using System.Net;
using System.Net.Http.Headers;

namespace DotNetMastery.Chapter09.Tests;

public class HttpTests
{
    [Fact]
    public async Task Health_is_plain_text_and_anonymous()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await factory.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("ok", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Create_without_a_token_is_401_with_bearer_challenge()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.CreateClient(), "k", """{"day":"2026-12-05","title":"ship","tag":"work"}""");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Bearer", response.Headers.WwwAuthenticate.ToString(), StringComparison.Ordinal);
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Create_returns_201_and_the_trimmed_entry()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        using HttpResponseMessage response = await Post(client, null, """{"day":"2026-12-05","title":"  ship  ","tag":" work "}""");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("/entries/1", response.Headers.Location?.ToString());
        Assert.Equal("on", response.Headers.GetValues("X-Journal-Filter").Single());
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("\"id\":\"1\"", body, StringComparison.Ordinal);
        Assert.Contains("\"owner\":\"ada\"", body, StringComparison.Ordinal);
        Assert.Contains("\"title\":\"ship\"", body, StringComparison.Ordinal);
        Assert.Contains("\"tag\":\"work\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_blank_title_is_a_problem_document()
    {
        await using var factory = new JournalFactory();
        using HttpResponseMessage response = await Post(factory.ClientFor("ada"), null, """{"day":"2026-12-05","title":"  ","tag":"work"}""");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("\"title\":\"Invalid title\"", body, StringComparison.Ordinal);
        Assert.Contains("\"status\":400", body, StringComparison.Ordinal);
        Assert.Contains("Title is required.", body, StringComparison.Ordinal);
        Assert.Contains("https://tools.ietf.org/html/rfc9110#section-15.5.1", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_stranger_cannot_tell_a_missing_entry_from_someone_elses()
    {
        await using var factory = new JournalFactory();
        using HttpClient owner = factory.ClientFor("ada");
        await Post(owner, null, """{"day":"2026-12-05","title":"ship","tag":"work"}""");
        using HttpClient stranger = factory.ClientFor("bea");
        using HttpResponseMessage hidden = await Put(stranger, "/entries/1", """{"title":"nope"}""");
        using HttpResponseMessage missing = await Put(stranger, "/entries/9", """{"title":"nope"}""");
        using HttpResponseMessage badHidden = await Put(stranger, "/entries/1", """{"title":"  "}""");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badHidden.StatusCode);
        Assert.Equal(string.Empty, await hidden.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(await hidden.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), await missing.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task The_owner_gets_400_for_a_bad_title_and_200_for_a_good_one()
    {
        await using var factory = new JournalFactory();
        using HttpClient owner = factory.ClientFor("ada");
        await Post(owner, null, """{"day":"2026-12-05","title":"ship","tag":"work"}""");
        using HttpResponseMessage bad = await Put(owner, "/entries/1", """{"title":" "}""");
        Assert.Equal(HttpStatusCode.BadRequest, bad.StatusCode);
        using HttpResponseMessage good = await Put(owner, "/entries/1", """{"title":"shipped"}""");
        Assert.Equal(HttpStatusCode.OK, good.StatusCode);
        Assert.Contains("\"title\":\"shipped\"", await good.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public async Task List_filters_by_tag()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.ClientFor("ada");
        await Post(client, null, """{"day":"2026-12-05","title":"ship","tag":"work"}""");
        await Post(client, null, """{"day":"2026-12-06","title":"rest","tag":"home"}""");
        using HttpResponseMessage response = await client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("ship", body, StringComparison.Ordinal);
        Assert.DoesNotContain("rest", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_legacy_controller_uses_the_same_gate()
    {
        await using var factory = new JournalFactory();
        using HttpClient owner = factory.ClientFor("ada");
        await Post(owner, null, """{"day":"2026-12-05","title":"ship","tag":"work"}""");
        using HttpResponseMessage ok = await owner.GetAsync("/legacy/entries/1", TestContext.Current.CancellationToken);
        using HttpResponseMessage hidden = await factory.ClientFor("bea").GetAsync("/legacy/entries/1", TestContext.Current.CancellationToken);
        using HttpResponseMessage anon = await factory.CreateClient().GetAsync("/legacy/entries/1", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anon.StatusCode);
    }

    [Fact]
    public async Task A_bad_signature_is_401()
    {
        await using var factory = new JournalFactory();
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-jwt");
        using HttpResponseMessage response = await client.GetAsync("/entries", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static Task<HttpResponseMessage> Post(HttpClient client, string? key, string json)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/entries")
        {
            Content = JournalFactory.Json(json),
        };
        if (key is not null)
        {
            request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        }

        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    private static Task<HttpResponseMessage> Put(HttpClient client, string path, string json)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, path)
        {
            Content = JournalFactory.Json(json),
        };
        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
