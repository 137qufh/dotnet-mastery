namespace DotNetMastery.Chapter02;

public interface ICell
{
    int Value { get; }

    void Write(int value);
}

#pragma warning disable CA1815
public struct MutableCell : ICell
{
    public int Value { get; set; }

    public void Write(int value)
    {
        throw new NotImplementedException();
    }
}
#pragma warning restore CA1815

public readonly struct Pin : IEquatable<Pin>
{
    public Pin(int id)
    {
        throw new NotImplementedException();
    }

    public int Id { get; }

    public bool Equals(Pin other)
    {
        throw new NotImplementedException();
    }

    public override bool Equals(object? obj)
    {
        throw new NotImplementedException();
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    public static bool operator ==(Pin left, Pin right)
    {
        throw new NotImplementedException();
    }

    public static bool operator !=(Pin left, Pin right)
    {
        throw new NotImplementedException();
    }
}

public static class Boxes
{
    public static int UnboxInt(object value)
    {
        throw new NotImplementedException();
    }

    public static int BoxedStaysWhenLocalChanges(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int LocalStaysWhenBoxChanges(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int BoxFollowsInterfaceSet(int start, int next)
    {
        throw new NotImplementedException();
    }

#pragma warning disable CA1859 // The interface conversion is the box this drill exists to show.
    private static ICell AsCell(MutableCell cell)
    {
        throw new NotImplementedException();
    }
#pragma warning restore CA1859
}

public static class Pins
{
    public static bool Same(Pin left, Pin right)
    {
        throw new NotImplementedException();
    }
}
