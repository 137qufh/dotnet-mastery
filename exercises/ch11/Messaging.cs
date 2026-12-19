namespace DotNetMastery.Chapter11.Messaging;

public sealed class Inbox
{
    public void Publish(string key, string body)
    {
        throw new NotImplementedException();
    }

    public int Handle(Func<string, string, bool> handler)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}
