namespace DotNetMastery.Chapter03.Tests;

public class StreamTests
{
    [Fact]
    public void TopLargest_returns_values_descending()
    {
        Assert.Equal([9, 5, 3], StreamStats.TopLargest([1, 5, 2, 9, 3], 3));
        Assert.Equal([5, 5], StreamStats.TopLargest([5, 1, 5, 3], 2));
        Assert.Equal([3, 2, 1], StreamStats.TopLargest([1, 2, 3], 10));
        Assert.Empty(StreamStats.TopLargest([], 3));
    }

    [Fact]
    public void TopLargest_keeps_an_earlier_equal_value()
    {
        Assert.Equal([4, 4, 3], StreamStats.TopLargest([4, 3, 4, 2], 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => StreamStats.TopLargest([1], 0));
        Assert.Throws<ArgumentNullException>(() => StreamStats.TopLargest(null!, 1));
    }

    [Fact]
    public void Sum_and_summarize_stream_without_buffering_values()
    {
        Assert.Equal(6L, StreamStats.Sum([1, 2, 3]));
        Assert.Equal(0L, StreamStats.Sum(Array.Empty<int>()));
        Assert.Equal(-1L, StreamStats.Sum([2, -3]));
        Assert.Equal((-2, 4, 3), StreamStats.Summarize([4, -2, 0]));
        Assert.Throws<ArgumentException>(() => StreamStats.Summarize([]));
        Assert.Throws<ArgumentNullException>(() => StreamStats.Sum(null!));
        Assert.Equal(3L * int.MaxValue, StreamStats.Sum([int.MaxValue, int.MaxValue, int.MaxValue]));
    }

    [Fact]
    public void TopLargest_allocates_less_than_copying_the_whole_sequence()
    {
        _ = StreamStats.TopLargest(Range(1000), 10);
        _ = Range(1000).ToArray();
        long start = GC.GetAllocatedBytesForCurrentThread();
        int[] top = StreamStats.TopLargest(Range(20_000), 10);
        long afterTop = GC.GetAllocatedBytesForCurrentThread();
        _ = Range(20_000).ToArray();
        long afterArray = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(10, top.Length);
        Assert.Equal(19_999, top[0]);
        Assert.Equal(19_990, top[9]);
        Assert.True(afterArray - afterTop > afterTop - start);
    }

    private static IEnumerable<int> Range(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return i;
        }
    }

}
