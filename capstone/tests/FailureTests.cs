using System.Net;
using System.Net.Http.Json;

namespace DotNetMastery.Capstone.Tests;

public class FailureTests
{
    [Fact]
    public async Task A_blank_title_returns_problem_details()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor("ada");
        using HttpRequestMessage request = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"  ","tag":"work"}"""),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", "blank-1");
        HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Title is required.", body, StringComparison.Ordinal);
        Assert.Contains("problem", response.Content.Headers.ContentType?.MediaType ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_duplicate_title_returns_conflict_problem_details()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor("ada");
        await Create(client, "ship", "dup-1");
        using HttpRequestMessage request = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("""{"day":"2026-12-05","title":"ship","tag":"work"}"""),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", "dup-2");
        HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Title already exists.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_missing_token_returns_unauthorized_problem_details()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor(null);
        HttpResponseMessage response = await client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Unauthorized", body, StringComparison.Ordinal);
        Assert.DoesNotContain("500", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_expired_token_returns_unauthorized_problem_details()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.ClientFor("ada", DateTimeOffset.UtcNow.AddMinutes(-5));
        HttpResponseMessage response = await client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Unauthorized", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_bad_token_returns_unauthorized_problem_details()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer not-a-token");
        HttpResponseMessage response = await client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Unauthorized", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_outbound_timeout_returns_gateway_timeout_problem_details()
    {
        await using var factory = new ForgeFactory
        {
            Outbound = new HangHandler(),
            OutboundTimeout = "00:00:00.050",
        };
        HttpClient client = factory.ClientFor("ada");
        HttpResponseMessage response = await client.GetAsync("/outbound", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Outbound timeout", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Another_owner_cannot_rename_the_entry()
    {
        await using var factory = new ForgeFactory();
        HttpClient ada = factory.ClientFor("ada");
        HttpResponseMessage created = await Create(ada, "ship", "own-1");
        ForgeEntry? entry = await created.Content.ReadFromJsonAsync<ForgeEntry>(TestContext.Current.CancellationToken);
        Assert.NotNull(entry);
        HttpClient grace = factory.ClientFor("grace");
        HttpResponseMessage response = await grace.PutAsync(
            "/entries/" + entry.Id + "/title",
            ForgeFactory.Json("""{"title":"land"}"""),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        string body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("owner", body, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<HttpResponseMessage> Create(HttpClient client, string title, string key)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "/entries")
        {
            Content = ForgeFactory.Json("{\"day\":\"2026-12-05\",\"title\":\"" + title + "\",\"tag\":\"work\"}"),
        };
        request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        HttpResponseMessage response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return response;
    }
}
