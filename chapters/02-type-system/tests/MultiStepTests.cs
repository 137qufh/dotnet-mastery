namespace DotNetMastery.Chapter02.Tests;

public class MultiStepTests
{
    [Fact]
    public void Checkout_adds_one_currency_and_rejects_a_mix()
    {
        Outcome<Money> total = Checkout.Total([new Money(100, "CNY"), new Money(40, " CNY ")]);
        Assert.True(Outcomes.TryGet(total, out Money? money));
        Assert.Equal(new Money(140, "CNY"), money);

        Outcome<Money> one = Checkout.Total([new Money(-5, "CNY")]);
        Assert.True(Outcomes.TryGet(one, out money));
        Assert.Equal(new Money(-5, "CNY"), money);

        Assert.Equal("err:empty", Outcomes.Describe(Checkout.Total([])));
        Assert.Equal("err:currency", Outcomes.Describe(Checkout.Total([new Money(int.MaxValue, "CNY"), new Money(1, "USD")])));
        Assert.Equal("err:currency", Outcomes.Describe(Checkout.Total([new Money(1, "CNY"), new Money(1, "cny")])));
        Assert.Throws<OverflowException>(() => Checkout.Total([new Money(int.MaxValue, "CNY"), new Money(1, "CNY")]));
        Assert.Throws<OverflowException>(() => Checkout.Total([new Money(int.MinValue, "CNY"), new Money(-1, "CNY")]));
        Assert.Throws<ArgumentNullException>(() => Checkout.Total(null!));
        Assert.Throws<ArgumentNullException>(() => Checkout.Total([new Money(1, "CNY"), null!]));
    }

    [Fact]
    public void Quote_multiplies_count_by_unit_price()
    {
        Outcome<Money> quote = Quotes.Quote(new Quantity(2, " kg "), new Money(150, " CNY "));
        Assert.True(Outcomes.TryGet(quote, out Money? money));
        Assert.Equal(new Money(300, "CNY"), money);
        Assert.Equal(new Money(0, "CNY"), Outcomes.Match(Quotes.Quote(new Quantity(0, "kg"), new Money(150, "CNY")), value => value, _ => new Money(1, "USD")));
        Assert.Equal("err:negative", Outcomes.Describe(Quotes.Quote(new Quantity(-1, "kg"), new Money(150, "CNY"))));
        Assert.Throws<OverflowException>(() => Quotes.Quote(new Quantity(2, "kg"), new Money(int.MaxValue, "CNY")));
        Assert.Throws<ArgumentNullException>(() => Quotes.Quote(new Quantity(1, "kg"), null!));
    }

    [Fact]
    public void Discount_subtracts_a_truncated_percent()
    {
        var price = new Money(200, "CNY");
        Assert.Equal(new Money(170, "CNY"), Outcomes.Match(Quotes.Discount(price, new Percent(15)), value => value, _ => new Money(0, "CNY")));
        Assert.Equal(200, price.Cents);
        Assert.Equal(new Money(9, "CNY"), Outcomes.Match(Quotes.Discount(new Money(10, "CNY"), new Percent(15)), value => value, _ => new Money(0, "CNY")));
        Assert.Equal(new Money(10, "CNY"), Outcomes.Match(Quotes.Discount(new Money(10, "CNY"), new Percent(0)), value => value, _ => new Money(0, "CNY")));
        Assert.Equal(new Money(0, "CNY"), Outcomes.Match(Quotes.Discount(new Money(10, "CNY"), new Percent(100)), value => value, _ => new Money(1, "CNY")));
        Assert.Equal(new Money(-50, "CNY"), Outcomes.Match(Quotes.Discount(new Money(-100, "CNY"), new Percent(50)), value => value, _ => new Money(0, "CNY")));
        Assert.Throws<ArgumentNullException>(() => Quotes.Discount(null!, new Percent(10)));
    }

    [Fact]
    public void Access_policy_requires_write_after_the_entry_is_valid()
    {
        Assert.Equal("accepted:fix parser:2", EntryRules.Describe(AccessPolicy.Decide(" fix parser ", ["bug", "修复"], AccessRight.Read | AccessRight.Write)));
        Assert.Equal("rejected:missing-write", EntryRules.Describe(AccessPolicy.Decide("title", ["bug"], AccessRight.Read)));
        Assert.Equal("rejected:missing-write", EntryRules.Describe(AccessPolicy.Decide("title", ["bug"], AccessRight.None)));
        Assert.Equal("rejected:blank-title", EntryRules.Describe(AccessPolicy.Decide("  ", ["bug"], AccessRight.Write)));
        Assert.Equal("rejected:blank-title", EntryRules.Describe(AccessPolicy.Decide("  ", ["bug"], AccessRight.Read)));
        Assert.Equal("rejected:duplicate-tag", EntryRules.Describe(AccessPolicy.Decide("title", ["A", "A"], AccessRight.Write)));
        Assert.Equal("accepted:title:2", EntryRules.Describe(AccessPolicy.Decide("title", ["A", "a"], AccessRight.Write)));
        Assert.Throws<ArgumentNullException>(() => AccessPolicy.Decide(null, ["bug"], AccessRight.Write));
        Assert.Throws<ArgumentNullException>(() => AccessPolicy.Decide("title", null, AccessRight.Write));
    }
}
