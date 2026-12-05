namespace DotNetMastery.Chapter05.Tests;

public class SequenceTests
{
    [Fact]
    public async Task Steps_are_written_around_the_pauses()
    {
        var log = new List<string>();
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task running = AsyncSequence.RunAsync(log, first.Task, second.Task);
        Assert.Equal(["start"], log);
        Assert.False(running.IsCompleted);
        first.SetResult();
        await WaitForAsync(() => log.Count == 2);
        Assert.Equal(["start", "middle"], log);
        second.SetResult();
        await running;
        Assert.Equal(["start", "middle", "end"], log);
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

    private static async Task WaitForAsync(Func<bool> ready)
    {
        for (int i = 0; i < 1000 && !ready(); i++)
        {
            await Task.Yield();
        }

        Assert.True(ready());
    }
}
