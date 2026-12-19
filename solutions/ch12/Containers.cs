namespace DotNetMastery.Chapter12;

public sealed class DockerfileReport
{
    public bool MultiStage { get; init; }

    public bool NonRoot { get; init; }

    public bool Chiseled { get; init; }

    public bool HasDotnetSettings { get; init; }

    public bool HasHealthProbe { get; init; }

    public IReadOnlyList<string> Problems { get; init; } = [];
}

public static class DockerfileValidator
{
    public static DockerfileReport Validate(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        string[] lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        int fromCount = 0;
        bool nonRoot = false;
        bool chiseled = false;
        bool dotnet = false;
        bool health = false;
        bool secret = false;
        foreach (string raw in lines)
        {
            string line = raw.Trim();
            if (line.StartsWith("FROM ", StringComparison.OrdinalIgnoreCase))
            {
                fromCount++;
                if (line.Contains("chiseled", StringComparison.OrdinalIgnoreCase))
                {
                    chiseled = true;
                }
            }

            if (line.StartsWith("USER ", StringComparison.OrdinalIgnoreCase))
            {
                string user = line[5..].Trim();
                nonRoot = user is not ("root" or "0");
            }

            if (line.Contains("DOTNET_", StringComparison.Ordinal))
            {
                dotnet = true;
            }

            if (line.Contains("/health/ready", StringComparison.Ordinal) || line.Contains("/health/live", StringComparison.Ordinal))
            {
                health = true;
            }

            if (line.Contains("PASSWORD=", StringComparison.OrdinalIgnoreCase) || line.Contains("TOKEN=", StringComparison.OrdinalIgnoreCase))
            {
                secret = true;
            }
        }

        var problems = new List<string>();
        if (fromCount < 2)
        {
            problems.Add("multi-stage");
        }

        if (!nonRoot)
        {
            problems.Add("non-root");
        }

        if (!chiseled)
        {
            problems.Add("chiseled");
        }

        if (!dotnet)
        {
            problems.Add("dotnet-settings");
        }

        if (!health)
        {
            problems.Add("health-probe");
        }

        if (secret)
        {
            problems.Add("secret");
        }

        return new DockerfileReport
        {
            MultiStage = fromCount >= 2,
            NonRoot = nonRoot,
            Chiseled = chiseled,
            HasDotnetSettings = dotnet,
            HasHealthProbe = health,
            Problems = problems,
        };
    }
}
