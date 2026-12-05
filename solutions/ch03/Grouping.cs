namespace DotNetMastery.Chapter03;

public static class Grouping
{
    public static string[] GroupByLength(string[] words)
    {
        Require(words);
        return words
            .GroupBy(word => word.Length)
            .Select(group => group.Key.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + group.Count().ToString(System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
    }

    public static string[] InnerJoin(string[] left, string[] right)
    {
        Require(left);
        Require(right);
        return left.Join(right, item => item, item => item, (item, _) => item, StringComparer.Ordinal).ToArray();
    }

    public static string[] LeftJoin(string[] left, string[] right)
    {
        Require(left);
        Require(right);
        var rightSet = new HashSet<string>(right, StringComparer.Ordinal);
        return left.Select(item => rightSet.Contains(item) ? item + ":yes" : item + ":no").ToArray();
    }

    public static int[] ZipSum(int[] left, int[] right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left.Zip(right, (a, b) => checked(a + b)).ToArray();
    }

    public static string[] ExceptOrdinal(string[] left, string[] right)
    {
        Require(left);
        Require(right);
        return left.Except(right, StringComparer.Ordinal).ToArray();
    }

    public static string[] DistinctOrdinal(string[] values)
    {
        Require(values);
        return values.Distinct(StringComparer.Ordinal).ToArray();
    }

    private static void Require(string[] values)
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
    }
}
