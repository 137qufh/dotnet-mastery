using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter11.Tests;

public class FlagTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData("false", false)]
    [InlineData("", false)]
    public void Cache_flag_is_true_only_for_the_word_true(string value, bool enabled)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Features:Cache"] = value })
            .Build();
        Assert.Equal(enabled, FeatureGate.Enabled(configuration, "Cache"));
    }

    [Fact]
    public void A_missing_flag_is_off()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        Assert.False(FeatureGate.Enabled(configuration, "Cache"));
    }

    [Fact]
    public void Aspire_does_not_choose_the_retry_numbers()
    {
        IReadOnlyList<string> lines = AspireBoundary.LocalComposition();
        Assert.Contains(lines, line => line.Contains("circuit-breaker: minimum 4 calls", StringComparison.Ordinal));
        Assert.Contains(lines, line => line.Contains("ActivitySource DotNetMastery.Chapter11", StringComparison.Ordinal));
    }

    [Fact]
    public void A_blank_flag_name_is_rejected()
    {
        IConfiguration configuration = new ConfigurationBuilder().Build();
        Assert.Throws<ArgumentException>(() => FeatureGate.Enabled(configuration, " "));
    }
}
