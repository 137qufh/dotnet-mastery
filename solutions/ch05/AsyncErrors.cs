namespace DotNetMastery.Chapter05;

public static class AsyncErrors
{
    public static Task<IReadOnlyList<string>> MessagesAsync(IReadOnlyList<Task> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        for (int i = 0; i < tasks.Count; i++)
        {
            ArgumentNullException.ThrowIfNull(tasks[i]);
        }

        return CollectAsync(tasks);
    }

    private static async Task<IReadOnlyList<string>> CollectAsync(IReadOnlyList<Task> tasks)
    {
        try
        {
            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // awaiting WhenAll surfaces one exception. The tasks still hold the rest.
        }

        var messages = new List<string>();
        for (int i = 0; i < tasks.Count; i++)
        {
            Task task = tasks[i];
            if (task.IsFaulted)
            {
                messages.Add(task.Exception!.InnerExceptions[0].Message);
            }
            else if (task.IsCanceled)
            {
                messages.Add("canceled");
            }
        }

        return messages;
    }
}
