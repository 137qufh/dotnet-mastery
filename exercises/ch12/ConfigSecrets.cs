using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter12;

public static class ConfigLayers
{
    public static string? Read(IConfiguration configuration, string key)
    {
        throw new NotImplementedException();
    }

    public static IConfiguration Build(IReadOnlyDictionary<string, string?> file, IReadOnlyDictionary<string, string?> environment)
    {
        throw new NotImplementedException();
    }
}

public static class SecretGuard
{
    public static void RejectCommittedSecret(string text)
    {
        throw new NotImplementedException();
    }
}
