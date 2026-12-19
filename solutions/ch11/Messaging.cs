namespace DotNetMastery.Chapter11.Messaging;

public sealed class Inbox
{
    private readonly Queue<Delivery> pending = new();

    private readonly HashSet<string> applied = new(StringComparer.Ordinal);

    public void Publish(string key, string body)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(body);
        pending.Enqueue(new Delivery(key, body));
        Pending = pending.Count;
    }

    public int Handle(Func<string, string, bool> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        if (pending.Count == 0)
        {
            return 0;
        }

        Delivery delivery = pending.Peek();
        if (applied.Contains(delivery.Key))
        {
            pending.Dequeue();
            Pending = pending.Count;
            return 0;
        }

        bool ok = handler(delivery.Key, delivery.Body);
        if (!ok)
        {
            return 1;
        }

        applied.Add(delivery.Key);
        pending.Dequeue();
        Pending = pending.Count;
        return 1;
    }

    public int Pending { get; private set; }

    private readonly record struct Delivery(string Key, string Body);
}

public enum ImportStep
{
    None,
    Received,
    Stored,
    Notified,
}

public sealed class ImportSaga
{
    public ImportStep Step { get; private set; } = ImportStep.None;

    public bool Advance(ImportStep message)
    {
        ImportStep expected = Step switch
        {
            ImportStep.None => ImportStep.Received,
            ImportStep.Received => ImportStep.Stored,
            ImportStep.Stored => ImportStep.Notified,
            _ => ImportStep.None,
        };
        if (message != expected)
        {
            return false;
        }

        Step = message;
        return true;
    }
}
