namespace DotNetMastery.Chapter05;

public static class ParallelWork
{
    public static Task<long> SumAsync(IReadOnlyList<int> values, int degree, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (degree < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(degree));
        }

        return SumCoreAsync(values, degree, cancellationToken);
    }

    public static Task RunAsync<T>(
        IReadOnlyList<T> items,
        int degree,
        Func<T, CancellationToken, ValueTask> body,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(body);
        if (degree < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(degree));
        }

        return Parallel.ForEachAsync(
            items,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = degree,
                CancellationToken = cancellationToken,
            },
            (item, token) => body(item, token));
    }

    public static long PlinqSum(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.AsParallel().Aggregate(0L, (sum, value) => checked(sum + value));
    }

    private static async Task<long> SumCoreAsync(IReadOnlyList<int> values, int degree, CancellationToken cancellationToken)
    {
        long sum = 0;
        var gate = new object();
        await Parallel.ForEachAsync(
            values,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = degree,
                CancellationToken = cancellationToken,
            },
            (value, _) =>
            {
                lock (gate)
                {
                    checked
                    {
                        sum += value;
                    }
                }

                return ValueTask.CompletedTask;
            }).ConfigureAwait(false);
        return sum;
    }
}
