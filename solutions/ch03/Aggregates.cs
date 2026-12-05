namespace DotNetMastery.Chapter03;

public static class Aggregates
{
    public static int SumChecked(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum = checked(sum + values[i]);
        }

        return sum;
    }

    public static int Product(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        int product = 1;
        for (int i = 0; i < values.Length; i++)
        {
            product = checked(product * values[i]);
        }

        return product;
    }

    public static string[] OrderStableByLength(string[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] is null)
            {
                throw new ArgumentException("Values cannot contain null.", nameof(values));
            }
        }

        // LINQ to Objects OrderBy is stable: equal keys keep their original order.
        return values.OrderBy(value => value.Length).ToArray();
    }

    public static int MaxOrThrow(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        if (values.Length == 0)
        {
            throw new InvalidOperationException("Sequence contains no elements.");
        }

        return values.Max();
    }
}
