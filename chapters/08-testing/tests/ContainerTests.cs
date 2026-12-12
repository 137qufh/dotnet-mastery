using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;

namespace DotNetMastery.Chapter08.Tests;

public class ContainerTests
{
    [Fact]
    public async Task Alpine_echoes_when_docker_is_available()
    {
        string? osType = await DockerOsType();
        Assert.SkipWhen(osType is null, "Docker is not available. This agent skips the container.");
        Assert.SkipWhen(
            !string.Equals(osType, "linux", StringComparison.Ordinal),
            $"Docker daemon OSType is {osType}, not linux. alpine:3.20 needs a Linux daemon. Windows CI runs Windows containers and skips.");

        await using var container = new ContainerBuilder("alpine:3.20")
            .WithCommand("sleep", "infinity")
            .Build();
        await container.StartAsync(TestContext.Current.CancellationToken);
        ExecResult result = await container.ExecAsync(["echo", "container-ok"], TestContext.Current.CancellationToken);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("container-ok", result.Stdout, StringComparison.Ordinal);
    }

    private static async Task<string?> DockerOsType()
    {
        try
        {
            IDockerEndpointAuthenticationConfiguration? endpoint = TestcontainersSettings.OS?.DockerEndpointAuthConfig;
            if (endpoint is null)
            {
                return null;
            }

            using DockerClient client = endpoint.GetDockerClientBuilder(Guid.NewGuid()).Build();
            SystemInfoResponse info = await client.System.GetSystemInfoAsync(TestContext.Current.CancellationToken);
            return info.OSType;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
