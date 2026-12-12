namespace DotNetMastery.Chapter10;

public static class SavepointLab
{
    public static Task<IReadOnlyList<string>> KeepTheMark(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<string>> KeepTheMarkCore(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public readonly record struct SnapshotRead(string First, string DuringUncommitted, string AfterCommitInsideReader, string AfterReaderCommits);

public static class IsolationLab
{
    public static SnapshotRead ReadAcrossACommittedWrite(string path)
    {
        throw new NotImplementedException();
    }

    public static void RejectSnapshot(SqliteConnection connection)
    {
        throw new NotImplementedException();
    }

    private static string Scalar(SqliteConnection connection, string sql)
    {
        throw new NotImplementedException();
    }

    private static void TryDelete(string path)
    {
        throw new NotImplementedException();
    }
}
