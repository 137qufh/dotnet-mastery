namespace DotNetMastery.Chapter04.Tests;

public class TableTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(64)]
    [InlineData(1_000)]
    [InlineData(84_000)]
    [InlineData(84_968)]
    [InlineData(84_975)]
    public void Byte_arrays_below_the_cutoff_are_not_on_the_large_object_heap(int length)
    {
        Assert.True(Heaps.GenerationOfBytes(length) < 2);
    }

    [Theory]
    [InlineData(84_976)]
    [InlineData(85_000)]
    [InlineData(200_000)]
    public void Byte_arrays_at_the_cutoff_are_generation_2(int length)
    {
        Assert.Equal(2, Heaps.GenerationOfBytes(length));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(42_480)]
    [InlineData(42_485)]
    public void Strings_below_the_cutoff_are_not_on_the_large_object_heap(int length)
    {
        Assert.True(Heaps.GenerationOfString(length) < 2);
    }

    [Theory]
    [InlineData(42_486)]
    [InlineData(42_500)]
    [InlineData(50_000)]
    public void Strings_at_the_cutoff_are_generation_2(int length)
    {
        Assert.Equal(2, Heaps.GenerationOfString(length));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 6)]
    [InlineData(4, 10)]
    [InlineData(5, 15)]
    [InlineData(10, 55)]
    public void SumFirst_is_the_triangular_number(int count, int sum)
    {
        Assert.Equal(sum, StackAlloc.SumFirst(count));
    }
}
