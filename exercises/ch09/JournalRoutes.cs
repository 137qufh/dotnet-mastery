namespace DotNetMastery.Chapter09;

public static class JournalRoutes
{
    public static void Map(WebApplication app)
    {
        throw new NotImplementedException();
    }
}

public sealed class CreateBody
{
    public DateOnly Day { get; set; }

    public string? Title { get; set; }

    public string? Tag { get; set; }
}

public sealed class RetitleBody
{
    public string? Title { get; set; }
}
