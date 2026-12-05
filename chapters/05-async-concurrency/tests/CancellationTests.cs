using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter05.Tests;

public class CancellationTests
{
    [Fact]
    public async Task Sum_adds_every_value()
    {
        Assert.Equal(6, await Cooperative.SumAsync([1, 2, 3], CancellationToken.None));
    }

    [Fact]
    public async Task An_empty_list_sums_to_zero()
    {
        Assert.Equal(0, await Cooperative.SumAsync([], CancellationToken.None));
    }

    [Fact]
    public async Task A_cancelled_token_fails_before_any_addition()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() => Cooperative.SumAsync([1, 2], source.Token));
    }

    [Fact]
    public async Task Cancellation_between_items_fails_the_sum()
    {
        var values = new CancelOnFirstRead();
        await WorkerTests.AssertCanceled(() => Cooperative.SumAsync(values, values.Source.Token));
    }

    [Fact]
    public async Task Checked_addition_throws_on_overflow()
    {
        await Assert.ThrowsAsync<OverflowException>(() => Cooperative.SumAsync([int.MaxValue, 1], CancellationToken.None));
    }

    [Fact]
    public async Task Null_values_are_rejected()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Cooperative.SumAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void Linking_no_tokens_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => Cooperative.Link());
        Assert.Throws<ArgumentNullException>(() => Cooperative.Link(null!));
    }

    [Fact]
    public void Either_linked_token_cancels_the_source()
    {
        using var first = new CancellationTokenSource();
        using var second = new CancellationTokenSource();
        using CancellationTokenSource linked = Cooperative.Link(first.Token, second.Token);
        Assert.False(linked.IsCancellationRequested);
        second.Cancel();
        Assert.True(linked.Token.IsCancellationRequested);
    }

    [Fact]
    public void A_zero_timeout_is_already_cancelled()
    {
        using CancellationTokenSource source = Cooperative.Timeout(TimeProvider.System, TimeSpan.Zero);
        Assert.True(source.IsCancellationRequested);
    }

    [Fact]
    public void Advancing_the_clock_cancels_the_timeout()
    {
        var time = new FakeTimeProvider();
        using CancellationTokenSource source = Cooperative.Timeout(time, TimeSpan.FromSeconds(2));
        Assert.False(source.IsCancellationRequested);
        time.Advance(TimeSpan.FromSeconds(2));
        Assert.True(source.IsCancellationRequested);
    }

    [Fact]
    public void A_negative_delay_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Cooperative.Timeout(TimeProvider.System, TimeSpan.FromSeconds(-1)));
        Assert.Throws<ArgumentNullException>(() => Cooperative.Timeout(null!, TimeSpan.FromSeconds(1)));
    }

    private sealed class CancelOnFirstRead : IReadOnlyList<int>
    {
        public CancellationTokenSource Source { get; } = new();

        public int Count => 3;

        public int this[int index]
        {
            get
            {
                if (index == 0)
                {
                    Source.Cancel();
                }

                return 1;
            }
        }

        public IEnumerator<int> GetEnumerator() => throw new NotSupportedException();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
