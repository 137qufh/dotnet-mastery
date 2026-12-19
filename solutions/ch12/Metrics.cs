namespace DotNetMastery.Chapter12;

public sealed class JournalMetrics : IDisposable
{
    public const string MeterName = "DotNetMastery.Chapter12";

    private readonly Meter meter;

    private readonly Counter<int> adds;

    private readonly Histogram<double> duration;

    private int queue;

    public JournalMetrics()
    {
        meter = new Meter(MeterName);
        adds = meter.CreateCounter<int>("journal.adds");
        duration = meter.CreateHistogram<double>("journal.request.duration", unit: "ms");
        meter.CreateObservableGauge("journal.queue.depth", () => queue);
    }

    public void Add()
    {
        adds.Add(1);
    }

    public void RecordDuration(double milliseconds)
    {
        if (milliseconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(milliseconds));
        }

        duration.Record(milliseconds);
    }

    public void SetQueue(int depth)
    {
        if (depth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(depth));
        }

        queue = depth;
    }

    public void Dispose()
    {
        meter.Dispose();
    }
}

public sealed class MetricSnapshot
{
    public int Adds { get; set; }

    public int DurationCount { get; set; }

    public double DurationSum { get; set; }

    public int Queue { get; set; }
}

public static class MetricCapture
{
    public static MetricSnapshot Read(JournalMetrics metrics, Action observe)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        ArgumentNullException.ThrowIfNull(observe);
        var snapshot = new MetricSnapshot();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == JournalMetrics.MeterName)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<int>((instrument, measurement, _, _) =>
        {
            if (instrument.Name == "journal.adds")
            {
                snapshot.Adds += measurement;
            }
            else if (instrument.Name == "journal.queue.depth")
            {
                snapshot.Queue = measurement;
            }
        });
        listener.SetMeasurementEventCallback<double>((instrument, measurement, _, _) =>
        {
            if (instrument.Name == "journal.request.duration")
            {
                snapshot.DurationCount++;
                snapshot.DurationSum += measurement;
            }
        });
        listener.Start();
        observe();
        listener.RecordObservableInstruments();
        return snapshot;
    }
}
