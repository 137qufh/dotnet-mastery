namespace DotNetMastery.Chapter05.Tests;

public class ParallelTests
{
    [Fact]
    public async Task Sum_adds_every_integer_into_a_long()
    {
        Assert.Equal(10, await ParallelWork.SumAsync([1, 2, 3, 4], 2));
    }

    [Fact]
    public async Task An_empty_sum_is_zero()
    {
        Assert.Equal(0, await ParallelWork.SumAsync([], 2));
    }

    [Fact]
    public async Task Degree_below_one_is_rejected()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => ParallelWork.SumAsync([1], 0));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ParallelWork.SumAsync(null!, 1));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => ParallelWork.RunAsync<int>([1], 0, (_, _) => ValueTask.CompletedTask));
    }

    [Fact]
    public async Task Run_keeps_the_requested_degree()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var twoInside = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int entered = 0;
        Task running = ParallelWork.RunAsync(Enumerable.Range(0, 8).ToArray(), 2, async (_, _) =>
        {
            if (Interlocked.Increment(ref entered) == 2)
            {
                twoInside.TrySetResult();
            }

            await release.Task;
        });
        await twoInside.Task;
        Assert.Equal(2, Volatile.Read(ref entered));
        release.TrySetResult();
        await running;
        Assert.Equal(8, entered);
    }

    [Fact]
    public async Task An_already_cancelled_parallel_loop_does_not_run_the_body()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        int calls = 0;
        await WorkerTests.AssertCanceled(() => ParallelWork.RunAsync([1, 2, 3], 2, (_, _) =>
        {
            Interlocked.Increment(ref calls);
            return ValueTask.CompletedTask;
        }, source.Token));
        Assert.Equal(0, calls);
    }

    [Fact]
    public void Plinq_sum_matches_the_sequential_total()
    {
        Assert.Equal(10, ParallelWork.PlinqSum([1, 2, 3, 4]));
        Assert.Equal(0, ParallelWork.PlinqSum([]));
    }

    [Fact]
    public void Plinq_sum_rejects_null_and_fits_two_large_ints_in_a_long()
    {
        Assert.Throws<ArgumentNullException>(() => ParallelWork.PlinqSum(null!));
        Assert.Equal(2L * int.MaxValue, ParallelWork.PlinqSum([int.MaxValue, int.MaxValue]));
    }
}
