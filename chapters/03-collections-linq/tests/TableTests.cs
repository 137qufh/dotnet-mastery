namespace DotNetMastery.Chapter03.Tests;

public class TableTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 4)]
    [InlineData(4, 1)]
    [InlineData(-1, 4)]
    [InlineData(-2, 3)]
    [InlineData(5, 2)]
    public void RotateLeft_first_item_follows_the_offset(int offset, int first)
    {
        Assert.Equal(first, Arrays.RotateLeft([1, 2, 3, 4], offset)[0]);
    }

    [Theory]
    [InlineData(1, 5, 2)]
    [InlineData(2, 2, 1)]
    [InlineData(0, 4, 3)]
    [InlineData(-3, -1, 1)]
    [InlineData(4, 4, 1)]
    [InlineData(9, 10, 0)]
    [InlineData(int.MinValue, int.MaxValue, 4)]
    [InlineData(0, 0, 1)]
    public void CountInRange_counts_closed_intervals(int min, int max, int count)
    {
        Assert.Equal(count, Arrays.CountInRange([-3, 0, 2, 4], min, max));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 1)]
    [InlineData(3, -1)]
    [InlineData(9, -1)]
    public void LastIndexOf_table(int value, int index)
    {
        Assert.Equal(index, Arrays.LastIndexOf([1, 2, 1], value));
    }

    [Theory]
    [InlineData(new[] { 1, 2, 3 }, 6)]
    [InlineData(new[] { -1, -2 }, -3)]
    [InlineData(new[] { 0 }, 0)]
    [InlineData(new[] { 4, -4 }, 0)]
    [InlineData(new int[0], 0)]
    [InlineData(new[] { 10, 20, 30 }, 60)]
    public void SumChecked_table(int[] values, int sum)
    {
        Assert.Equal(sum, Aggregates.SumChecked(values));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 6)]
    [InlineData(4, 24)]
    [InlineData(5, 120)]
    [InlineData(6, 720)]
    [InlineData(7, 5040)]
    public void Product_of_the_prefix(int count, int product)
    {
        int[] values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = i + 1;
        }

        Assert.Equal(product, Aggregates.Product(values));
    }

    [Theory]
    [InlineData(1, 19)]
    [InlineData(2, 18)]
    [InlineData(3, 17)]
    [InlineData(4, 16)]
    [InlineData(5, 15)]
    public void TopLargest_smallest_kept_value(int k, int smallest)
    {
        int[] top = StreamStats.TopLargest(Enumerable.Range(0, 20), k);
        Assert.Equal(k, top.Length);
        Assert.Equal(19, top[0]);
        Assert.Equal(smallest, top[k - 1]);
    }
}
