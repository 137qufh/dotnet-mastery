namespace DotNetMastery.Chapter03.Tests;

public class EdgeTests
{
    [Fact]
    public void CopyRange_can_copy_the_whole_array()
    {
        Assert.Equal([1, 2], Arrays.CopyRange([1, 2], 0, 2));
    }

    [Fact]
    public void ReverseCopy_of_one_element_is_that_element()
    {
        Assert.Equal([7], Arrays.ReverseCopy([7]));
    }

    [Fact]
    public void RotateLeft_by_the_length_is_a_copy()
    {
        Assert.Equal([1, 2, 3], Arrays.RotateLeft([1, 2, 3], 3));
        Assert.Equal([1, 2, 3], Arrays.RotateLeft([1, 2, 3], 0));
    }

    [Fact]
    public void Flatten_one_row_keeps_its_items()
    {
        Assert.Equal([4, 5], Arrays.Flatten([[4, 5]]));
    }

    [Fact]
    public void LastIndexOf_finds_a_unique_first_item()
    {
        Assert.Equal(0, Arrays.LastIndexOf([8, 9], 8));
    }

    [Fact]
    public void Create_zero_has_zero_capacity()
    {
        List<int> list = Lists.Create(0);
        Assert.Empty(list);
        Assert.Equal(0, list.Capacity);
    }

    [Fact]
    public void InsertAt_front_shifts_the_tail()
    {
        var items = new List<int> { 2 };
        Lists.InsertAt(items, 0, 1);
        Assert.Equal([1, 2], items);
    }

    [Fact]
    public void RemoveFirst_can_remove_the_only_item()
    {
        var items = new List<int> { 4 };
        Assert.Equal(1, Lists.RemoveFirst(items, 4));
        Assert.Empty(items);
    }

    [Fact]
    public void CountTags_of_an_empty_array_is_empty()
    {
        Assert.Empty(HashTables.CountTags([]));
        Assert.Empty(HashTables.Distinct([]));
    }

    [Fact]
    public void StoreCollision_keeps_two_keys_in_different_buckets()
    {
        Assert.Equal(2, HashTables.StoreCollision(1));
        Assert.Equal(2, HashTables.StoreCollision(2));
    }

    [Fact]
    public void Freeze_empty_inputs()
    {
        Assert.Empty(Freezes.FreezeOrdinal([]));
        Assert.Empty(Freezes.FreezeTags([]));
        Assert.Empty(Freezes.AddImmutable(System.Collections.Immutable.ImmutableList<int>.Empty, 1).Skip(1));
    }

    [Fact]
    public void Range_of_one_and_fail_after_zero()
    {
        Assert.Equal([4], Iterators.Range(4, 1).ToArray());
        IEnumerable<int> none = Iterators.FailAfter(0);
        Assert.Throws<InvalidOperationException>(() => none.First());
    }

    [Fact]
    public void TimesTen_of_an_empty_list_is_empty()
    {
        Assert.Empty(Deferred.TimesTen(new List<int>()));
        Assert.Equal(0, Deferred.CountTwice(Array.Empty<int>()));
    }

    [Fact]
    public void Evens_of_only_odds_is_empty()
    {
        Assert.Empty(Projections.Evens([1, 3, 5]));
    }

    [Fact]
    public void Group_join_and_order_accept_empty_input()
    {
        Assert.Empty(Grouping.GroupByLength([]));
        Assert.Empty(Grouping.InnerJoin([], ["a"]));
        Assert.Equal(["a", "b"], Grouping.ExceptOrdinal(["a", "b"], []));
        Assert.Equal([3], Grouping.ZipSum([1], [2]));
        Assert.Empty(Aggregates.OrderStableByLength([]));
        Assert.Equal(4, Aggregates.Product([4]));
        Assert.Equal(8, Aggregates.MaxOrThrow([8]));
    }

    [Fact]
    public void GreaterThan_can_match_nothing()
    {
        Assert.Empty(Queryables.GreaterThan([1, 2], 5));
    }

    [Fact]
    public void Presized_zero_is_an_empty_list()
    {
        Assert.Empty(Budgets.Presized(0));
        Assert.Empty(Budgets.Materialize(Array.Empty<int>()));
    }

    [Fact]
    public void IntBag_keeps_a_caller_supplied_capacity()
    {
        var bag = new IntBag(8);
        bag.Add(1);
        Assert.Equal(8, bag.Capacity);
        Assert.Equal(1, bag.At(0));
    }

    [Fact]
    public void Batch_of_an_exact_multiple_has_no_short_tail()
    {
        int[][] batches = LazyOps.Batch([1, 2, 3, 4], 2).ToArray();
        Assert.Equal(2, batches.Length);
        Assert.Equal([3, 4], batches[1]);
    }

    [Fact]
    public void Window_of_the_whole_sequence_yields_one_frame()
    {
        Assert.Equal([1, 2, 3], LazyOps.Window([1, 2, 3], 3).Single());
        Assert.Throws<ArgumentOutOfRangeException>(() => LazyOps.Window([1], 0));
    }

    [Fact]
    public void Getting_the_other_key_makes_it_most_recent()
    {
        var cache = new LruCache<string, int>(2);
        cache.Set("a", 1);
        cache.Set("b", 2);
        Assert.True(cache.TryGet("b", out _));
        cache.Set("c", 3);
        Assert.False(cache.Contains("a"));
        Assert.True(cache.Contains("b"));
        Assert.True(cache.Contains("c"));
    }

    [Fact]
    public void TopLargest_of_equal_values_keeps_k_copies()
    {
        Assert.Equal([7, 7], StreamStats.TopLargest([7, 7, 7], 2));
        Assert.Equal((5, 5, 1), StreamStats.Summarize([5]));
    }

    [Fact]
    public void Reports_cover_empty_and_unmatched_tags()
    {
        Assert.Empty(JournalReports.WithTag([], "bug"));
        Assert.Equal(0, JournalReports.TotalMinutes([]));
        Assert.Empty(JournalReports.MinutesByTag([]));
        LogLine[] lines = [new("a", "bug", 2)];
        Assert.Equal(lines, JournalReports.Page(lines, 0, 10));
        Assert.Empty(JournalReports.WithTag(lines, "task"));
    }
}
