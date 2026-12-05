using System.Reflection;

namespace DotNetMastery.Chapter06;

public static class AttributeReader
{
    public static string? InheritedName(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type.GetCustomAttribute<AuditDescribeAttribute>(inherit: true)?.Name;
    }

    public static string? DeclaredName(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type.GetCustomAttribute<AuditDescribeAttribute>(inherit: false)?.Name;
    }

    public static IReadOnlyList<string> DescribedProperties(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        var names = new List<string>();
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        foreach (PropertyInfo property in type.GetProperties(flags))
        {
            AuditDescribeAttribute? attribute = property.GetCustomAttribute<AuditDescribeAttribute>(inherit: true);
            if (attribute is not null)
            {
                names.Add(property.Name + "=" + attribute.Name);
            }
        }

        names.Sort(StringComparer.Ordinal);
        return names;
    }
}
