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
        ArgumentNullException.ThrowIfNull(store);
        Result<JournalEntry> created = JournalEntry.Create(store.NextId(), owner, title);
        if (!created.IsSuccess || created.Value is null)
        {
            return Results.Failure<int>(created.Error ?? "Entry was not created.");
        }

        store.Add(created.Value);
        return Results.Success(created.Value.Id);
    }

    public static Result<string> Rename(IEntryStore store, int id, string title)
    {
        ArgumentNullException.ThrowIfNull(store);
        JournalEntry? entry = store.Find(id);
        if (entry is null)
        {
            return Results.Failure<string>("Entry was not found.");
        }

        return entry.Rename(title);
    }
}

public static class EntryQueries
{
    public static IReadOnlyList<string> ListTitles(IEntryStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        return store.Titles();
    }
}
