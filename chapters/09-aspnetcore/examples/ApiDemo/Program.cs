using System.Net.Http.Headers;
using System.Text;
using DotNetMastery.Chapter09;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;

const string Key = "0123456789abcdef0123456789abcdef";
var failures = new List<string>();

WebApplication app = JournalApplication.Build(
[
    "--Journal:SigningKey=" + Key,
    "--Journal:MaxTitleLength=80",
    "--Journal:EventInterval=00:00:00",
]);
await app.StartAsync();
try
{
    string baseUrl = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
    using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };

    await Exchange(client, HttpMethod.Get, "/health", null, null, 200, "ok");

    string token = JournalTokens.Create(Key, "ada");
    await Exchange(client, HttpMethod.Post, "/entries", null, """{"day":"2026-12-05","title":"ship","tag":"work"}""", 401, null);
    string created = await Exchange(client, HttpMethod.Post, "/entries", token, """{"day":"2026-12-05","title":"ship","tag":"work"}""", 201, "ship");
    Expect("created-id", created.Contains("\"id\":\"1\"", StringComparison.Ordinal));

    await Exchange(client, HttpMethod.Put, "/entries/1", JournalTokens.Create(Key, "bea"), """{"title":"nope"}""", 404, null);
    await Exchange(client, HttpMethod.Put, "/entries/1", token, """{"title":"shipped"}""", 200, "shipped");

    using var preflight = new HttpRequestMessage(HttpMethod.Options, "/entries");
    preflight.Headers.TryAddWithoutValidation("Origin", "https://journal.example");
    preflight.Headers.TryAddWithoutValidation("Access-Control-Request-Method", "POST");
    using HttpResponseMessage cors = await client.SendAsync(preflight);
    Console.WriteLine("> OPTIONS /entries HTTP/1.1");
    Console.WriteLine("> Origin: https://journal.example");
    Console.WriteLine("< " + (int)cors.StatusCode);
    foreach (var header in cors.Headers)
    {
        Console.WriteLine("< " + header.Key + ": " + string.Join(",", header.Value));
    }

    Expect("cors", cors.Headers.TryGetValues("Access-Control-Allow-Origin", out IEnumerable<string>? origins) && origins.Contains("https://journal.example"));

    using HttpResponseMessage openApi = await client.GetAsync("/openapi/v1.json");
    string document = await openApi.Content.ReadAsStringAsync();
    Console.WriteLine("> GET /openapi/v1.json HTTP/1.1");
    Console.WriteLine("< " + (int)openApi.StatusCode + " bytes=" + document.Length);
    Expect("openapi", openApi.IsSuccessStatusCode && document.Contains("/entries", StringComparison.Ordinal));

    if (failures.Count > 0)
    {
        foreach (string failure in failures)
        {
            Console.Error.WriteLine(failure);
        }

        return 1;
    }

    Console.WriteLine("ApiDemo: ok");
    return 0;
}
finally
{
    await app.StopAsync();
}

async Task<string> Exchange(HttpClient client, HttpMethod method, string path, string? token, string? json, int status, string? bodyPart)
{
    using var request = new HttpRequestMessage(method, path);
    Console.WriteLine("> " + method.Method + " " + path + " HTTP/1.1");
    if (token is not null)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        Console.WriteLine("> Authorization: Bearer <jwt>");
    }

    if (json is not null)
    {
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        Console.WriteLine("> " + json);
    }

    using HttpResponseMessage response = await client.SendAsync(request);
    string body = await response.Content.ReadAsStringAsync();
    Console.WriteLine("< " + (int)response.StatusCode + " " + response.ReasonPhrase);
    foreach (var header in response.Headers.Concat(response.Content.Headers))
    {
        Console.WriteLine("< " + header.Key + ": " + string.Join(",", header.Value));
    }

    Console.WriteLine("< " + body);
    Expect(method.Method + " " + path, (int)response.StatusCode == status && (bodyPart is null || body.Contains(bodyPart, StringComparison.Ordinal)));
    return body;
}

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}
