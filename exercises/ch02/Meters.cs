namespace DotNetMastery.Chapter02;

public readonly struct Meters
{
    public Meters(int value)
    {
        throw new NotImplementedException();
    }

    public int Value { get; }

    public static Meters operator +(Meters left, Meters right)
    {
        throw new NotImplementedException();
    }

    public static explicit operator int(Meters meters)
    {
        throw new NotImplementedException();
    }
}
