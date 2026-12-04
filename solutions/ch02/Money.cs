namespace DotNetMastery.Chapter02;

public sealed record Money
{
    public Money(int cents, string currency)
    {
        if (currency is null)
        {
            throw new ArgumentNullException(nameof(currency));
        }

        string trimmed = currency.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        Cents = cents;
        Currency = trimmed;
    }

    public int Cents { get; }

    public string Currency { get; }

    public Money Add(Money other)
    {
        if (other is null)
        {
            throw new ArgumentNullException(nameof(other));
        }

        if (!string.Equals(Currency, other.Currency, StringComparison.Ordinal))
        {
            throw new ArgumentException("Currencies differ.", nameof(other));
        }

        checked
        {
            return new Money(Cents + other.Cents, Currency);
        }
    }
}
