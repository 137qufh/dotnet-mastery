namespace DotNetMastery.Chapter05.Tests;

public class AsyncEnumerableTests
{
    [Fact]
    public async Task Range_yields_count_values_from_the_start()
    {
        var values = new List<int>();
        await foreach (int value in Sequences.RangeAsync(3, 4))
        {
            values.Add(value);
        }

        Assert.Equal([3, 4, 5, 6], values);
    }

    [Fact]
    public async Task A_zero_count_yields_nothing()
    {
        int count = 0;
        await foreach (int _ in Sequences.RangeAsync(10, 0))
        {
            count++;
        }

        Assert.Equal(0, count);
    }

    [Fact]
    public void A_negative_count_is_rejected_before_enumeration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Sequences.RangeAsync(0, -1));
    }

    [Fact]
    public async Task Cancellation_stops_later_items()
    {
        using var source = new CancellationTokenSource();
        var values = new List<int>();
        await WorkerTests.AssertCanceled(async () =>
        {
            await foreach (int value in Sequences.RangeAsync(1, 5, source.Token))
            {
                values.Add(value);
                source.Cancel();
            }
        });
        Assert.Equal([1], values);
    }

    [Fact]
    public async Task The_sequence_uses_checked_arithmetic()
    {
        await Assert.ThrowsAsync<OverflowException>(async () =>
        {
            await foreach (int _ in Sequences.RangeAsync(int.MaxValue, 2))
            {
            }
        });
    }
}
