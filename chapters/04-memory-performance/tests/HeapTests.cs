namespace DotNetMastery.Chapter04.Tests;

public class HeapTests
{
    [Fact]
    public void Byte_array_crosses_the_large_object_heap_at_84976()
    {
        Assert.Equal(0, Heaps.GenerationOfBytes(Heaps.LargestSmallByteLength));
        Assert.Equal(2, Heaps.GenerationOfBytes(Heaps.SmallestLargeByteLength));
        Assert.Equal(84_975, Heaps.LargestSmallByteLength);
        Assert.Equal(84_976, Heaps.SmallestLargeByteLength);
    }

    [Fact]
    public void String_crosses_the_large_object_heap_at_42486_chars()
    {
        Assert.Equal(0, Heaps.GenerationOfString(Heaps.LargestSmallStringLength));
        Assert.Equal(2, Heaps.GenerationOfString(Heaps.SmallestLargeStringLength));
    }

    [Fact]
    public void A_small_pinned_array_is_not_generation_zero()
    {
        Assert.Equal(0, Heaps.GenerationOfOrdinaryBytes(64));
        Assert.Equal(2, Heaps.GenerationOfPinnedBytes(64));
    }

    [Fact]
    public void Negative_lengths_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Heaps.GenerationOfBytes(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Heaps.GenerationOfString(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Heaps.GenerationOfPinnedBytes(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Heaps.GenerationOfOrdinaryBytes(0));
    }

    [Fact]
    public void A_boxed_int_starts_in_generation_zero()
    {
        object boxed = 42;
        Assert.Equal(0, GC.GetGeneration(boxed));
        Assert.Equal(42, (int)boxed);
    }
}
