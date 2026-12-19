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
        throw new NotImplementedException();
    }
}

public sealed class ReadyCheck : IHealthCheck
{
    public ReadyCheck(ProbeState state)
    {
        throw new NotImplementedException();
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public sealed class StartupCheck : IHealthCheck
{
    public StartupCheck(ProbeState state)
    {
        throw new NotImplementedException();
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
