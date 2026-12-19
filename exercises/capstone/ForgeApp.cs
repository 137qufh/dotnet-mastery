using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DotNetMastery.Capstone;

public sealed class ForgeOptions
{
    public string Database { get; set; } = "Data Source=forge.db";

    public string SigningKey { get; set; } = "";

    public string OutboundBase { get; set; } = "http://127.0.0.1:9/";

    public TimeSpan OutboundTimeout { get; set; } = TimeSpan.FromSeconds(2);
}

public sealed class ProbeFlags
{
    public bool Ready { get; set; } = true;
}

public static class ForgeApp
{
    public static WebApplication Build(string[] args)
    {
        throw new NotImplementedException();
    }
}

public sealed class ReadyCheck : IHealthCheck
{
    public ReadyCheck(ProbeFlags flags)
    {
        throw new NotImplementedException();
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public sealed class RequestHold
{
    public RequestHold()
    {
        throw new NotImplementedException();
    }

    public Task Started { get; } = Task.CompletedTask;

    public void Arm()
    {
        throw new NotImplementedException();
    }

    public void Release()
    {
        throw new NotImplementedException();
    }

    public Task WaitIfArmedAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}

public sealed class DrainState
{
    public bool TryEnter()
    {
        throw new NotImplementedException();
    }

    public void Exit()
    {
        throw new NotImplementedException();
    }

    public void Begin()
    {
        throw new NotImplementedException();
    }
}

public sealed record CreateRequest(string Day, string Title, string Tag);

public sealed record RenameRequest(string Title);

public sealed record ImportRequest(string Day, string Title, string Tag, string Key);
