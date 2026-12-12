namespace DotNetMastery.Chapter10;

public sealed class CommandCounter : DbCommandInterceptor
{
    public int Commands { get; private set; }

    public List<string> Texts { get; } = [];

    public void Reset()
    {
        Commands = 0;
        Texts.Clear();
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        Note(command);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Note(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        Note(command);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Note(command);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        Note(command);
        return base.ScalarExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        Note(command);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }

    private void Note(DbCommand command)
    {
        Commands++;
        Texts.Add(command.CommandText);
    }
}

public static class JournalDatabase
{
    public static string MemorySource()
    {
        return "file:journal-" + Guid.NewGuid().ToString("N") + "?mode=memory&cache=shared";
    }

    public static SqliteConnection Open(string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        var connection = new SqliteConnection("Data Source=" + source);
        connection.Open();
        return connection;
    }

    public static JournalContext Create(string source, CommandCounter? counter = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        var builder = new DbContextOptionsBuilder<JournalContext>().UseSqlite("Data Source=" + source);
        if (counter is not null)
        {
            builder.AddInterceptors(counter);
        }

        return new JournalContext(builder.Options);
    }

    public static string CreateScript(JournalContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        return db.Database.GenerateCreateScript();
    }
}

public static class EntryReader
{
    public static Task<IReadOnlyList<JournalEntry>> LoadWithNPlusOne(JournalContext db, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return LoadWithNPlusOneCore(db, cancellationToken);
    }

    public static Task<IReadOnlyList<JournalEntry>> LoadWithInclude(JournalContext db, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return LoadWithIncludeCore(db, cancellationToken);
    }

    public static Task<IReadOnlyList<JournalEntry>> LoadSplit(JournalContext db, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return LoadSplitCore(db, cancellationToken);
    }

    public static Task<IReadOnlyList<string>> ProjectTitles(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(owner);
        return ProjectTitlesCore(db, owner, cancellationToken);
    }

    private static async Task<IReadOnlyList<JournalEntry>> LoadWithNPlusOneCore(JournalContext db, CancellationToken cancellationToken)
    {
        List<JournalEntry> entries = await db.Entries.OrderBy(e => e.Id).ToListAsync(cancellationToken).ConfigureAwait(false);
        foreach (JournalEntry entry in entries)
        {
            await db.Entry(entry).Collection(e => e.Labels).LoadAsync(cancellationToken).ConfigureAwait(false);
        }

        return entries;
    }

    private static async Task<IReadOnlyList<JournalEntry>> LoadWithIncludeCore(JournalContext db, CancellationToken cancellationToken)
    {
        return await db.Entries.Include(e => e.Labels).OrderBy(e => e.Id).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<IReadOnlyList<JournalEntry>> LoadSplitCore(JournalContext db, CancellationToken cancellationToken)
    {
        return await db.Entries.Include(e => e.Labels).AsSplitQuery().OrderBy(e => e.Id).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task<IReadOnlyList<string>> ProjectTitlesCore(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        return await db.Entries
            .Where(e => e.Owner == owner)
            .OrderBy(e => e.Id)
            .Select(e => e.Title)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public static string IncludeSql(JournalContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        return db.Entries.Include(e => e.Labels).OrderBy(e => e.Id).ToQueryString();
    }
}

public static class TitleRules
{
    public static bool OddLength(string title)
    {
        ArgumentNullException.ThrowIfNull(title);
        return title.Length % 2 == 1;
    }
}

public static class JournalQueries
{
    private static readonly Func<JournalContext, EntryId, Task<JournalEntry?>> Compiled =
        EF.CompileAsyncQuery((JournalContext db, EntryId id) => db.Entries.FirstOrDefault(entry => entry.Id == id));

    public static Task<JournalEntry?> FindCompiled(JournalContext db, EntryId id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        cancellationToken.ThrowIfCancellationRequested();
        return Compiled(db, id);
    }

    public static Task<IReadOnlyList<string>> TitlesLongerThan(JournalContext db, int length, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return TitlesLongerThanCore(db, length, cancellationToken);
    }

    public static Task<int> CountOddTitles(JournalContext db, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        return db.Entries.CountAsync(e => TitleRules.OddLength(e.Title), cancellationToken);
    }

    private static async Task<IReadOnlyList<string>> TitlesLongerThanCore(JournalContext db, int length, CancellationToken cancellationToken)
    {
        return await db.Entries
            .Where(e => e.Title.Length > length)
            .OrderBy(e => e.Id)
            .Select(e => e.Title)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public static string FilterSql(JournalContext db, string owner, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(owner);
        return db.Entries.Where(e => e.Owner == owner && e.Day == day).ToQueryString();
    }
}
