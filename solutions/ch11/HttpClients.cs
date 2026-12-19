namespace DotNetMastery.Chapter11.Http;

public sealed class JournalClient
{
    private readonly HttpClient http;

    public JournalClient(HttpClient http)
    {
        ArgumentNullException.ThrowIfNull(http);
        this.http = http;
    }

    public Task<string> GetHealthAsync(CancellationToken cancellationToken)
    {
        return Read(http, cancellationToken);
    }

    private static async Task<string> Read(HttpClient http, CancellationToken cancellationToken)
    {
        return await http.GetStringAsync(new Uri("/health", UriKind.Relative), cancellationToken).ConfigureAwait(false);
    }
}

public static class JournalClients
{
    public static SocketsHttpHandler CreatePoolingHandler(TimeSpan pooledConnectionLifetime)
    {
        if (pooledConnectionLifetime <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(pooledConnectionLifetime));
        }

        return new SocketsHttpHandler { PooledConnectionLifetime = pooledConnectionLifetime };
    }

    public static ServiceProvider Build(HttpMessageHandler handler, TimeSpan handlerLifetime)
    {
        ArgumentNullException.ThrowIfNull(handler);
        if (handlerLifetime <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(handlerLifetime));
        }

        var services = new ServiceCollection();
        services.AddHttpClient<JournalClient>(client =>
            {
                client.BaseAddress = new Uri("http://journal.example");
            })
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .SetHandlerLifetime(handlerLifetime);
        return services.BuildServiceProvider();
    }
}
