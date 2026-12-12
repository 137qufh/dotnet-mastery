namespace DotNetMastery.Chapter09;

public sealed class RequestClock
{
    public Guid Id { get; } = Guid.NewGuid();
}

public sealed class CaptiveSingleton
{
    public CaptiveSingleton(RequestClock clock)
    {
        throw new NotImplementedException();
    }

    public RequestClock Clock { get; } = null!;
}

public static class ScopeCheck
{
    public static ServiceProvider Build(bool validateScopes)
    {
        throw new NotImplementedException();
    }
}
