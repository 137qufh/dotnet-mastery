namespace DotNetMastery.Chapter11.Http;

public sealed class JournalClient
{
    public JournalClient(HttpClient http)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetHealthAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<string> Read(HttpClient http, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public static class JournalClients
{
    public static SocketsHttpHandler CreatePoolingHandler(TimeSpan pooledConnectionLifetime)
    {
        throw new NotImplementedException();
    }

    public static ServiceProvider Build(HttpMessageHandler handler, TimeSpan handlerLifetime)
    {
        throw new NotImplementedException();
    }
}
