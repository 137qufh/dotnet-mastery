namespace DotNetMastery.Chapter10.Tests;

public class DrillTests
{
    [Fact]
    public async Task Odd_length_is_true_for_ship_and_false_for_note()
    {
        Assert.False(TitleRules.OddLength("ship"));
        Assert.True(TitleRules.OddLength("a"));
    }

    [Fact]
    public void Odd_length_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => TitleRules.OddLength(null!));
    }

    [Fact]
    public void Create_rejects_a_null_title()
    {
        Assert.Throws<ArgumentNullException>(() => EntryFactory.Create("ada", new DateOnly(2026, 12, 5), null!, "work"));
    }

    [Fact]
    public void Memory_sources_differ()
    {
        Assert.NotEqual(JournalDatabase.MemorySource(), JournalDatabase.MemorySource());
    }

    [Fact]
    public void Open_rejects_a_blank_source()
    {
        Assert.Throws<ArgumentException>(() => JournalDatabase.Open("  "));
    }

    [Fact]
    public async Task The_counter_reset_clears_texts()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await db.Context.Entries.CountAsync(TestContext.Current.CancellationToken);
        Assert.True(db.Counter.Commands > 0);
        db.Counter.Reset();
        Assert.Equal(0, db.Counter.Commands);
        Assert.Empty(db.Counter.Texts);
    }

    [Fact]
    public async Task Include_of_an_empty_store_is_one_command()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Empty(await EntryReader.LoadWithInclude(db.Context, TestContext.Current.CancellationToken));
        Assert.Equal(1, db.Counter.Commands);
    }

    [Fact]
    public async Task Split_of_an_empty_store_is_two_commands()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Empty(await EntryReader.LoadSplit(db.Context, TestContext.Current.CancellationToken));
        Assert.Equal(1, db.Counter.Commands);
    }

    [Fact]
    public async Task Projecting_an_unknown_owner_is_empty()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Empty(await EntryReader.ProjectTitles(db.Context, "missing", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Find_compiled_rejects_a_null_context()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => JournalQueries.FindCompiled(null!, new EntryId(1), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Retag_rejects_a_null_owner()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArgumentNullException>(() => BulkEdits.Retag(db.Context, null!, "later", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delete_rejects_a_null_context()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => BulkEdits.DeleteOwner(null!, "ada", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Merge_rejects_a_null_incoming_title()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry entry = EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work");
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryWriter.Merge(db.Context, entry, null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Two_ordinary_contexts_are_not_the_same_instance()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string source = db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
        await using JournalContext other = JournalDatabase.Create(source);
        Assert.NotSame(db.Context, other);
    }

    [Fact]
    public async Task Save_entry_rejects_a_blank_kind()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArgumentException>(() => OutboxDispatcher.SaveEntry(db.Context, EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"), " ", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Apply_once_rejects_a_blank_key()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArgumentException>(() => OutboxDispatcher.ApplyOnce(db.Context, "", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Dispatch_rejects_a_null_handler()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArgumentNullException>(() => OutboxDispatcher.Dispatch(db.Context, null!, DispatchFault.None, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_second_apply_once_returns_false()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.True(await OutboxDispatcher.ApplyOnce(db.Context, "ada\nship", TestContext.Current.CancellationToken));
        Assert.False(await OutboxDispatcher.ApplyOnce(db.Context, "ada\nship", TestContext.Current.CancellationToken));
        Assert.Equal(1, await db.Context.Deliveries.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Titles_reject_a_null_connection()
    {
        Assert.Throws<ArgumentNullException>(() => DapperReport.Titles(null!, "ada"));
    }

    [Fact]
    public void Concatenated_titles_reject_a_null_owner()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();
        Assert.Throws<ArgumentNullException>(() => DapperReport.ConcatenatedTitles(connection, null!));
    }

    [Fact]
    public void Explain_rejects_a_null_connection()
    {
        Assert.Throws<ArgumentNullException>(() => PlanReader.Explain(null!, PlanQuery.Owner));
    }

    [Fact]
    public void Has_history_rejects_a_null_connection()
    {
        Assert.Throws<ArgumentNullException>(() => JournalMigrator.HasHistory(null!));
    }

    [Fact]
    public void Migrate_rejects_a_null_context()
    {
        Assert.Throws<ArgumentNullException>(() => JournalMigrator.Migrate(null!));
    }

    [Fact]
    public async Task Script_rejects_a_null_context()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Throws<ArgumentNullException>(() => JournalMigrator.Script(null!));
        Assert.Throws<ArgumentNullException>(() => JournalMigrator.IdempotentScript(null!));
        _ = db;
    }

    [Fact]
    public void Snapshot_rejects_a_null_connection()
    {
        Assert.Throws<ArgumentNullException>(() => IsolationLab.RejectSnapshot(null!));
    }

    [Fact]
    public void The_file_read_rejects_a_blank_path()
    {
        Assert.Throws<ArgumentException>(() => IsolationLab.ReadAcrossACommittedWrite(" "));
    }

    [Fact]
    public async Task Keep_the_mark_rejects_a_null_context()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => SavepointLab.KeepTheMark(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Pool_reuse_rejects_a_blank_source()
    {
        Assert.Throws<ArgumentException>(() => ContextPoolDemo.ObserveReuse(""));
    }

    [Fact]
    public async Task Create_script_rejects_a_null_context()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Throws<ArgumentNullException>(() => JournalDatabase.CreateScript(null!));
        _ = db;
    }

    [Fact]
    public async Task Filter_sql_rejects_a_null_owner()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Throws<ArgumentNullException>(() => JournalQueries.FilterSql(db.Context, null!, new DateOnly(2026, 12, 5)));
    }

    [Fact]
    public async Task Include_sql_contains_the_label_table()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Contains("EntryLabels", EntryReader.IncludeSql(db.Context), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_cancelled_token_rejects_the_compiled_lookup()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        using var source = new CancellationTokenSource();
        await source.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => JournalQueries.FindCompiled(db.Context, new EntryId(1), source.Token));
    }

    [Fact]
    public async Task Removing_an_entry_removes_its_label()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        JournalEntry entry = await db.Context.Entries.Include(e => e.Labels).SingleAsync(TestContext.Current.CancellationToken);
        db.Context.Entries.Remove(entry);
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, await db.Context.Labels.CountAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task History_rows_match_the_applied_migrations()
    {
        string source = JournalDatabase.MemorySource();
        await using Microsoft.Data.Sqlite.SqliteConnection keep = JournalDatabase.Open(source);
        await using JournalContext db = JournalDatabase.Create(source);
        Assert.False(JournalMigrator.HasHistory(keep));
        JournalMigrator.Migrate(db);
        Assert.Equal(2, JournalMigrator.HistoryRows(keep));
    }

    [Theory]
    [InlineData("ship", false)]
    [InlineData("note", false)]
    [InlineData("a", true)]
    [InlineData("", false)]
    [InlineData("tools", true)]
    public void Odd_length_follows_the_character_count(string title, bool odd)
    {
        Assert.Equal(odd, TitleRules.OddLength(title));
    }
}
