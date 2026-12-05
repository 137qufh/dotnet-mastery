using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter04;

public sealed class WeakCache
{
    private readonly ConditionalWeakTable<object, object> _entries = new();

    public void Set(object key, object value)
    {
        throw new NotImplementedException();
    }

    public bool TryGet(object key, out object? value)
    {
        throw new NotImplementedException();
    }
}
