using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter12.Tests;

public class ConfigTests
{
    [Fact]
    public void Environment_overrides_the_file_value()
    {
        IConfiguration configuration = ConfigLayers.Build(
            new Dictionary<string, string?> { ["Journal:Title"] = "file" },
            new Dictionary<string, string?> { ["Journal:Title"] = "env" });
        Assert.Equal("env", ConfigLayers.Read(configuration, "Journal:Title"));
    }

    [Fact]
    public void A_missing_key_is_null()
    {
        IConfiguration configuration = ConfigLayers.Build(new Dictionary<string, string?>(), new Dictionary<string, string?>());
        Assert.Null(ConfigLayers.Read(configuration, "Journal:Title"));
    }

    [Fact]
    public void A_committed_password_is_rejected()
    {
        Assert.Throws<InvalidOperationException>(() => SecretGuard.RejectCommittedSecret("Password=hunter2"));
    }

    [Fact]
    public void Ordinary_text_is_accepted()
    {
        SecretGuard.RejectCommittedSecret("Journal:Title=ship");
    }

    [Fact]
    public void Read_rejects_a_blank_key()
    {
        IConfiguration configuration = ConfigLayers.Build(new Dictionary<string, string?>(), new Dictionary<string, string?>());
        Assert.Throws<ArgumentException>(() => ConfigLayers.Read(configuration, " "));
    }

    [Fact]
    public void File_value_is_used_when_the_environment_omits_the_key()
    {
        IConfiguration configuration = ConfigLayers.Build(
            new Dictionary<string, string?> { ["Journal:Title"] = "file" },
            new Dictionary<string, string?>());
        Assert.Equal("file", ConfigLayers.Read(configuration, "Journal:Title"));
    }

    [Fact]
    public void A_committed_token_is_rejected()
    {
        Assert.Throws<InvalidOperationException>(() => SecretGuard.RejectCommittedSecret("TOKEN=abc"));
    }

    [Fact]
    public void Reject_rejects_null_text()
    {
        Assert.Throws<ArgumentNullException>(() => SecretGuard.RejectCommittedSecret(null!));
    }

    [Fact]
    public void Build_rejects_a_null_file()
    {
        Assert.Throws<ArgumentNullException>(() => ConfigLayers.Build(null!, new Dictionary<string, string?>()));
    }

    [Theory]
    [InlineData("Journal:Owner", "ada")]
    [InlineData("Journal:Title", "ship")]
    [InlineData("Journal:Tag", "work")]
    public void Environment_values_round_trip(string key, string value)
    {
        IConfiguration configuration = ConfigLayers.Build(
            new Dictionary<string, string?>(),
            new Dictionary<string, string?> { [key] = value });
        Assert.Equal(value, ConfigLayers.Read(configuration, key));
    }

    [Theory]
    [InlineData("Journal:A", "1", "2")]
    [InlineData("Journal:B", "file", "env")]
    [InlineData("Journal:C", "old", "new")]
    public void Environment_wins_for_each_key(string key, string file, string environment)
    {
        IConfiguration configuration = ConfigLayers.Build(
            new Dictionary<string, string?> { [key] = file },
            new Dictionary<string, string?> { [key] = environment });
        Assert.Equal(environment, ConfigLayers.Read(configuration, key));
    }

    [Fact]
    public void Build_rejects_a_null_environment()
    {
        Assert.Throws<ArgumentNullException>(() => ConfigLayers.Build(new Dictionary<string, string?>(), null!));
    }

    [Fact]
    public void Read_rejects_a_null_configuration()
    {
        Assert.Throws<ArgumentNullException>(() => ConfigLayers.Read(null!, "Journal:Title"));
    }

    [Theory]
    [InlineData("Journal:One", "a")]
    [InlineData("Journal:Two", "b")]
    [InlineData("Journal:Three", "c")]
    [InlineData("Journal:Four", "d")]
    public void File_values_round_trip_when_environment_is_empty(string key, string value)
    {
        IConfiguration configuration = ConfigLayers.Build(
            new Dictionary<string, string?> { [key] = value },
            new Dictionary<string, string?>());
        Assert.Equal(value, ConfigLayers.Read(configuration, key));
    }

    [Fact]
    public void Password_check_is_case_insensitive()
    {
        Assert.Throws<InvalidOperationException>(() => SecretGuard.RejectCommittedSecret("password=x"));
    }
}
