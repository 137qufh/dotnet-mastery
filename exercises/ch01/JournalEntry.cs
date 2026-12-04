namespace DotNetMastery.Chapter01;

public sealed class JournalEntry
{
    public JournalEntry(DateOnly day, string title, string[] tags)
    {
        throw new NotImplementedException();
    }

    public DateOnly Day { get; }

    public string Title { get; }

    public IReadOnlyList<string> Tags { get; }
}
