using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter09.Tests;

public class LimiterTests
{
    [Fact]
    public void Two_permits_then_the_window_must_move()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        var limiter = new ClockWindowLimiter(clock, permitLimit: 2, window: TimeSpan.FromMinutes(1));
        Assert.True(limiter.AttemptAcquire().IsAcquired);
        Assert.True(limiter.AttemptAcquire().IsAcquired);
        Assert.False(limiter.AttemptAcquire().IsAcquired);
        clock.Advance(TimeSpan.FromSeconds(59));
        Assert.False(limiter.AttemptAcquire().IsAcquired);
        clock.Advance(TimeSpan.FromSeconds(1));
        Assert.True(limiter.AttemptAcquire().IsAcquired);
    }

    [Fact]
    public async Task AcquireAsync_uses_the_same_window()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        var limiter = new ClockWindowLimiter(clock, permitLimit: 1, window: TimeSpan.FromMinutes(1));
        Assert.True((await limiter.AcquireAsync(1, TestContext.Current.CancellationToken)).IsAcquired);
        Assert.False((await limiter.AcquireAsync(1, TestContext.Current.CancellationToken)).IsAcquired);
    }

    [Fact]
    public void A_32_byte_key_passes_validation()
    {
        ValidateOptionsResult ok = new LimitValidation().Validate(null, new JournalLimits { SigningKey = JournalFactory.Key, MaxTitleLength = 80 });
        Assert.True(ok.Succeeded);
        ValidateOptionsResult shortKey = new LimitValidation().Validate(null, new JournalLimits { SigningKey = new string('k', 31), MaxTitleLength = 80 });
        Assert.False(shortKey.Succeeded);
    }

    [Fact]
    public void The_maximum_bounds_are_1_and_200()
    {
        var validation = new LimitValidation();
        Assert.True(validation.Validate(null, Limits(1)).Succeeded);
        Assert.True(validation.Validate(null, Limits(200)).Succeeded);
        Assert.False(validation.Validate(null, Limits(201)).Succeeded);
    }

    [Fact]
    public void Tokens_differ_by_subject()
    {
        string ada = JournalTokens.Create(JournalFactory.Key, "ada");
        string bea = JournalTokens.Create(JournalFactory.Key, "bea");
        Assert.NotEqual(ada, bea);
        Assert.Equal(2, ada.Count(character => character == '.'));
    }

    private static JournalLimits Limits(int max) => new() { MaxTitleLength = max, SigningKey = JournalFactory.Key };
}
