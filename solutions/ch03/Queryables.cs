namespace DotNetMastery.Chapter03;

public static class Queryables
{
    public static IQueryable<int> GreaterThan(int[] values, int min)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        // AsQueryable on an array still executes in this process.
        return values.AsQueryable().Where(value => value > min);
    }

    public static string NodeKind(int[] values)
    {
        IQueryable<int> query = GreaterThan(values, 0);
        return query.Expression.NodeType.ToString();
    }

    public static bool ExecutesLocally(int[] values, int min)
    {
        return GreaterThan(values, min).Count() == values.Count(value => value > min);
    }
}
