namespace DotNetMastery.Chapter05;

public static class Cooperative
{
    public static Task<int> SumAsync(IReadOnlyList<int> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        cancellationToken.ThrowIfCancellationRequested();
        return SumCoreAsync(values, cancellationToken);
    }

    public static CancellationTokenSource Link(params CancellationToken[] tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (tokens.Length == 0)
        {
            throw new ArgumentException("At least one token is required.", nameof(tokens));
        }

        return CancellationTokenSource.CreateLinkedTokenSource(tokens);
    }

    public static CancellationTokenSource Timeout(TimeProvider timeProvider, TimeSpan delay)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        if (delay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(delay));
        }

        var source = new CancellationTokenSource();
        if (delay == TimeSpan.Zero)
        {
            source.Cancel();
            return source;
        }

        var holder = new TimerHolder(source);
        holder.Timer = timeProvider.CreateTimer(
            static state =>
            {
                var self = (TimerHolder)state!;
                try
                {
                    self.Source.Cancel();
                }
                catch (ObjectDisposedException)
                {
                    // The caller disposed the source before the timer fired.
                }

                self.Timer?.Dispose();
            },
            holder,
            delay,
            System.Threading.Timeout.InfiniteTimeSpan);
        return source;
    }

    private static async Task<int> SumCoreAsync(IReadOnlyList<int> values, CancellationToken cancellationToken)
    {
        int sum = 0;
        for (int i = 0; i < values.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            checked
            {
                sum += values[i];
            }

            await Task.Yield();
        }

        return sum;
    }

    private sealed class TimerHolder(CancellationTokenSource source)
    {
        public CancellationTokenSource Source { get; } = source;

        public ITimer? Timer { get; set; }
    }
}
