namespace DotNetMastery.Chapter03;

public static class Budgets
{
    public static List<int> Presized(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        var list = new List<int>(count);
        for (int i = 0; i < count; i++)
        {
            list.Add(i);
        }

        return list;
    }

    public static int[] Materialize(IEnumerable<int> source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        return source.ToArray();
    }

    public static long SumOnce(IEnumerable<int> source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        long sum = 0;
        foreach (int value in source)
        {
            sum += value;
        }

        return sum;
    }
}
