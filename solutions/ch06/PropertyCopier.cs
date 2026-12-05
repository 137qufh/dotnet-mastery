using System.Linq.Expressions;
using System.Reflection;

namespace DotNetMastery.Chapter06;

public static class PropertyCopier
{
    public static void Copy<T>(T source, T destination)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        Cache<T>.Action(source, destination);
    }

    public static void CopyByReflection<T>(T source, T destination)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        foreach (PropertyInfo property in WritableProperties(typeof(T)))
        {
            property.SetValue(destination, property.GetValue(source));
        }
    }

    private static Action<T, T> Compile<T>()
        where T : class
    {
        ParameterExpression source = Expression.Parameter(typeof(T), "source");
        ParameterExpression destination = Expression.Parameter(typeof(T), "destination");
        var writes = new List<Expression>();
        foreach (PropertyInfo property in WritableProperties(typeof(T)))
        {
            writes.Add(Expression.Assign(Expression.Property(destination, property), Expression.Property(source, property)));
        }

        Expression body = writes.Count == 0 ? Expression.Empty() : Expression.Block(writes);
        return Expression.Lambda<Action<T, T>>(body, source, destination).Compile();
    }

    private static List<PropertyInfo> WritableProperties(Type type)
    {
        var properties = new List<PropertyInfo>();
        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.GetMethod is not { IsPublic: true })
            {
                continue;
            }

            if (property.SetMethod is not { IsPublic: true } setter || setter.IsStatic)
            {
                continue;
            }

            if (property.GetIndexParameters().Length != 0 || IsInitOnly(setter))
            {
                continue;
            }

            properties.Add(property);
        }

        return properties;
    }

    private static bool IsInitOnly(MethodInfo setter)
    {
        foreach (Type modifier in setter.ReturnParameter.GetRequiredCustomModifiers())
        {
            if (modifier.FullName == "System.Runtime.CompilerServices.IsExternalInit")
            {
                return true;
            }
        }

        return false;
    }

    private static class Cache<T>
        where T : class
    {
        public static readonly Action<T, T> Action = Compile<T>();
    }
}
