namespace DotNetMastery.Chapter02;

public readonly struct Meters
{
    public Meters(int value)
    {
        Value = value;
    }

    public int Value { get; }

    public static Meters operator +(Meters left, Meters right)
    {
        checked
        {
            return new Meters(left.Value + right.Value);
        }
    }

    public static explicit operator int(Meters meters)
    {
        return meters.Value;
    }
}
