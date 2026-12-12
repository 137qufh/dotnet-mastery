namespace DotNetMastery.Chapter07;

public sealed class UnloadedPlugin
{
    public UnloadedPlugin(int value, System.WeakReference context, string contextName)
    {
        throw new NotImplementedException();
    }

    public int Value { get; }

    public System.WeakReference Context { get; }

    public string ContextName { get; }
}

public static class PluginHost
{
    public static UnloadedPlugin ExecuteAndUnload(byte[] assembly, string typeName, string methodName, int argument)
    {
        throw new NotImplementedException();
    }
}
