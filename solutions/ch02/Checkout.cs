namespace DotNetMastery.Chapter02;

public static class Checkout
{
    public static Outcome<Money> Total(Money[] lines)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        if (lines.Length == 0)
        {
            return Outcomes.Fail<Money>("empty");
        }

        if (lines[0] is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        string currency = lines[0].Currency;
        int cents = 0;
        checked
        {
            for (int i = 0; i < lines.Length; i++)
            {
                Money line = lines[i];
                if (line is null)
                {
                    throw new ArgumentNullException(nameof(lines));
                }

                if (!string.Equals(line.Currency, currency, StringComparison.Ordinal))
                {
                    return Outcomes.Fail<Money>("currency");
                }

                cents += line.Cents;
            }
        }

        return Outcomes.Ok(new Money(cents, currency));
    }
}
