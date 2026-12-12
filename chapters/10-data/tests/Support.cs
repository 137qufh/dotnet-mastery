using Microsoft.Data.Sqlite;

namespace DotNetMastery.Chapter10.Tests;

internal sealed class MemoryDb : IAsyncDisposable
{
    public MemoryDb(SqliteConnection keep, JournalContext context, CommandCounter counter)
    {
        Keep = keep;
        Context = context;
        Counter = counter;
    }

    public SqliteConnection Keep { get; }

    public JournalContext Context { get; }

    public CommandCounter Counter { get; }

    public static async Task<MemoryDb> Open(CancellationToken cancellationToken)
    {
        string source = JournalDatabase.MemorySource();
        var keep = JournalDatabase.Open(source);
        var counter = new CommandCounter();
        JournalContext context = JournalDatabase.Create(source, counter);
        await context.Database.EnsureCreatedAsync(cancellationToken);
        counter.Reset();
        return new MemoryDb(keep, context, counter);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await Keep.DisposeAsync();
    }
}

internal sealed class CountingHandler(JournalContext db, Action applied) : IDeliveryHandler
{
    public int Calls { get; private set; }

    public async Task HandleAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        Calls++;
        if (await OutboxDispatcher.ApplyOnce(db, message.IdempotencyKey, cancellationToken))
        {
            applied();
        }
    }
}
