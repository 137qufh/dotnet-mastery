using DotNetMastery.Chapter11.Application;
using DotNetMastery.Chapter11.Domain;

namespace DotNetMastery.Chapter11.Infrastructure;

public sealed class MemoryEntryStore : IEntryStore
{
    private readonly List<JournalEntry> entries = [];

    private int nextId = 1;

    public void Add(JournalEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        entries.Add(entry);
    }

    public JournalEntry? Find(int id)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Id == id)
            {
                return entries[i];
            }
        }

        return null;
    }

    public IReadOnlyList<string> Titles()
    {
        var titles = new List<string>(entries.Count);
        for (int i = 0; i < entries.Count; i++)
        {
            titles.Add(entries[i].Title);
        }

        return titles;
    }

    public int NextId()
    {
        return nextId++;
    }
}
