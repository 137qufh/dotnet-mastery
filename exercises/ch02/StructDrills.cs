namespace DotNetMastery.Chapter02;

public struct Counter
{
#pragma warning disable CA1051
    public int Value;
#pragma warning restore CA1051

    public void Increment()
    {
        throw new NotImplementedException();
    }
}

public readonly struct ReadonlyCounterBox
{
    public ReadonlyCounterBox(int start)
    {
        throw new NotImplementedException();
    }

    public int ValueAfterCallingIncrement()
    {
        throw new NotImplementedException();
    }
}
