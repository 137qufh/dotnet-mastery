using System.Diagnostics.CodeAnalysis;

namespace DotNetMastery.Chapter07;

public static class ProbeTarget
{
    public static int Add(int left, int right)
    {
        throw new NotImplementedException();
    }

    public static int Negate(int value)
    {
        throw new NotImplementedException();
    }
}

public static class ProbeCatalog
{
    public const string SwitchName = "DotNetMastery.Chapter07.ProbeReflection";

    [FeatureSwitchDefinition(SwitchName)]
    public static bool IsReflectionEnabled { get; } = true;

    public static string[] PublicMethodNames(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
    {
        throw new NotImplementedException();
    }

    public static string[] EnabledNames(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
    {
        throw new NotImplementedException();
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(ProbeTarget))]
    public static int KnownCount()
    {
        throw new NotImplementedException();
    }
}
