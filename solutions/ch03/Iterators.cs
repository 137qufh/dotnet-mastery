namespace DotNetMastery.Chapter03;

public static class Iterators
{
    public static IEnumerable<int> Range(int start, int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        return RangeCore(start, count);
    }

    public static IEnumerable<int> FailAfter(int good)
    {
        if (good < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(good));
        }

        return FailAfterCore(good);
    }

    private static IEnumerable<int> RangeCore(int start, int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return checked(start + i);
        }
    }

    private static IEnumerable<int> FailAfterCore(int good)
    {
        for (int i = 0; i < good; i++)
        {
            yield return i;
        }

        throw new InvalidOperationException("Iterator failed after the requested prefix.");
    }
}
