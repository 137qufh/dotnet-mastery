using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter05;

public static class ContextFlow
{
    public static Task<string> AfterYieldAsync(bool continueOnCapturedContext)
    {
        var pause = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return ResumeAsync(pause, continueOnCapturedContext);
    }

    private static async Task<string> ResumeAsync(TaskCompletionSource pause, bool continueOnCapturedContext)
    {
        // IsCompleted is false until OnCompleted runs, so ConfigureAwait observes an
        // incomplete task. The task is completed only after that continuation is hooked.
        // An already completed task would ignore ConfigureAwait(false) and stay on the caller.
        await new ResumeAfterRegistration(pause, continueOnCapturedContext);
        return SynchronizationContext.Current?.ToString() ?? "none";
    }

    private sealed class ResumeAfterRegistration : ICriticalNotifyCompletion
    {
        private readonly TaskCompletionSource _pause;
        private readonly bool _continueOnCapturedContext;

        public ResumeAfterRegistration(TaskCompletionSource pause, bool continueOnCapturedContext)
        {
            _pause = pause;
            _continueOnCapturedContext = continueOnCapturedContext;
        }

        public ResumeAfterRegistration GetAwaiter() => this;

        public bool IsCompleted => false;

        public void GetResult() => _pause.Task.GetAwaiter().GetResult();

        public void OnCompleted(Action continuation) => UnsafeOnCompleted(continuation);

        public void UnsafeOnCompleted(Action continuation)
        {
            _pause.Task.ConfigureAwait(_continueOnCapturedContext).GetAwaiter().UnsafeOnCompleted(continuation);
            ThreadPool.UnsafeQueueUserWorkItem(static state => ((TaskCompletionSource)state!).SetResult(), _pause);
        }
    }
}
