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
    }
}

public interface IGate
{
    Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken);
}

public sealed class PollyGate : IGate
{
    private readonly ResiliencePipeline pipeline;

    public PollyGate(TimeProvider time, BreakerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(time);
        ArgumentNullException.ThrowIfNull(settings);
        var builder = new ResiliencePipelineBuilder { TimeProvider = time };
        builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
        {
            FailureRatio = settings.FailureRatio,
            MinimumThroughput = settings.MinimumThroughput,
            SamplingDuration = settings.SamplingDuration,
            BreakDuration = settings.BreakDuration,
            ShouldHandle = new PredicateBuilder().Handle<InvalidOperationException>(),
        });
        pipeline = builder.Build();
    }

    public Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        return pipeline.ExecuteAsync(ct => new ValueTask<T>(action(ct)), cancellationToken).AsTask();
    }
}

public sealed class JournalBreaker : IGate
{
    private readonly TimeProvider time;

    private readonly BreakerSettings settings;

    private readonly List<Sample> samples = [];

    private DateTimeOffset openUntil;

    private State state = State.Closed;

    public JournalBreaker(TimeProvider time, BreakerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(time);
        ArgumentNullException.ThrowIfNull(settings);
        this.time = time;
        this.settings = settings;
    }

    public Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        return ExecuteCore(action, cancellationToken);
    }

    private async Task<T> ExecuteCore<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken)
    {
        DateTimeOffset now = time.GetUtcNow();
        if (state == State.Open)
        {
            if (now < openUntil)
            {
                throw new CircuitOpenException();
            }

            state = State.HalfOpen;
        }

        if (state == State.HalfOpen)
        {
            try
            {
                T value = await action(cancellationToken).ConfigureAwait(false);
                state = State.Closed;
                samples.Clear();
                return value;
            }
            catch (InvalidOperationException)
            {
                Trip(time.GetUtcNow());
                throw;
            }
        }

        try
        {
            T value = await action(cancellationToken).ConfigureAwait(false);
            Record(time.GetUtcNow(), failed: false);
            return value;
        }
        catch (InvalidOperationException)
        {
            DateTimeOffset failedAt = time.GetUtcNow();
            Record(failedAt, failed: true);
            if (ShouldOpen(failedAt))
            {
                Trip(failedAt);
            }

            throw;
        }
    }

    private void Record(DateTimeOffset at, bool failed)
    {
        Prune(at);
        samples.Add(new Sample(at, failed));
    }

    private void Prune(DateTimeOffset now)
    {
        samples.RemoveAll(sample => now - sample.At >= settings.SamplingDuration);
    }

    private bool ShouldOpen(DateTimeOffset now)
    {
        Prune(now);
        if (samples.Count < settings.MinimumThroughput)
        {
            return false;
        }

        int failures = 0;
        for (int i = 0; i < samples.Count; i++)
        {
            if (samples[i].Failed)
            {
                failures++;
            }
        }

        return failures / (double)samples.Count >= settings.FailureRatio;
    }

    private void Trip(DateTimeOffset now)
    {
        state = State.Open;
        openUntil = now + settings.BreakDuration;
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
        if (first < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(first));
        }

        if (zeroBasedAttempt < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(zeroBasedAttempt));
        }

        double factor = Math.Pow(2, zeroBasedAttempt);
        return TimeSpan.FromTicks((long)(first.Ticks * factor));
    }

    public static Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> action,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (maxAttempts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        }

        return ExecuteCore(action, maxAttempts, cancellationToken);
    }

    private static async Task<T> ExecuteCore<T>(
        Func<CancellationToken, Task<T>> action,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        InvalidOperationException? last = null;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            try
            {
                return await action(cancellationToken).ConfigureAwait(false);
            }
            catch (InvalidOperationException ex)
            {
                last = ex;
            }
        }

        throw last!;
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
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(time);
        if (timeout < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout));
        }

        return ExecuteCore(action, timeout, time, cancellationToken);
    }

    private static async Task<T> ExecuteCore<T>(
        Func<CancellationToken, Task<T>> action,
        TimeSpan timeout,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        using var timeoutSource = new CancellationTokenSource();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutSource.Token);
        using ITimer timer = time.CreateTimer(
            static state => ((CancellationTokenSource)state!).Cancel(),
            timeoutSource,
            timeout,
            Timeout.InfiniteTimeSpan);
        try
        {
            return await action(linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeoutSource.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("The call timed out.");
        }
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
        ArgumentNullException.ThrowIfNull(primary);
        ArgumentNullException.ThrowIfNull(secondary);
        ArgumentNullException.ThrowIfNull(whenToHedge);
        return RunCore(primary, secondary, whenToHedge, cancellationToken);
    }

    private static async Task<T> RunCore<T>(
        Func<CancellationToken, Task<T>> primary,
        Func<CancellationToken, Task<T>> secondary,
        Task whenToHedge,
        CancellationToken cancellationToken)
    {
        Task<T> first = primary(cancellationToken);
        if (first.IsCompletedSuccessfully)
        {
            return await first.ConfigureAwait(false);
        }

        Task finished = await Task.WhenAny(first, whenToHedge).ConfigureAwait(false);
        if (finished == first)
        {
            return await first.ConfigureAwait(false);
        }

        Task<T> second = secondary(cancellationToken);
        Task<T> winner = await Task.WhenAny(first, second).ConfigureAwait(false);
        return await winner.ConfigureAwait(false);
    }
}
