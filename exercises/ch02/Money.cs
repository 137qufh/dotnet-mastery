namespace DotNetMastery.Chapter02;

public sealed record Money
{
    public Money(int cents, string currency)
    {
        throw new NotImplementedException();
    }

    public int Cents { get; }

    public string Currency { get; }

    public Money Add(Money other)
    {
        throw new NotImplementedException();
    }
}
