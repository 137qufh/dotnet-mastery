using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Testcontainers.PostgreSql;

namespace DotNetMastery.Chapter10.Tests;

public class PostgresTests
{
    [Fact]
    public async Task Postgres_has_a_sequence_sqlite_rejects()
    {
        string? osType = await DockerOsType();
        Assert.SkipWhen(osType is null, "Docker is not available. This agent skips the container.");
        Assert.SkipWhen(
            !string.Equals(osType, "linux", StringComparison.Ordinal),
            $"Docker daemon OSType is {osType}, not linux. postgres:16 needs a Linux daemon. Windows CI runs Windows containers and skips.");

        await using PostgreSqlContainer container = new PostgreSqlBuilder("postgres:16-alpine").Build();
        await container.StartAsync(TestContext.Current.CancellationToken);
        ExecResult created = await container.ExecAsync(["psql", "-U", "postgres", "-d", "postgres", "-v", "ON_ERROR_STOP=1", "-c", "CREATE SEQUENCE entry_seq;"], TestContext.Current.CancellationToken);
        ExecResult next = await container.ExecAsync(["psql", "-U", "postgres", "-d", "postgres", "-v", "ON_ERROR_STOP=1", "-c", "SELECT nextval('entry_seq');"], TestContext.Current.CancellationToken);
        Assert.Equal(0, created.ExitCode);
        Assert.Equal(0, next.ExitCode);
        Assert.Contains("1", next.Stdout, StringComparison.Ordinal);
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
