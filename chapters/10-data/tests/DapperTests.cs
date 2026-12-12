namespace DotNetMastery.Chapter10.Tests;

public class DapperTests
{
    [Fact]
    public async Task A_parameter_does_not_treat_quotes_as_sql()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        const string Owner = "x' OR '1'='1";
        Assert.Empty(DapperReport.Titles(db.Keep, Owner));
        Assert.Equal(0, DapperReport.CountOwner(db.Keep, Owner));
        Assert.Equal(["note", "ship"], DapperReport.ConcatenatedTitles(db.Keep, Owner).OrderBy(title => title, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public async Task The_parameterized_query_returns_one_owner()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["ship"], DapperReport.Titles(db.Keep, "ada"));
    }

    [Theory]
    [InlineData("ada", 1)]
    [InlineData("bea", 1)]
    [InlineData("cy", 0)]
    [InlineData("", 0)]
    public async Task Count_matches_the_owner_exactly(string owner, int expected)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(expected, DapperReport.CountOwner(db.Keep, owner));
    }
}
