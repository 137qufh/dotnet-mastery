using Microsoft.Extensions.DependencyInjection;

namespace DotNetMastery.Chapter09.Tests;

public class ScopeTests
{
    [Fact]
    public void ValidateScopes_names_the_captive_pair()
    {
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
        {
            using ServiceProvider provider = ScopeCheck.Build(validateScopes: true);
            provider.GetRequiredService<CaptiveSingleton>();
        });
        Assert.Contains("Cannot consume scoped service 'DotNetMastery.Chapter09.RequestClock'", ex.Message, StringComparison.Ordinal);
        Assert.Contains("from singleton 'DotNetMastery.Chapter09.CaptiveSingleton'", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_validation_the_singleton_keeps_the_root_clock()
    {
        using ServiceProvider provider = ScopeCheck.Build(validateScopes: false);
        CaptiveSingleton singleton = provider.GetRequiredService<CaptiveSingleton>();
        using IServiceScope first = provider.CreateScope();
        using IServiceScope second = provider.CreateScope();
        Guid scoped = first.ServiceProvider.GetRequiredService<RequestClock>().Id;
        Guid other = second.ServiceProvider.GetRequiredService<RequestClock>().Id;
        Assert.NotEqual(scoped, other);
        Assert.NotEqual(scoped, singleton.Clock.Id);
        Assert.Equal(singleton.Clock.Id, provider.GetRequiredService<CaptiveSingleton>().Clock.Id);
    }
}
