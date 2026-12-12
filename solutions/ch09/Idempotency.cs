namespace DotNetMastery.Chapter09;

public sealed record IdempotentResponse(int Status, string ContentType, byte[] Body, string? Location);

public sealed class IdempotencyStore
{
    private readonly ConcurrentDictionary<string, Slot> _slots = new(StringComparer.Ordinal);
    private readonly TaskCompletionSource _joined = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WaitForJoiner() => _joined.Task;

    public Task<IdempotentResponse> Execute(string key, Func<Task<IdempotentResponse>> factory)
    {
        Slot slot = _slots.GetOrAdd(key, static _ => new Slot());
        bool started = false;
        Task<IdempotentResponse> task = slot.Execute(factory, () => started = true);
        if (!started)
        {
            _joined.TrySetResult();
        }

        return task;
    }

    private sealed class Slot
    {
        private readonly object _gate = new();
        private Task<IdempotentResponse>? _task;

        public Task<IdempotentResponse> Execute(Func<Task<IdempotentResponse>> factory, Action markOwner)
        {
            lock (_gate)
            {
                if (_task is null)
                {
                    markOwner();
                    _task = Run(factory);
                }

                return _task;
            }
        }

        private async Task<IdempotentResponse> Run(Func<Task<IdempotentResponse>> factory)
        {
            try
            {
                return await factory().ConfigureAwait(false);
            }
            catch
            {
                lock (_gate)
                {
                    _task = null;
                }

                throw;
            }
        }
    }
}

public sealed class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;

    public IdempotencyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context, IdempotencyStore store)
    {
        if (!HttpMethods.IsPost(context.Request.Method))
        {
            return _next(context);
        }

        if (!context.Request.Headers.TryGetValue("Idempotency-Key", out StringValues keyValues))
        {
            return _next(context);
        }

        string key = keyValues.ToString().Trim();
        if (key.Length == 0)
        {
            return _next(context);
        }

        if (key.Length > 128)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return context.Response.WriteAsync("Idempotency-Key must be 1..128 characters.");
        }

        string? subject = Subjects.Current(context.User);
        if (subject is null)
        {
            return _next(context);
        }

        string slot = subject + "\n" + key;
        bool owner = false;
        Task<IdempotentResponse> pending = store.Execute(slot, () => Capture(context, () => owner = true));
        return Write(context, pending, () => owner);
    }

    private async Task<IdempotentResponse> Capture(HttpContext context, Action markOwner)
    {
        markOwner();
        Stream original = context.Response.Body;
        var buffer = new MemoryStream();
        context.Response.Body = buffer;
        try
        {
            await _next(context).ConfigureAwait(false);
            byte[] body = buffer.ToArray();
            context.Response.Body = original;
            if (body.Length > 0)
            {
                await context.Response.Body.WriteAsync(body).ConfigureAwait(false);
            }

            string contentType = context.Response.ContentType ?? "application/json";
            string? location = context.Response.Headers.Location.Count > 0 ? context.Response.Headers.Location.ToString() : null;
            return new IdempotentResponse(context.Response.StatusCode, contentType, body, location);
        }
        finally
        {
            context.Response.Body = original;
        }
    }

    private static async Task Write(HttpContext context, Task<IdempotentResponse> pending, Func<bool> isOwner)
    {
        IdempotentResponse stored = await pending.ConfigureAwait(false);
        if (isOwner())
        {
            return;
        }

        context.Response.StatusCode = stored.Status;
        context.Response.ContentType = stored.ContentType;
        if (stored.Location is not null)
        {
            context.Response.Headers.Location = stored.Location;
        }

        context.Response.Headers["Idempotency-Replayed"] = "true";
        if (stored.Body.Length > 0)
        {
            await context.Response.Body.WriteAsync(stored.Body).ConfigureAwait(false);
        }
    }
}
