namespace DotNetMastery.Chapter03;

public static class LazyOps
{
    public static IEnumerable<T[]> Batch<T>(this IEnumerable<T> source, int size)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        return BatchCore(source, size);
    }

    public static IEnumerable<T[]> Window<T>(this IEnumerable<T> source, int size)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        return WindowCore(source, size);
    }

    public static IEnumerable<TAccumulate> Scan<TSource, TAccumulate>(
        this IEnumerable<TSource> source,
        TAccumulate seed,
        Func<TAccumulate, TSource, TAccumulate> func)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (func is null)
        {
            throw new ArgumentNullException(nameof(func));
        }

        return ScanCore(source, seed, func);
    }

    private static IEnumerable<T[]> BatchCore<T>(IEnumerable<T> source, int size)
    {
        var bucket = new List<T>(size);
        foreach (T item in source)
        {
            bucket.Add(item);
            if (bucket.Count == size)
            {
                yield return bucket.ToArray();
                bucket.Clear();
            }
        }

        if (bucket.Count > 0)
        {
            yield return bucket.ToArray();
        }
    }

    private static IEnumerable<T[]> WindowCore<T>(IEnumerable<T> source, int size)
    {
        var window = new Queue<T>(size);
        foreach (T item in source)
        {
            window.Enqueue(item);
            if (window.Count == size)
            {
                yield return window.ToArray();
                window.Dequeue();
            }
        }
    }

    private static IEnumerable<TAccumulate> ScanCore<TSource, TAccumulate>(
        IEnumerable<TSource> source,
        TAccumulate seed,
        Func<TAccumulate, TSource, TAccumulate> func)
    {
        TAccumulate acc = seed;
        foreach (TSource item in source)
        {
            acc = func(acc, item);
            yield return acc;
        }
    }
}
