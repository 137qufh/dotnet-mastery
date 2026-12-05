namespace DotNetMastery.Chapter03.Tests;

public class ListTests
{
    [Fact]
    public void Create_reserves_capacity_without_adding_items()
    {
        List<int> list = Lists.Create(10);
        Assert.Empty(list);
        Assert.Equal(10, list.Capacity);
        Assert.Throws<ArgumentOutOfRangeException>(() => Lists.Create(-1));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 4)]
    [InlineData(4, 4)]
    [InlineData(5, 8)]
    [InlineData(8, 8)]
    [InlineData(9, 16)]
    [InlineData(17, 32)]
    public void Capacity_grows_from_zero_to_four_then_doubles(int adds, int capacity)
    {
        Assert.Equal(capacity, Lists.CapacityAfterAdds(adds));
    }

    [Fact]
    public void CapacityAfterAdds_rejects_a_negative_count()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Lists.CapacityAfterAdds(-1));
    }

    [Fact]
    public void InsertAt_edits_the_same_list()
    {
        var items = new List<int> { 1, 3 };
        List<int> same = Lists.InsertAt(items, 1, 2);
        Assert.Same(items, same);
        Assert.Equal([1, 2, 3], items);
        Assert.Throws<ArgumentOutOfRangeException>(() => Lists.InsertAt(items, 4, 0));
        Assert.Throws<ArgumentNullException>(() => Lists.InsertAt(null!, 0, 1));
    }

    [Fact]
    public void RemoveFirst_removes_one_match()
    {
        var items = new List<int> { 1, 2, 1 };
        Assert.Equal(1, Lists.RemoveFirst(items, 1));
        Assert.Equal([2, 1], items);
        Assert.Equal(0, Lists.RemoveFirst(items, 9));
        Assert.Throws<ArgumentNullException>(() => Lists.RemoveFirst(null!, 1));
    }

    [Fact]
    public void Snapshot_is_isolated_from_later_adds()
    {
        var items = new List<int> { 1, 2 };
        int[] snapshot = Lists.Snapshot(items);
        items.Add(3);
        Assert.Equal([1, 2], snapshot);
        Assert.Throws<ArgumentNullException>(() => Lists.Snapshot(null!));
    }

    [Fact]
    public void Foreach_notices_a_list_change_on_the_next_step()
    {
        var items = new List<int> { 1, 2, 3 };
        var seen = new List<int>();
        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (int value in items)
            {
                seen.Add(value);
                items.Add(9);
            }
        });
        Assert.Equal([1], seen);
    }
}
