namespace DotNetMastery.Chapter03.Tests;

public class IntBagTests
{
    [Fact]
    public void Add_and_At_round_trip()
    {
        var bag = new IntBag(0);
        bag.Add(4);
        bag.Add(5);
        Assert.Equal(2, bag.Count);
        Assert.Equal(4, bag.At(0));
        Assert.Equal(5, bag.At(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => bag.At(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => bag.At(-1));
    }

    [Fact]
    public void Capacity_starts_at_four_when_the_first_item_is_added()
    {
        var bag = new IntBag(0);
        Assert.Equal(0, bag.Capacity);
        bag.Add(1);
        Assert.Equal(4, bag.Capacity);
        Assert.Throws<ArgumentOutOfRangeException>(() => new IntBag(-1));
    }

    [Fact]
    public void Foreach_uses_the_struct_enumerator()
    {
        var bag = new IntBag(2);
        bag.Add(1);
        bag.Add(2);
        var seen = new List<int>();
        foreach (int value in bag)
        {
            seen.Add(value);
        }

        Assert.Equal([1, 2], seen);
    }

    [Fact]
    public void Foreach_throws_if_the_bag_changes()
    {
        var bag = new IntBag(2);
        bag.Add(1);
        bag.Add(2);
        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (int _ in bag)
            {
                bag.Add(3);
            }
        });
    }

    [Fact]
    public void Struct_foreach_allocates_less_than_the_interface_path()
    {
        var bag = new IntBag(0);
        for (int i = 0; i < 100; i++)
        {
            bag.Add(i);
        }

        int warm = 0;
        foreach (int value in bag)
        {
            warm += value;
        }

        IEnumerable<int> boxed = bag;
        foreach (int value in boxed)
        {
            warm += value;
        }

        long start = GC.GetAllocatedBytesForCurrentThread();
        int direct = 0;
        foreach (int value in bag)
        {
            direct += value;
        }

        long afterDirect = GC.GetAllocatedBytesForCurrentThread();
        int throughInterface = 0;
        foreach (int value in boxed)
        {
            throughInterface += value;
        }

        long afterInterface = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(direct, throughInterface);
        Assert.True(afterInterface - afterDirect > afterDirect - start);
        Assert.True(warm != 0);
    }
}
