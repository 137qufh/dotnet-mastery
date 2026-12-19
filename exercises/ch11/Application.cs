using DotNetMastery.Chapter11.Domain;

namespace DotNetMastery.Chapter11.Application;

public interface IEntryStore
{
    void Add(JournalEntry entry);

    JournalEntry? Find(int id);

    IReadOnlyList<string> Titles();

    int NextId();
}

public static class EntryCommands
{
    public static Result<int> Add(IEntryStore store, string owner, string title)
    {
        throw new NotImplementedException();
    }

    public static Result<string> Rename(IEntryStore store, int id, string title)
    {
        throw new NotImplementedException();
    }
}

public static class EntryQueries
{
    public static IReadOnlyList<string> ListTitles(IEntryStore store)
    {
        throw new NotImplementedException();
    }
}
