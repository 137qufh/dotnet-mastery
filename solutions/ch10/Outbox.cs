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
    }
}

public static class OutboxDispatcher
{
    public static Task<EntryId> SaveEntry(JournalContext db, JournalEntry entry, string kind, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        return SaveEntryCore(db, entry, kind, cancellationToken);
    }

    private static async Task<EntryId> SaveEntryCore(JournalContext db, JournalEntry entry, string kind, CancellationToken cancellationToken)
    {
        db.Entries.Add(entry);
        db.Outbox.Add(new OutboxMessage
        {
            Kind = kind,
            Payload = entry.Title,
            IdempotencyKey = entry.Owner + "\n" + entry.Title,
            DeliveryCount = 0,
        });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entry.Id;
    }

    public static Task<bool> ApplyOnce(JournalContext db, string key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return ApplyOnceCore(db, key, cancellationToken);
    }

    private static async Task<bool> ApplyOnceCore(JournalContext db, string key, CancellationToken cancellationToken)
    {
        bool seen = await db.Deliveries.AnyAsync(delivery => delivery.IdempotencyKey == key, cancellationToken).ConfigureAwait(false);
        if (seen)
        {
            return false;
        }

        db.Deliveries.Add(new AppliedDelivery { IdempotencyKey = key });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    public static Task<int> Dispatch(JournalContext db, IDeliveryHandler handler, DispatchFault fault, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(handler);
        return DispatchCore(db, handler, fault, cancellationToken);
    }

    private static async Task<int> DispatchCore(JournalContext db, IDeliveryHandler handler, DispatchFault fault, CancellationToken cancellationToken)
    {
        List<OutboxMessage> pending = await db.Outbox
            .Where(message => message.DeliveryCount == 0)
            .OrderBy(message => message.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        int delivered = 0;
        foreach (OutboxMessage message in pending)
        {
            await handler.HandleAsync(message, cancellationToken).ConfigureAwait(false);
            if (fault == DispatchFault.BeforeAck)
            {
                throw new DispatchInterruptedException();
            }

            message.DeliveryCount = 1;
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            delivered++;
        }

        return delivered;
    }
}
