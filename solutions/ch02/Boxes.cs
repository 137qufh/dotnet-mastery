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
        Value = value;
    }
}
#pragma warning restore CA1815

public readonly struct Pin : IEquatable<Pin>
{
    public Pin(int id)
    {
        Id = id;
    }

    public int Id { get; }

    public bool Equals(Pin other)
    {
        return Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is Pin other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Id;
    }

    public static bool operator ==(Pin left, Pin right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Pin left, Pin right)
    {
        return !left.Equals(right);
    }
}

public static class Boxes
{
    public static int UnboxInt(object value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return (int)value;
    }

    public static int BoxedStaysWhenLocalChanges(int start, int next)
    {
        var cell = new MutableCell { Value = start };
        ICell boxed = AsCell(cell);
        cell.Write(next);
        return boxed.Value;
    }

    public static int LocalStaysWhenBoxChanges(int start, int next)
    {
        var cell = new MutableCell { Value = start };
        ICell boxed = AsCell(cell);
        boxed.Write(next);
        return cell.Value;
    }

    public static int BoxFollowsInterfaceSet(int start, int next)
    {
        var cell = new MutableCell { Value = start };
        ICell boxed = AsCell(cell);
        boxed.Write(next);
        return boxed.Value;
    }

#pragma warning disable CA1859 // The interface conversion is the box this drill exists to show.
    private static ICell AsCell(MutableCell cell)
    {
        return cell;
    }
#pragma warning restore CA1859
}

public static class Pins
{
    public static bool Same(Pin left, Pin right)
    {
        return EqualityComparer<Pin>.Default.Equals(left, right);
    }
}
