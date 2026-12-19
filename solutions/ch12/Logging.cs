namespace DotNetMastery.Chapter12;

public static class SecretRedactor
{
    public static string Mask(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return "***";
    }

    public static bool IsSensitiveName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Contains("token", StringComparison.OrdinalIgnoreCase)
            || name.Contains("password", StringComparison.OrdinalIgnoreCase)
            || name.Contains("secret", StringComparison.OrdinalIgnoreCase)
            || name.Contains("authorization", StringComparison.OrdinalIgnoreCase);
    }
}

public static partial class JournalLog
{
    public static void WriteAdded(ILogger logger, int entryId, string owner)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        Added(logger, entryId, owner);
    }

    public static void WriteRejected(ILogger logger, string reason)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        Rejected(logger, reason);
    }

    public static string FormatInterpolated(string title, Func<string> expensive)
    {
        ArgumentNullException.ThrowIfNull(expensive);
        return $"added {title} {expensive()}";
    }

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information, Message = "Added entry {EntryId} for {Owner}")]
    private static partial void Added(ILogger logger, int entryId, string owner);

    [LoggerMessage(EventId = 1202, Level = LogLevel.Warning, Message = "Rejected entry: {Reason}")]
    private static partial void Rejected(ILogger logger, string reason);
}

public sealed class ListLogger : ILogger
{
    private readonly List<string> lines = [];

    public ListLogger(LogLevel minimum)
    {
        Minimum = minimum;
        Lines = lines;
    }

    public LogLevel Minimum { get; }

    public IReadOnlyList<string> Lines { get; }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        lines.Add("scope:" + state);
        return NullScope.Instance;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel >= Minimum && logLevel != LogLevel.None;
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        ArgumentNullException.ThrowIfNull(formatter);
        if (!IsEnabled(logLevel))
        {
            return;
        }

        lines.Add(formatter(state, exception));
    }

    private sealed class NullScope : IDisposable
    {
        public static NullScope Instance { get; } = new();

        public void Dispose()
        {
        }
    }
}
