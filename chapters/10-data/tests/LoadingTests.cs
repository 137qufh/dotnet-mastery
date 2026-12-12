namespace DotNetMastery.Chapter10.Tests;

public class LoadingTests
{
    [Fact]
    public async Task Three_entries_load_labels_in_four_commands()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Seed(db.Context, 3);
        db.Counter.Reset();
        IReadOnlyList<JournalEntry> entries = await EntryReader.LoadWithNPlusOne(db.Context, TestContext.Current.CancellationToken);
        Assert.Equal(3, entries.Count);
        Assert.All(entries, entry => Assert.Single(entry.Labels));
        Assert.Equal(4, db.Counter.Commands);
        Assert.Contains(db.Counter.Texts, sql => sql.Contains("WHERE \"e\".\"EntryId\" = @p", StringComparison.Ordinal) || sql.Contains("EntryId\" = @", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Include_is_one_left_join()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Seed(db.Context, 3);
        db.Counter.Reset();
        IReadOnlyList<JournalEntry> entries = await EntryReader.LoadWithInclude(db.Context, TestContext.Current.CancellationToken);
        Assert.Equal(3, entries.Sum(entry => entry.Labels.Count));
        Assert.Equal(1, db.Counter.Commands);
        Assert.Contains("LEFT JOIN", db.Counter.Texts[0], StringComparison.Ordinal);
        Assert.Contains("LEFT JOIN", EntryReader.IncludeSql(db.Context), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Split_query_is_two_commands()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Seed(db.Context, 3);
        db.Counter.Reset();
        IReadOnlyList<JournalEntry> entries = await EntryReader.LoadSplit(db.Context, TestContext.Current.CancellationToken);
        Assert.Equal(3, entries.Count);
        Assert.Equal(2, db.Counter.Commands);
        Assert.DoesNotContain("LEFT JOIN", db.Counter.Texts[0], StringComparison.Ordinal);
        Assert.Contains("INNER JOIN", db.Counter.Texts[1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Projection_selects_titles_in_one_command()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Seed(db.Context, 3);
        db.Counter.Reset();
        IReadOnlyList<string> titles = await EntryReader.ProjectTitles(db.Context, "ada", TestContext.Current.CancellationToken);
        Assert.Equal(["t0", "t1", "t2"], titles);
        Assert.Equal(1, db.Counter.Commands);
        Assert.Contains("\"Title\"", db.Counter.Texts[0], StringComparison.Ordinal);
        Assert.DoesNotContain("Origin_Source", db.Counter.Texts[0], StringComparison.Ordinal);
        Assert.DoesNotContain("JOIN", db.Counter.Texts[0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_empty_store_still_issues_the_entry_query()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        IReadOnlyList<JournalEntry> entries = await EntryReader.LoadWithNPlusOne(db.Context, TestContext.Current.CancellationToken);
        Assert.Empty(entries);
        Assert.Equal(1, db.Counter.Commands);
    }

    private static async Task Seed(JournalContext db, int count)
    {
        for (int i = 0; i < count; i++)
        {
            db.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "t" + i, "work"));
        }

        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
