namespace DotNetMastery.Chapter05.Tests;

public class SequenceTests
{
    [Fact]
    public async Task Steps_are_written_around_the_pauses()
    {
        var log = new List<string>();
        // Default completion runs the await continuation on this thread, before SetResult returns.
        // RunContinuationsAsynchronously would queue that write on the pool, and a yield loop can miss it.
        var first = new TaskCompletionSource();
        var second = new TaskCompletionSource();
        Task running = AsyncSequence.RunAsync(log, first.Task, second.Task);
        Assert.Equal(["start"], log);
        Assert.False(running.IsCompleted);
        first.SetResult();
        Assert.Equal(["start", "middle"], log);
        Assert.False(running.IsCompleted);
        second.SetResult();
        Assert.Equal(["start", "middle", "end"], log);
        Assert.True(running.IsCompletedSuccessfully);
        await running;
    }

    [Fact]
    public async Task Null_arguments_are_rejected()
    {
        var log = new List<string>();
        Task pause = Task.CompletedTask;
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncSequence.RunAsync(null!, pause, pause));
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncSequence.RunAsync(log, null!, pause));
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncSequence.RunAsync(log, pause, null!));
    }

    [Fact]
    public async Task Completed_pauses_still_record_every_step()
    {
        var log = new List<string>();
        await AsyncSequence.RunAsync(log, Task.CompletedTask, Task.CompletedTask);
        Assert.Equal(["start", "middle", "end"], log);
    }
}
