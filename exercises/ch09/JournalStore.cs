namespace DotNetMastery.Chapter09;

public sealed class IdSource
{
    public string Next()
    {
        throw new NotImplementedException();
    }
}

public sealed class JournalStore
{
    public JournalStore(IOptionsMonitor<JournalLimits> limits, IdSource ids)
    {
        throw new NotImplementedException();
    }

    public StoredEntry Add(string owner, DateOnly day, string title, string tag)
    {
        throw new NotImplementedException();
    }

    public StoredEntry? Find(string id)
    {
        throw new NotImplementedException();
    }

    public bool TryRetitle(string id, string title, out StoredEntry updated)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<StoredEntry> List(string? tag)
    {
        throw new NotImplementedException();
    }
}
