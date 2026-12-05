namespace DotNetMastery.Chapter03;

public static class Deferred
{
    public static IEnumerable<int> TimesTen(IList<int> source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        // The list is captured. Enumeration reads whatever it holds then.
        return source.Select(value => value * 10);
    }

    public static int CountTwice(IEnumerable<int> source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        int count = 0;
        foreach (int _ in source)
        {
            count++;
        }

        foreach (int _ in source)
        {
            count++;
        }

        return count;
    }
}
