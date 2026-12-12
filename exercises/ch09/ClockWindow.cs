using System.Threading.RateLimiting;

namespace DotNetMastery.Chapter09;

public sealed class ClockWindowLimiter : RateLimiter
{
    public ClockWindowLimiter(TimeProvider time, int permitLimit, TimeSpan window)
    {
        throw new NotImplementedException();
    }

    public override TimeSpan? IdleDuration { get; }

    public override RateLimiterStatistics? GetStatistics()
    {
        throw new NotImplementedException();
    }

    protected override RateLimitLease AttemptAcquireCore(int permitCount)
    {
        throw new NotImplementedException();
    }

    protected override ValueTask<RateLimitLease> AcquireAsyncCore(int permitCount, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
