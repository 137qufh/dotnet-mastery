namespace DotNetMastery.Chapter02;

public readonly struct Percent
{
    public Percent(int value)
    {
        throw new NotImplementedException();
    }

    public int Value { get; }

    public int ApplyTo(int whole)
    {
        throw new NotImplementedException();
    }

    public static Percent operator +(Percent left, Percent right)
    {
        throw new NotImplementedException();
    }

    public static explicit operator int(Percent percent)
    {
        throw new NotImplementedException();
    }
}
