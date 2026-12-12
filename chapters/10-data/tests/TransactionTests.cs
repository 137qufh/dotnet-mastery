namespace DotNetMastery.Chapter10.Tests;

public class TransactionTests
{
    [Fact]
    public async Task Rolling_back_removes_the_saved_row()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        await using var transaction = await db.Context.Database.BeginTransactionAsync(TestContext.Current.CancellationToken);
        db.Context.Entries.Add(EntryFactory.Create("nope", new DateOnly(2026, 12, 5), "gone", "t"));
        await db.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        await transaction.RollbackAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, await db.Context.Entries.CountAsync(e => e.Owner == "nope", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_savepoint_keeps_the_first_title_only()
    {
        await using MemoryDb db = await MemoryDb.Open(TestContext.Current.CancellationToken);
        IReadOnlyList<string> titles = await SavepointLab.KeepTheMark(db.Context, TestContext.Current.CancellationToken);
        Assert.Equal(["one"], titles);
    }

    [Fact]
    public void A_deferred_wal_read_does_not_see_the_other_commit()
    {
        string path = Path.Combine(Path.GetTempPath(), "ch10-" + Guid.NewGuid().ToString("N") + ".db");
        SnapshotRead read = IsolationLab.ReadAcrossACommittedWrite(path);
        Assert.Equal("ship", read.First);
        Assert.Equal("ship", read.DuringUncommitted);
        Assert.Equal("ship", read.AfterCommitInsideReader);
        Assert.Equal("changed", read.AfterReaderCommits);
        Assert.False(File.Exists(path));
    }

    [Fact]
    public void Snapshot_isolation_is_rejected()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();
        ArgumentException ex = Assert.Throws<ArgumentException>(() => IsolationLab.RejectSnapshot(connection));
        Assert.Contains("Snapshot", ex.Message, StringComparison.Ordinal);
    }
}
