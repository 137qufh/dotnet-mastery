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
        var exported = new List<Activity>();
        using TracerProvider provider = Sdk.CreateTracerProviderBuilder()
            .AddSource(JournalTelemetry.Name)
            .AddInMemoryExporter(exported)
            .Build();
        var channel = Channel.CreateUnbounded<Carrier>();
        var handler = new ServerHandler(channel.Writer);
        using var http = new HttpClient(handler, disposeHandler: false);
        using (Activity? ingress = JournalTelemetry.Source.StartActivity("ingress"))
        using (Activity? client = JournalTelemetry.Source.StartActivity("http.client", ActivityKind.Client))
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "http://journal.example/health");
            if (client?.Id is not null)
            {
                request.Headers.TryAddWithoutValidation("traceparent", client.Id);
            }

            using HttpResponseMessage response = http.Send(request, CancellationToken.None);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new InvalidOperationException("The hop did not return 200.");
            }
        }

        if (!channel.Reader.TryRead(out Carrier carrier))
        {
            throw new InvalidOperationException("The server did not hand off a message.");
        }

        var parent = new ActivityContext(
            ActivityTraceId.CreateFromString(carrier.Trace),
            ActivitySpanId.CreateFromString(carrier.Span),
            ActivityTraceFlags.Recorded);
        using (Activity? handle = JournalTelemetry.Source.StartActivity("message.handle", ActivityKind.Consumer, parent))
        {
            _ = handle;
        }

        provider.ForceFlush();
        var links = new List<SpanLink>(exported.Count);
        for (int i = 0; i < exported.Count; i++)
        {
            Activity activity = exported[i];
            links.Add(new SpanLink(
                activity.DisplayName,
                activity.ParentSpanId.ToString(),
                activity.SpanId.ToString(),
                activity.TraceId.ToString()));
        }

        return links;
    }

    private readonly record struct Carrier(string Trace, string Span);

    private sealed class ServerHandler : HttpMessageHandler
    {
        private readonly ChannelWriter<Carrier> writer;

        public ServerHandler(ChannelWriter<Carrier> writer)
        {
            this.writer = writer;
        }

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Handle(request);
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Handle(request));
        }

        private HttpResponseMessage Handle(HttpRequestMessage request)
        {
            string traceParent = string.Empty;
            if (request.Headers.TryGetValues("traceparent", out IEnumerable<string>? values))
            {
                traceParent = values.First();
            }

            if (!ActivityContext.TryParse(traceParent, null, out ActivityContext parent))
            {
                throw new InvalidOperationException("traceparent was missing.");
            }

            using Activity? server = JournalTelemetry.Source.StartActivity("http.server", ActivityKind.Server, parent);
            if (server is null)
            {
                throw new InvalidOperationException("The server span was not recorded.");
            }

            writer.TryWrite(new Carrier(server.TraceId.ToString(), server.SpanId.ToString()));
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
