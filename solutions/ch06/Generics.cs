namespace DotNetMastery.Chapter06;

public static class Generics
{
    public static bool IsDefinition(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return type.IsGenericTypeDefinition;
    }

    public static Type Close(Type definition, params Type[] typeArguments)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(typeArguments);
        if (!definition.IsGenericTypeDefinition)
        {
            throw new ArgumentException("The type must be an open generic definition.", nameof(definition));
        }

        if (typeArguments.Length != definition.GetGenericArguments().Length)
        {
            throw new ArgumentException("The argument count does not match the definition.", nameof(typeArguments));
        }

        for (int i = 0; i < typeArguments.Length; i++)
        {
            ArgumentNullException.ThrowIfNull(typeArguments[i]);
        }

        return definition.MakeGenericType(typeArguments);
    }
}
