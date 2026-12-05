namespace DotNetMastery.Chapter05;

public static class ContextFlow
{
    public static Task<string> AfterYieldAsync(bool continueOnCapturedContext)
    {
        var pause = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        ThreadPool.QueueUserWorkItem(static state => ((TaskCompletionSource)state!).SetResult(), pause);
        return ResumeAsync(pause.Task, continueOnCapturedContext);
    }

    private static async Task<string> ResumeAsync(Task pause, bool continueOnCapturedContext)
    {
        await pause.ConfigureAwait(continueOnCapturedContext);
        return SynchronizationContext.Current?.ToString() ?? "none";
    }
}
