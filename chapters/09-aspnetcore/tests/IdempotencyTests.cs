using System.Net;

namespace DotNetMastery.Chapter09.Tests;

public class IdempotencyTests
{
    [Fact]
    public async Task The_same_key_replays_the_first_response()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        using HttpResponseMessage first = await Post(client, "ship-1");
        using HttpResponseMessage second = await Post(client, "ship-1");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(first.Headers.Contains("Idempotency-Replayed"));
        Assert.Equal("true", second.Headers.GetValues("Idempotency-Replayed").Single());
        Assert.Equal("/entries/1", second.Headers.Location?.ToString());
        string body = await first.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(body, await second.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using HttpResponseMessage list = await client.GetAsync("/entries", TestContext.Current.CancellationToken);
        Assert.Equal(1, Count(await list.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), "\"id\""));
    }

    [Fact]
    public async Task A_different_key_creates_another_entry()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "one");
        using HttpResponseMessage second = await Post(client, "two");
        Assert.Equal("/entries/2", second.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Two_owners_do_not_share_a_key()
    {
        await using var factory = new JournalFactory();
        await Post(factory.ClientFor("ada"), "same");
        using HttpResponseMessage second = await Post(factory.ClientFor("bea"), "same");
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False(second.Headers.Contains("Idempotency-Replayed"));
        Assert.Equal("/entries/2", second.Headers.Location?.ToString());
    }

    [Fact]
    public async Task A_key_longer_than_128_is_400_and_stores_nothing()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), new string('k', 129));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("1..128", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_empty_key_is_not_a_replay_slot()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, "   ");
        using HttpResponseMessage second = await Post(client, "");
        Assert.False(second.Headers.Contains("Idempotency-Replayed"));
        Assert.Equal("/entries/2", second.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Concurrent_duplicates_run_the_handler_once()
    {
        var hold = new HoldGate();
        await using var factory = new JournalFactory { Hold = hold };
        using HttpClient client = factory.ClientFor("ada");
        IdempotencyStore store = factory.Services.GetRequiredService<IdempotencyStore>();
        Task<HttpResponseMessage> first = Post(client, "race");
        await hold.Arrived().WaitAsync(TestContext.Current.CancellationToken);
        Task<HttpResponseMessage> second = Post(client, "race");
        await store.WaitForJoiner().WaitAsync(TestContext.Current.CancellationToken);
        hold.Release();
        using HttpResponseMessage left = await first;
        using HttpResponseMessage right = await second;
        Assert.Equal(HttpStatusCode.Created, left.StatusCode);
        Assert.Equal(HttpStatusCode.Created, right.StatusCode);
        Assert.Equal("/entries/1", right.Headers.Location?.ToString());
        Assert.Equal("true", right.Headers.GetValues("Idempotency-Replayed").Single());
    }

    [Fact]
    public async Task A_401_is_not_stored_for_a_later_token()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage denied = await Post(factory.CreateClient(), "later");
        using HttpResponseMessage created = await Post(factory.ClientFor("ada"), "later");
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.False(created.Headers.Contains("Idempotency-Replayed"));
    }

    private static Task<HttpResponseMessage> Post(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static int Count(string text, string token)
    {
        int count = 0;
        int index = 0;
        while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += token.Length;
        }

        return count;
    }
}
