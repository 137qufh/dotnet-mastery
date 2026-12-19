namespace DotNetMastery.Chapter12.Tests;

public class SecurityTests
{
    [Fact]
    public void A_trusted_proxy_supplies_the_client_address()
    {
        string client = ForwardedClient.Resolve("10.0.0.2", "203.0.113.9, 10.0.0.2", new HashSet<string>(StringComparer.Ordinal) { "10.0.0.2" });
        Assert.Equal("203.0.113.9", client);
    }

    [Fact]
    public void An_untrusted_hop_cannot_spoof_the_client()
    {
        string client = ForwardedClient.Resolve("198.51.100.4", "203.0.113.9", new HashSet<string>(StringComparer.Ordinal) { "10.0.0.2" });
        Assert.Equal("198.51.100.4", client);
    }

    [Fact]
    public void A_missing_forwarded_header_keeps_the_remote_address()
    {
        string client = ForwardedClient.Resolve("10.0.0.2", null, new HashSet<string>(StringComparer.Ordinal) { "10.0.0.2" });
        Assert.Equal("10.0.0.2", client);
    }

    [Fact]
    public void The_audit_command_asks_for_vulnerable_packages()
    {
        Assert.Equal("dotnet package list --vulnerable --include-transitive", AuditNotes.VulnerableCommand());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Resolve_rejects_a_blank_remote_address(string remote)
    {
        Assert.Throws<ArgumentException>(() => ForwardedClient.Resolve(remote, "203.0.113.9", new HashSet<string>(StringComparer.Ordinal)));
    }

    [Fact]
    public void Resolve_rejects_a_null_trust_set()
    {
        Assert.Throws<ArgumentNullException>(() => ForwardedClient.Resolve("10.0.0.2", "203.0.113.9", null!));
    }

    [Fact]
    public void A_blank_forwarded_header_keeps_the_proxy_address()
    {
        string client = ForwardedClient.Resolve("10.0.0.2", "  ", new HashSet<string>(StringComparer.Ordinal) { "10.0.0.2" });
        Assert.Equal("10.0.0.2", client);
    }

    [Theory]
    [InlineData("203.0.113.1")]
    [InlineData("203.0.113.2")]
    [InlineData("203.0.113.3")]
    public void The_first_forwarded_address_is_the_client(string clientAddress)
    {
        string client = ForwardedClient.Resolve("10.0.0.8", clientAddress + ", 10.0.0.8", new HashSet<string>(StringComparer.Ordinal) { "10.0.0.8" });
        Assert.Equal(clientAddress, client);
    }

    [Theory]
    [InlineData("10.0.0.1")]
    [InlineData("10.0.0.2")]
    [InlineData("10.0.0.3")]
    public void Untrusted_addresses_ignore_forwarded_headers(string remote)
    {
        string client = ForwardedClient.Resolve(remote, "203.0.113.9", new HashSet<string>(StringComparer.Ordinal) { "192.0.2.1" });
        Assert.Equal(remote, client);
    }

    [Theory]
    [InlineData("192.0.2.10")]
    [InlineData("192.0.2.11")]
    public void Trusted_proxy_without_header_returns_itself(string remote)
    {
        string client = ForwardedClient.Resolve(remote, null, new HashSet<string>(StringComparer.Ordinal) { remote });
        Assert.Equal(remote, client);
    }
}
