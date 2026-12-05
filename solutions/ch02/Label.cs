namespace DotNetMastery.Chapter02;

public readonly struct Label : IEquatable<Label>, IComparable<Label>
{
    public Label(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Label is required.", nameof(text));
        }

        Text = trimmed;
    }

    public string Text { get; }

    public bool Equals(Label other)
    {
        return string.Equals(Text, other.Text, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return obj is Label other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Text.GetHashCode(StringComparison.Ordinal);
    }

    public int CompareTo(Label other)
    {
        return string.Compare(Text, other.Text, StringComparison.Ordinal);
    }

    public static bool operator ==(Label left, Label right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Label left, Label right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Label left, Label right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Label left, Label right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Label left, Label right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Label left, Label right)
    {
        return left.CompareTo(right) >= 0;
    }
}
