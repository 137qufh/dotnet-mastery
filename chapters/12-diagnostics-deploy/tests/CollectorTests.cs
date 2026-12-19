namespace DotNetMastery.Chapter12.Tests;

public class CollectorTests
{
    [Fact]
    public void Rising_retained_memory_with_gen2_is_a_leak()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(10, 1, 20),
            new DiagnosticSample(20, 2, 20),
            new DiagnosticSample(40, 3, 20),
        ]);
        Assert.Equal(SignalKind.MemoryLeak, kind);
    }

    [Fact]
    public void Gen2_collections_without_retained_growth_are_pressure()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(10, 1, 20),
            new DiagnosticSample(10, 3, 20),
            new DiagnosticSample(10, 5, 20),
        ]);
        Assert.Equal(SignalKind.GcPressure, kind);
    }

    [Fact]
    public void A_high_p99_is_a_slow_request_anomaly()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(10, 1, 20),
            new DiagnosticSample(10, 1, 30),
            new DiagnosticSample(10, 1, 250),
        ]);
        Assert.Equal(SignalKind.SlowRequests, kind);
    }

    [Fact]
    public void A_quiet_window_is_none()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(10, 1, 20),
            new DiagnosticSample(10, 1, 20),
            new DiagnosticSample(10, 2, 40),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }

    [Fact]
    public void Fewer_than_three_samples_are_none()
    {
        Assert.Equal(SignalKind.None, DiagnosticCollector.Classify([new DiagnosticSample(1, 1, 1)]));
    }

    [Fact]
    public void Classify_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => DiagnosticCollector.Classify(null!));
    }

    [Theory]
    [InlineData(201, SignalKind.SlowRequests)]
    [InlineData(200, SignalKind.None)]
    [InlineData(199, SignalKind.None)]
    public void The_slow_request_threshold_is_above_200(int p99, SignalKind expected)
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(4, 0, 10),
            new DiagnosticSample(4, 0, 10),
            new DiagnosticSample(4, 0, p99),
        ]);
        Assert.Equal(expected, kind);
    }

    [Fact]
    public void A_leak_outranks_a_slow_request()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(1, 0, 10),
            new DiagnosticSample(2, 1, 10),
            new DiagnosticSample(3, 2, 900),
        ]);
        Assert.Equal(SignalKind.MemoryLeak, kind);
    }

    [Fact]
    public void Pressure_requires_three_gen2_collections()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(8, 1, 10),
            new DiagnosticSample(8, 2, 10),
            new DiagnosticSample(8, 3, 10),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }

    [Fact]
    public void Empty_samples_are_none()
    {
        Assert.Equal(SignalKind.None, DiagnosticCollector.Classify([]));
    }

    [Theory]
    [InlineData(3, SignalKind.GcPressure)]
    [InlineData(4, SignalKind.GcPressure)]
    [InlineData(2, SignalKind.None)]
    public void Gen2_delta_of_three_is_pressure(int delta, SignalKind expected)
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(5, 0, 10),
            new DiagnosticSample(5, 1, 10),
            new DiagnosticSample(5, delta, 10),
        ]);
        Assert.Equal(expected, kind);
    }

    [Theory]
    [InlineData(250)]
    [InlineData(400)]
    [InlineData(1000)]
    public void Slow_samples_above_the_threshold_are_flagged(int p99)
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(3, 0, 10),
            new DiagnosticSample(3, 0, 10),
            new DiagnosticSample(3, 0, p99),
        ]);
        Assert.Equal(SignalKind.SlowRequests, kind);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(8)]
    public void Two_samples_are_never_classified(int retained)
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(retained, 0, 10),
            new DiagnosticSample(retained + 10, 9, 900),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }

    [Fact]
    public void Retained_growth_without_gen2_is_not_a_leak()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(1, 4, 10),
            new DiagnosticSample(2, 4, 10),
            new DiagnosticSample(3, 4, 10),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(80)]
    [InlineData(120)]
    [InlineData(200)]
    public void Quiet_p99_values_stay_none(int p99)
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(2, 0, 10),
            new DiagnosticSample(2, 0, 10),
            new DiagnosticSample(2, 1, p99),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }

    [Fact]
    public void Three_equal_samples_are_none()
    {
        SignalKind kind = DiagnosticCollector.Classify(
        [
            new DiagnosticSample(7, 2, 15),
            new DiagnosticSample(7, 2, 15),
            new DiagnosticSample(7, 2, 15),
        ]);
        Assert.Equal(SignalKind.None, kind);
    }
}
