namespace DotNetMastery.Chapter10;

public enum DispatchFault
{
    None,
    BeforeAck,
}

public interface IDeliveryHandler
{
    Task HandleAsync(OutboxMessage message, CancellationToken cancellationToken);
}

public sealed class DispatchInterruptedException : Exception
{
    public DispatchInterruptedException()
    {
        throw new NotImplementedException();
    }
}

public static class OutboxDispatcher
{
    public static Task<EntryId> SaveEntry(JournalContext db, JournalEntry entry, string kind, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<EntryId> SaveEntryCore(JournalContext db, JournalEntry entry, string kind, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<bool> ApplyOnce(JournalContext db, string key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<bool> ApplyOnceCore(JournalContext db, string key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<int> Dispatch(JournalContext db, IDeliveryHandler handler, DispatchFault fault, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<int> DispatchCore(JournalContext db, IDeliveryHandler handler, DispatchFault fault, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
