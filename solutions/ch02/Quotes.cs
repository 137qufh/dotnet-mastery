namespace DotNetMastery.Chapter02;

public static class Quotes
{
    public static Outcome<Money> Quote(Quantity quantity, Money unitPrice)
    {
        if (unitPrice is null)
        {
            throw new ArgumentNullException(nameof(unitPrice));
        }

        if (quantity.Amount < 0)
        {
            return Outcomes.Fail<Money>("negative");
        }

        checked
        {
            int cents = unitPrice.Cents * quantity.Amount;
            return Outcomes.Ok(new Money(cents, unitPrice.Currency));
        }
    }

    public static Outcome<Money> Discount(Money price, Percent percent)
    {
        if (price is null)
        {
            throw new ArgumentNullException(nameof(price));
        }

        int off = percent.ApplyTo(price.Cents);
        checked
        {
            return Outcomes.Ok(new Money(price.Cents - off, price.Currency));
        }
    }
}
