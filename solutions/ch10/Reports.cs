namespace DotNetMastery.Chapter10;

public static class DapperReport
{
    public static IReadOnlyList<string> Titles(SqliteConnection connection, string owner)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(owner);
        return connection.Query<string>(
            "SELECT Title FROM Entries WHERE Owner = @owner ORDER BY Id",
            new { owner }).AsList();
    }

    public static IReadOnlyList<string> ConcatenatedTitles(SqliteConnection connection, string owner)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(owner);
        return connection.Query<string>(
            "SELECT Title FROM Entries WHERE Owner = '" + owner + "' ORDER BY Id").AsList();
    }

    public static int CountOwner(SqliteConnection connection, string owner)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(owner);
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Entries WHERE Owner = @owner",
            new { owner });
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
        ArgumentNullException.ThrowIfNull(connection);
        string sql = query switch
        {
            PlanQuery.Owner => "EXPLAIN QUERY PLAN SELECT Title FROM Entries WHERE Owner = 'ada'",
            PlanQuery.Title => "EXPLAIN QUERY PLAN SELECT Title FROM Entries WHERE Title = 'ship'",
            _ => throw new ArgumentOutOfRangeException(nameof(query)),
        };
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        using SqliteDataReader reader = command.ExecuteReader();
        var lines = new List<string>();
        while (reader.Read())
        {
            lines.Add(reader.GetString(3));
        }

        return lines;
    }
}
