namespace DotNetMastery.Chapter10;

public static class SavepointLab
{
    public static Task<IReadOnlyList<string>> KeepTheMark(JournalContext db, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return KeepTheMarkCore(db, cancellationToken);
    }

    private static async Task<IReadOnlyList<string>> KeepTheMarkCore(JournalContext db, CancellationToken cancellationToken)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        db.Entries.Add(EntryFactory.Create("cy", new DateOnly(2026, 12, 5), "one", "t"));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CreateSavepointAsync("mark", cancellationToken).ConfigureAwait(false);
        db.Entries.Add(EntryFactory.Create("cy", new DateOnly(2026, 12, 5), "two", "t"));
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.RollbackToSavepointAsync("mark", cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return await db.Entries.Where(e => e.Owner == "cy").OrderBy(e => e.Id).Select(e => e.Title).ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}

public readonly record struct SnapshotRead(string First, string DuringUncommitted, string AfterCommitInsideReader, string AfterReaderCommits);

public static class IsolationLab
{
    public static SnapshotRead ReadAcrossACommittedWrite(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string source = "Data Source=" + path + ";Default Timeout=1";
        try
        {
            using (JournalContext setup = JournalDatabase.Create(path))
            {
                setup.Database.EnsureCreated();
                setup.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "ship", "work"));
                setup.SaveChanges();
            }

            SqliteConnection.ClearAllPools();
            using var reader = new SqliteConnection(source);
            reader.Open();
            using (SqliteCommand mode = reader.CreateCommand())
            {
                mode.CommandText = "PRAGMA journal_mode=wal";
                mode.ExecuteScalar();
            }

            using var writer = new SqliteConnection(source);
            writer.Open();
            using (SqliteCommand begin = reader.CreateCommand())
            {
                begin.CommandText = "BEGIN DEFERRED";
                begin.ExecuteNonQuery();
            }

            string first = Scalar(reader, "SELECT Title FROM Entries WHERE Owner = 'ada'");
            using (SqliteCommand beginWrite = writer.CreateCommand())
            {
                beginWrite.CommandText = "BEGIN IMMEDIATE";
                beginWrite.ExecuteNonQuery();
            }

            using (SqliteCommand update = writer.CreateCommand())
            {
                update.CommandText = "UPDATE Entries SET Title = 'changed' WHERE Owner = 'ada'";
                update.ExecuteNonQuery();
            }

            string during = Scalar(reader, "SELECT Title FROM Entries WHERE Owner = 'ada'");
            using (SqliteCommand commitWrite = writer.CreateCommand())
            {
                commitWrite.CommandText = "COMMIT";
                commitWrite.ExecuteNonQuery();
            }

            string inside = Scalar(reader, "SELECT Title FROM Entries WHERE Owner = 'ada'");
            using (SqliteCommand commitRead = reader.CreateCommand())
            {
                commitRead.CommandText = "COMMIT";
                commitRead.ExecuteNonQuery();
            }

            string after = Scalar(reader, "SELECT Title FROM Entries WHERE Owner = 'ada'");
            return new SnapshotRead(first, during, inside, after);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            TryDelete(path);
            TryDelete(path + "-wal");
            TryDelete(path + "-shm");
        }
    }

    public static void RejectSnapshot(SqliteConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        connection.BeginTransaction(IsolationLevel.Snapshot).Dispose();
    }

    private static string Scalar(SqliteConnection connection, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        return (string)command.ExecuteScalar()!;
    }

    private static void TryDelete(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
