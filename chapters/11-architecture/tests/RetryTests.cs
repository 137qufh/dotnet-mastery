namespace DotNetMastery.Chapter11.Tests;

public class RetryTests
{
    [Theory]
    [InlineData(0, 200)]
    [InlineData(1, 400)]
    [InlineData(2, 800)]
    [InlineData(3, 1600)]
    public void Exponential_delay_doubles_each_attempt(int attempt, int milliseconds)
    {
        TimeSpan delay = RetrySchedule.Exponential(TimeSpan.FromMilliseconds(200), attempt);
        Assert.Equal(TimeSpan.FromMilliseconds(milliseconds), delay);
    }

    [Fact]
    public async Task A_failing_action_runs_once_per_attempt()
    {
        int calls = 0;
        int value = await RetrySchedule.ExecuteAsync<int>(_ =>
        {
            calls++;
            if (calls < 3)
            {
                throw new InvalidOperationException("down");
            }

            return Task.FromResult(9);
        }, 3, TestContext.Current.CancellationToken);
        Assert.Equal(9, value);
        Assert.Equal(3, calls);
    }

    [Fact]
    public async Task Retries_stop_on_the_last_failure()
    {
        int calls = 0;
        await Assert.ThrowsAsync<InvalidOperationException>(() => RetrySchedule.ExecuteAsync<int>(_ =>
        {
            calls++;
            throw new InvalidOperationException("down");
        }, 2, TestContext.Current.CancellationToken));
        Assert.Equal(2, calls);
    }

    [Fact]
    public void A_negative_attempt_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RetrySchedule.Exponential(TimeSpan.FromMilliseconds(1), -1));
    }

    [Fact]
    public async Task The_primary_finishes_before_the_hedge_starts()
    {
        int hedges = 0;
        int value = await Hedge.RunAsync(
            _ => Task.FromResult(4),
            _ =>
            {
                hedges++;
                return Task.FromResult(5);
            },
            Task.Delay(Timeout.Infinite, TestContext.Current.CancellationToken),
            TestContext.Current.CancellationToken);
        Assert.Equal(4, value);
        Assert.Equal(0, hedges);
    }

    [Fact]
    public async Task The_hedge_runs_when_the_signal_wins()
    {
        var primary = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var signal = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int hedges = 0;
        Task<int> run = Hedge.RunAsync(
            _ => primary.Task,
            _ =>
            {
                hedges++;
                return Task.FromResult(5);
            },
            signal.Task,
            TestContext.Current.CancellationToken);
        signal.SetResult();
        Assert.Equal(5, await run);
        Assert.Equal(1, hedges);
        primary.SetResult(4);
    }

    [Fact]
    public async Task A_call_that_finishes_before_the_timeout_returns_the_value()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        int value = await CallTimeout.ExecuteAsync(_ => Task.FromResult(6), TimeSpan.FromSeconds(5), time, TestContext.Current.CancellationToken);
        Assert.Equal(6, value);
    }

    [Fact]
    public async Task A_hanging_call_times_out_when_the_clock_reaches_the_limit()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var hang = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> run = CallTimeout.ExecuteAsync(
            async cancellationToken =>
            {
                started.SetResult();
                return await hang.Task.WaitAsync(cancellationToken);
            },
            TimeSpan.FromSeconds(5),
            time,
            TestContext.Current.CancellationToken);
        await started.Task;
        time.Advance(TimeSpan.FromSeconds(4));
        Assert.False(run.IsCompleted);
        time.Advance(TimeSpan.FromSeconds(1));
        TimeoutException ex = await Assert.ThrowsAsync<TimeoutException>(() => run);
        Assert.Equal("The call timed out.", ex.Message);
    }

    [Fact]
    public async Task Timeout_rejects_a_negative_duration()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => CallTimeout.ExecuteAsync(_ => Task.FromResult(1), TimeSpan.FromSeconds(-1), TimeProvider.System, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Timeout_rejects_a_null_clock()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => CallTimeout.ExecuteAsync(_ => Task.FromResult(1), TimeSpan.FromSeconds(1), null!, TestContext.Current.CancellationToken));
    }
}
