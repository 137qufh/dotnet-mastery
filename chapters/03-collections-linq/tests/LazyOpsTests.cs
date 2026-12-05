namespace DotNetMastery.Chapter03.Tests;

public class LazyOpsTests
{
    [Fact]
    public void Batch_keeps_a_short_tail_and_does_not_share_buffers()
    {
        int[][] batches = LazyOps.Batch([1, 2, 3], 2).ToArray();
        Assert.Equal([1, 2], batches[0]);
        Assert.Equal([3], batches[1]);
        batches[0][0] = 9;
        Assert.Equal([1, 2], LazyOps.Batch([1, 2, 3], 2).First());
    }

    [Fact]
    public void Batch_validates_arguments_before_enumeration()
    {
        var source = new Boom();
        Assert.Throws<ArgumentNullException>(() => LazyOps.Batch<int>(null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LazyOps.Batch(source, 0));
        Assert.False(source.Started);
        IEnumerable<int[]> query = LazyOps.Batch(source, 1);
        Assert.False(source.Started);
        Assert.Throws<InvalidOperationException>(() => query.First());
        Assert.True(source.Started);
    }

    [Fact]
    public void Window_slides_and_is_empty_when_the_source_is_shorter()
    {
        int[][] windows = LazyOps.Window([1, 2, 3, 4], 2).ToArray();
        Assert.Equal(3, windows.Length);
        Assert.Equal([1, 2], windows[0]);
        Assert.Equal([2, 3], windows[1]);
        Assert.Equal([3, 4], windows[2]);
        Assert.Empty(LazyOps.Window([1], 2));
        Assert.Equal([1], LazyOps.Window([1], 1).Single());
    }

    [Fact]
    public void Scan_yields_each_accumulator_and_not_the_seed()
    {
        Assert.Equal([1, 3, 6], LazyOps.Scan([1, 2, 3], 0, (acc, value) => acc + value).ToArray());
        Assert.Empty(LazyOps.Scan(Array.Empty<int>(), 5, (acc, value) => acc + value));
    }

    [Fact]
    public void Scan_calls_the_function_only_while_enumerating()
    {
        int calls = 0;
        IEnumerable<int> query = LazyOps.Scan([1, 2], 0, (acc, value) =>
        {
            calls++;
            if (calls == 2)
            {
                throw new InvalidOperationException("second");
            }

            return acc + value;
        });
        Assert.Equal(0, calls);
        using IEnumerator<int> enumerator = query.GetEnumerator();
        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, enumerator.Current);
        Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
        Assert.Throws<ArgumentNullException>(() => LazyOps.Scan([1], 0, null!));
        Assert.Throws<ArgumentNullException>(() => LazyOps.Scan<int, int>(null!, 0, (a, b) => a + b));
    }

    private sealed class Boom : IEnumerable<int>
    {
        public bool Started { get; private set; }

        public IEnumerator<int> GetEnumerator()
        {
            Started = true;
            throw new InvalidOperationException("start");
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
