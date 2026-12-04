namespace DotNetMastery.Chapter01;

public sealed class WorkJournal
{
    public WorkJournal()
    {
        throw new NotImplementedException();
    }

    public void Add(DateOnly day, string title, string[] tags)
    {
        throw new NotImplementedException();
    }

    public void Rename(DateOnly day, string currentTitle, string newTitle)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<JournalEntry> Entries { get; }

    public IReadOnlyList<JournalEntry> FindByTag(string tag)
    {
        throw new NotImplementedException();
    }

    public JournalSummary Summarize()
    {
        throw new NotImplementedException();
    }
}
