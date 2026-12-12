namespace DotNetMastery.Chapter09;

public sealed record IdempotentResponse(int Status, string ContentType, byte[] Body, string? Location);

public sealed class IdempotencyStore
{
    public Task WaitForJoiner()
    {
        throw new NotImplementedException();
    }

    public Task<IdempotentResponse> Execute(string key, Func<Task<IdempotentResponse>> factory)
    {
        throw new NotImplementedException();
    }
}

public sealed class IdempotencyMiddleware
{
    public IdempotencyMiddleware(RequestDelegate next)
    {
        throw new NotImplementedException();
    }

    public Task InvokeAsync(HttpContext context, IdempotencyStore store)
    {
        throw new NotImplementedException();
    }
}
