namespace DotNetMastery.Chapter11.Flags;

public static class FeatureGate
{
    public static bool Enabled(IConfiguration configuration, string name)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string? value = configuration["Features:" + name];
        return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }
}

public static class AspireBoundary
{
    public static IReadOnlyList<string> LocalComposition()
    {
        return
        [
            "retry: zero-delay in tests, exponential with jitter in production",
            "circuit-breaker: minimum 4 calls, ratio 0.5, break 5s",
            "cache: fresh 1m, stale 1m, single-flight per key",
            "trace: ActivitySource DotNetMastery.Chapter11",
        ];
    }
}
