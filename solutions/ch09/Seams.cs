namespace DotNetMastery.Chapter09;

public sealed class HoldGate
{
    private readonly TaskCompletionSource _arrived = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _go = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task Arrived() => _arrived.Task;

    public void Enter() => _arrived.TrySetResult();

    public Task WaitAsync(CancellationToken cancellationToken) => _go.Task.WaitAsync(cancellationToken);

    public void Release() => _go.TrySetResult();
}

public sealed class StreamProbe
{
    private readonly TaskCompletionSource _done = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _first = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _frames;

    public int ReadFrames() => Volatile.Read(ref _frames);

    public Task First() => _first.Task;

    public void Frame()
    {
        if (Interlocked.Increment(ref _frames) == 1)
        {
            _first.TrySetResult();
        }
    }

    public void Finish() => _done.TrySetResult();

    public Task Done() => _done.Task;
}

public sealed class CatalogCounter
{
    private int _count;

    public int Read() => Volatile.Read(ref _count);

    public string Next()
    {
        int value = Interlocked.Increment(ref _count);
        return "catalog " + value.ToString(CultureInfo.InvariantCulture);
    }
}

public sealed class StatsCounter
{
    private int _builds;

    public int Read() => Volatile.Read(ref _builds);

    public int Next() => Interlocked.Increment(ref _builds);
}

public static class JournalTokens
{
    public const string Issuer = "dotnet-mastery";

    public const string Audience = "journal";

    public static string Create(string signingKey, string subject)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: [new Claim("sub", subject)],
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
