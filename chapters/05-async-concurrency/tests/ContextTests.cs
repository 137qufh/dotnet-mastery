namespace DotNetMastery.Chapter05.Tests;

public class ContextTests
{
    [Fact]
    public async Task ConfigureAwait_true_resumes_on_the_captured_context()
    {
        var context = new ProbeContext();
        SynchronizationContext? previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            Assert.Equal("probe", await ContextFlow.AfterYieldAsync(true));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    [Fact]
    public async Task ConfigureAwait_false_does_not_restore_the_context()
    {
        var context = new ProbeContext();
        SynchronizationContext? previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            Assert.Equal("none", await ContextFlow.AfterYieldAsync(false));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    [Fact]
    public async Task Without_a_context_both_choices_report_none()
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(null);
        try
        {
            Assert.Equal("none", await ContextFlow.AfterYieldAsync(true));
            Assert.Equal("none", await ContextFlow.AfterYieldAsync(false));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    private sealed class ProbeContext : SynchronizationContext
    {
        public override void Post(SendOrPostCallback callback, object? state)
        {
            SynchronizationContext? previous = Current;
            SetSynchronizationContext(this);
            try
            {
                callback(state);
            }
            finally
            {
                SetSynchronizationContext(previous);
            }
        }

        public override SynchronizationContext CreateCopy() => this;

        public override string ToString() => "probe";
    }
}
