using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.Sqlite;

namespace DotNetMastery.Capstone.Tests;

public class PersistenceTests
{
    [Fact]
    public void Migrate_creates_the_schema_on_an_empty_database()
    {
        string path = Path.Combine(Path.GetTempPath(), "forge-empty-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            var store = new ForgeStore("Data Source=" + path + ";Pooling=false");
            store.Migrate();
            using var connection = new SqliteConnection("Data Source=" + path + ";Pooling=false");
            connection.Open();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE name IN ('Entries','Outbox','Idempotency','__EFMigrationsHistory')";
            long count = (long)(command.ExecuteScalar() ?? 0L);
            Assert.Equal(4, count);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task An_entry_survives_reopening_the_same_database_file()
    {
        string path = Path.Combine(Path.GetTempPath(), "forge-restart-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            var store = new ForgeStore("Data Source=" + path + ";Pooling=false");
            store.Migrate();
            CreateOutcome created = await store.CreateAsync("ada", "2026-12-05", "ship", "work", "restart-1", TestContext.Current.CancellationToken);
            Assert.True(created.Success);

            var reopened = new ForgeStore("Data Source=" + path + ";Pooling=false");
            reopened.Migrate();
            ForgeEntry? found = await reopened.FindAsync(created.Entry!.Id, TestContext.Current.CancellationToken);
            Assert.NotNull(found);
            Assert.Equal("ship", found.Title);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task Http_create_survives_a_new_host_on_the_same_file()
    {
        string path = Path.Combine(Path.GetTempPath(), "forge-host-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            await using (var first = new ForgeFactory(path))
            {
                HttpClient client = first.ClientFor("ada");
                using HttpRequestMessage request = new(HttpMethod.Post, "/entries")
                {
                    Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
                };
                request.Headers.TryAddWithoutValidation("Idempotency-Key", "host-1");
                HttpResponseMessage created = await client.SendAsync(request, TestContext.Current.CancellationToken);
                Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            }

            await using var second = new ForgeFactory(path);
            HttpClient again = second.ClientFor("ada");
            ForgeEntry[]? rows = await again.GetFromJsonAsync<ForgeEntry[]>("/entries?tag=work", TestContext.Current.CancellationToken);
            Assert.NotNull(rows);
            Assert.Contains(rows, row => row.Title == "ship");
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task Rename_and_the_outbox_commit_together()
    {
        string path = Path.Combine(Path.GetTempPath(), "forge-tx-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            var store = new ForgeStore("Data Source=" + path + ";Pooling=false");
            store.Migrate();
            CreateOutcome created = await store.CreateAsync("ada", "2026-12-05", "ship", "work", "tx-1", TestContext.Current.CancellationToken);
            RenameOutcome renamed = await store.RenameAsync("ada", created.Entry!.Id, "land", TestContext.Current.CancellationToken);
            Assert.True(renamed.Success);
            await using ForgeContext db = store.Open();
            Assert.Equal("land", (await db.Entries.FindAsync([created.Entry.Id], TestContext.Current.CancellationToken))!.Title);
            Assert.Contains(db.Outbox, row => row.Kind == "entry.renamed" && row.Payload == "land");
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
