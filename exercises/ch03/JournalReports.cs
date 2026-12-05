namespace DotNetMastery.Chapter03;

public readonly record struct LogLine(string Title, string Tag, int Minutes);

public static class JournalReports
{
    public static IEnumerable<LogLine> WithTag(IEnumerable<LogLine> lines, string tag)
    {
        throw new NotImplementedException();
    }

    public static long TotalMinutes(IEnumerable<LogLine> lines)
    {
        throw new NotImplementedException();
    }

    public static LogLine[] Page(IEnumerable<LogLine> lines, int page, int size)
    {
        throw new NotImplementedException();
    }

    public static (string Tag, long Minutes)[] MinutesByTag(IEnumerable<LogLine> lines)
    {
        throw new NotImplementedException();
    }
}
