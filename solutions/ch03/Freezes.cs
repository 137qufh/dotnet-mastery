using System.Collections.Frozen;
using System.Collections.Immutable;

namespace DotNetMastery.Chapter03;

public static class Freezes
{
    public static ImmutableList<int> AddImmutable(ImmutableList<int> source, int value)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return source.Add(value);
    }

    public static FrozenDictionary<string, int> FreezeOrdinal(IEnumerable<KeyValuePair<string, int>> pairs)
    {
        if (pairs is null)
        {
            throw new ArgumentNullException(nameof(pairs));
        }

        return pairs.ToFrozenDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
    }

    public static FrozenSet<string> FreezeTags(IEnumerable<string> tags)
    {
        if (tags is null)
        {
            throw new ArgumentNullException(nameof(tags));
        }

        return tags.ToFrozenSet(StringComparer.Ordinal);
    }
}
