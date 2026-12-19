using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DotNetMastery.Capstone.Tests;

public sealed class ForgeFactory : WebApplicationFactory<Program>
{
    public const string Key = "0123456789abcdef0123456789abcdef";

    public ForgeFactory()
        : this(null)
    {
    }

    public ForgeFactory(string? databasePath)
    {
        Environment.SetEnvironmentVariable("Forge__SigningKey", Key);
        DatabasePath = databasePath ?? Path.Combine(Path.GetTempPath(), "forge-" + Guid.NewGuid().ToString("N") + ".db");
        DeleteOnDispose = databasePath is null;
    }

    public string DatabasePath { get; }

    public bool DeleteOnDispose { get; }

    public string OutboundTimeout { get; init; } = "00:00:02";

    public HttpMessageHandler Outbound { get; init; } = new OkHandler();

    public RequestHold? Hold { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Forge:Database"] = "Data Source=" + DatabasePath + ";Pooling=false",
                ["Forge:SigningKey"] = Key,
                ["Forge:OutboundBase"] = "http://outbound.test/",
                ["Forge:OutboundTimeout"] = OutboundTimeout,
            });
        });
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient("outbound").ConfigurePrimaryHttpMessageHandler(() => Outbound);
            if (Hold is not null)
            {
                services.AddSingleton(Hold);
            }
        });
    }

    public HttpClient ClientFor(string? owner, DateTimeOffset? expires = null)
    {
        HttpClient client = CreateClient();
        if (owner is not null)
        {
            DateTimeOffset until = expires ?? DateTimeOffset.UtcNow.AddHours(1);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ForgeTokens.Create(Key, owner, until));
        }

        return client;
    }

    public static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && DeleteOnDispose && File.Exists(DatabasePath))
        {
            File.Delete(DatabasePath);
        }
    }
}

public sealed class OkHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent("ready"),
        });
    }
}

public sealed class SequenceHandler : HttpMessageHandler
{
    private readonly Queue<HttpResponseMessage> responses;

    public SequenceHandler(params HttpResponseMessage[] responses)
    {
        this.responses = new Queue<HttpResponseMessage>(responses);
    }

    public int Calls { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(responses.Dequeue());
    }
}

public sealed class HangHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK);
    }
}

public sealed class GateHandler : HttpMessageHandler
{
    private readonly TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public int Calls { get; private set; }

    public Task Started => started.Task;

    public void Release()
    {
        release.TrySetResult();
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Calls++;
        started.TrySetResult();
        await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent("shared"),
        };
    }
}
