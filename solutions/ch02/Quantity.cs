namespace DotNetMastery.Chapter02;

public readonly struct Quantity : IEquatable<Quantity>, IComparable<Quantity>
{
    public Quantity(int amount, string unit)
    {
        if (unit is null)
        {
            throw new ArgumentNullException(nameof(unit));
        }

        string trimmed = unit.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Unit is required.", nameof(unit));
        }

        Amount = amount;
        Unit = trimmed;
    }

    public int Amount { get; }

    public string Unit { get; }

    public bool Equals(Quantity other)
    {
        return Amount == other.Amount && string.Equals(Unit, other.Unit, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return obj is Quantity other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Unit);
    }

    public static bool operator ==(Quantity left, Quantity right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Quantity left, Quantity right)
    {
        return !left.Equals(right);
    }

    public int CompareTo(Quantity other)
    {
        // Unit first, then amount. This clusters equal units; it does not convert them.
        int unit = string.Compare(Unit, other.Unit, StringComparison.Ordinal);
        if (unit != 0)
        {
            return unit;
        }

        return Amount.CompareTo(other.Amount);
    }

    public static bool operator <(Quantity left, Quantity right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Quantity left, Quantity right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Quantity left, Quantity right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Quantity left, Quantity right)
    {
        return left.CompareTo(right) >= 0;
    }
}
