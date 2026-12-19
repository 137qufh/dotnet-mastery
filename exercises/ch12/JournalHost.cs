using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DotNetMastery.Chapter12;

public static class JournalHost
{
    public static WebApplication Build(string[] args, ProbeState state, DrainGate drain)
    {
        throw new NotImplementedException();
    }
}

public sealed class RequestHold
{
    public bool Armed { get; private set; }

    public Task Started { get; }

    public RequestHold()
    {
        throw new NotImplementedException();
    }

    public void Arm()
    {
        throw new NotImplementedException();
    }

    public void Release()
    {
        throw new NotImplementedException();
    }

    public Task WaitAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
