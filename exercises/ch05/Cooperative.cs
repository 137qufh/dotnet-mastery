namespace DotNetMastery.Chapter05;

public static class Cooperative
{
    public static Task<int> SumAsync(IReadOnlyList<int> values, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public static CancellationTokenSource Link(params CancellationToken[] tokens)
    {
        throw new NotImplementedException();
    }

    public static CancellationTokenSource Timeout(TimeProvider timeProvider, TimeSpan delay)
    {
        throw new NotImplementedException();
    }
}
