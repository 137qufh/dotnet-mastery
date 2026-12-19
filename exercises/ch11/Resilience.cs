namespace DotNetMastery.Chapter11.Resilience;

public sealed class BreakerSettings
{
    public int MinimumThroughput { get; init; } = 4;

    public double FailureRatio { get; init; } = 0.5;

    public TimeSpan SamplingDuration { get; init; } = TimeSpan.FromSeconds(10);

    public TimeSpan BreakDuration { get; init; } = TimeSpan.FromSeconds(5);
}

public sealed class CircuitOpenException : Exception
{
    public CircuitOpenException()
        : base("The circuit is open.")
    {
        throw new NotImplementedException();
    }
}

public interface IGate
{
    Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken);
}

public sealed class PollyGate : IGate
{
    public PollyGate(TimeProvider time, BreakerSettings settings)
    {
        throw new NotImplementedException();
    }

    public Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public sealed class JournalBreaker : IGate
{
    public JournalBreaker(TimeProvider time, BreakerSettings settings)
    {
        throw new NotImplementedException();
    }

    public Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private Task<T> ExecuteCore<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private void Record(DateTimeOffset at, bool failed)
    {
        throw new NotImplementedException();
    }

    private void Prune(DateTimeOffset now)
    {
        throw new NotImplementedException();
    }

    private bool ShouldOpen(DateTimeOffset now)
    {
        throw new NotImplementedException();
    }

    private void Trip(DateTimeOffset now)
    {
        throw new NotImplementedException();
    }

    private readonly record struct Sample(DateTimeOffset At, bool Failed);

    private enum State
    {
        Closed,
        Open,
        HalfOpen,
    }
}

public static class RetrySchedule
{
    public static TimeSpan Exponential(TimeSpan first, int zeroBasedAttempt)
    {
        throw new NotImplementedException();
    }

    public static Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> action,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<T> ExecuteCore<T>(
        Func<CancellationToken, Task<T>> action,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public static class CallTimeout
{
    public static Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> action,
        TimeSpan timeout,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<T> ExecuteCore<T>(
        Func<CancellationToken, Task<T>> action,
        TimeSpan timeout,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public static class Hedge
{
    public static Task<T> RunAsync<T>(
        Func<CancellationToken, Task<T>> primary,
        Func<CancellationToken, Task<T>> secondary,
        Task whenToHedge,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<T> RunCore<T>(
        Func<CancellationToken, Task<T>> primary,
        Func<CancellationToken, Task<T>> secondary,
        Task whenToHedge,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
