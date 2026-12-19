using System.Net;
using System.Net.Http.Json;

namespace DotNetMastery.Capstone.Tests;

public class HostTests
{
    [Fact]
    public async Task Create_list_rename_report_and_import_round_trip()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor("ada");
        using HttpRequestMessage create = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        create.Headers.TryAddWithoutValidation("Idempotency-Key", "round-1");
        HttpResponseMessage created = await client.SendAsync(create, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        ForgeEntry? entry = await created.Content.ReadFromJsonAsync<ForgeEntry>(TestContext.Current.CancellationToken);
        Assert.NotNull(entry);

        using HttpRequestMessage replay = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        replay.Headers.TryAddWithoutValidation("Idempotency-Key", "round-1");
        HttpResponseMessage replayed = await client.SendAsync(replay, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, replayed.StatusCode);

        ForgeEntry[]? listed = await client.GetFromJsonAsync<ForgeEntry[]>("/entries?tag=work", TestContext.Current.CancellationToken);
        Assert.NotNull(listed);
        Assert.Single(listed);

        HttpResponseMessage renamed = await client.PutAsync("/entries/" + entry.Id + "/title", ForgeFactory.Json("""{"title":"land"}"""), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);

        string report = await client.GetStringAsync("/reports/2026-12-05", TestContext.Current.CancellationToken);
        Assert.Contains("land", report, StringComparison.Ordinal);

        using HttpRequestMessage import = new(HttpMethod.Post, "/imports")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"note","tag":"work","key":"imp-1"}"""),
        };
        HttpResponseMessage imported = await client.SendAsync(import, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, imported.StatusCode);

        string audit = await client.GetStringAsync("/audit/land", TestContext.Current.CancellationToken);
        Assert.Equal("audit:land", audit);
    }

    [Fact]
    public void Self_check_rejects_a_short_signing_key()
    {
        using var error = new StringWriter();
        Assert.Equal(1, ForgeSelfCheck.Run("short", error));
        Assert.Contains("SigningKey", error.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Self_check_accepts_the_pinned_runtime()
    {
        using var error = new StringWriter();
        Assert.Equal(0, ForgeSelfCheck.Run(ForgeFactory.Key, error));
    }
}
