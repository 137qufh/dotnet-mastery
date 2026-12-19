using NetArchTest.Rules;

namespace DotNetMastery.Chapter11.Tests;

public class ArchitectureTests
{
    [Fact]
    public void The_domain_does_not_depend_on_the_application_or_the_infrastructure()
    {
        NetArchTest.Rules.TestResult result = Types.InAssembly(typeof(JournalEntry).Assembly)
            .That()
            .ResideInNamespace("DotNetMastery.Chapter11.Domain")
            .ShouldNot()
            .HaveDependencyOnAny("DotNetMastery.Chapter11.Application", "DotNetMastery.Chapter11.Infrastructure")
            .GetResult();
        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void The_application_does_not_depend_on_the_infrastructure()
    {
        NetArchTest.Rules.TestResult result = Types.InAssembly(typeof(JournalEntry).Assembly)
            .That()
            .ResideInNamespace("DotNetMastery.Chapter11.Application")
            .ShouldNot()
            .HaveDependencyOn("DotNetMastery.Chapter11.Infrastructure")
            .GetResult();
        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void The_infrastructure_may_use_the_store_port()
    {
        NetArchTest.Rules.TestResult result = Types.InAssembly(typeof(JournalEntry).Assembly)
            .That()
            .ResideInNamespace("DotNetMastery.Chapter11.Infrastructure")
            .Should()
            .HaveDependencyOn("DotNetMastery.Chapter11.Application")
            .GetResult();
        Assert.True(result.IsSuccessful);
    }
}
