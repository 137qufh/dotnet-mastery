using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DotNetMastery.Chapter09.Tests;

public class OptionsTests
{
    [Fact]
    public async Task A_short_signing_key_fails_at_start()
    {
        OptionsValidationException ex = await StartRejected(
            "--Journal:SigningKey=short",
            "--Journal:MaxTitleLength=80",
            "--Journal:EventInterval=00:00:01");
        Assert.Contains("SigningKey must be at least 32 bytes.", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_zero_maximum_fails_at_start()
    {
        OptionsValidationException ex = await StartRejected(
            "--Journal:SigningKey=" + JournalFactory.Key,
            "--Journal:MaxTitleLength=0",
            "--Journal:EventInterval=00:00:01");
        Assert.Contains("MaxTitleLength must be 1..200.", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_negative_interval_fails_validation()
    {
        var validation = new LimitValidation();
        ValidateOptionsResult result = validation.Validate(null, new JournalLimits { SigningKey = JournalFactory.Key, EventInterval = TimeSpan.FromSeconds(-1) });
        Assert.False(result.Succeeded);
        Assert.Contains("EventInterval must not be negative.", result.FailureMessage, StringComparison.Ordinal);
    }

    [Fact]
    public void Monitor_sees_a_reloaded_maximum()
    {
        var data = new Dictionary<string, string?>
        {
            ["Journal:MaxTitleLength"] = "40",
            ["Journal:SigningKey"] = JournalFactory.Key,
            ["Journal:EventInterval"] = "00:00:01",
        };
        IConfigurationRoot config = new ConfigurationBuilder().AddInMemoryCollection(data).Build();
        var services = new ServiceCollection();
        services.Configure<JournalLimits>(config.GetSection("Journal"));
        using ServiceProvider provider = services.BuildServiceProvider();
        IOptionsMonitor<JournalLimits> monitor = provider.GetRequiredService<IOptionsMonitor<JournalLimits>>();
        Assert.Equal(40, monitor.CurrentValue.MaxTitleLength);
        config["Journal:MaxTitleLength"] = "12";
        config.Reload();
        Assert.Equal("12", config["Journal:MaxTitleLength"]);
        Assert.Equal(12, monitor.CurrentValue.MaxTitleLength);
    }

    private static async Task<OptionsValidationException> StartRejected(params string[] args)
    {
        // WebApplicationFactory.CreateClient goes through DeferredHost.StartAsync, which
        // reads IServiceProvider after Run's finally has disposed a failed host. That race
        // surfaces ObjectDisposedException and hides OptionsValidationException.
        WebApplication app = JournalApplication.Build(args);
        try
        {
            return await Assert.ThrowsAsync<OptionsValidationException>(() => app.StartAsync(TestContext.Current.CancellationToken));
        }
        finally
        {
            await app.DisposeAsync();
        }
    }
}
