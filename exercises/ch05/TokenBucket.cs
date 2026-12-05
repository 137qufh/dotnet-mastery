namespace DotNetMastery.Chapter05;

public sealed class TokenBucket
{
    public TokenBucket(int capacity, TimeSpan refillInterval, TimeProvider timeProvider)
    {
        throw new NotImplementedException();
    }

    public int ReadAvailable()
    {
        throw new NotImplementedException();
    }

    public ValueTask AcquireAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
