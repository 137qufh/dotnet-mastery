namespace DotNetMastery.Chapter12;

public static class ForwardedClient
{
    public static string Resolve(string remoteAddress, string? forwardedFor, IReadOnlySet<string> trustedProxies)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(remoteAddress);
        ArgumentNullException.ThrowIfNull(trustedProxies);
        if (!trustedProxies.Contains(remoteAddress) || string.IsNullOrWhiteSpace(forwardedFor))
        {
            return remoteAddress;
        }

        string first = forwardedFor.Split(',')[0].Trim();
        return first.Length == 0 ? remoteAddress : first;
    }
}

public static class AuditNotes
{
    public static string VulnerableCommand()
    {
        return "dotnet package list --vulnerable --include-transitive";
    }
}
