namespace DotNetMastery.Chapter03;

public static class Projections
{
    public static int[] Evens(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.Where(value => value % 2 == 0).ToArray();
    }

    public static string[] Labels(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.Select(value => "n:" + value.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToArray();
    }

    public static int[] Flatten(int[][] rows)
    {
        if (rows is null)
        {
            throw new ArgumentNullException(nameof(rows));
        }

        if (rows.Any(row => row is null))
        {
            throw new ArgumentException("Rows cannot contain null.", nameof(rows));
        }

        return rows.SelectMany(row => row).ToArray();
    }

    public static int[] PlusIndex(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.Select((value, index) => checked(value + index)).ToArray();
    }
}
