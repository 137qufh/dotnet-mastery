using System.Net;

namespace DotNetMastery.Chapter09.Tests;

public class CaseTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(80)]
    [InlineData(200)]
    public void Length_at_the_maximum_is_ok(int length)
    {
        Assert.True(TitleRules.Check(new string('a', length), length).Ok);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(80)]
    public void One_past_the_maximum_is_rejected(int max)
    {
        Assert.False(TitleRules.Check(new string('a', max + 1), max).Ok);
    }

    [Fact]
    public async Task Health_can_be_called_twice()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        Assert.Equal("ok", await client.GetStringAsync("/health", TestContext.Current.CancellationToken));
        Assert.Equal("ok", await client.GetStringAsync("/health", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Stats_do_not_require_a_token()
    {
        await using var factory = new JournalFactory();
        Assert.Equal("1", await factory.CreateClient().GetStringAsync("/stats", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_second_catalog_call_does_not_increment()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        await client.GetStringAsync("/catalog", TestContext.Current.CancellationToken);
        await client.GetStringAsync("/catalog", TestContext.Current.CancellationToken);
        Assert.Equal(1, factory.Services.GetRequiredService<CatalogCounter>().Read());
    }

    [Fact]
    public async Task Replay_keeps_the_first_id()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        using HttpResponseMessage first = await Send(client, "once");
        using HttpResponseMessage second = await Send(client, "once");
        string body = await second.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("\"id\":\"1\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("\"id\":\"2\"", body, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    }

    [Fact]
    public async Task The_problem_type_points_at_the_status_code_section()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), " ");
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("\"type\":\"https://tools.ietf.org/html/rfc9110#section-15.5.1\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task List_without_a_tag_returns_every_entry()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "ship");
        await Post(client, "rest");
        string body = await client.GetStringAsync("/entries", TestContext.Current.CancellationToken);
        Assert.Contains("ship", body, StringComparison.Ordinal);
        Assert.Contains("rest", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Retitle_keeps_the_id()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "ship");
        using HttpResponseMessage response = await Put(client);
        Assert.Contains("\"id\":\"1\"", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public void Two_resolves_return_the_same_singleton()
    {
        using var provider = ScopeCheck.Build(false);
        Assert.Same(provider.GetRequiredService<CaptiveSingleton>(), provider.GetRequiredService<CaptiveSingleton>());
    }

    [Fact]
    public async Task Events_advertise_the_event_stream_type()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await factory.CreateClient().GetAsync("/events", TestContext.Current.CancellationToken);
        Assert.Equal("text/event-stream", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task A_stranger_read_is_404()
    {
        await using var factory = new JournalFactory();
        await Post(factory.ClientFor("ada"), "ship");
        using HttpResponseMessage response = await factory.ClientFor("bea").GetAsync("/entries/1", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task The_fourth_event_after_a_full_window_is_ok()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 9, 0, 0, TimeSpan.Zero));
        await using var factory = new JournalFactory { ReplaceClock = clock };
        using HttpClient client = factory.CreateClient();
        await client.GetAsync("/events", TestContext.Current.CancellationToken);
        await client.GetAsync("/events", TestContext.Current.CancellationToken);
        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.GetAsync("/events", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public void Zero_interval_passes_validation()
    {
        Assert.True(new LimitValidation().Validate(null, new JournalLimits { SigningKey = JournalFactory.Key, EventInterval = TimeSpan.Zero, MaxTitleLength = 80 }).Succeeded);
    }

    [Fact]
    public async Task Created_responses_are_json()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), "ship");
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task The_owner_claim_is_the_jwt_subject()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), "ship");
        Assert.Contains("\"owner\":\"ada\"", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public void Whitespace_tag_becomes_empty()
    {
        JournalStore store = new(new Fixed(), new IdSource());
        Assert.Equal(string.Empty, store.Add("ada", new DateOnly(2026, 12, 5), "ship", "   ").Tag);
    }

    [Fact]
    public async Task Idempotency_replay_is_still_json()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Send(client, "k");
        using HttpResponseMessage second = await Send(client, "k");
        Assert.Equal("application/json", second.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Get_without_a_token_is_401()
    {
        await using var factory = new JournalFactory();
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/entries/1", TestContext.Current.CancellationToken)).StatusCode);
    }

    private static Task<HttpResponseMessage> Post(HttpClient client, string title) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json("{\"day\":\"2026-12-05\",\"title\":\"" + title + "\",\"tag\":\"work\"}"),
        }, TestContext.Current.CancellationToken);

    private static Task<HttpResponseMessage> Send(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static Task<HttpResponseMessage> Put(HttpClient client) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Put, "/entries/1")
        {
            Content = JournalFactory.Json("""{"title":"shipped"}"""),
        }, TestContext.Current.CancellationToken);

    private sealed class Fixed : IOptionsMonitor<JournalLimits>
    {
        public JournalLimits CurrentValue => new() { MaxTitleLength = 80, SigningKey = JournalFactory.Key };

        public JournalLimits Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<JournalLimits, string?> listener) => null;
    }
}
