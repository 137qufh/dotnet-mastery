using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace DotNetMastery.Chapter07;

public static class ProbeTarget
{
    public static int Add(int left, int right) => left + right;

    public static int Negate(int value) => -value;
}

public static class ProbeCatalog
{
    public const string SwitchName = "DotNetMastery.Chapter07.ProbeReflection";

    [FeatureSwitchDefinition(SwitchName)]
    public static bool IsReflectionEnabled =>
        !AppContext.TryGetSwitch(SwitchName, out bool enabled) || enabled;

    public static string[] PublicMethodNames(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName)
            .Select(method => method.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    public static string[] EnabledNames(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
    {
        if (!IsReflectionEnabled)
        {
            return [];
        }

        return PublicMethodNames(type);
    }

    [DynamicDependency(DynamicallyAccessedMemberTypes.PublicMethods, typeof(ProbeTarget))]
    public static int KnownCount() => PublicMethodNames(typeof(ProbeTarget)).Length;
}
