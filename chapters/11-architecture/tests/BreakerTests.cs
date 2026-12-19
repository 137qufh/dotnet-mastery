using Polly.CircuitBreaker;

namespace DotNetMastery.Chapter11.Tests;

public class BreakerTests
{
    public static IEnumerable<Func<TimeProvider, IGate>> Gates()
    {
        yield return time => new JournalBreaker(time, new BreakerSettings());
        yield return time => new PollyGate(time, new BreakerSettings());
    }

    [Theory]
    [MemberData(nameof(GateData))]
    public async Task Four_failures_open_the_circuit_until_the_break_elapses(string name)
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        IGate gate = Gate(name, time);
        for (int i = 0; i < 4; i++)
        {
            InvalidOperationException failure = await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
            Assert.Equal("down", failure.Message);
        }

        await AssertOpen(gate);
        time.Advance(TimeSpan.FromSeconds(4));
        await AssertOpen(gate);
        time.Advance(TimeSpan.FromSeconds(1));
        Assert.Equal(1, await gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
        Assert.Equal(2, await gate.ExecuteAsync(_ => Task.FromResult(2), TestContext.Current.CancellationToken));
    }

    [Theory]
    [MemberData(nameof(GateData))]
    public async Task A_half_open_failure_opens_the_circuit_again(string name)
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        IGate gate = Gate(name, time);
        for (int i = 0; i < 4; i++)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        }

        time.Advance(TimeSpan.FromSeconds(5));
        await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        await AssertOpen(gate);
    }

    [Theory]
    [MemberData(nameof(GateData))]
    public async Task Three_failures_do_not_open_the_circuit(string name)
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        IGate gate = Gate(name, time);
        for (int i = 0; i < 3; i++)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        }

        Assert.Equal(7, await gate.ExecuteAsync(_ => Task.FromResult(7), TestContext.Current.CancellationToken));
    }

    [Theory]
    [MemberData(nameof(GateData))]
    public async Task Failures_older_than_the_sampling_window_do_not_count(string name)
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        IGate gate = Gate(name, time);
        for (int i = 0; i < 3; i++)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        }

        time.Advance(TimeSpan.FromSeconds(10));
        for (int i = 0; i < 3; i++)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        }

        Assert.Equal(1, await gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
    }

    [Theory]
    [MemberData(nameof(GateData))]
    public async Task An_unhandled_exception_does_not_count_as_a_failure(string name)
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        IGate gate = Gate(name, time);
        for (int i = 0; i < 4; i++)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => gate.ExecuteAsync<int>(_ => throw new ArgumentException("no"), TestContext.Current.CancellationToken));
        }

        Assert.Equal(1, await gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
    }

    public static TheoryData<string> GateData()
    {
        return new TheoryData<string>("journal", "polly");
    }

    private static IGate Gate(string name, TimeProvider time)
    {
        return name switch
        {
            "journal" => new JournalBreaker(time, new BreakerSettings()),
            "polly" => new PollyGate(time, new BreakerSettings()),
            _ => throw new ArgumentOutOfRangeException(nameof(name)),
        };
    }

    private static async Task AssertOpen(IGate gate)
    {
        Exception ex = await Assert.ThrowsAnyAsync<Exception>(() => gate.ExecuteAsync(_ => Task.FromResult(0), TestContext.Current.CancellationToken));
        Assert.True(ex is CircuitOpenException or BrokenCircuitException);
    }
}
