using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter04;

public sealed class WeakCache
{
    private readonly ConditionalWeakTable<object, object> _entries = new();

    public void Set(object key, object value)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        _entries.Remove(key);
        _entries.Add(key, value);
    }

    public bool TryGet(object key, out object? value)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (_entries.TryGetValue(key, out object? found))
        {
            value = found;
            return true;
        }

        value = null;
        return false;
    }
}
