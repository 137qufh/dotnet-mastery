namespace DotNetMastery.Chapter03.Tests;

public class BudgetTests
{
    [Fact]
    public void Presized_does_not_grow_while_it_is_filled()
    {
        List<int> list = Budgets.Presized(100);
        Assert.Equal(100, list.Count);
        Assert.Equal(99, list[99]);
        Assert.True(list.Capacity >= 100);
        Assert.Throws<ArgumentOutOfRangeException>(() => Budgets.Presized(-1));
    }

    [Fact]
    public void Materialize_copies_the_sequence()
    {
        var source = new List<int> { 1, 2 };
        int[] copy = Budgets.Materialize(source);
        source.Add(3);
        Assert.Equal([1, 2], copy);
        Assert.Throws<ArgumentNullException>(() => Budgets.Materialize(null!));
    }

    [Fact]
    public void SumOnce_adds_every_item_including_negatives()
    {
        Assert.Equal(6, Budgets.SumOnce([1, 2, 3]));
        Assert.Equal(-1, Budgets.SumOnce([2, -3]));
        Assert.Equal(0, Budgets.SumOnce(Array.Empty<int>()));
        Assert.Throws<ArgumentNullException>(() => Budgets.SumOnce(null!));
    }

    [Fact]
    public void SumOnce_allocates_less_than_copying_the_sequence()
    {
        _ = Budgets.SumOnce(Range(1000));
        _ = Range(1000).ToArray();
        long start = GC.GetAllocatedBytesForCurrentThread();
        long sum = Budgets.SumOnce(Range(20_000));
        long afterSum = GC.GetAllocatedBytesForCurrentThread();
        _ = Range(20_000).ToArray();
        long afterArray = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(199_990_000L, sum);
        Assert.True(afterArray - afterSum > afterSum - start);
    }

    private static IEnumerable<int> Range(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return i;
        }
    }
}
