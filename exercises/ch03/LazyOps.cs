namespace DotNetMastery.Chapter03;

public static class LazyOps
{
    public static IEnumerable<T[]> Batch<T>(this IEnumerable<T> source, int size)
    {
        throw new NotImplementedException();
    }

    public static IEnumerable<T[]> Window<T>(this IEnumerable<T> source, int size)
    {
        throw new NotImplementedException();
    }

    public static IEnumerable<TAccumulate> Scan<TSource, TAccumulate>(
        this IEnumerable<TSource> source,
        TAccumulate seed,
        Func<TAccumulate, TSource, TAccumulate> func)
    {
        throw new NotImplementedException();
    }

    private static IEnumerable<T[]> BatchCore<T>(IEnumerable<T> source, int size)
    {
        throw new NotImplementedException();
    }

    private static IEnumerable<T[]> WindowCore<T>(IEnumerable<T> source, int size)
    {
        throw new NotImplementedException();
    }

    private static IEnumerable<TAccumulate> ScanCore<TSource, TAccumulate>(
        IEnumerable<TSource> source,
        TAccumulate seed,
        Func<TAccumulate, TSource, TAccumulate> func)
    {
        throw new NotImplementedException();
    }
}
