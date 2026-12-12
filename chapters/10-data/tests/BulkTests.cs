namespace DotNetMastery.Chapter10.Tests;

public class BulkTests
{
    [Fact]
    public async Task ExecuteUpdate_does_not_refresh_the_tracked_tag()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry tracked = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        int updated = await BulkEdits.Retag(db.Context, "ada", "later", TestContext.Current.CancellationToken);
        Assert.Equal(1, updated);
        Assert.Equal("work", tracked.Tag);
        Assert.Equal(EntityState.Unchanged, db.Context.Entry(tracked).State);
        Assert.Contains("UPDATE \"Entries\"", db.Counter.Texts[^1], StringComparison.Ordinal);
        Assert.Contains("NOT (\"e\".\"Archived\")", db.Counter.Texts[^1], StringComparison.Ordinal);
        await db.Context.Entry(tracked).ReloadAsync(TestContext.Current.CancellationToken);
        Assert.Equal("later", tracked.Tag);
    }

    [Fact]
    public async Task ExecuteDelete_removes_the_owner_without_a_tracked_delete()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        int deleted = await BulkEdits.DeleteOwner(db.Context, "bea", TestContext.Current.CancellationToken);
        Assert.Equal(1, deleted);
        Assert.Equal(0, await db.Context.Entries.CountAsync(e => e.Owner == "bea", TestContext.Current.CancellationToken));
        Assert.Equal(0, await BulkEdits.DeleteOwner(db.Context, "missing", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ExecuteUpdate_skips_archived_rows()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry hidden = EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "secret", "work");
        hidden.Archived = true;
        db.Context.Entries.Add(hidden);
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        int updated = await BulkEdits.Retag(db.Context, "ada", "later", TestContext.Current.CancellationToken);
        Assert.Equal(0, updated);
        using Microsoft.Data.Sqlite.SqliteCommand command = db.Keep.CreateCommand();
        command.CommandText = "SELECT Tag FROM Entries WHERE Owner = 'ada'";
        Assert.Equal("work", command.ExecuteScalar());
    }

    [Fact]
    public async Task Three_inserts_are_six_commands_on_sqlite()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        for (int i = 0; i < 3; i++)
        {
            db.Context.Entries.Add(EntryFactory.Create("b" + i, new DateOnly(2026, 12, 5), "t", "work"));
        }

        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(6, db.Counter.Commands);
        Assert.Equal(3, db.Counter.Texts.Count(sql => sql.Contains("INSERT INTO \"Entries\"", StringComparison.Ordinal)));
        Assert.Equal(3, db.Counter.Texts.Count(sql => sql.Contains("INSERT INTO \"EntryLabels\"", StringComparison.Ordinal)));
    }
}
