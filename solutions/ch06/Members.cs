using System.Reflection;

namespace DotNetMastery.Chapter06;

public static class Members
{
    public static IReadOnlyList<string> DeclaredPublicInstanceMethods(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var names = new List<string>();
        foreach (MethodInfo method in type.GetMethods(flags))
        {
            if (method.IsSpecialName)
            {
                continue;
            }

            names.Add(method.Name);
        }

        names.Sort(StringComparer.Ordinal);
        return names;
    }

    public static MethodInfo? NonPublicInstance(Type type, string name)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentException.ThrowIfNullOrEmpty(name);
        return type.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
    }

    public static object? Invoke(object target, string name, params object?[] args)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentException.ThrowIfNullOrEmpty(name);
        MethodInfo? match = null;
        foreach (MethodInfo method in target.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!string.Equals(method.Name, name, StringComparison.Ordinal) || method.GetParameters().Length != args.Length)
            {
                continue;
            }

            if (match is not null)
            {
                throw new AmbiguousMatchException(name);
            }

            match = method;
        }

        if (match is null)
        {
            throw new MissingMethodException(target.GetType().FullName, name);
        }

        return match.Invoke(target, args);
    }
}
