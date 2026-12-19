namespace DotNetMastery.Chapter12;

public sealed class ProbeState
{
    public bool DatabaseReady { get; set; } = true;

    public bool Started { get; set; }

    public bool Stopping { get; set; }
}

public sealed class LiveCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(HealthCheckResult.Healthy("live"));
    }
}

public sealed class ReadyCheck : IHealthCheck
{
    private readonly ProbeState state;

    public ReadyCheck(ProbeState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        this.state = state;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (state.Stopping)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("stopping"));
        }

        if (!state.DatabaseReady)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("database"));
        }

        return Task.FromResult(HealthCheckResult.Healthy("ready"));
    }
}

public sealed class StartupCheck : IHealthCheck
{
    private readonly ProbeState state;

    public StartupCheck(ProbeState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        this.state = state;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (!state.Started)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("starting"));
        }

        return Task.FromResult(HealthCheckResult.Healthy("started"));
    }
}
