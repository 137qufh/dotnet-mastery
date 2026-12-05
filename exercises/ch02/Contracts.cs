namespace DotNetMastery.Chapter02;

public interface INamed
{
    string Name();

    string Extra()
    {
        throw new NotImplementedException();
    }
}

public sealed class LogName : INamed
{
    public LogName(string name)
    {
        throw new NotImplementedException();
    }

    public string Name()
    {
        throw new NotImplementedException();
    }
}

public interface IHidden
{
    int Code();
}

public sealed class Ticket : IHidden
{
    public Ticket(int code)
    {
        throw new NotImplementedException();
    }

    int IHidden.Code()
    {
        throw new NotImplementedException();
    }
}

public static class Contracts
{
    public static bool WidenIsSameInstance(string[] values)
    {
        throw new NotImplementedException();
    }

    public static int CompareForward(IComparer<object> comparer, string left, string right)
    {
        throw new NotImplementedException();
    }
}
