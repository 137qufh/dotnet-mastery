namespace DotNetMastery.Chapter04.Tests;

public class HeapTests
{
    [Fact]
    public void Byte_array_crosses_the_large_object_heap_at_84976()
    {
        Assert.True(Heaps.GenerationOfBytes(Heaps.LargestSmallByteLength) < 2);
        Assert.Equal(2, Heaps.GenerationOfBytes(Heaps.SmallestLargeByteLength));
        Assert.Equal(84_975, Heaps.LargestSmallByteLength);
        Assert.Equal(84_976, Heaps.SmallestLargeByteLength);
    }

    [Fact]
    public void String_crosses_the_large_object_heap_at_42486_chars()
    {
        Assert.True(Heaps.GenerationOfString(Heaps.LargestSmallStringLength) < 2);
        Assert.Equal(2, Heaps.GenerationOfString(Heaps.SmallestLargeStringLength));
    }

    [Fact]
    public void A_small_pinned_array_is_not_generation_zero()
    {
        Assert.True(Heaps.GenerationOfOrdinaryBytes(64) < 2);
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
        Assert.True(GC.GetGeneration(boxed) < 2);
        Assert.Equal(42, (int)boxed);
    }

    [Fact]
    public void One_byte_is_not_on_the_large_object_heap()
    {
        Assert.True(Heaps.GenerationOfBytes(1) < 2);
    }

    [Fact]
    public void A_thousand_bytes_stay_off_the_large_object_heap()
    {
        Assert.True(Heaps.GenerationOfBytes(1_000) < 2);
    }

    [Fact]
    public void A_one_character_string_is_not_on_the_large_object_heap()
    {
        Assert.True(Heaps.GenerationOfString(1) < 2);
    }

    [Fact]
    public void Ordinary_and_pinned_generations_differ_at_length_8()
    {
        Assert.True(Heaps.GenerationOfOrdinaryBytes(8) < 2);
        Assert.Equal(2, Heaps.GenerationOfPinnedBytes(8));
    }
}
