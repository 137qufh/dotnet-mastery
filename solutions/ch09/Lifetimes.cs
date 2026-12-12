namespace DotNetMastery.Chapter09;

public sealed class RequestClock
{
    public Guid Id { get; } = Guid.NewGuid();
}

public sealed class CaptiveSingleton
{
    public CaptiveSingleton(RequestClock clock)
    {
        Clock = clock;
    }

    public RequestClock Clock { get; }
}

public static class ScopeCheck
{
    public static ServiceProvider Build(bool validateScopes)
    {
        var services = new ServiceCollection();
        services.AddScoped<RequestClock>();
        services.AddSingleton<CaptiveSingleton>();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = validateScopes });
    }
}
