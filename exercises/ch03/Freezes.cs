using System.Collections.Frozen;
using System.Collections.Immutable;

namespace DotNetMastery.Chapter03;

public static class Freezes
{
    public static ImmutableList<int> AddImmutable(ImmutableList<int> source, int value)
    {
        throw new NotImplementedException();
    }

    public static FrozenDictionary<string, int> FreezeOrdinal(IEnumerable<KeyValuePair<string, int>> pairs)
    {
        throw new NotImplementedException();
    }

    public static FrozenSet<string> FreezeTags(IEnumerable<string> tags)
    {
        throw new NotImplementedException();
    }
}
