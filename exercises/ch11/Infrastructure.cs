using DotNetMastery.Chapter11.Application;
using DotNetMastery.Chapter11.Domain;

namespace DotNetMastery.Chapter11.Infrastructure;

public sealed class MemoryEntryStore : IEntryStore
{
    public void Add(JournalEntry entry)
    {
        throw new NotImplementedException();
    }

    public JournalEntry? Find(int id)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<string> Titles()
    {
        throw new NotImplementedException();
    }

    public int NextId()
    {
        throw new NotImplementedException();
    }
}
