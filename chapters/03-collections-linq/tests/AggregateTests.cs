namespace DotNetMastery.Chapter03.Tests;

public class AggregateTests
{
    [Fact]
    public void SumChecked_overflows_instead_of_wrapping()
    {
        Assert.Equal(6, Aggregates.SumChecked([1, 2, 3]));
        Assert.Equal(-3, Aggregates.SumChecked([-1, -2]));
        Assert.Equal(0, Aggregates.SumChecked([]));
        Assert.Throws<OverflowException>(() => Aggregates.SumChecked([int.MaxValue, 1]));
        Assert.Throws<ArgumentNullException>(() => Aggregates.SumChecked(null!));
    }

    [Fact]
    public void Product_of_an_empty_sequence_is_one()
    {
        Assert.Equal(1, Aggregates.Product([]));
        Assert.Equal(-6, Aggregates.Product([1, -2, 3]));
        Assert.Equal(0, Aggregates.Product([2, 0, 4]));
        Assert.Throws<OverflowException>(() => Aggregates.Product([int.MaxValue, 2]));
        Assert.Throws<ArgumentNullException>(() => Aggregates.Product(null!));
    }

    [Fact]
    public void OrderBy_length_is_stable()
    {
        Assert.Equal(["a", "b", "bb", "ccc"], Aggregates.OrderStableByLength(["bb", "a", "ccc", "b"]));
        Assert.Equal(["a2", "a1"], Aggregates.OrderStableByLength(["a2", "a1"]));
        Assert.Throws<ArgumentException>(() => Aggregates.OrderStableByLength(["a", null!]));
        Assert.Throws<ArgumentNullException>(() => Aggregates.OrderStableByLength(null!));
    }

    [Fact]
    public void MaxOrThrow_rejects_an_empty_sequence()
    {
        Assert.Equal(3, Aggregates.MaxOrThrow([-1, 3, 2]));
        Assert.Throws<InvalidOperationException>(() => Aggregates.MaxOrThrow([]));
        Assert.Throws<ArgumentNullException>(() => Aggregates.MaxOrThrow(null!));
    }
}
