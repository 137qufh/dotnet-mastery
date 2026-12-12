namespace DotNetMastery.Chapter10;

public static class EntryFactory
{
    public static JournalEntry Create(string owner, DateOnly day, string title, string tag)
    {
        throw new NotImplementedException();
    }
}

public static class EntryWriter
{
    public static Task<string> Merge(JournalContext db, JournalEntry entity, string incoming, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<string> MergeCore(JournalContext db, JournalEntry entity, string incoming, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public static class BulkEdits
{
    public static Task<int> Retag(JournalContext db, string owner, string tag, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static Task<int> DeleteOwner(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public readonly record struct PoolObservation(bool SameInstance, int TrackedBeforeRelease, int TrackedAfterReuse);

public static class ContextPoolDemo
{
    public static PoolObservation ObserveReuse(string source)
    {
        throw new NotImplementedException();
    }
}
