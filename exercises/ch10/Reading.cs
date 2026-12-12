namespace DotNetMastery.Chapter10;

public sealed class CommandCounter : DbCommandInterceptor
{
    public int Commands { get; private set; }

    public List<string> Texts { get; } = [];

    public void Reset()
    {
        throw new NotImplementedException();
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        throw new NotImplementedException();
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        throw new NotImplementedException();
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        throw new NotImplementedException();
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private void Note(DbCommand command)
    {
        throw new NotImplementedException();
    }
}

public static class JournalDatabase
{
    public static string MemorySource()
    {
        throw new NotImplementedException();
    }

    public static SqliteConnection Open(string source)
    {
        throw new NotImplementedException();
    }

    public static JournalContext Create(string source, CommandCounter? counter = null)
    {
        throw new NotImplementedException();
    }

    public static string CreateScript(JournalContext db)
    {
        throw new NotImplementedException();
    }
}

public static class EntryReader
{
    public static Task<IReadOnlyList<JournalEntry>> LoadWithNPlusOne(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<IReadOnlyList<JournalEntry>> LoadWithInclude(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<IReadOnlyList<JournalEntry>> LoadSplit(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<IReadOnlyList<string>> ProjectTitles(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<JournalEntry>> LoadWithNPlusOneCore(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<JournalEntry>> LoadWithIncludeCore(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<JournalEntry>> LoadSplitCore(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<string>> ProjectTitlesCore(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static string IncludeSql(JournalContext db)
    {
        throw new NotImplementedException();
    }
}

public static class TitleRules
{
    public static bool OddLength(string title)
    {
        throw new NotImplementedException();
    }
}

public static class JournalQueries
{
    private static readonly Func<JournalContext, EntryId, Task<JournalEntry?>> Compiled =
        EF.CompileAsyncQuery((JournalContext db, EntryId id) => db.Entries.FirstOrDefault(entry => entry.Id == id));

    public static Task<JournalEntry?> FindCompiled(JournalContext db, EntryId id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<IReadOnlyList<string>> TitlesLongerThan(JournalContext db, int length, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<int> CountOddTitles(JournalContext db, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<IReadOnlyList<string>> TitlesLongerThanCore(JournalContext db, int length, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static string FilterSql(JournalContext db, string owner, DateOnly day)
    {
        throw new NotImplementedException();
    }
}
