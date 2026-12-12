using System.Threading.RateLimiting;

namespace DotNetMastery.Chapter09;

public sealed class ClockWindowLimiter : RateLimiter
{
    private readonly TimeProvider _time;
    private readonly int _permitLimit;
    private readonly TimeSpan _window;
    private readonly object _gate = new();
    private DateTimeOffset _windowStart;
    private int _used;

    public ClockWindowLimiter(TimeProvider time, int permitLimit, TimeSpan window)
    {
        _time = time;
        _permitLimit = permitLimit;
        _window = window;
        _windowStart = time.GetUtcNow();
    }

    public override TimeSpan? IdleDuration => null;

    public override RateLimiterStatistics? GetStatistics() => null;

    protected override RateLimitLease AttemptAcquireCore(int permitCount) => Acquire(permitCount);

    protected override ValueTask<RateLimitLease> AcquireAsyncCore(int permitCount, CancellationToken cancellationToken) =>
        new(Acquire(permitCount));

    private Lease Acquire(int permitCount)
    {
        lock (_gate)
        {
            DateTimeOffset now = _time.GetUtcNow();
            if (now - _windowStart >= _window)
            {
                _windowStart = now;
                _used = 0;
            }

            if (_used + permitCount > _permitLimit)
            {
                return new Lease(false);
            }

            _used += permitCount;
            return new Lease(true);
        }
    }

    private sealed class Lease(bool acquired) : RateLimitLease
    {
        public override bool IsAcquired { get; } = acquired;

        public override IEnumerable<string> MetadataNames => [];

        public override bool TryGetMetadata(string metadataName, out object? metadata)
        {
            metadata = null;
            return false;
        }
    }
}
