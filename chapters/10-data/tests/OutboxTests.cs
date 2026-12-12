namespace DotNetMastery.Chapter10.Tests;

public class OutboxTests
{
    [Fact]
    public async Task The_entry_and_the_message_commit_together()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        EntryId id = await OutboxDispatcher.SaveEntry(
            db.Context,
            EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"),
            "entry-added",
            TestContext.Current.CancellationToken);
        Assert.Equal(1, id.Value);
        Assert.Equal(1, await db.Context.Entries.CountAsync(TestContext.Current.CancellationToken));
        OutboxMessage message = await db.Context.Outbox.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("entry-added", message.Kind);
        Assert.Equal("ship", message.Payload);
        Assert.Equal("ada\nship", message.IdempotencyKey);
        Assert.Equal(0, message.DeliveryCount);
    }

    [Fact]
    public async Task A_rollback_leaves_neither_row()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await using var transaction = await db.Context.Database.BeginTransactionAsync(TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(
            db.Context,
            EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"),
            "entry-added",
            TestContext.Current.CancellationToken);
        await transaction.RollbackAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, await db.Context.Entries.CountAsync(TestContext.Current.CancellationToken));
        Assert.Equal(0, await db.Context.Outbox.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_committed_message_survives_until_a_later_dispatch()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(
            db.Context,
            EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"),
            "entry-added",
            TestContext.Current.CancellationToken);
        int applied = 0;
        string source = db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
        await using JournalContext later = JournalDatabase.Create(source);
        var handler = new CountingHandler(later, () => applied++);
        Assert.Equal(0, (await later.Outbox.SingleAsync(TestContext.Current.CancellationToken)).DeliveryCount);
        int delivered = await OutboxDispatcher.Dispatch(later, handler, DispatchFault.None, TestContext.Current.CancellationToken);
        Assert.Equal(1, delivered);
        Assert.Equal(1, applied);
        Assert.Equal(1, handler.Calls);
        Assert.Equal(1, (await later.Outbox.SingleAsync(TestContext.Current.CancellationToken)).DeliveryCount);
    }

    [Fact]
    public async Task A_second_dispatch_does_not_call_the_handler()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(
            db.Context,
            EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"),
            "entry-added",
            TestContext.Current.CancellationToken);
        int applied = 0;
        var handler = new CountingHandler(db.Context, () => applied++);
        await OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.None, TestContext.Current.CancellationToken);
        int second = await OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.None, TestContext.Current.CancellationToken);
        Assert.Equal(0, second);
        Assert.Equal(1, handler.Calls);
        Assert.Equal(1, applied);
    }

    [Fact]
    public async Task A_crash_before_ack_redelivers_without_a_second_side_effect()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(
            db.Context,
            EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"),
            "entry-added",
            TestContext.Current.CancellationToken);
        int applied = 0;
        var handler = new CountingHandler(db.Context, () => applied++);
        await Assert.ThrowsAsync<DispatchInterruptedException>(() => OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.BeforeAck, TestContext.Current.CancellationToken));
        Assert.Equal(1, applied);
        Assert.Equal(0, (await db.Context.Outbox.SingleAsync(TestContext.Current.CancellationToken)).DeliveryCount);
        int delivered = await OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.None, TestContext.Current.CancellationToken);
        Assert.Equal(1, delivered);
        Assert.Equal(1, applied);
        Assert.Equal(2, handler.Calls);
        Assert.Equal(1, await db.Context.Deliveries.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Dispatch_with_no_messages_returns_zero()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        var handler = new CountingHandler(db.Context, () => { });
        Assert.Equal(0, await OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.None, TestContext.Current.CancellationToken));
        Assert.Equal(0, handler.Calls);
    }
}
