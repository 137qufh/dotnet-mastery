using System.Net;
using System.Net.Http.Headers;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter09.Tests;

public class EdgeTests
{
    [Fact]
    public async Task Preflight_from_the_allowed_origin_is_not_challenged()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Preflight(factory.CreateClient(), "https://journal.example");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("https://journal.example", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Equal("true", response.Headers.GetValues("Access-Control-Allow-Credentials").Single());
        Assert.Contains("Idempotency-Key", response.Headers.GetValues("Access-Control-Allow-Headers").Single(), StringComparison.Ordinal);
        Assert.Empty(response.Headers.WwwAuthenticate);
    }

    [Fact]
    public async Task A_foreign_origin_is_not_echoed()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Preflight(factory.CreateClient(), "https://evil.example");
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Catalog_is_served_from_output_cache()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        string first = await client.GetStringAsync("/catalog", TestContext.Current.CancellationToken);
        string second = await client.GetStringAsync("/catalog", TestContext.Current.CancellationToken);
        Assert.Equal("catalog 1", first);
        Assert.Equal(first, second);
        Assert.Equal(1, factory.Services.GetRequiredService<CatalogCounter>().Read());
    }

    [Fact]
    public async Task Stats_are_served_from_hybrid_cache()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        string first = await client.GetStringAsync("/stats", TestContext.Current.CancellationToken);
        string second = await client.GetStringAsync("/stats", TestContext.Current.CancellationToken);
        Assert.Equal("1", first);
        Assert.Equal(first, second);
        Assert.Equal(1, factory.Services.GetRequiredService<StatsCounter>().Read());
    }

    [Fact]
    public async Task OpenApi_lists_the_entry_routes_without_a_token()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await factory.CreateClient().GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("/entries", body, StringComparison.Ordinal);
        Assert.Contains("/health", body, StringComparison.Ordinal);
        Assert.Contains("/events", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Events_with_a_zero_interval_write_three_frames()
    {
        await using var factory = new JournalFactory();
        string body = await factory.CreateClient().GetStringAsync("/events", TestContext.Current.CancellationToken);
        Assert.Equal("data: 0\n\ndata: 1\n\ndata: 2\n\n", body);
        Assert.Equal(3, factory.Services.GetRequiredService<StreamProbe>().ReadFrames());
    }

    [Fact]
    public async Task The_third_event_stream_is_429_until_the_window_moves()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        await using var factory = new JournalFactory { ReplaceClock = clock };
        using HttpClient client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
        using HttpResponseMessage blocked = await client.GetAsync("/events", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Cancelling_the_client_stops_the_event_stream()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        await using var factory = new JournalFactory { EventInterval = "01:00:00", ReplaceClock = clock };
        using HttpClient client = factory.CreateClient();
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        StreamProbe probe = factory.Services.GetRequiredService<StreamProbe>();
        Task<HttpResponseMessage> pending = client.GetAsync("/events", cts.Token);
        await probe.First().WaitAsync(TestContext.Current.CancellationToken);
        await cts.CancelAsync();
        await probe.Done().WaitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(1, probe.ReadFrames());
        client.Dispose();
        await Assert.ThrowsAnyAsync<Exception>(() => pending.WaitAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Grpc_add_and_watch_share_the_store()
    {
        await using var factory = new JournalFactory();
        using var channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() });
        var client = new JournalBridge.JournalBridgeClient(channel);
        AddReply added = await client.AddAsync(new AddRequest { Owner = "ada", Day = "2026-12-05", Title = "ship", Tag = "work" }, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("1", added.Id);
        using AsyncServerStreamingCall<WatchReply> watch = client.Watch(new WatchRequest(), cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(await watch.ResponseStream.MoveNext(TestContext.Current.CancellationToken));
        Assert.Equal("1", watch.ResponseStream.Current.Id);
        Assert.Equal("ship", watch.ResponseStream.Current.Title);
        Assert.False(await watch.ResponseStream.MoveNext(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Grpc_rejects_a_blank_title()
    {
        await using var factory = new JournalFactory();
        using var channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() });
        var client = new JournalBridge.JournalBridgeClient(channel);
        RpcException ex = await Assert.ThrowsAsync<RpcException>(() => client.AddAsync(new AddRequest { Owner = "ada", Day = "2026-12-05", Title = "  ", Tag = "work" }, cancellationToken: TestContext.Current.CancellationToken).ResponseAsync);
        Assert.Equal(StatusCode.InvalidArgument, ex.StatusCode);
        Assert.Contains("Title is required.", ex.Status.Detail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SignalR_broadcasts_the_new_id()
    {
        await using var factory = new JournalFactory();
        await using HubConnection connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "/hubs/journal"), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(JournalTokens.Create(JournalFactory.Key, "ada"));
                options.Transports = HttpTransportType.LongPolling;
            })
            .Build();
        var seen = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        connection.On<string>("added", id => seen.TrySetResult(id));
        await connection.StartAsync(TestContext.Current.CancellationToken);
        await connection.InvokeAsync("Add", "ship", "work", TestContext.Current.CancellationToken);
        Assert.Equal("1", await seen.Task.WaitAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SignalR_without_a_token_does_not_connect()
    {
        await using var factory = new JournalFactory();
        await using HubConnection connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "/hubs/journal"), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
            })
            .Build();
        await Assert.ThrowsAnyAsync<Exception>(() => connection.StartAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Stopping_the_host_cancels_a_held_request()
    {
        var hold = new HoldGate();
        await using var factory = new JournalFactory { Hold = hold };
        using HttpClient client = factory.ClientFor("ada");
        var request = new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        Task<HttpResponseMessage> pending = client.SendAsync(request, TestContext.Current.CancellationToken);
        await hold.Arrived().WaitAsync(TestContext.Current.CancellationToken);
        await factory.DisposeAsync();
        Exception ex = await Assert.ThrowsAnyAsync<Exception>(() => pending.WaitAsync(TestContext.Current.CancellationToken));
        Assert.True(ex is HttpRequestException or ObjectDisposedException or TaskCanceledException);
    }

    private static Task<HttpResponseMessage> Preflight(HttpClient client, string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/entries");
        request.Headers.TryAddWithoutValidation("Origin", origin);
        request.Headers.TryAddWithoutValidation("Access-Control-Request-Method", "POST");
        request.Headers.TryAddWithoutValidation("Access-Control-Request-Headers", "authorization,content-type,idempotency-key");
        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
