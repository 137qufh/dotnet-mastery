namespace DotNetMastery.Chapter10.Tests;

public class ModelTests
{
    [Fact]
    public async Task A_saved_entry_round_trips_id_origin_and_tone()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry stored = await db.Context.Entries.SingleAsync(e => e.Owner == "ada", TestContext.Current.CancellationToken);
        Assert.Equal(1, stored.Id.Value);
        Assert.Equal("journal", stored.Origin.Source);
        Assert.Equal(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero), stored.Origin.WrittenAt);
        Assert.Equal("plain", stored.Tone.Name);
        Assert.Equal(1, stored.Tone.Rank);
        Assert.Equal(0, stored.Version);
    }

    [Fact]
    public async Task Sqlite_stores_a_title_longer_than_the_model_maximum()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string title = new('a', 81);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), title, "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry stored = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(81, stored.Title.Length);
    }

    [Fact]
    public async Task A_missing_owner_fails_on_save()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.ChangeTracker.Entries<JournalEntry>().Single().Property(e => e.Owner).CurrentValue = null!;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.Context.SaveChangesAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task The_filter_sql_contains_the_owner_the_day_and_the_archived_predicate()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string sql = JournalQueries.FilterSql(db.Context, "ada", new DateOnly(2026, 12, 5));
        Assert.Contains("NOT (\"e\".\"Archived\")", sql, StringComparison.Ordinal);
        Assert.Contains("'ada'", sql, StringComparison.Ordinal);
        Assert.Contains("'2026-12-05'", sql, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Archived_rows_are_hidden_from_ef_and_visible_to_dapper()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry hidden = EntryFactory.Create("hid", new DateOnly(2026, 12, 5), "secret", "work");
        hidden.Archived = true;
        db.Context.Entries.Add(hidden);
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, await db.Context.Entries.CountAsync(e => e.Owner == "hid", TestContext.Current.CancellationToken));
        Assert.Equal(1, DapperReport.CountOwner(db.Keep, "hid"));
    }

    [Fact]
    public async Task Create_script_names_the_entries_table_and_the_owner_index()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string script = JournalDatabase.CreateScript(db.Context);
        Assert.Contains("CREATE TABLE \"Entries\"", script, StringComparison.Ordinal);
        Assert.Contains("IX_Entries_Owner", script, StringComparison.Ordinal);
    }

    [Fact]
    public void Configure_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => JournalModel.Configure(null!));
    }
}
