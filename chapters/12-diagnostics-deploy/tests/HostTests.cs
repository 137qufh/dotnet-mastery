using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DotNetMastery.Chapter12.Tests;

public class HostTests
{
    [Fact]
    public async Task Ready_and_live_are_healthy_before_shutdown()
    {
        await using HostSession session = await HostSession.Start();
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/startup", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task A_database_failure_fails_ready_and_leaves_live_healthy()
    {
        await using HostSession session = await HostSession.Start();
        session.State.DatabaseReady = false;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await session.Client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Stopping_flips_ready_to_unhealthy_while_live_stays_healthy()
    {
        await using HostSession session = await HostSession.Start();
        RequestHold hold = session.App.Services.GetRequiredService<RequestHold>();
        hold.Arm();
        Task<HttpResponseMessage> inflight = session.Client.GetAsync("/work", TestContext.Current.CancellationToken);
        await hold.Started.WaitAsync(TestContext.Current.CancellationToken);
        session.App.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await session.Client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await session.Client.GetAsync("/work", TestContext.Current.CancellationToken)).StatusCode);
        hold.Release();
        using HttpResponseMessage finished = await inflight;
        Assert.Equal(HttpStatusCode.OK, finished.StatusCode);
        Assert.Equal("done", await finished.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Work_returns_done_when_the_hold_is_not_armed()
    {
        await using HostSession session = await HostSession.Start();
        using HttpResponseMessage response = await session.Client.GetAsync("/work", TestContext.Current.CancellationToken);
        Assert.Equal("done", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Startup_is_unavailable_until_started()
    {
        var state = new ProbeState { Started = false };
        var drain = new DrainGate();
        await using WebApplication app = JournalHost.Build([], state, drain);
        app.Urls.Clear();
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync(TestContext.Current.CancellationToken);
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client.GetAsync("/health/startup", TestContext.Current.CancellationToken)).StatusCode);
        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Live_stays_ok_when_startup_has_not_finished()
    {
        var state = new ProbeState { Started = false };
        var drain = new DrainGate();
        await using WebApplication app = JournalHost.Build([], state, drain);
        app.Urls.Clear();
        app.Urls.Add("http://127.0.0.1:0");
        await app.StartAsync(TestContext.Current.CancellationToken);
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Ready_is_ok_when_the_database_flag_stays_true()
    {
        await using HostSession session = await HostSession.Start();
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Live_is_ok_on_a_fresh_host()
    {
        await using HostSession session = await HostSession.Start();
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode);
    }

    [Fact]
    public async Task Startup_is_ok_after_the_host_marks_started()
    {
        await using HostSession session = await HostSession.Start();
        Assert.Equal(HttpStatusCode.OK, (await session.Client.GetAsync("/health/startup", TestContext.Current.CancellationToken)).StatusCode);
    }

    private sealed class HostSession : IAsyncDisposable
    {
        private HostSession(WebApplication app, HttpClient client, ProbeState state)
        {
            App = app;
            Client = client;
            State = state;
        }

        public WebApplication App { get; }

        public HttpClient Client { get; }

        public ProbeState State { get; }

        public static async Task<HostSession> Start()
        {
            var state = new ProbeState { Started = true };
            var drain = new DrainGate();
            WebApplication app = JournalHost.Build([], state, drain);
            app.Urls.Clear();
            app.Urls.Add("http://127.0.0.1:0");
            await app.StartAsync(TestContext.Current.CancellationToken);
            var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
            return new HostSession(app, client, state);
        }

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await App.StopAsync();
            await App.DisposeAsync();
        }
    }
}
