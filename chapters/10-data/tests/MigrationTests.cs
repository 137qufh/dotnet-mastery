namespace DotNetMastery.Chapter10.Tests;

public class MigrationTests
{
    [Fact]
    public async Task EnsureCreated_does_not_create_the_history_table()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        Assert.False(JournalMigrator.HasHistory(db.Keep));
    }

    [Fact]
    public async Task Migrate_applies_both_migrations_and_backfills_the_origin()
    {
        string source = JournalDatabase.MemorySource();
        await using Microsoft.Data.Sqlite.SqliteConnection keep = JournalDatabase.Open(source);
        await using JournalContext db = JournalDatabase.Create(source);
        JournalMigrator.Migrate(db);
        Assert.True(JournalMigrator.HasHistory(keep));
        Assert.Equal(2, JournalMigrator.HistoryRows(keep));
        JournalEntry seeded = await db.Entries.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("ada", seeded.Owner);
        Assert.Equal("ship", seeded.Title);
        Assert.Equal("backfill", seeded.Origin.Source);
        JournalMigrator.Migrate(db);
        Assert.Equal(2, JournalMigrator.HistoryRows(keep));
    }

    [Fact]
    public async Task The_migration_script_creates_entries_and_backfills_origin()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        string script = JournalMigrator.Script(db.Context);
        Assert.Contains("CREATE TABLE IF NOT EXISTS \"__EFMigrationsHistory\"", script, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE \"Entries\"", script, StringComparison.Ordinal);
        Assert.DoesNotContain("CREATE TABLE IF NOT EXISTS \"Entries\"", script, StringComparison.Ordinal);
        Assert.Contains("backfill", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sqlite_refuses_an_idempotent_migration_script()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() => JournalMigrator.IdempotentScript(db.Context));
        Assert.Contains("not currently supported for SQLite", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_migrated_database_accepts_another_entry()
    {
        string source = JournalDatabase.MemorySource();
        await using Microsoft.Data.Sqlite.SqliteConnection keep = JournalDatabase.Open(source);
        await using JournalContext db = JournalDatabase.Create(source);
        JournalMigrator.Migrate(db);
        db.Entries.Add(EntryFactory.Create("bea", new DateOnly(2026, 12, 6), "note", "home"));
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, await db.Entries.CountAsync(TestContext.Current.CancellationToken));
        _ = keep;
    }
}
