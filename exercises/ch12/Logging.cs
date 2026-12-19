namespace DotNetMastery.Chapter12;

public static class SecretRedactor
{
    public static string Mask(string? value)
    {
        throw new NotImplementedException();
    }

    public static bool IsSensitiveName(string name)
    {
        throw new NotImplementedException();
    }
}

public static partial class JournalLog
{
    public static void WriteAdded(ILogger logger, int entryId, string owner)
    {
        throw new NotImplementedException();
    }

    public static void WriteRejected(ILogger logger, string reason)
    {
        throw new NotImplementedException();
    }

    public static string FormatInterpolated(string title, Func<string> expensive)
    {
        throw new NotImplementedException();
    }

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information, Message = "Added entry {EntryId} for {Owner}")]
    private static partial void Added(ILogger logger, int entryId, string owner);

    [LoggerMessage(EventId = 1202, Level = LogLevel.Warning, Message = "Rejected entry: {Reason}")]
    private static partial void Rejected(ILogger logger, string reason);
}

public sealed class ListLogger : ILogger
{
    public ListLogger(LogLevel minimum)
    {
        throw new NotImplementedException();
    }

    public LogLevel Minimum { get; }

    public IReadOnlyList<string> Lines { get; }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        throw new NotImplementedException();
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        throw new NotImplementedException();
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        throw new NotImplementedException();
    }

    private sealed class NullScope : IDisposable
    {
        public static NullScope Instance { get; } = new();

        public void Dispose()
        {
        throw new NotImplementedException();
    }
    }
}
