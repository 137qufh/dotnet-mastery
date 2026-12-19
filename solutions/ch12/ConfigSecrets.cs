using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter12;

public static class ConfigLayers
{
    public static string? Read(IConfiguration configuration, string key)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        return configuration[key];
    }

    public static IConfiguration Build(IReadOnlyDictionary<string, string?> file, IReadOnlyDictionary<string, string?> environment)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(environment);
        return new ConfigurationBuilder()
            .AddInMemoryCollection(file)
            .AddInMemoryCollection(environment)
            .Build();
    }
}

public static class SecretGuard
{
    public static void RejectCommittedSecret(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Contains("Password=", StringComparison.OrdinalIgnoreCase)
            || text.Contains("TOKEN=", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A secret must not be committed.");
        }
    }
}
