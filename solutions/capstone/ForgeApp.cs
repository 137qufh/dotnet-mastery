using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry;
using OpenTelemetry.Trace;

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
        ArgumentNullException.ThrowIfNull(args);
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.Configure<ForgeOptions>(builder.Configuration.GetSection("Forge"));
        builder.Services.AddSingleton(sp =>
        {
            ForgeOptions options = sp.GetRequiredService<IOptions<ForgeOptions>>().Value;
            return new ForgeStore(options.Database);
        });
        builder.Services.AddSingleton<ProbeFlags>();
        builder.Services.AddSingleton<ImportPump>();
        builder.Services.AddSingleton<DrainState>();
        builder.Services.AddProblemDetails();
        builder.Services.AddHealthChecks()
            .AddCheck("live", () => HealthCheckResult.Healthy("live"), tags: ["live"])
            .AddCheck<ReadyCheck>("ready", tags: ["ready"]);
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<ForgeOptions>>((jwt, forge) =>
            {
                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = ForgeTokens.Issuer,
                    ValidateAudience = true,
                    ValidAudience = ForgeTokens.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(forge.Value.SigningKey)),
                    NameClaimType = "sub",
                };
                jwt.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/problem+json";
                        await context.Response.WriteAsJsonAsync(new ProblemDetails
                        {
                            Status = StatusCodes.Status401Unauthorized,
                            Title = "Unauthorized",
                            Detail = "The bearer token is missing, invalid, or expired.",
                        }).ConfigureAwait(false);
                    },
                };
            });
        builder.Services.AddAuthorization();
        builder.Services.AddHttpClient("outbound", (sp, client) =>
        {
            ForgeOptions options = sp.GetRequiredService<IOptions<ForgeOptions>>().Value;
            client.BaseAddress = new Uri(options.OutboundBase);
        });
        builder.Services.AddSingleton(sp =>
        {
            ForgeOptions options = sp.GetRequiredService<IOptions<ForgeOptions>>().Value;
            HttpClient client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("outbound");
            return new OutboundGateway(client, options.OutboundTimeout);
        });
        var traces = new List<Activity>();
        builder.Services.AddSingleton(traces);
        TracerProvider tracer = Sdk.CreateTracerProviderBuilder()
            .SetSampler(new AlwaysOnSampler())
            .AddSource(ForgeTelemetry.SourceName)
            .AddInMemoryExporter(traces)
            .Build();
        builder.Services.AddSingleton(tracer);

        WebApplication app = builder.Build();
        app.Lifetime.ApplicationStopped.Register(tracer.Dispose);
        app.Services.GetRequiredService<ForgeStore>().Migrate();
        DrainState drain = app.Services.GetRequiredService<DrainState>();
        ProbeFlags flags = app.Services.GetRequiredService<ProbeFlags>();
        app.Lifetime.ApplicationStopping.Register(() =>
        {
            drain.Begin();
            flags.Ready = false;
        });
        app.UseExceptionHandler();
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
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status503ServiceUnavailable,
                    Title = "Draining",
                    Detail = "The process is stopping.",
                }).ConfigureAwait(false);
                return;
            }

            try
            {
                RequestHold? hold = context.RequestServices.GetService<RequestHold>();
                if (hold is not null)
                {
                    await hold.WaitIfArmedAsync(context.RequestAborted).ConfigureAwait(false);
                }

                await next(context).ConfigureAwait(false);
            }
            finally
            {
                drain.Exit();
            }
        });
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = check => check.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });
        MapApi(app);
        return app;
    }

    private static void MapApi(WebApplication app)
    {
        app.MapPost("/entries", async (HttpContext http, ForgeStore store, OutboundGateway gateway, ILogger<Program> logger) =>
        {
            string? owner = Owner(http);
            if (owner is null)
            {
                return Results.Problem(statusCode: 401, title: "Unauthorized");
            }

            CreateRequest? body = await http.Request.ReadFromJsonAsync<CreateRequest>().ConfigureAwait(false);
            string key = http.Request.Headers["Idempotency-Key"].ToString();
            using Activity? span = ForgeTelemetry.Source.StartActivity("forge.http");
            span?.SetTag("forge.key", key);
            using Activity? db = ForgeTelemetry.Source.StartActivity("forge.db");
            db?.SetTag("forge.key", key);
            CreateOutcome outcome = await store.CreateAsync(owner, body?.Day ?? "", body?.Title ?? "", body?.Tag ?? "", key, http.RequestAborted).ConfigureAwait(false);
            db?.Stop();
            if (!outcome.Success)
            {
                ForgeLog.Rejected(logger, outcome.Error ?? "invalid");
                int status = outcome.Error == "Title already exists." ? 409 : 400;
                return Results.Problem(statusCode: status, title: outcome.Error, detail: outcome.Error);
            }

            using (Activity? outbound = ForgeTelemetry.Source.StartActivity("forge.outbound"))
            {
                outbound?.SetTag("forge.key", key);
                try
                {
                    await gateway.GetAsync("/status", http.RequestAborted).ConfigureAwait(false);
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or Polly.Timeout.TimeoutRejectedException or Polly.CircuitBreaker.BrokenCircuitException)
                {
                    ForgeLog.Rejected(logger, "outbound");
                }
            }

            ForgeTelemetry.Adds.Add(1);
            ForgeLog.Added(logger, outcome.Entry!.Id, owner);
            return Results.Json(outcome.Entry, statusCode: outcome.Replay ? 200 : 201);
        }).RequireAuthorization();

        app.MapGet("/entries", async (HttpContext http, ForgeStore store, string? tag) =>
        {
            string? owner = Owner(http);
            if (owner is null)
            {
                return Results.Problem(statusCode: 401, title: "Unauthorized");
            }

            if (string.IsNullOrWhiteSpace(tag))
            {
                return Results.Problem(statusCode: 400, title: "Tag is required.", detail: "Tag is required.");
            }

            IReadOnlyList<ForgeEntry> rows = await store.ListByTagAsync(owner, tag, http.RequestAborted).ConfigureAwait(false);
            return Results.Json(rows);
        }).RequireAuthorization();

        app.MapPut("/entries/{id:int}/title", async (HttpContext http, ForgeStore store, int id) =>
        {
            string? owner = Owner(http);
            if (owner is null)
            {
                return Results.Problem(statusCode: 401, title: "Unauthorized");
            }

            RenameRequest? body = await http.Request.ReadFromJsonAsync<RenameRequest>().ConfigureAwait(false);
            RenameOutcome outcome = await store.RenameAsync(owner, id, body?.Title ?? "", http.RequestAborted).ConfigureAwait(false);
            if (!outcome.Success)
            {
                int status = outcome.Forbidden ? 403 : outcome.Error == "Entry was not found." ? 404 : outcome.Error == "Title already exists." ? 409 : 400;
                return Results.Problem(statusCode: status, title: outcome.Error, detail: outcome.Error);
            }

            return Results.Json(outcome.Entry);
        }).RequireAuthorization();

        app.MapGet("/reports/{day}", async (HttpContext http, ForgeStore store, string day) =>
        {
            string? owner = Owner(http);
            if (owner is null)
            {
                return Results.Problem(statusCode: 401, title: "Unauthorized");
            }

            IReadOnlyList<string> titles = await store.ReportTitlesAsync(owner, day, http.RequestAborted).ConfigureAwait(false);
            return Results.Text(ReportText.Format(day, titles), "text/plain");
        }).RequireAuthorization();

        app.MapPost("/imports", async (HttpContext http, ForgeStore store, ImportPump pump) =>
        {
            string? owner = Owner(http);
            if (owner is null)
            {
                return Results.Problem(statusCode: 401, title: "Unauthorized");
            }

            ImportRequest? body = await http.Request.ReadFromJsonAsync<ImportRequest>().ConfigureAwait(false);
            if (body is null)
            {
                return Results.Problem(statusCode: 400, title: "Import body is required.", detail: "Import body is required.");
            }

            var item = new ImportItem(owner, body.Day, body.Title, body.Tag, body.Key);
            await pump.Writer.WriteAsync(item, http.RequestAborted).ConfigureAwait(false);
            ImportItem taken = await pump.Reader.ReadAsync(http.RequestAborted).ConfigureAwait(false);
            CreateOutcome outcome = await store.CreateAsync(taken.Owner, taken.Day, taken.Title, taken.Tag, taken.Key, http.RequestAborted).ConfigureAwait(false);
            if (!outcome.Success)
            {
                int status = outcome.Error == "Title already exists." ? 409 : 400;
                return Results.Problem(statusCode: status, title: outcome.Error, detail: outcome.Error);
            }

            return Results.Json(outcome.Entry, statusCode: 201);
        }).RequireAuthorization();

        app.MapGet("/outbound", async (HttpContext http, OutboundGateway gateway) =>
        {
            using Activity? span = ForgeTelemetry.Source.StartActivity("forge.outbound");
            try
            {
                string body = await gateway.GetAsync("/status", http.RequestAborted).ConfigureAwait(false);
                return Results.Text(body);
            }
            catch (Exception ex) when (ex is TaskCanceledException or TimeoutException or Polly.Timeout.TimeoutRejectedException or OperationCanceledException)
            {
                return Results.Problem(statusCode: 504, title: "Outbound timeout", detail: "The outbound call timed out.");
            }
            catch (Exception ex) when (ex is HttpRequestException or Polly.CircuitBreaker.BrokenCircuitException)
            {
                return Results.Problem(statusCode: 503, title: "Outbound failed", detail: "The outbound call failed.");
            }
        }).RequireAuthorization();

        app.MapGet("/audit/{title}", (string title) => Results.Text(AuditCatalog.Describe(title))).RequireAuthorization();
    }

    private static string? Owner(HttpContext http)
    {
        return http.User.FindFirst("sub")?.Value;
    }
}

public sealed class ReadyCheck : IHealthCheck
{
    private readonly ProbeFlags flags;

    public ReadyCheck(ProbeFlags flags)
    {
        ArgumentNullException.ThrowIfNull(flags);
        this.flags = flags;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(flags.Ready ? HealthCheckResult.Healthy("ready") : HealthCheckResult.Unhealthy("stopping"));
    }
}

public sealed class RequestHold
{
    private readonly TaskCompletionSource started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int armed;

    public RequestHold()
    {
        Started = started.Task;
    }

    public Task Started { get; }

    public void Arm()
    {
        Volatile.Write(ref armed, 1);
    }

    public void Release()
    {
        release.TrySetResult();
    }

    public Task WaitIfArmedAsync(CancellationToken cancellationToken)
    {
        return WaitIfArmedCoreAsync(cancellationToken);
    }

    private async Task WaitIfArmedCoreAsync(CancellationToken cancellationToken)
    {
        if (Volatile.Read(ref armed) == 0)
        {
            return;
        }

        started.TrySetResult();
        await release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
    }
}

public sealed class DrainState
{
    private int inFlight;
    private int stopping;

    public bool TryEnter()
    {
        if (Volatile.Read(ref stopping) != 0)
        {
            return false;
        }

        Interlocked.Increment(ref inFlight);
        if (Volatile.Read(ref stopping) != 0)
        {
            Interlocked.Decrement(ref inFlight);
            return false;
        }

        return true;
    }

    public void Exit()
    {
        Interlocked.Decrement(ref inFlight);
    }

    public void Begin()
    {
        Volatile.Write(ref stopping, 1);
    }
}

public sealed record CreateRequest(string Day, string Title, string Tag);

public sealed record RenameRequest(string Title);

public sealed record ImportRequest(string Day, string Title, string Tag, string Key);
