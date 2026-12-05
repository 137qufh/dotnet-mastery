namespace DotNetMastery.Chapter03.Tests;

public class GroupingTests
{
    [Fact]
    public void GroupByLength_keeps_first_seen_key_order()
    {
        Assert.Equal(["1:2", "2:1", "3:1"], Grouping.GroupByLength(["a", "bb", "a", "ccc"]));
        Assert.Throws<ArgumentException>(() => Grouping.GroupByLength(["a", null!]));
        Assert.Throws<ArgumentNullException>(() => Grouping.GroupByLength(null!));
    }

    [Fact]
    public void InnerJoin_pairs_every_ordinal_match()
    {
        Assert.Equal(["a", "a", "a", "a"], Grouping.InnerJoin(["a", "a"], ["a", "a"]));
        Assert.Equal(["a"], Grouping.InnerJoin(["A", "a"], ["a"]));
        Assert.Empty(Grouping.InnerJoin(["a"], ["b"]));
    }

    [Fact]
    public void LeftJoin_marks_missing_keys()
    {
        Assert.Equal(["b:no", "a:yes", "a:yes"], Grouping.LeftJoin(["b", "a", "a"], ["a"]));
        Assert.Throws<ArgumentNullException>(() => Grouping.LeftJoin(null!, ["a"]));
    }

    [Fact]
    public void ZipSum_stops_at_the_shorter_side()
    {
        Assert.Equal([11, 22], Grouping.ZipSum([1, 2, 3], [10, 20]));
        Assert.Empty(Grouping.ZipSum([1], []));
        Assert.Throws<OverflowException>(() => Grouping.ZipSum([int.MaxValue], [1]));
        Assert.Throws<ArgumentNullException>(() => Grouping.ZipSum(null!, [1]));
    }

    [Fact]
    public void Except_and_distinct_are_ordinal_and_stable()
    {
        Assert.Equal(["a", "c"], Grouping.ExceptOrdinal(["b", "a", "b", "c"], ["b"]));
        Assert.Equal(["a"], Grouping.ExceptOrdinal(["a", "a"], []));
        Assert.Equal(["A", "a"], Grouping.DistinctOrdinal(["A", "a", "A"]));
        Assert.Throws<ArgumentException>(() => Grouping.DistinctOrdinal(["A", null!]));
    }
}
