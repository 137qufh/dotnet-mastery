namespace DotNetMastery.Chapter05.Tests;

public class WorkerTests
{
    [Fact]
    public void Constructor_rejects_a_non_positive_limit()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedWorkers(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedWorkers(-1));
    }

    [Fact]
    public async Task Null_work_is_rejected()
    {
        var workers = new BoundedWorkers(1);
        await Assert.ThrowsAsync<ArgumentNullException>(() => workers.RunAsync(null!));
        await workers.DisposeAsync();
    }

    [Fact]
    public async Task At_most_two_bodies_run_at_once()
    {
        var workers = new BoundedWorkers(2);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var twoInside = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int entered = 0;
        var tasks = new Task[6];
        for (int i = 0; i < tasks.Length; i++)
        {
            tasks[i] = workers.RunAsync(async _ =>
            {
                if (Interlocked.Increment(ref entered) == 2)
                {
                    twoInside.TrySetResult();
                }

                await release.Task;
            });
        }

        await twoInside.Task;
        Assert.Equal(2, Volatile.Read(ref entered));
        release.TrySetResult();
        await Task.WhenAll(tasks);
        Assert.Equal(6, entered);
        await workers.DisposeAsync();
    }

    [Fact]
    public async Task Dispose_rejects_later_work()
    {
        var workers = new BoundedWorkers(1);
        await workers.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => workers.RunAsync(_ => Task.CompletedTask));
    }

    [Fact]
    public async Task A_cancelled_token_does_not_enter_the_body()
    {
        var workers = new BoundedWorkers(1);
        int calls = 0;
        using var source = new CancellationTokenSource();
        source.Cancel();
        await AssertCanceled(() => workers.RunAsync(_ =>
        {
            Interlocked.Increment(ref calls);
            return Task.CompletedTask;
        }, source.Token));
        Assert.Equal(0, calls);
        await workers.DisposeAsync();
    }

    internal static async Task AssertCanceled(Func<Task> body)
    {
        try
        {
            await body();
            Assert.Fail("The operation completed.");
        }
        catch (OperationCanceledException)
        {
        }
    }
}
