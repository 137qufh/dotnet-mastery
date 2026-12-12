namespace DotNetMastery.Chapter10.Tests;

public class TableTests
{
    [Theory]
    [InlineData("ada", "ship")]
    [InlineData("bea", "note")]
    [InlineData("cy", "one")]
    public async Task A_parameterized_title_matches_that_owner(string owner, string title)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        db.Context.Entries.Add(EntryFactory.Create("cy", new DateOnly(2026, 12, 5), "one", "t"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal([title], DapperReport.Titles(db.Keep, owner));
    }

    [Theory]
    [InlineData(0, "ship")]
    [InlineData(3, "ship")]
    [InlineData(4, "")]
    public async Task Length_filter_keeps_ship_until_the_length_passes_four(int length, string expected)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IReadOnlyList<string> titles = await JournalQueries.TitlesLongerThan(db.Context, length, TestContext.Current.CancellationToken);
        Assert.Equal(expected, string.Join(",", titles));
    }

    [Theory]
    [InlineData("work")]
    [InlineData("home")]
    [InlineData("t")]
    public async Task The_label_stores_the_tag(string tag)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", tag));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(tag, (await db.Context.Labels.SingleAsync(TestContext.Current.CancellationToken)).Name);
    }
}
