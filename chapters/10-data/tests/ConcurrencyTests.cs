namespace DotNetMastery.Chapter10.Tests;

public class ConcurrencyTests
{
    [Fact]
    public async Task The_second_context_fails_with_the_row_count_message()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = Source(db);
        await using JournalContext winner = JournalDatabase.Create(source);
        await using JournalContext loser = JournalDatabase.Create(source);
        JournalEntry left = await winner.Entries.SingleAsync(TestContext.Current.CancellationToken);
        JournalEntry right = await loser.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, left.Version);
        Assert.Equal(0, right.Version);
        left.Title = "alpha";
        await winner.SaveChangesAsync(TestContext.Current.CancellationToken);
        right.Title = "beta";
        DbUpdateConcurrencyException ex = await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => loser.SaveChangesAsync(TestContext.Current.CancellationToken));
        Assert.Contains("expected to affect 1 row(s), but actually affected 0 row(s)", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Merge_keeps_both_titles_and_advances_the_version()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = Source(db);
        await using JournalContext winner = JournalDatabase.Create(source);
        await using JournalContext loser = JournalDatabase.Create(source);
        JournalEntry left = await winner.Entries.SingleAsync(TestContext.Current.CancellationToken);
        JournalEntry right = await loser.Entries.SingleAsync(TestContext.Current.CancellationToken);
        left.Title = "alpha";
        await winner.SaveChangesAsync(TestContext.Current.CancellationToken);
        string merged = await EntryWriter.Merge(loser, right, "beta", TestContext.Current.CancellationToken);
        Assert.Equal("alpha|beta", merged);
        await using JournalContext check = JournalDatabase.Create(source);
        JournalEntry stored = await check.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("alpha|beta", stored.Title);
        Assert.Equal(2, stored.Version);
    }

    [Fact]
    public async Task Merge_without_a_conflict_stores_the_incoming_title()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry entry = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        string merged = await EntryWriter.Merge(db.Context, entry, "shipped", TestContext.Current.CancellationToken);
        Assert.Equal("shipped", merged);
        Assert.Equal(1, entry.Version);
    }

    [Fact]
    public async Task Merge_of_the_same_title_after_a_conflict_does_not_append()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = Source(db);
        await using JournalContext winner = JournalDatabase.Create(source);
        await using JournalContext loser = JournalDatabase.Create(source);
        JournalEntry left = await winner.Entries.SingleAsync(TestContext.Current.CancellationToken);
        JournalEntry right = await loser.Entries.SingleAsync(TestContext.Current.CancellationToken);
        left.Title = "alpha";
        await winner.SaveChangesAsync(TestContext.Current.CancellationToken);
        string merged = await EntryWriter.Merge(loser, right, "alpha", TestContext.Current.CancellationToken);
        Assert.Equal("alpha", merged);
    }

    private static string Source(MemoryDb db) =>
        db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
}
