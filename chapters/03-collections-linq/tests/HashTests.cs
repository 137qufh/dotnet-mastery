namespace DotNetMastery.Chapter03.Tests;

public class HashTests
{
    [Fact]
    public void CountTags_folds_trim_and_keeps_case()
    {
        Dictionary<Tag, int> counts = HashTables.CountTags([" bug ", "bug", "Bug"]);
        Assert.Equal(2, counts[new Tag("bug")]);
        Assert.Equal(1, counts[new Tag("Bug")]);
        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void CountTags_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => HashTables.CountTags(null!));
        Assert.Throws<ArgumentException>(() => HashTables.CountTags(["ok", null!]));
        Assert.Throws<ArgumentException>(() => HashTables.CountTags([" "]));
    }

    [Fact]
    public void Distinct_uses_ordinal_tag_equality()
    {
        HashSet<Tag> set = HashTables.Distinct([" A ", "a", "A"]);
        Assert.Equal(2, set.Count);
        Assert.Contains(new Tag("A"), set);
        Assert.Contains(new Tag("a"), set);
        Assert.Throws<ArgumentNullException>(() => HashTables.Distinct(null!));
    }

    [Fact]
    public void Same_hash_does_not_collapse_unequal_keys()
    {
        Assert.Equal(2, HashTables.StoreCollision(7));
        var map = new Dictionary<BucketKey, string>
        {
            [new BucketKey(7, 1)] = "a",
            [new BucketKey(7, 2)] = "b",
        };
        Assert.Equal("a", map[new BucketKey(7, 1)]);
        Assert.Equal("b", map[new BucketKey(7, 2)]);
        Assert.Equal(new BucketKey(7, 1).GetHashCode(), new BucketKey(7, 2).GetHashCode());
    }

    [Fact]
    public void Dictionary_rejects_a_null_key_and_overwrites_a_live_one()
    {
        var map = new Dictionary<string, int>();
        Assert.Throws<ArgumentNullException>(() => map.Add(null!, 1));
        map["a"] = 1;
        map["a"] = 2;
        Assert.Equal(2, map["a"]);
        Assert.Single(map);
    }
}
