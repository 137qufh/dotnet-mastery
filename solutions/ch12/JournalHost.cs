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
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(drain);
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.AddSingleton(state);
        builder.Services.AddSingleton(drain);
        builder.Services.AddSingleton<RequestHold>();
        builder.Services.AddHealthChecks()
            .AddCheck<LiveCheck>("live", tags: ["live"])
            .AddCheck<ReadyCheck>("ready", tags: ["ready"])
            .AddCheck<StartupCheck>("startup", tags: ["startup"]);
        WebApplication app = builder.Build();
        app.Lifetime.ApplicationStopping.Register(() =>
        {
            state.Stopping = true;
            drain.BeginDrain();
        });
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/health"))
            {
                await next(context).ConfigureAwait(false);
                return;
            }

            if (!drain.TryEnter())
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                return;
            }

            try
            {
                await next(context).ConfigureAwait(false);
            }
            finally
            {
                drain.Exit();
            }
        });
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = check => check.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
        app.MapHealthChecks("/health/startup", new HealthCheckOptions { Predicate = check => check.Tags.Contains("startup") });
        app.MapGet("/work", async (RequestHold hold, CancellationToken cancellationToken) =>
        {
            if (hold.Armed)
            {
                await hold.WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            return Results.Text("done");
        });
        return app;
    }
}

public sealed class RequestHold
{
    private readonly TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool Armed { get; private set; }

    public Task Started { get; }

    public RequestHold()
    {
        Started = started.Task;
    }

    public void Arm()
    {
        Armed = true;
    }

    public void Release()
    {
        release.TrySetResult();
    }

    public Task WaitAsync(CancellationToken cancellationToken)
    {
        started.TrySetResult();
        return release.Task.WaitAsync(cancellationToken);
    }
}
