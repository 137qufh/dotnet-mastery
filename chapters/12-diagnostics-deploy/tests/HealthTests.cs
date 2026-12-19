namespace DotNetMastery.Chapter12.Tests;

public class HealthTests
{
    [Fact]
    public async Task Liveness_stays_healthy_when_the_database_is_down()
    {
        HealthCheckResult live = await new LiveCheck().CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Healthy, live.Status);
    }

    [Fact]
    public async Task Readiness_fails_when_the_database_is_down()
    {
        var state = new ProbeState { DatabaseReady = false, Started = true };
        HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Unhealthy, ready.Status);
        Assert.Equal("database", ready.Description);
    }

    [Fact]
    public async Task Readiness_fails_while_stopping()
    {
        var state = new ProbeState { Stopping = true, Started = true };
        HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Unhealthy, ready.Status);
        Assert.Equal("stopping", ready.Description);
    }

    [Fact]
    public async Task Startup_fails_until_the_process_marks_itself_started()
    {
        var state = new ProbeState();
        HealthCheckResult starting = await new StartupCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Unhealthy, starting.Status);
        state.Started = true;
        HealthCheckResult started = await new StartupCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Healthy, started.Status);
    }

    [Fact]
    public async Task Readiness_is_healthy_when_the_database_is_ready()
    {
        var state = new ProbeState { Started = true };
        HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Healthy, ready.Status);
    }

    [Fact]
    public void Ready_check_rejects_a_null_state()
    {
        Assert.Throws<ArgumentNullException>(() => new ReadyCheck(null!));
    }

    [Fact]
    public void Startup_check_rejects_a_null_state()
    {
        Assert.Throws<ArgumentNullException>(() => new StartupCheck(null!));
    }

    [Fact]
    public async Task Stopping_wins_over_a_ready_database()
    {
        var state = new ProbeState { DatabaseReady = true, Stopping = true, Started = true };
        HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal("stopping", ready.Description);
    }

    [Fact]
    public async Task Liveness_description_is_live()
    {
        HealthCheckResult live = await new LiveCheck().CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal("live", live.Description);
    }

    [Fact]
    public async Task Startup_description_is_starting_before_ready()
    {
        HealthCheckResult starting = await new StartupCheck(new ProbeState()).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal("starting", starting.Description);
    }

    [Theory]
    [InlineData(true, HealthStatus.Healthy)]
    [InlineData(false, HealthStatus.Unhealthy)]
    public async Task Readiness_follows_the_database_flag(bool databaseReady, HealthStatus expected)
    {
        var state = new ProbeState { DatabaseReady = databaseReady, Started = true };
        HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(expected, ready.Status);
    }

    [Theory]
    [InlineData(false, HealthStatus.Unhealthy)]
    [InlineData(true, HealthStatus.Healthy)]
    public async Task Startup_follows_the_started_flag(bool started, HealthStatus expected)
    {
        var state = new ProbeState { Started = started };
        HealthCheckResult result = await new StartupCheck(state).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(expected, result.Status);
    }

    [Fact]
    public async Task Ready_description_is_ready_when_healthy()
    {
        HealthCheckResult ready = await new ReadyCheck(new ProbeState { Started = true }).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal("ready", ready.Description);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Liveness_ignores_the_database_flag(bool databaseReady)
    {
        _ = databaseReady;
        HealthCheckResult live = await new LiveCheck().CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal(HealthStatus.Healthy, live.Status);
    }

    [Fact]
    public async Task Startup_description_is_started_when_ready()
    {
        HealthCheckResult started = await new StartupCheck(new ProbeState { Started = true }).CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);
        Assert.Equal("started", started.Description);
    }
}
