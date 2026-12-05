using System.Collections.Immutable;

namespace DotNetMastery.Chapter03.Tests;

public class FreezeTests
{
    [Fact]
    public void AddImmutable_returns_a_new_list()
    {
        ImmutableList<int> source = ImmutableList.Create(1, 2);
        ImmutableList<int> next = Freezes.AddImmutable(source, 3);
        Assert.Equal(2, source.Count);
        Assert.Equal([1, 2, 3], next);
        Assert.False(ReferenceEquals(source, next));
        Assert.Throws<ArgumentNullException>(() => Freezes.AddImmutable(null!, 1));
    }

    [Fact]
    public void FreezeOrdinal_keeps_case_and_rejects_duplicate_keys()
    {
        var frozen = Freezes.FreezeOrdinal([new KeyValuePair<string, int>("a", 1), new("b", 2)]);
        Assert.Equal(1, frozen["a"]);
        Assert.False(frozen.TryGetValue("A", out _));
        Assert.Throws<ArgumentException>(() => Freezes.FreezeOrdinal([
            new KeyValuePair<string, int>("a", 1),
            new("a", 2),
        ]));
        Assert.Throws<ArgumentNullException>(() => Freezes.FreezeOrdinal(null!));
    }

    [Fact]
    public void FreezeTags_uses_ordinal_comparison()
    {
        var tags = Freezes.FreezeTags(["A", "a", "A"]);
        Assert.Equal(2, tags.Count);
        IEnumerable<string> asEnumerable = tags;
        Assert.Contains("A", asEnumerable);
        Assert.Contains("a", asEnumerable);
        Assert.DoesNotContain(" A ", asEnumerable);
        Assert.Throws<ArgumentNullException>(() => Freezes.FreezeTags(null!));
    }
}
