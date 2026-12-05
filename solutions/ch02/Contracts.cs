namespace DotNetMastery.Chapter02;

public interface INamed
{
    string Name();

    string Extra()
    {
        return Name() + "!";
    }
}

public sealed class LogName : INamed
{
    private readonly string _name;

    public LogName(string name)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        string trimmed = name.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        _name = trimmed;
    }

    public string Name()
    {
        return _name;
    }
}

public interface IHidden
{
    int Code();
}

public sealed class Ticket : IHidden
{
    private readonly int _code;

    public Ticket(int code)
    {
        _code = code;
    }

    int IHidden.Code()
    {
        return _code;
    }
}

public static class Contracts
{
    public static bool WidenIsSameInstance(string[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        // IEnumerable<out T> lets the same array be read as objects. No copy.
        IEnumerable<object> wide = values;
        return ReferenceEquals(values, wide);
    }

    public static int CompareForward(IComparer<object> comparer, string left, string right)
    {
        if (comparer is null)
        {
            throw new ArgumentNullException(nameof(comparer));
        }

        // IComparer<in T>: a comparer of object can compare strings.
        IComparer<string> narrowed = comparer;
        return narrowed.Compare(left, right);
    }
}
