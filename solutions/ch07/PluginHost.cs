using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

namespace DotNetMastery.Chapter07;

public sealed class UnloadedPlugin
{
    public UnloadedPlugin(int value, System.WeakReference context, string contextName)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(contextName);
        Value = value;
        Context = context;
        ContextName = contextName;
    }

    public int Value { get; }

    public System.WeakReference Context { get; }

    public string ContextName { get; }
}

public static class PluginHost
{
    public static UnloadedPlugin ExecuteAndUnload(byte[] assembly, string typeName, string methodName, int argument)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        if (assembly.Length == 0)
        {
            throw new ArgumentException("Assembly is empty.", nameof(assembly));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);
        ArgumentException.ThrowIfNullOrWhiteSpace(methodName);
        return ExecuteCore(assembly, typeName, methodName, argument);
    }

    // The locals that point at the collectible context must die before the caller collects.
    // Keeping them in this frame, then returning only a WeakReference, is what makes unload observable.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static UnloadedPlugin ExecuteCore(byte[] assembly, string typeName, string methodName, int argument)
    {
        string contextName = "plugin-" + Guid.NewGuid().ToString("N");
        var context = new AssemblyLoadContext(contextName, isCollectible: true);
        var weak = new WeakReference(context);
        try
        {
            using var stream = new MemoryStream(assembly, writable: false);
            Assembly loaded = context.LoadFromStream(stream);
            Type? type = loaded.GetType(typeName, throwOnError: false);
            if (type is null)
            {
                throw new InvalidOperationException($"Type '{typeName}' was not found.");
            }

            MethodInfo? method = type.GetMethod(
                methodName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly,
                null,
                [typeof(int)],
                null);
            if (method is null)
            {
                throw new InvalidOperationException($"Method '{methodName}' was not found.");
            }

            object? instance = method.IsStatic ? null : Activator.CreateInstance(type);
            object? result = method.Invoke(instance, [argument]);
            if (result is not int value)
            {
                throw new InvalidOperationException("Method did not return int.");
            }

            return new UnloadedPlugin(value, weak, contextName);
        }
        finally
        {
            context.Unload();
        }
    }
}
