namespace DotNetMastery.Chapter11.Tests;

public class HttpTests
{
    [Fact]
    public void The_pooling_handler_keeps_connections_for_two_minutes()
    {
        using SocketsHttpHandler handler = JournalClients.CreatePoolingHandler(TimeSpan.FromMinutes(2));
        Assert.Equal(TimeSpan.FromMinutes(2), handler.PooledConnectionLifetime);
    }

    [Fact]
    public async Task The_typed_client_reads_health_from_the_stub()
    {
        using var handler = new StubHandler("ok");
        await using ServiceProvider provider = JournalClients.Build(handler, TimeSpan.FromMinutes(2));
        JournalClient client = provider.GetRequiredService<JournalClient>();
        Assert.Equal("ok", await client.GetHealthAsync(TestContext.Current.CancellationToken));
        Assert.Equal("/health", handler.Path);
    }

    [Fact]
    public void A_non_positive_lifetime_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalClients.CreatePoolingHandler(TimeSpan.Zero));
    }

    private sealed class StubHandler(string body) : HttpMessageHandler
    {
        public string? Path { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Path = request.RequestUri?.PathAndQuery;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(body),
            });
        }
    }
}
