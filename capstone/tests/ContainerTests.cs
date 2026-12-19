namespace DotNetMastery.Capstone.Tests;

public class ContainerTests
{
    [Fact]
    public void The_dockerfile_is_multi_stage_non_root_and_chiseled()
    {
        string text = File.ReadAllText(FindDockerfile());
        Assert.Contains("AS build", text, StringComparison.Ordinal);
        Assert.Contains("AS final", text, StringComparison.Ordinal);
        Assert.Contains("USER $APP_UID", text, StringComparison.Ordinal);
        Assert.Contains("11.0-resolute-chiseled", text, StringComparison.Ordinal);
        Assert.Contains("DOTNET_RUNNING_IN_CONTAINER=true", text, StringComparison.Ordinal);
        Assert.Contains("/health/live", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_runbook_says_when_to_capture_counters_before_trace()
    {
        string text = File.ReadAllText(Path.Combine(FindCapstone(), "runbook.md"));
        Assert.Contains("dotnet-counters", text, StringComparison.Ordinal);
        Assert.Contains("dotnet-trace", text, StringComparison.Ordinal);
        Assert.Contains("counters", text, StringComparison.OrdinalIgnoreCase);
    }

    private static string FindDockerfile()
    {
        return Path.Combine(FindCapstone(), "Dockerfile");
    }

    private static string FindCapstone()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string candidate = Path.Combine(dir.FullName, "capstone", "Dockerfile");
            if (File.Exists(candidate))
            {
                return Path.Combine(dir.FullName, "capstone");
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException("capstone directory was not found.");
    }
}
