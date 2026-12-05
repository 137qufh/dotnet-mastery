using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter05.Tests;

public class DrillTests
{
    [Fact]
    public async Task One_worker_runs_the_body()
    {
        var workers = new BoundedWorkers(1);
        bool ran = false;
        await workers.RunAsync(_ =>
        {
            ran = true;
            return Task.CompletedTask;
        });
        Assert.True(ran);
        await workers.DisposeAsync();
    }

    [Fact]
    public async Task A_negative_cache_value_round_trips()
    {
        Assert.Equal(-5, await new CompletedCache<int>(-5).ReadAsync());
    }

    [Fact]
    public async Task The_log_is_unchanged_when_the_first_pause_is_still_running()
    {
        var log = new List<string>();
        var first = new TaskCompletionSource();
        Task running = AsyncSequence.RunAsync(log, first.Task, Task.CompletedTask);
        Assert.Equal("start", Assert.Single(log));
        first.SetResult();
        await running;
        Assert.Equal("end", log[^1]);
    }

    [Fact]
    public void One_token_links_to_itself()
    {
        using var source = new CancellationTokenSource();
        using CancellationTokenSource linked = Cooperative.Link(source.Token);
        source.Cancel();
        Assert.True(linked.IsCancellationRequested);
    }

    [Fact]
    public void The_clock_does_not_cancel_a_longer_timeout_early()
    {
        var time = new FakeTimeProvider();
        using CancellationTokenSource source = Cooperative.Timeout(time, TimeSpan.FromSeconds(5));
        time.Advance(TimeSpan.FromSeconds(4));
        Assert.False(source.IsCancellationRequested);
    }

    [Fact]
    public async Task Sum_of_one_value_is_that_value()
    {
        Assert.Equal(9, await Cooperative.SumAsync([9], CancellationToken.None));
    }

    [Fact]
    public async Task Messages_keep_the_exception_text()
    {
        var error = new InvalidOperationException();
        Assert.Equal([error.Message], await AsyncErrors.MessagesAsync([Task.FromException(error)]));
    }

    [Fact]
    public async Task Range_of_one_is_the_start()
    {
        int value = 0;
        await foreach (int item in Sequences.RangeAsync(-2, 1))
        {
            value = item;
        }

        Assert.Equal(-2, value);
    }

    [Fact]
    public void A_negative_amount_reduces_the_counter()
    {
        var counter = new LockedCounter();
        counter.Add(4);
        counter.Add(-1);
        Assert.Equal(3, counter.Read());
    }

    [Fact]
    public void Adding_zero_leaves_the_location()
    {
        int location = 6;
        Assert.Equal(6, Atomics.Add(ref location, 0));
    }

    [Fact]
    public void Publishing_twice_keeps_the_latest_value()
    {
        var publication = new Publication();
        publication.Publish(1);
        publication.Publish(2);
        Assert.True(publication.TryRead(out int value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void Replacing_a_registry_value_hides_the_old_one()
    {
        using var registry = new ReadWriteRegistry();
        registry.Set("a", 1);
        registry.Set("a", 2);
        Assert.Equal(1, registry.Count());
        Assert.True(registry.TryGet("a", out int value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void Disposing_a_registry_twice_is_safe()
    {
        var registry = new ReadWriteRegistry();
        registry.Dispose();
        registry.Dispose();
    }

    [Fact]
    public async Task Extra_workers_do_not_change_the_counts()
    {
        IReadOnlyDictionary<string, int> counts = await WordCounts.CountAsync(["x", "x", "y"], 8);
        Assert.Equal(2, counts["x"]);
        Assert.Equal(1, counts["y"]);
    }

    [Fact]
    public async Task Parallel_sum_of_a_negative_is_negative()
    {
        Assert.Equal(-3, await ParallelWork.SumAsync([-3], 1));
    }

    [Fact]
    public async Task Run_rejects_a_null_body()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => ParallelWork.RunAsync<int>([1], 1, null!));
    }

    [Fact]
    public async Task A_second_completion_waits_for_the_same_drain()
    {
        var pipeline = new ImportPipeline<int>(1, 1, (_, _) => ValueTask.CompletedTask);
        await pipeline.WriteAsync(1);
        Task first = pipeline.CompleteAsync();
        Task second = pipeline.CompleteAsync();
        await first;
        await second;
        Assert.True(first.IsCompletedSuccessfully);
        Assert.True(second.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task The_bucket_never_exceeds_capacity_after_a_long_advance()
    {
        var time = new FakeTimeProvider();
        var bucket = new TokenBucket(2, TimeSpan.FromSeconds(1), time);
        await bucket.AcquireAsync();
        time.Advance(TimeSpan.FromSeconds(10));
        Assert.Equal(2, bucket.ReadAvailable());
    }

    [Fact]
    public async Task Different_memoizer_keys_call_the_factory_again()
    {
        int calls = 0;
        var memo = new AsyncMemoizer<string, int>(4, (key, _) =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult(key.Length);
        });
        Assert.Equal(1, await memo.GetAsync("a"));
        Assert.Equal(2, await memo.GetAsync("bb"));
        Assert.Equal(2, calls);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(4, 10)]
    [InlineData(5, 15)]
    public async Task Parallel_sum_matches_the_triangular_number(int count, int sum)
    {
        int[] values = Enumerable.Range(1, count).ToArray();
        Assert.Equal(sum, await ParallelWork.SumAsync(values, 2));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(5, 2)]
    [InlineData(-3, 3)]
    public async Task Range_matches_the_start_and_count(int start, int count)
    {
        var values = new List<int>();
        await foreach (int value in Sequences.RangeAsync(start, count))
        {
            values.Add(value);
        }

        Assert.Equal(count, values.Count);
        Assert.Equal(start, values[0]);
        Assert.Equal(start + count - 1, values[^1]);
    }
}
