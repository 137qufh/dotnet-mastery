using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter05.Tests;

public class TokenBucketTests
{
    [Fact]
    public void Constructors_reject_bad_arguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBucket(0, TimeSpan.FromSeconds(1), TimeProvider.System));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TokenBucket(1, TimeSpan.Zero, TimeProvider.System));
        Assert.Throws<ArgumentNullException>(() => new TokenBucket(1, TimeSpan.FromSeconds(1), null!));
    }

    [Fact]
    public async Task The_bucket_starts_full()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(2, TimeSpan.FromSeconds(1), time);
        Assert.Equal(2, bucket.ReadAvailable());
        await bucket.AcquireAsync();
        await bucket.AcquireAsync();
        Assert.Equal(0, bucket.ReadAvailable());
    }

    [Fact]
    public async Task A_waiter_completes_when_the_clock_advances_one_interval()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(1, TimeSpan.FromSeconds(1), time);
        await bucket.AcquireAsync();
        ValueTask waiting = bucket.AcquireAsync();
        Assert.False(waiting.IsCompleted);
        time.Advance(TimeSpan.FromSeconds(1));
        await waiting;
        Assert.Equal(0, bucket.ReadAvailable());
    }

    [Fact]
    public async Task Waiters_are_released_in_order()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(1, TimeSpan.FromSeconds(1), time);
        await bucket.AcquireAsync();
        var order = new List<int>();
        ValueTask first = Observe(bucket, 1, order);
        ValueTask second = Observe(bucket, 2, order);
        time.Advance(TimeSpan.FromSeconds(1));
        await first;
        Assert.Equal([1], order);
        time.Advance(TimeSpan.FromSeconds(1));
        await second;
        Assert.Equal([1, 2], order);
    }

    [Fact]
    public async Task Advancing_several_intervals_releases_that_many_waiters()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(3, TimeSpan.FromSeconds(1), time);
        await bucket.AcquireAsync();
        await bucket.AcquireAsync();
        await bucket.AcquireAsync();
        ValueTask first = bucket.AcquireAsync();
        ValueTask second = bucket.AcquireAsync();
        time.Advance(TimeSpan.FromSeconds(2));
        await first;
        await second;
    }

    [Fact]
    public async Task Cancelling_a_waiter_does_not_spend_a_token()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(1, TimeSpan.FromSeconds(1), time);
        await bucket.AcquireAsync();
        using var source = new CancellationTokenSource();
        ValueTask waiting = bucket.AcquireAsync(source.Token);
        source.Cancel();
        await WorkerTests.AssertCanceled(() => waiting.AsTask());
        Assert.Equal(0, bucket.ReadAvailable());
        time.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(1, bucket.ReadAvailable());
    }

    [Fact]
    public async Task An_already_cancelled_acquire_throws()
    {
        var bucket = new TokenBucket(1, TimeSpan.FromSeconds(1), TimeProvider.System);
        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() => bucket.AcquireAsync(source.Token).AsTask());
    }

    private static async ValueTask Observe(TokenBucket bucket, int id, List<int> order)
    {
        await bucket.AcquireAsync();
        lock (order)
        {
            order.Add(id);
        }
    }
}
