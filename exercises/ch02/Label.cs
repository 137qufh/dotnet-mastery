namespace DotNetMastery.Chapter02;

public readonly struct Label : IEquatable<Label>, IComparable<Label>
{
    public Label(string text)
    {
        throw new NotImplementedException();
    }

    public string Text { get; }

    public bool Equals(Label other)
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

    public int CompareTo(Label other)
    {
        throw new NotImplementedException();
    }

    public static bool operator ==(Label left, Label right)
    {
        throw new NotImplementedException();
    }

    public static bool operator !=(Label left, Label right)
    {
        throw new NotImplementedException();
    }

    public static bool operator <(Label left, Label right)
    {
        throw new NotImplementedException();
    }

    public static bool operator >(Label left, Label right)
    {
        throw new NotImplementedException();
    }

    public static bool operator <=(Label left, Label right)
    {
        throw new NotImplementedException();
    }

    public static bool operator >=(Label left, Label right)
    {
        throw new NotImplementedException();
    }
}
