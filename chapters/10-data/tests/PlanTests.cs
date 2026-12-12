namespace DotNetMastery.Chapter10.Tests;

public class PlanTests
{
    [Fact]
    public async Task The_owner_filter_searches_the_index()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IReadOnlyList<string> lines = PlanReader.Explain(db.Keep, PlanQuery.Owner);
        Assert.Contains(lines, line => line.Contains("SEARCH Entries USING INDEX IX_Entries_Owner", StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_title_filter_scans()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        IReadOnlyList<string> lines = PlanReader.Explain(db.Keep, PlanQuery.Title);
        Assert.Contains(lines, line => line.Contains("SCAN Entries", StringComparison.Ordinal));
    }

    [Fact]
    public void An_unknown_plan_is_rejected()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();
        Assert.Throws<ArgumentOutOfRangeException>(() => PlanReader.Explain(connection, (PlanQuery)99));
    }
}
