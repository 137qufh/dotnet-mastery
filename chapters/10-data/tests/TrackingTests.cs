namespace DotNetMastery.Chapter10.Tests;

public class TrackingTests
{
    [Fact]
    public async Task Two_queries_for_the_same_key_return_one_instance()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry first = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        JournalEntry second = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Same(first, second);
        Assert.Equal(EntityState.Unchanged, db.Context.Entry(first).State);
    }

    [Fact]
    public async Task AsNoTracking_returns_a_detached_copy_with_the_stored_title()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry tracked = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        tracked.Title = "shipped";
        Assert.Equal(EntityState.Modified, db.Context.Entry(tracked).State);
        JournalEntry first = await db.Context.Entries.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        JournalEntry second = await db.Context.Entries.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        Assert.NotSame(first, second);
        Assert.Equal(EntityState.Detached, db.Context.Entry(first).State);
        Assert.Equal("ship", first.Title);
        Assert.Equal("shipped", tracked.Title);
    }

    [Fact]
    public async Task Add_is_added_until_save_then_unchanged()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry entry = EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work");
        db.Context.Entries.Add(entry);
        Assert.Equal(EntityState.Added, db.Context.Entry(entry).State);
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(EntityState.Unchanged, db.Context.Entry(entry).State);
    }

    [Fact]
    public async Task A_pooled_context_is_reused_with_an_empty_tracker()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
        PoolObservation observation = ContextPoolDemo.ObserveReuse(source);
        Assert.True(observation.SameInstance);
        Assert.Equal(2, observation.TrackedBeforeRelease);
        Assert.Equal(0, observation.TrackedAfterReuse);
    }
}
