namespace DotNetMastery.Chapter12;

public sealed class JournalMetrics : IDisposable
{
    public const string MeterName = "DotNetMastery.Chapter12";

    public JournalMetrics()
    {
        throw new NotImplementedException();
    }

    public void Add()
    {
        throw new NotImplementedException();
    }

    public void RecordDuration(double milliseconds)
    {
        throw new NotImplementedException();
    }

    public void SetQueue(int depth)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}
