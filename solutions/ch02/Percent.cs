namespace DotNetMastery.Chapter02;

public readonly struct Percent
{
    public Percent(int value)
    {
        if (value < 0 || value > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        Value = value;
    }

    public int Value { get; }

    public int ApplyTo(int whole)
    {
        checked
        {
            return whole * Value / 100;
        }
    }

    public static Percent operator +(Percent left, Percent right)
    {
        int sum = checked(left.Value + right.Value);
        if (sum > 100)
        {
            throw new OverflowException();
        }

        return new Percent(sum);
    }

    public static explicit operator int(Percent percent)
    {
        return percent.Value;
    }
}
