namespace DotNetMastery.Chapter10.Tests;

public class EdgeTests
{
    [Fact]
    public async Task Load_with_n_plus_one_rejects_null()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryReader.LoadWithNPlusOne(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Load_with_include_rejects_null()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryReader.LoadWithInclude(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Load_split_rejects_null()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryReader.LoadSplit(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Project_titles_rejects_a_null_owner()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArgumentNullException>(() => EntryReader.ProjectTitles(db.Context, null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Titles_longer_than_rejects_null()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => JournalQueries.TitlesLongerThan(null!, 1, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Count_odd_titles_rejects_null()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => JournalQueries.CountOddTitles(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Create_rejects_a_blank_source_string()
    {
        Assert.Throws<ArgumentException>(() => JournalDatabase.Create(""));
    }

    [Fact]
    public void Count_owner_rejects_a_null_owner()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();
        Assert.Throws<ArgumentNullException>(() => DapperReport.CountOwner(connection, null!));
    }

    [Fact]
    public async Task One_insert_is_two_commands()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, db.Counter.Commands);
        Assert.Contains("RETURNING \"Id\"", db.Counter.Texts[0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_day_filter_uses_an_iso_date_literal()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        int count = await db.Context.Entries.CountAsync(e => e.Day == new DateOnly(2026, 12, 5), TestContext.Current.CancellationToken);
        Assert.Equal(1, count);
        Assert.Contains("'2026-12-05'", db.Counter.Texts[^1], StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_label_name_is_the_tag()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        EntryLabel label = await db.Context.Labels.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("work", label.Name);
        Assert.Equal(1, label.EntryId.Value);
    }

    [Fact]
    public async Task Version_stays_zero_when_execute_update_changes_the_tag()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        await BulkEdits.Retag(db.Context, "ada", "later", TestContext.Current.CancellationToken);
        await using JournalContext fresh = JournalDatabase.Create(db.Keep.ConnectionString.Replace("Data Source=", "", StringComparison.Ordinal));
        JournalEntry stored = await fresh.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("later", stored.Tag);
        Assert.Equal(0, stored.Version);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public async Task N_plus_one_commands_are_one_plus_the_entry_count(int count)
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        for (int i = 0; i < count; i++)
        {
            db.Context.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "t" + i, "work"));
        }

        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        db.Counter.Reset();
        await EntryReader.LoadWithNPlusOne(db.Context, TestContext.Current.CancellationToken);
        Assert.Equal(1 + count, db.Counter.Commands);
    }
}
