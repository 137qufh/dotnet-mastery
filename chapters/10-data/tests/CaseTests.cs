namespace DotNetMastery.Chapter10.Tests;

public class CaseTests
{
    [Fact]
    public async Task An_entry_with_no_label_still_queries_once_per_entry()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry entry = EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work");
        entry.Labels.Clear();
        db.Context.Entries.Add(entry);
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        IReadOnlyList<JournalEntry> loaded = await EntryReader.LoadWithNPlusOne(db.Context, TestContext.Current.CancellationToken);
        Assert.Empty(Assert.Single(loaded).Labels);
        Assert.Equal(2, db.Counter.Commands);
    }

    [Fact]
    public async Task Include_does_not_track_when_asked_not_to()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.Context.ChangeTracker.Clear();
        JournalEntry entry = await db.Context.Entries.AsNoTracking().Include(e => e.Labels).SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(EntityState.Detached, db.Context.Entry(entry).State);
        Assert.Equal("work", Assert.Single(entry.Labels).Name);
    }

    [Fact]
    public async Task Insert_command_text_uses_parameters()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Contains("@p0", db.Counter.Texts[0], StringComparison.Ordinal);
        Assert.DoesNotContain("'ship'", db.Counter.Texts[0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Execute_delete_removes_the_label_as_well()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        await BulkEdits.DeleteOwner(db.Context, "ada", TestContext.Current.CancellationToken);
        using Microsoft.Data.Sqlite.SqliteCommand command = db.Keep.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM EntryLabels";
        Assert.Equal(0L, (long)command.ExecuteScalar()!);
    }

    [Fact]
    public async Task Commit_keeps_the_row()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await using var transaction = await db.Context.Database.BeginTransactionAsync(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        await transaction.CommitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(1, await db.Context.Entries.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Two_outbox_messages_stop_at_the_first_when_ack_crashes()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(db.Context, EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"), "entry-added", TestContext.Current.CancellationToken);
        await OutboxDispatcher.SaveEntry(db.Context, EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"), "entry-added", TestContext.Current.CancellationToken);
        int applied = 0;
        var handler = new CountingHandler(db.Context, () => applied++);
        await Assert.ThrowsAsync<DispatchInterruptedException>(() => OutboxDispatcher.Dispatch(db.Context, handler, DispatchFault.BeforeAck, TestContext.Current.CancellationToken));
        Assert.Equal(1, applied);
        Assert.Equal(2, await db.Context.Outbox.CountAsync(message => message.DeliveryCount == 0, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Distinct_keys_both_apply()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.True(await OutboxDispatcher.ApplyOnce(db.Context, "ada\nship", TestContext.Current.CancellationToken));
        Assert.True(await OutboxDispatcher.ApplyOnce(db.Context, "bea\nnote", TestContext.Current.CancellationToken));
        Assert.Equal(2, await db.Context.Deliveries.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task The_create_script_names_every_table()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string script = JournalDatabase.CreateScript(db.Context);
        Assert.Contains("EntryLabels", script, StringComparison.Ordinal);
        Assert.Contains("Outbox", script, StringComparison.Ordinal);
        Assert.Contains("Deliveries", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_owner_plan_is_not_a_scan()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string plan = string.Join("\n", PlanReader.Explain(db.Keep, PlanQuery.Owner));
        Assert.DoesNotContain("SCAN Entries", plan, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_blank_title_is_stored()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal("", (await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken)).Title);
    }

    [Fact]
    public async Task Sqlite_stores_an_owner_past_the_model_maximum()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string owner = new('o', 41);
        db.Context.Entries.Add(EntryFactory.Create(owner, new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(41, (await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken)).Owner.Length);
    }

    [Fact]
    public async Task Repeated_saves_increment_the_version()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry entry = await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken);
        entry.Title = "one";
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        entry.Title = "two";
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, entry.Version);
        Assert.Equal("two", entry.Title);
    }

    [Theory]
    [InlineData("x' OR '1'='1")]
    [InlineData("' OR '1'='1")]
    [InlineData("nope' OR '1'='1")]
    public async Task Parameterized_counts_stay_zero_for_hostile_owners(string owner)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, DapperReport.CountOwner(db.Keep, owner));
        Assert.Empty(DapperReport.Titles(db.Keep, owner));
        Assert.Equal(2, DapperReport.ConcatenatedTitles(db.Keep, owner).Count);
    }

    [Theory]
    [InlineData(2026, 12, 5)]
    [InlineData(2026, 1, 1)]
    [InlineData(2024, 2, 29)]
    [InlineData(2026, 12, 31)]
    public async Task A_date_round_trips_as_an_iso_value(int year, int month, int day)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        var date = new DateOnly(year, month, day);
        db.Context.Entries.Add(EntryFactory.Create("ada", date, "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(date, (await db.Context.Entries.SingleAsync(TestContext.Current.CancellationToken)).Day);
    }
}
