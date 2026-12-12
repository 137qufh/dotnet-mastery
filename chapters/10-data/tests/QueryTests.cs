namespace DotNetMastery.Chapter10.Tests;

public class QueryTests
{
    [Fact]
    public async Task String_length_translates_to_the_sqlite_length_function()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "no", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        IReadOnlyList<string> titles = await JournalQueries.TitlesLongerThan(db.Context, 3, TestContext.Current.CancellationToken);
        Assert.Equal(["ship"], titles);
        Assert.Contains("length(\"e\".\"Title\")", db.Counter.Texts[^1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_local_method_is_not_translated()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        InvalidOperationException ex = await Assert.ThrowsAsync<InvalidOperationException>(() => JournalQueries.CountOddTitles(db.Context, TestContext.Current.CancellationToken));
        Assert.Contains("could not be translated", ex.Message, StringComparison.Ordinal);
        Assert.Contains("TitleRules.OddLength", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_compiled_query_finds_an_entry_by_its_typed_id()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry? found = await JournalQueries.FindCompiled(db.Context, new EntryId(1), TestContext.Current.CancellationToken);
        Assert.NotNull(found);
        Assert.Equal("ship", found.Title);
        Assert.Null(await JournalQueries.FindCompiled(db.Context, new EntryId(9), TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(3, 1)]
    [InlineData(4, 0)]
    [InlineData(80, 0)]
    public async Task Titles_longer_than_a_boundary_are_filtered_in_the_database(int length, int expected)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "no", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IReadOnlyList<string> titles = await JournalQueries.TitlesLongerThan(db.Context, length, TestContext.Current.CancellationToken);
        Assert.Equal(expected, titles.Count);
    }
}
