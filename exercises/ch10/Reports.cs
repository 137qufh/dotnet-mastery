namespace DotNetMastery.Chapter10;

public static class DapperReport
{
    public static IReadOnlyList<string> Titles(SqliteConnection connection, string owner)
    {
        throw new NotImplementedException();
    }

    public static IReadOnlyList<string> ConcatenatedTitles(SqliteConnection connection, string owner)
    {
        throw new NotImplementedException();
    }

    public static int CountOwner(SqliteConnection connection, string owner)
    {
        throw new NotImplementedException();
    }
}

public enum PlanQuery
{
    Owner,
    Title,
}

public static class PlanReader
{
    public static IReadOnlyList<string> Explain(SqliteConnection connection, PlanQuery query)
    {
        throw new NotImplementedException();
    }
}
