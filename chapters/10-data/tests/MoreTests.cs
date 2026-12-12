namespace DotNetMastery.Chapter10.Tests;

public class MoreTests
{
    [Fact]
    public async Task The_script_names_both_migrations()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string script = JournalMigrator.Script(db.Context);
        Assert.Contains("20261212000000_InitialJournal", script, StringComparison.Ordinal);
        Assert.Contains("20261212000100_BackfillOrigin", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_archived_title_is_absent_from_the_projection()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        JournalEntry hidden = EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "secret", "work");
        hidden.Archived = true;
        db.Context.Entries.Add(hidden);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["ship"], await EntryReader.ProjectTitles(db.Context, "ada", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task The_compiled_query_returns_the_tracked_instance()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
        await using JournalContext other = JournalDatabase.Create(source);
        JournalEntry tracked = await other.Entries.SingleAsync(TestContext.Current.CancellationToken);
        tracked.Title = "local";
        JournalEntry? compiled = await JournalQueries.FindCompiled(other, tracked.Id, TestContext.Current.CancellationToken);
        Assert.Same(tracked, compiled);
        Assert.Equal("local", compiled!.Title);
    }

    [Fact]
    public async Task A_second_context_sees_a_committed_title()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string source = db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal);
        await using JournalContext other = JournalDatabase.Create(source);
        Assert.Equal("ship", (await other.Entries.SingleAsync(TestContext.Current.CancellationToken)).Title);
    }

    [Fact]
    public async Task The_title_plan_does_not_use_the_owner_index()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        string plan = string.Join("\n", PlanReader.Explain(db.Keep, PlanQuery.Title));
        Assert.Contains("SCAN Entries", plan, StringComparison.Ordinal);
        Assert.DoesNotContain("IX_Entries_Owner", plan, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Opening_resets_the_counter_after_ensure_created()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Equal(0, db.Counter.Commands);
    }

    [Fact]
    public async Task Create_without_a_counter_still_saves()
    {
        string source = JournalDatabase.MemorySource();
        await using Microsoft.Data.Sqlite.SqliteConnection keep = JournalDatabase.Open(source);
        await using JournalContext db = JournalDatabase.Create(source);
        await db.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);
        db.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(1, await db.Entries.CountAsync(TestContext.Current.CancellationToken));
        _ = keep;
    }

    [Fact]
    public async Task Filter_sql_rejects_a_null_context()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Throws<ArgumentNullException>(() => JournalQueries.FilterSql(null!, "ada", new DateOnly(2026, 12, 5)));
        _ = db;
    }

    [Fact]
    public async Task Include_sql_rejects_a_null_context()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.Throws<ArgumentNullException>(() => EntryReader.IncludeSql(null!));
        _ = db;
    }

    [Fact]
    public async Task Two_entries_get_distinct_ids()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        db.Context.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 5), "note", "home"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        int[] ids = await db.Context.Entries.OrderBy(e => e.Id).Select(e => e.Id.Value).ToArrayAsync(TestContext.Current.CancellationToken);
        Assert.Equal([1, 2], ids);
    }

    [Fact]
    public async Task The_savepoint_does_not_leave_the_second_title()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await SavepointLab.KeepTheMark(db.Context, TestContext.Current.CancellationToken);
        Assert.Empty(DapperReport.Titles(db.Keep, "missing"));
        Assert.Equal(["one"], DapperReport.Titles(db.Keep, "cy"));
    }

    [Fact]
    public void Create_rejects_a_null_owner()
    {
        Assert.Throws<ArgumentNullException>(() => EntryFactory.Create(null!, new DateOnly(2026, 12, 5), "ship", "work"));
    }

    [Fact]
    public void Create_rejects_a_null_tag()
    {
        Assert.Throws<ArgumentNullException>(() => EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", null!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("ab")]
    [InlineData("abc")]
    [InlineData("ship")]
    [InlineData("note")]
    [InlineData("tools")]
    [InlineData("journal")]
    [InlineData("x")]
    [InlineData("yy")]
    [InlineData("zzz")]
    [InlineData("work")]
    [InlineData("home")]
    [InlineData("plain")]
    [InlineData("backfill")]
    [InlineData("changed")]
    [InlineData("alpha")]
    [InlineData("beta")]
    public void Odd_length_matches_the_remainder(string title)
    {
        Assert.Equal(title.Length % 2 == 1, TitleRules.OddLength(title));
    }

    [Theory]
    [InlineData("ada")]
    [InlineData("bea")]
    [InlineData("cy")]
    [InlineData("io")]
    [InlineData("nyx")]
    [InlineData("omo")]
    [InlineData("pa")]
    [InlineData("qu")]
    [InlineData("rae")]
    [InlineData("sol")]
    [InlineData("tao")]
    [InlineData("uma")]
    public async Task Each_owner_is_returned_only_by_its_parameter(string owner)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        foreach (string name in new[] { "ada", "bea", "cy", "io", "nyx", "omo", "pa", "qu", "rae", "sol", "tao", "uma" })
        {
            db.Context.Entries.Add(EntryFactory.Create(name, new DateOnly(2026, 12, 5), name, "work"));
        }

        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal([owner], DapperReport.Titles(db.Keep, owner));
    }
}
