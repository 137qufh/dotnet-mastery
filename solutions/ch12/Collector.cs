namespace DotNetMastery.Chapter12;

public enum SignalKind
{
    None,
    MemoryLeak,
    GcPressure,
    SlowRequests,
}

public readonly record struct DiagnosticSample(long Retained, int Gen2Collections, double P99Milliseconds);

public static class DiagnosticCollector
{
    public static SignalKind Classify(IReadOnlyList<DiagnosticSample> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);
        if (samples.Count < 3)
        {
            return SignalKind.None;
        }

        DiagnosticSample first = samples[0];
        DiagnosticSample last = samples[^1];
        bool retainedGrew = last.Retained > first.Retained && samples[1].Retained > first.Retained && last.Retained > samples[1].Retained;
        int gen2Delta = last.Gen2Collections - first.Gen2Collections;
        if (retainedGrew && gen2Delta > 0)
        {
            return SignalKind.MemoryLeak;
        }

        if (!retainedGrew && gen2Delta >= 3)
        {
            return SignalKind.GcPressure;
        }

        if (last.P99Milliseconds > 200)
        {
            return SignalKind.SlowRequests;
        }

        return SignalKind.None;
    }
}

public sealed class GcEventCounter : EventListener
{
    private readonly TaskCompletionSource seen = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private int starts;

    public int Starts { get; private set; }

    public Task WaitForCollectionAsync(CancellationToken cancellationToken)
    {
        if (Starts > 0)
        {
            return Task.CompletedTask;
        }

        return seen.Task.WaitAsync(cancellationToken);
    }

    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        if (eventSource.Name == "Microsoft-Windows-DotNETRuntime")
        {
            EnableEvents(eventSource, EventLevel.Verbose, (EventKeywords)0x1);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData)
    {
        if (eventData.EventName is "GCStart" or "GCStart_V2" or "GCStart_V1")
        {
            Starts = Interlocked.Increment(ref starts);
            seen.TrySetResult();
        }
    }
}
