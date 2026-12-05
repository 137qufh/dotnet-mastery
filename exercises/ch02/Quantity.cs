namespace DotNetMastery.Chapter02;

public readonly struct Quantity : IEquatable<Quantity>, IComparable<Quantity>
{
    public Quantity(int amount, string unit)
    {
        throw new NotImplementedException();
    }

    public int Amount { get; }

    public string Unit { get; }

    public bool Equals(Quantity other)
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

    public static bool operator ==(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }

    public static bool operator !=(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }

    public int CompareTo(Quantity other)
    {
        throw new NotImplementedException();
    }

    public static bool operator <(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }

    public static bool operator >(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }

    public static bool operator <=(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }

    public static bool operator >=(Quantity left, Quantity right)
    {
        throw new NotImplementedException();
    }
}
