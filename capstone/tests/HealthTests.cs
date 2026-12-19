using System.Net;
using Microsoft.Extensions.DependencyInjection;

namespace DotNetMastery.Capstone.Tests;

public class HealthTests
{
    [Fact]
    public async Task Live_and_ready_are_healthy_before_shutdown()
    {
        await using var factory = new ForgeFactory();
        HttpClient client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Stopping_flips_ready_to_unhealthy_while_live_stays_healthy()
    {
        var hold = new RequestHold();
        await using var factory = new ForgeFactory { Hold = hold };
        HttpClient client = factory.ClientFor("ada");
        hold.Arm();
        Task<HttpResponseMessage> inflight = client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        await hold.Started.WaitAsync(TestContext.Current.CancellationToken);
        factory.Services.GetRequiredService<DrainState>().Begin();
        factory.Services.GetRequiredService<ProbeFlags>().Ready = false;
        HttpClient probe = factory.CreateClient();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await probe.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await probe.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
        HttpResponseMessage rejected = await client.GetAsync("/entries?tag=work", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, rejected.StatusCode);
        hold.Release();
        Assert.Equal(HttpStatusCode.OK, (await inflight).StatusCode);
    }
}
