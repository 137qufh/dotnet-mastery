using System.Reflection;

namespace DotNetMastery.Chapter06;

public static class Members
{
    public static IReadOnlyList<string> DeclaredPublicInstanceMethods(Type type)
    {
        throw new NotImplementedException();
    }

    public static MethodInfo? NonPublicInstance(Type type, string name)
    {
        throw new NotImplementedException();
    }

    public static object? Invoke(object target, string name, params object?[] args)
    {
        throw new NotImplementedException();
    }
}
