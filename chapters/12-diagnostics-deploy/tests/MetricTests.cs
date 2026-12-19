namespace DotNetMastery.Chapter12.Tests;

public class MetricTests
{
    [Fact]
    public void Adds_and_duration_are_captured()
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () =>
        {
            metrics.Add();
            metrics.Add();
            metrics.RecordDuration(15);
        });
        Assert.Equal(2, snapshot.Adds);
        Assert.Equal(1, snapshot.DurationCount);
        Assert.Equal(15, snapshot.DurationSum);
    }

    [Fact]
    public void The_observable_gauge_reports_the_queue()
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () => metrics.SetQueue(7));
        Assert.Equal(7, snapshot.Queue);
    }

    [Fact]
    public void A_negative_duration_is_rejected()
    {
        using var metrics = new JournalMetrics();
        Assert.Throws<ArgumentOutOfRangeException>(() => metrics.RecordDuration(-1));
    }

    [Fact]
    public void A_negative_queue_is_rejected()
    {
        using var metrics = new JournalMetrics();
        Assert.Throws<ArgumentOutOfRangeException>(() => metrics.SetQueue(-1));
    }

    [Fact]
    public void Capture_rejects_a_null_callback()
    {
        using var metrics = new JournalMetrics();
        Assert.Throws<ArgumentNullException>(() => MetricCapture.Read(metrics, null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(25)]
    public void Duration_sum_matches_the_recorded_value(int milliseconds)
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () => metrics.RecordDuration(milliseconds));
        Assert.Equal(milliseconds, snapshot.DurationSum);
    }

    [Fact]
    public void Two_captures_do_not_share_counts()
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot first = MetricCapture.Read(metrics, metrics.Add);
        MetricSnapshot second = MetricCapture.Read(metrics, () => { });
        Assert.Equal(1, first.Adds);
        Assert.Equal(0, second.Adds);
    }

    [Fact]
    public void Queue_zero_is_allowed()
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () => metrics.SetQueue(0));
        Assert.Equal(0, snapshot.Queue);
    }

    [Fact]
    public void Capture_rejects_a_null_metrics_instance()
    {
        Assert.Throws<ArgumentNullException>(() => MetricCapture.Read(null!, () => { }));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(9)]
    public void Add_count_matches_the_calls(int count)
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () =>
        {
            for (int i = 0; i < count; i++)
            {
                metrics.Add();
            }
        });
        Assert.Equal(count, snapshot.Adds);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(11)]
    [InlineData(30)]
    public void Queue_gauge_matches_the_depth(int depth)
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () => metrics.SetQueue(depth));
        Assert.Equal(depth, snapshot.Queue);
    }

    [Theory]
    [InlineData(3, 4)]
    [InlineData(10, 1)]
    [InlineData(0, 8)]
    public void Two_durations_sum(int first, int second)
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () =>
        {
            metrics.RecordDuration(first);
            metrics.RecordDuration(second);
        });
        Assert.Equal(2, snapshot.DurationCount);
        Assert.Equal(first + second, snapshot.DurationSum);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(18)]
    [InlineData(24)]
    public void Repeated_adds_accumulate(int count)
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () =>
        {
            for (int i = 0; i < count; i++)
            {
                metrics.Add();
            }
        });
        Assert.Equal(count, snapshot.Adds);
    }

    [Fact]
    public void A_fresh_capture_starts_at_zero()
    {
        using var metrics = new JournalMetrics();
        MetricSnapshot snapshot = MetricCapture.Read(metrics, () => { });
        Assert.Equal(0, snapshot.Adds);
        Assert.Equal(0, snapshot.DurationCount);
    }
}
