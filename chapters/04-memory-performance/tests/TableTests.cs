namespace DotNetMastery.Chapter04.Tests;

public class TableTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(64, 0)]
    [InlineData(1_000, 0)]
    [InlineData(84_000, 0)]
    [InlineData(84_968, 0)]
    [InlineData(84_975, 0)]
    [InlineData(84_976, 2)]
    [InlineData(85_000, 2)]
    [InlineData(200_000, 2)]
    public void Byte_array_generation_follows_the_measured_cutoff(int length, int generation)
    {
        Assert.Equal(generation, Heaps.GenerationOfBytes(length));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(100, 0)]
    [InlineData(42_480, 0)]
    [InlineData(42_485, 0)]
    [InlineData(42_486, 2)]
    [InlineData(42_500, 2)]
    [InlineData(50_000, 2)]
    public void String_generation_follows_the_measured_cutoff(int length, int generation)
    {
        Assert.Equal(generation, Heaps.GenerationOfString(length));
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
