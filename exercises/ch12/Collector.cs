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
        throw new NotImplementedException();
    }
}

public sealed class GcEventCounter : EventListener
{
    public int Starts { get; private set; }

    public Task WaitForCollectionAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        throw new NotImplementedException();
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData)
    {
        throw new NotImplementedException();
    }
}
