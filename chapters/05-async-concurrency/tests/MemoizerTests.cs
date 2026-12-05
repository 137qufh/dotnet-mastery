namespace DotNetMastery.Chapter05.Tests;

public class MemoizerTests
{
    [Fact]
    public void Constructors_reject_bad_arguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new AsyncMemoizer<string, int>(0, (_, _) => Task.FromResult(1)));
        Assert.Throws<ArgumentNullException>(() => new AsyncMemoizer<string, int>(1, null!));
    }

    [Fact]
    public async Task Concurrent_calls_share_one_factory_invocation()
    {
        var release = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        var memo = new AsyncMemoizer<string, int>(4, (_, _) =>
        {
            Interlocked.Increment(ref calls);
            return release.Task;
        });
        Task<int> first = memo.GetAsync("k");
        Task<int> second = memo.GetAsync("k");
        Assert.Equal(1, calls);
        release.SetResult(5);
        Assert.Equal(5, await first);
        Assert.Equal(5, await second);
        Assert.Equal(5, await memo.GetAsync("k"));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Cancelling_one_waiter_leaves_the_shared_factory_running()
    {
        var release = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        bool factoryCancelled = false;
        var memo = new AsyncMemoizer<string, int>(2, (_, token) =>
        {
            token.Register(() => factoryCancelled = true);
            return release.Task;
        });
        using var source = new CancellationTokenSource();
        Task<int> first = memo.GetAsync("k", source.Token);
        Task<int> second = memo.GetAsync("k");
        source.Cancel();
        await WorkerTests.AssertCanceled(() => first);
        release.SetResult(4);
        Assert.Equal(4, await second);
        Assert.False(factoryCancelled);
    }

    [Fact]
    public async Task Cancelling_the_only_waiter_cancels_the_factory()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var sawCancel = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var memo = new AsyncMemoizer<string, int>(1, async (_, token) =>
        {
            started.TrySetResult();
            try
            {
                await Task.Delay(Timeout.Infinite, token);
            }
            catch (OperationCanceledException)
            {
                sawCancel.TrySetResult();
                throw;
            }

            return 1;
        });
        using var source = new CancellationTokenSource();
        Task<int> pending = memo.GetAsync("k", source.Token);
        await started.Task;
        source.Cancel();
        await WorkerTests.AssertCanceled(() => pending);
        await sawCancel.Task;
    }

    [Fact]
    public async Task A_failed_call_is_not_cached()
    {
        int calls = 0;
        var memo = new AsyncMemoizer<string, int>(1, (_, _) =>
        {
            int n = Interlocked.Increment(ref calls);
            if (n == 1)
            {
                return Task.FromException<int>(new InvalidOperationException("first"));
            }

            return Task.FromResult(3);
        });
        await Assert.ThrowsAsync<InvalidOperationException>(() => memo.GetAsync("k"));
        Assert.Equal(3, await memo.GetAsync("k"));
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task The_least_recently_used_completed_entry_is_evicted()
    {
        int calls = 0;
        var memo = new AsyncMemoizer<string, int>(2, (key, _) =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult((int)key[0]);
        });
        Assert.Equal('a', await memo.GetAsync("a"));
        Assert.Equal('b', await memo.GetAsync("b"));
        Assert.Equal('a', await memo.GetAsync("a"));
        Assert.Equal('c', await memo.GetAsync("c"));
        Assert.Equal('b', await memo.GetAsync("b"));
        Assert.Equal(4, calls);
    }

    [Fact]
    public async Task A_full_set_of_in_flight_calls_rejects_a_new_key()
    {
        var release = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var memo = new AsyncMemoizer<string, int>(1, (_, _) => release.Task);
        Task<int> pending = memo.GetAsync("a");
        await Assert.ThrowsAsync<InvalidOperationException>(() => memo.GetAsync("b"));
        release.SetResult(1);
        Assert.Equal(1, await pending);
    }

    [Fact]
    public async Task A_null_key_is_rejected()
    {
        var memo = new AsyncMemoizer<string, int>(1, (_, _) => Task.FromResult(1));
        await Assert.ThrowsAsync<ArgumentNullException>(() => memo.GetAsync(null!));
    }
}
