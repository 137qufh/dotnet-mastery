using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

namespace DotNetMastery.Chapter09.Tests;

public class DrillTests
{
    [Fact]
    public async Task A_title_of_eighty_characters_is_accepted()
    {
        await using var factory = new JournalFactory();
        string title = new('a', 80);
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), title);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task A_title_of_eighty_one_characters_is_a_problem()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), new string('a', 81));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("1..80", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_configured_maximum_is_what_the_endpoint_uses()
    {
        await using var factory = new JournalFactory { MaxTitleLength = "4" };
        using HttpResponseMessage ok = await Post(factory.ClientFor("ada"), "ship");
        using HttpResponseMessage over = await Post(factory.ClientFor("ada"), "ships");
        Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, over.StatusCode);
    }

    [Fact]
    public async Task The_owner_can_read_the_entry_back()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "ship");
        using HttpResponseMessage response = await client.GetAsync("/entries/1", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"title\":\"ship\"", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_unknown_id_is_404_for_the_owner()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await factory.ClientFor("ada").GetAsync("/entries/9", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Anonymous_list_and_put_are_401()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/entries", TestContext.Current.CancellationToken)).StatusCode);
        var put = new HttpRequestMessage(HttpMethod.Put, "/entries/1") { Content = JournalFactory.Json("""{"title":"ship"}""") };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(put, TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Catalog_and_events_do_not_require_a_token()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/catalog", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task A_128_character_key_is_accepted()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), "ship", new string('k', 128));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Missing_the_header_creates_two_entries()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "ship");
        using HttpResponseMessage second = await Post(client, "rest");
        Assert.Equal("/entries/2", second.Headers.Location?.ToString());
    }

    [Fact]
    public async Task The_filter_header_is_on_a_get()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "ship");
        using HttpResponseMessage response = await client.GetAsync("/entries/1", TestContext.Current.CancellationToken);
        Assert.Equal("on", response.Headers.GetValues("X-Journal-Filter").Single());
    }

    [Fact]
    public async Task The_day_round_trips()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), "ship");
        Assert.Contains("\"day\":\"2026-12-05\"", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_newline_title_is_a_problem()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), "bad\\nship");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("newline", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task OpenApi_lists_the_legacy_controller()
    {
        await using var factory = new JournalFactory();
        string body = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        Assert.Contains("/legacy/entries/{id}", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Preflight_allows_put()
    {
        await using var factory = new JournalFactory();
        var request = new HttpRequestMessage(HttpMethod.Options, "/entries");
        request.Headers.TryAddWithoutValidation("Origin", "https://journal.example");
        request.Headers.TryAddWithoutValidation("Access-Control-Request-Method", "PUT");
        using HttpResponseMessage response = await factory.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Contains("PUT", response.Headers.GetValues("Access-Control-Allow-Methods").Single(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Advancing_less_than_the_window_does_not_reset_the_limit()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        await using var factory = new JournalFactory { ReplaceClock = clock };
        using HttpClient client = factory.CreateClient();
        await client.GetAsync("/events", TestContext.Current.CancellationToken);
        await client.GetAsync("/events", TestContext.Current.CancellationToken);
        clock.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task The_legacy_route_404s_a_missing_id()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await factory.ClientFor("ada").GetAsync("/legacy/entries/4", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task An_empty_bearer_token_is_401()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string.Empty);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/entries", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task A_200_character_maximum_accepts_that_title()
    {
        await using var factory = new JournalFactory { MaxTitleLength = "200" };
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), new string('b', 200));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task A_negative_interval_fails_the_host()
    {
        WebApplication app = JournalApplication.Build(
        [
            "--Journal:SigningKey=" + JournalFactory.Key,
            "--Journal:MaxTitleLength=80",
            "--Journal:EventInterval=-00:00:01",
        ]);
        try
        {
            OptionsValidationException ex = await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync(TestContext.Current.CancellationToken));
            Assert.Contains("EventInterval must not be negative.", ex.Message, StringComparison.Ordinal);
        }
        finally
        {
            await app.DisposeAsync();
        }
    }

    [Fact]
    public void Clocks_in_one_scope_match_and_singletons_do_not_follow_the_scope()
    {
        using var provider = ScopeCheck.Build(false);
        using var scope = provider.CreateScope();
        RequestClock left = scope.ServiceProvider.GetRequiredService<RequestClock>();
        RequestClock right = scope.ServiceProvider.GetRequiredService<RequestClock>();
        Assert.Equal(left.Id, right.Id);
    }

    [Fact]
    public void Id_source_starts_at_one()
    {
        var ids = new IdSource();
        Assert.Equal("1", ids.Next());
        Assert.Equal("2", ids.Next());
    }

    [Fact]
    public async Task Hold_releases_the_waiter()
    {
        var hold = new HoldGate();
        Task pending = hold.WaitAsync(TestContext.Current.CancellationToken);
        Assert.False(pending.IsCompleted);
        hold.Release();
        await pending;
    }

    [Fact]
    public async Task The_stream_probe_completes_when_finished()
    {
        var probe = new StreamProbe();
        probe.Frame();
        probe.Finish();
        await probe.First().WaitAsync(TestContext.Current.CancellationToken);
        await probe.Done().WaitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(1, probe.ReadFrames());
    }

    [Fact]
    public void Hidden_is_not_403()
    {
        Assert.NotEqual(403, EntryGate.StatusCode(EntryDecision.Hidden));
    }

    [Fact]
    public void Tag_filter_is_ordinal()
    {
        JournalStore store = new(new FixedLimits(), new IdSource());
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.Empty(store.List("Work"));
        Assert.Single(store.List("work"));
    }

    [Fact]
    public async Task SignalR_add_is_visible_on_the_http_list()
    {
        await using var factory = new JournalFactory();
        await using var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, "/hubs/journal"), options =>
            {
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                options.AccessTokenProvider = () => Task.FromResult<string?>(JournalTokens.Create(JournalFactory.Key, "ada"));
                options.Transports = HttpTransportType.LongPolling;
            })
            .Build();
        await connection.StartAsync(TestContext.Current.CancellationToken);
        await connection.InvokeAsync("Add", "ship", "work", TestContext.Current.CancellationToken);
        string body = await factory.ClientFor("ada").GetStringAsync("/entries", TestContext.Current.CancellationToken);
        Assert.Contains("ship", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Grpc_watch_of_an_empty_store_completes()
    {
        await using var factory = new JournalFactory();
        using var channel = Grpc.Net.Client.GrpcChannel.ForAddress("http://localhost", new Grpc.Net.Client.GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() });
        var client = new JournalBridge.JournalBridgeClient(channel);
        using var watch = client.Watch(new WatchRequest(), cancellationToken: TestContext.Current.CancellationToken);
        Assert.False(await watch.ResponseStream.MoveNext(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Grpc_rejects_a_day_that_is_not_a_date()
    {
        await using var factory = new JournalFactory();
        using var channel = Grpc.Net.Client.GrpcChannel.ForAddress("http://localhost", new Grpc.Net.Client.GrpcChannelOptions { HttpHandler = factory.Server.CreateHandler() });
        var client = new JournalBridge.JournalBridgeClient(channel);
        Grpc.Core.RpcException ex = await Assert.ThrowsAsync<Grpc.Core.RpcException>(() => client.AddAsync(new AddRequest { Owner = "ada", Day = "tomorrow", Title = "ship", Tag = "work" }, cancellationToken: TestContext.Current.CancellationToken).ResponseAsync);
        Assert.Equal(Grpc.Core.StatusCode.InvalidArgument, ex.StatusCode);
    }

    [Fact]
    public void Enter_signals_arrived()
    {
        var hold = new HoldGate();
        Assert.False(hold.Arrived().IsCompleted);
        hold.Enter();
        Assert.True(hold.Arrived().IsCompleted);
    }

    private static Task<HttpResponseMessage> Post(HttpClient client, string title, string? key = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json("{\"day\":\"2026-12-05\",\"title\":\"" + title + "\",\"tag\":\"work\"}"),
        };
        if (key is not null)
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        }

        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private sealed class FixedLimits : IOptionsMonitor<JournalLimits>
    {
        public JournalLimits CurrentValue => new() { MaxTitleLength = 80, SigningKey = JournalFactory.Key };

        public JournalLimits Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<JournalLimits, string?> listener) => null;
    }
}
