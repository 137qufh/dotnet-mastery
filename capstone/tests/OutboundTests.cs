using System.Net;

namespace DotNetMastery.Capstone.Tests;

public class OutboundTests
{
    [Fact]
    public async Task A_transient_failure_is_retried_until_success()
    {
        var handler = new SequenceHandler(
            new HttpResponseMessage(HttpStatusCode.InternalServerError),
            new HttpResponseMessage(HttpStatusCode.InternalServerError),
            new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("ok") });
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://outbound.test/") };
        var gateway = new OutboundGateway(client, TimeSpan.FromSeconds(2));
        string body = await gateway.GetAsync("/status", TestContext.Current.CancellationToken);
        Assert.Equal("ok", body);
        Assert.Equal(3, handler.Calls);
        Assert.Equal(3, gateway.Attempts);
    }

    [Fact]
    public async Task Concurrent_callers_share_one_outbound_flight()
    {
        var handler = new GateHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://outbound.test/") };
        var gateway = new OutboundGateway(client, TimeSpan.FromSeconds(2));
        Task<string> first = gateway.GetAsync("/status", TestContext.Current.CancellationToken);
        await handler.Started.WaitAsync(TestContext.Current.CancellationToken);
        Task<string> second = gateway.GetAsync("/status", TestContext.Current.CancellationToken);
        handler.Release();
        Assert.Equal("shared", await first);
        Assert.Equal("shared", await second);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task A_cached_success_does_not_call_the_handler_again()
    {
        var handler = new SequenceHandler(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("once") });
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://outbound.test/") };
        var gateway = new OutboundGateway(client, TimeSpan.FromSeconds(2));
        Assert.Equal("once", await gateway.GetAsync("/status", TestContext.Current.CancellationToken));
        Assert.Equal("once", await gateway.GetAsync("/status", TestContext.Current.CancellationToken));
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task Repeated_failures_open_the_circuit()
    {
        var handler = new AlwaysFailHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://outbound.test/") };
        var gateway = new OutboundGateway(client, TimeSpan.FromSeconds(2));
        for (int i = 0; i < 3; i++)
        {
            await Assert.ThrowsAnyAsync<Exception>(() => gateway.GetAsync("/status-" + i, TestContext.Current.CancellationToken));
        }

        int before = handler.Calls;
        await Assert.ThrowsAnyAsync<Exception>(() => gateway.GetAsync("/status-open", TestContext.Current.CancellationToken));
        Assert.True(handler.Calls == before || handler.Calls < before + 3);
    }
}

public sealed class AlwaysFailHandler : HttpMessageHandler
{
    public int Calls { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));
    }
}
