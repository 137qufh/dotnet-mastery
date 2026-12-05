using System.Collections.Concurrent;

namespace DotNetMastery.Chapter05.Tests;

public class PipelineTests
{
    [Fact]
    public void Constructors_reject_bad_arguments()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ImportPipeline<int>(0, 1, (_, _) => ValueTask.CompletedTask));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ImportPipeline<int>(1, 0, (_, _) => ValueTask.CompletedTask));
        Assert.Throws<ArgumentNullException>(() => new ImportPipeline<int>(1, 1, null!));
    }

    [Fact]
    public async Task A_full_channel_waits_for_a_worker()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var inside = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var seen = new ConcurrentBag<int>();
        var pipeline = new ImportPipeline<int>(1, 1, async (item, _) =>
        {
            inside.TrySetResult();
            await release.Task;
            seen.Add(item);
        });
        await pipeline.WriteAsync(1);
        await inside.Task;
        await pipeline.WriteAsync(2);
        ValueTask blocked = pipeline.WriteAsync(3);
        Assert.False(blocked.IsCompleted);
        release.TrySetResult();
        await blocked;
        await pipeline.CompleteAsync();
        Assert.Equal(3, seen.Count);
        Assert.Equal(3, seen.Distinct().Count());
    }

    [Fact]
    public async Task Completion_drains_items_already_accepted()
    {
        var seen = new ConcurrentQueue<int>();
        var pipeline = new ImportPipeline<int>(4, 2, (item, _) =>
        {
            seen.Enqueue(item);
            return ValueTask.CompletedTask;
        });
        for (int i = 0; i < 10; i++)
        {
            await pipeline.WriteAsync(i);
        }

        await pipeline.CompleteAsync();
        Assert.Equal(Enumerable.Range(0, 10), seen.Order());
    }

    [Fact]
    public async Task Concurrent_writers_neither_lose_nor_duplicate()
    {
        var seen = new ConcurrentDictionary<int, int>();
        var pipeline = new ImportPipeline<int>(8, 4, (item, _) =>
        {
            seen.AddOrUpdate(item, 1, (_, count) => count + 1);
            return ValueTask.CompletedTask;
        });
        Task[] writers = new Task[4];
        for (int writer = 0; writer < writers.Length; writer++)
        {
            int origin = writer * 25;
            writers[writer] = Task.Run(async () =>
            {
                for (int i = 0; i < 25; i++)
                {
                    await pipeline.WriteAsync(origin + i);
                }
            });
        }

        await Task.WhenAll(writers);
        await pipeline.CompleteAsync();
        Assert.Equal(100, seen.Count);
        Assert.All(seen.Values, count => Assert.Equal(1, count));
    }

    [Fact]
    public async Task Writes_after_completion_are_rejected()
    {
        var pipeline = new ImportPipeline<int>(1, 1, (_, _) => ValueTask.CompletedTask);
        await pipeline.WriteAsync(1);
        Task completed = pipeline.CompleteAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => pipeline.WriteAsync(2).AsTask());
        await completed;
    }

    [Fact]
    public async Task A_handler_exception_fails_completion()
    {
        var pipeline = new ImportPipeline<int>(1, 1, (_, _) => ValueTask.FromException(new InvalidOperationException("bad row")));
        await pipeline.WriteAsync(1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => pipeline.CompleteAsync());
    }

    [Fact]
    public async Task Cancelling_a_blocked_write_does_not_handle_that_item()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var inside = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var seen = new ConcurrentBag<int>();
        var pipeline = new ImportPipeline<int>(1, 1, async (item, _) =>
        {
            inside.TrySetResult();
            await release.Task;
            seen.Add(item);
        });
        await pipeline.WriteAsync(1);
        await inside.Task;
        await pipeline.WriteAsync(2);
        using var source = new CancellationTokenSource();
        ValueTask blocked = pipeline.WriteAsync(3, source.Token);
        source.Cancel();
        await WorkerTests.AssertCanceled(() => blocked.AsTask());
        release.TrySetResult();
        await pipeline.CompleteAsync();
        Assert.DoesNotContain(3, seen);
        Assert.Contains(1, seen);
        Assert.Contains(2, seen);
    }

    [Fact]
    public async Task Dispose_finishes_the_same_drain()
    {
        var seen = new ConcurrentBag<int>();
        var pipeline = new ImportPipeline<int>(2, 1, (item, _) =>
        {
            seen.Add(item);
            return ValueTask.CompletedTask;
        });
        await pipeline.WriteAsync(4);
        await pipeline.DisposeAsync();
        Assert.Contains(4, seen);
        await Assert.ThrowsAsync<InvalidOperationException>(() => pipeline.WriteAsync(5).AsTask());
    }
}
