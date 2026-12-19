namespace DotNetMastery.Chapter11.Telemetry;

public static class JournalTelemetry
{
    public const string Name = "DotNetMastery.Chapter11";

    public static ActivitySource Source { get; } = new(Name);

    public static Meter Meter { get; } = new(Name);

    public static Counter<int> Adds { get; } = Meter.CreateCounter<int>("journal.adds");
}

public readonly record struct SpanLink(string Name, string Parent, string Id, string Trace);

public static class TraceHop
{
    public static IReadOnlyList<SpanLink> Hop()
    {
        throw new NotImplementedException();
    }

    private readonly record struct Carrier(string Trace, string Span);

    private sealed class ServerHandler : HttpMessageHandler
    {
        public ServerHandler(ChannelWriter<Carrier> writer)
        {
            throw new NotImplementedException();
        }

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        private HttpResponseMessage Handle(HttpRequestMessage request)
        {
            throw new NotImplementedException();
        }
    }
}
