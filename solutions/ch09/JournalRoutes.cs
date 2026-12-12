namespace DotNetMastery.Chapter09;

public static class JournalRoutes
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/health", () => Results.Text("ok")).AllowAnonymous();

        app.MapGet("/catalog", (CatalogCounter counter) => Results.Text(counter.Next()))
            .AllowAnonymous()
            .CacheOutput();

        app.MapGet("/stats", async (HybridCache cache, StatsCounter stats, CancellationToken cancellationToken) =>
        {
            int value = await cache.GetOrCreateAsync(
                "stats",
                stats,
                static (state, _) => new ValueTask<int>(state.Next()),
                cancellationToken: cancellationToken).ConfigureAwait(false);
            return Results.Text(value.ToString(CultureInfo.InvariantCulture));
        }).AllowAnonymous();

        app.MapGet("/events", WriteEvents)
            .AllowAnonymous()
            .RequireRateLimiting("events");

        RouteGroupBuilder entries = app.MapGroup("/entries")
            .RequireAuthorization()
            .AddEndpointFilter(async (context, next) =>
            {
                context.HttpContext.Response.Headers["X-Journal-Filter"] = "on";
                return await next(context).ConfigureAwait(false);
            });

        entries.MapPost("/", Create);
        entries.MapGet("/", List);
        entries.MapGet("/{id}", Read);
        entries.MapPut("/{id}", Retitle);
    }

    private static async Task WriteEvents(HttpContext http, IOptionsMonitor<JournalLimits> limits, TimeProvider time, StreamProbe probe, CancellationToken cancellationToken)
    {
        http.Response.ContentType = "text/event-stream";
        http.Response.Headers.CacheControl = "no-cache";
        try
        {
            TimeSpan interval = limits.CurrentValue.EventInterval;
            for (int index = 0; index < 3; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await http.Response.WriteAsync("data: " + index.ToString(CultureInfo.InvariantCulture) + "\n\n", cancellationToken).ConfigureAwait(false);
                await http.Response.Body.FlushAsync(cancellationToken).ConfigureAwait(false);
                probe.Frame();
                if (index < 2 && interval > TimeSpan.Zero)
                {
                    await Task.Delay(interval, time, cancellationToken).ConfigureAwait(false);
                }
            }
        }
        finally
        {
            probe.Finish();
        }
    }

    private static async Task<IResult> Create(CreateBody body, ClaimsPrincipal user, JournalStore store, IOptionsMonitor<JournalLimits> limits, HttpContext http, CancellationToken cancellationToken)
    {
        string? subject = Subjects.Current(user);
        if (subject is null)
        {
            return Results.Unauthorized();
        }

        HoldGate? hold = http.RequestServices.GetService<HoldGate>();
        if (hold is not null)
        {
            hold.Enter();
            await hold.WaitAsync(cancellationToken).ConfigureAwait(false);
        }

        TitleCheck check = TitleRules.Check(body.Title, limits.CurrentValue.MaxTitleLength);
        if (!check.Ok)
        {
            return TitleProblem(check.Error);
        }

        StoredEntry entry = store.Add(subject!, body.Day, check.Title, body.Tag ?? string.Empty);
        return TypedResults.Created("/entries/" + entry.Id, entry);
    }

    private static IResult List(string? tag, ClaimsPrincipal user, JournalStore store)
    {
        if (Subjects.Current(user) is null)
        {
            return Results.Unauthorized();
        }

        return Results.Ok(store.List(tag));
    }

    private static IResult Read(string id, ClaimsPrincipal user, JournalStore store)
    {
        string? subject = Subjects.Current(user);
        StoredEntry? entry = store.Find(id);
        EntryDecision decision = EntryGate.Decide(subject, entry);
        if (decision != EntryDecision.Allowed)
        {
            return Results.StatusCode(EntryGate.StatusCode(decision));
        }

        return Results.Ok(entry);
    }

    private static IResult Retitle(string id, RetitleBody body, ClaimsPrincipal user, JournalStore store, IOptionsMonitor<JournalLimits> limits)
    {
        string? subject = Subjects.Current(user);
        StoredEntry? existing = store.Find(id);
        EntryDecision decision = EntryGate.Decide(subject, existing);
        if (decision != EntryDecision.Allowed)
        {
            return Results.StatusCode(EntryGate.StatusCode(decision));
        }

        TitleCheck check = TitleRules.Check(body.Title, limits.CurrentValue.MaxTitleLength);
        if (!check.Ok)
        {
            return TitleProblem(check.Error);
        }

        if (!store.TryRetitle(id, check.Title, out StoredEntry updated))
        {
            return Results.NotFound();
        }

        return Results.Ok(updated);
    }

    private static IResult TitleProblem(string detail) =>
        Results.Problem(title: "Invalid title", detail: detail, statusCode: StatusCodes.Status400BadRequest);
}

public sealed class CreateBody
{
    public DateOnly Day { get; set; }

    public string? Title { get; set; }

    public string? Tag { get; set; }
}

public sealed class RetitleBody
{
    public string? Title { get; set; }
}
