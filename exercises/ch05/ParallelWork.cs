namespace DotNetMastery.Chapter05;

public static class ParallelWork
{
    public static Task<long> SumAsync(IReadOnlyList<int> values, int degree, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public static Task RunAsync<T>(
        IReadOnlyList<T> items,
        int degree,
        Func<T, CancellationToken, ValueTask> body,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public static long PlinqSum(IReadOnlyList<int> values)
    {
        throw new NotImplementedException();
    }
}
