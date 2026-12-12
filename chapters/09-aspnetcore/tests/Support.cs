using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter09.Tests;

public sealed class JournalFactory : WebApplicationFactory<Program>
{
    public const string Key = "0123456789abcdef0123456789abcdef";

    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));

    public string EventInterval { get; init; } = "00:00:00";

    public string? SigningKey { get; init; } = Key;

    public string MaxTitleLength { get; init; } = "80";

    public HoldGate? Hold { get; init; }

    public FakeTimeProvider? ReplaceClock { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            var values = new Dictionary<string, string?>
            {
                ["Journal:MaxTitleLength"] = MaxTitleLength,
                ["Journal:EventInterval"] = EventInterval,
            };
            if (SigningKey is not null)
            {
                values["Journal:SigningKey"] = SigningKey;
            }

            config.AddInMemoryCollection(values);
        });
        builder.ConfigureTestServices(services =>
        {
            if (ReplaceClock is not null)
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(ReplaceClock);
            }

            if (Hold is not null)
            {
                services.AddSingleton(Hold);
            }
        });
    }

    public HttpClient ClientFor(string? subject)
    {
        HttpClient client = CreateClient();
        if (subject is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JournalTokens.Create(Key, subject));
        }

        return client;
    }

    public static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");
}
