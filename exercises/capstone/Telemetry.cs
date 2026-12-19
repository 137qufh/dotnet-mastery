namespace DotNetMastery.Capstone;

public static class ForgeTelemetry
{
    public const string SourceName = "DotNetMastery.Capstone";

    public static ActivitySource Source { get; } = new(SourceName);

    public static Meter Meter { get; } = new(SourceName);

    public static Counter<int> Adds { get; } = Meter.CreateCounter<int>("forge.adds");
}

public static partial class ForgeLog
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Added entry {EntryId} for {Owner}")]
    public static partial void Added(ILogger logger, int entryId, string owner);

    [LoggerMessage(EventId = 2, Level = LogLevel.Warning, Message = "Rejected {Reason}")]
    public static partial void Rejected(ILogger logger, string reason);
}
