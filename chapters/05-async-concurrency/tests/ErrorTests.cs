namespace DotNetMastery.Chapter05.Tests;

public class ErrorTests
{
    [Fact]
    public async Task Both_faults_are_reported_in_task_order()
    {
        Task[] tasks =
        [
            Task.FromException(new InvalidOperationException("alpha")),
            Task.FromException(new ArgumentException("beta")),
        ];
        Assert.Equal(["alpha", "beta"], await AsyncErrors.MessagesAsync(tasks));
    }

    [Fact]
    public async Task A_successful_task_contributes_no_message()
    {
        Task[] tasks =
        [
            Task.CompletedTask,
            Task.FromException(new InvalidOperationException("only")),
        ];
        Assert.Equal(["only"], await AsyncErrors.MessagesAsync(tasks));
    }

    [Fact]
    public async Task A_cancelled_task_is_labeled()
    {
        var source = new TaskCompletionSource();
        source.SetCanceled();
        Assert.Equal(["canceled"], await AsyncErrors.MessagesAsync([source.Task]));
    }

    [Fact]
    public async Task All_success_is_an_empty_list()
    {
        IReadOnlyList<string> messages = await AsyncErrors.MessagesAsync([Task.CompletedTask, Task.CompletedTask]);
        Assert.Empty(messages);
    }

    [Fact]
    public async Task Null_tasks_are_rejected()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncErrors.MessagesAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => AsyncErrors.MessagesAsync([null!]));
    }
}
