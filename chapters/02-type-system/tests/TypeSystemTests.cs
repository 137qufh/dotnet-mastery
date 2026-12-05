using System.Numerics;

namespace DotNetMastery.Chapter02.Tests;

public class TypeSystemTests
{
    [Fact]
    public void Readonly_field_call_does_not_mutate_the_struct()
    {
        var box = new ReadonlyCounterBox(1);
        Assert.Equal(1, box.ValueAfterCallingIncrement());
        Assert.Equal(1, box.ValueAfterCallingIncrement());
    }

    [Fact]
    public void Span_sum_reads_the_slice()
    {
        int[] values = [1, 2, 3, 4];
        Assert.Equal(9, SpanSums.Sum(values.AsSpan(1, 3)));
        Assert.Equal(0, SpanSums.Sum([]));
    }

    [Fact]
    public void Rectangle_area_uses_checked_multiplication()
    {
        Shape shape = new Rectangle(3, 4);
        Assert.Equal(12, shape.Area());
        Assert.Throws<ArgumentOutOfRangeException>(() => new Rectangle(0, 1));
        Assert.Throws<OverflowException>(() => new Rectangle(int.MaxValue, 2).Area());
    }

    [Fact]
    public void Money_adds_only_the_same_currency_and_compares_by_value()
    {
        var left = new Money(100, " CNY ");
        var right = new Money(50, "CNY");
        Money sum = left.Add(right);
        Assert.Equal(150, sum.Cents);
        Assert.Equal("CNY", sum.Currency);
        Assert.Equal(new Money(150, "CNY"), sum);
        Assert.Throws<ArgumentException>(() => left.Add(new Money(1, "USD")));
        Assert.Throws<OverflowException>(() => new Money(int.MaxValue, "CNY").Add(new Money(1, "CNY")));
        Assert.Throws<ArgumentNullException>(() => new Money(1, null!));
        Assert.Throws<ArgumentException>(() => new Money(1, "  "));
    }

    [Fact]
    public void Generics_respect_variance_direction()
    {
        Assert.Equal("b", Generics.MaxOf("a", "b"));
        Assert.Equal(3, Generics.MaxOf(3, 1));
        IEnumerable<object> objects = Generics.AsObjects(["a", "b"]);
        Assert.Equal("a", objects.First());
        IComparer<string> comparer = Generics.AsStringComparer(Comparer<object>.Default);
        Assert.True(comparer.Compare("a", "b") < 0);
        Assert.Throws<ArgumentNullException>(() => Generics.MaxOf<string>(null!, "a"));
    }

    [Fact]
    public void Number_stats_are_generic_and_truncating()
    {
        Assert.Equal(7, NumberStats.Sum([1, 2, 4]));
        Assert.Equal(1, NumberStats.Min([3, 1, 2]));
        Assert.Equal(4, NumberStats.Max([3, 1, 4]));
        Assert.Equal(2, NumberStats.MeanTruncating([1, 2, 4]));
        Assert.Equal(2.0, NumberStats.MeanTruncating([1.0, 2.0, 3.0]));
        Assert.Throws<ArgumentException>(() => NumberStats.Sum(Array.Empty<int>()));
        Assert.Throws<ArgumentNullException>(() => NumberStats.Max<int>(null!));
    }

    [Fact]
    public void Quantity_equality_is_ordinal_and_dictionary_stable()
    {
        var left = new Quantity(2, " kg ");
        var right = new Quantity(2, "kg");
        Assert.True(left == right);
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
        Assert.False(left.Equals(new Quantity(2, "g")));
        var map = new Dictionary<Quantity, string> { [left] = "mass" };
        Assert.Equal("mass", map[right]);
        Assert.Throws<ArgumentNullException>(() => new Quantity(1, null!));
        Assert.Throws<ArgumentException>(() => new Quantity(1, "  "));
        Assert.False(new Quantity(2, "kg") == new Quantity(2, "KG"));
        Quantity copy = left;
        Assert.Equal(2, copy.Amount);
    }

    [Fact]
    public void EqualityComparer_allocates_less_than_boxing_equals()
    {
        var left = new Quantity(1, "m");
        var right = new Quantity(1, "m");
        _ = EqualityComparer<Quantity>.Default.Equals(left, right);
        _ = ((object)left).Equals(right);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = EqualityComparer<Quantity>.Default.Equals(left, right);
        }

        long afterComparer = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = ((object)left).Equals(right);
        }

        long afterBox = GC.GetAllocatedBytesForCurrentThread();
        Assert.True(afterBox - afterComparer > afterComparer - start);
    }

    [Fact]
    public void AccessRights_use_bits_not_HasFlag()
    {
        AccessRight value = AccessRights.Grant(AccessRight.Read, AccessRight.Write);
        Assert.True(AccessRights.Has(value, AccessRight.Read));
        Assert.True(AccessRights.Has(value, AccessRight.Read | AccessRight.Write));
        Assert.False(AccessRights.Has(value, AccessRight.Execute));
        Assert.False(AccessRights.Has(value, AccessRight.None));
        Assert.Equal(AccessRight.Read, AccessRights.Revoke(value, AccessRight.Write));
    }

    [Fact]
    public void TryPick_rejects_blank_and_annotates_the_success_path()
    {
        Assert.False(NullFlow.TryPick(null, out string? picked));
        Assert.Null(picked);
        Assert.False(NullFlow.TryPick("   ", out picked));
        Assert.True(NullFlow.TryPick("  ok  ", out picked));
        Assert.Equal("ok", picked);
    }

    [Theory]
    [InlineData(0, 0, "origin")]
    [InlineData(0, 3, "y-axis")]
    [InlineData(-2, 0, "x-axis")]
    [InlineData(1, 2, "q1")]
    [InlineData(-1, 2, "q2")]
    [InlineData(-1, -2, "q3")]
    [InlineData(1, -2, "q4")]
    public void DescribePoint_uses_relational_patterns(int x, int y, string expected)
    {
        Assert.Equal(expected, Matchers.DescribePoint(x, y));
    }

    [Fact]
    public void ShapeOf_uses_list_patterns()
    {
        Assert.Equal("empty", Matchers.ShapeOf([]));
        Assert.Equal("one:4", Matchers.ShapeOf([4]));
        Assert.Equal("two:3", Matchers.ShapeOf([1, 2]));
        Assert.Equal("ends:1,9", Matchers.ShapeOf([1, 2, 3, 9]));
        Assert.Throws<ArgumentNullException>(() => Matchers.ShapeOf(null!));
    }

    [Fact]
    public void Meters_add_is_checked_and_conversion_is_explicit()
    {
        Meters sum = new Meters(2) + new Meters(3);
        Assert.Equal(5, (int)sum);
        Assert.Throws<OverflowException>(() => _ = new Meters(int.MaxValue) + new Meters(1));
    }

    [Fact]
    public void Outcome_switch_is_exhaustive()
    {
        Outcome<string> ok = Outcomes.Ok("go");
        Assert.True(Outcomes.TryGet(ok, out string? value));
        Assert.Equal("go", value);
        Assert.Equal("ok:go", Outcomes.Describe(ok));
        Outcome<string> bad = Outcomes.Fail<string>("nope");
        Assert.False(Outcomes.TryGet(bad, out value));
        Assert.Null(value);
        Assert.Equal("err:nope", Outcomes.Describe(bad));
        Assert.Throws<ArgumentException>(() => Outcomes.Fail<int>("  "));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Fail<int>(null!));
    }

    [Fact]
    public void Entry_rules_return_a_decision_instead_of_throwing_for_bad_input()
    {
        Assert.Equal("rejected:blank-title", EntryRules.Describe(EntryRules.Decide("  ", ["a"])));
        Assert.Equal("rejected:title-length", EntryRules.Describe(EntryRules.Decide(new string('a', 81), ["a"])));
        Assert.Equal("rejected:title-newline", EntryRules.Describe(EntryRules.Decide("a\nb", ["a"])));
        Assert.Equal("rejected:missing-tag", EntryRules.Describe(EntryRules.Decide("title", [])));
        Assert.Equal("rejected:bad-tag", EntryRules.Describe(EntryRules.Decide("title", ["bad tag"])));
        Assert.Equal("rejected:duplicate-tag", EntryRules.Describe(EntryRules.Decide("title", ["A", "A"])));
        Assert.Equal("accepted:fix parser:2", EntryRules.Describe(EntryRules.Decide(" fix parser ", ["bug", "修复"])));
        Assert.Equal("accepted:" + new string('a', 80) + ":2", EntryRules.Describe(EntryRules.Decide(new string('a', 80), ["A", "a"])));
        Assert.Equal("rejected:bad-tag", EntryRules.Describe(EntryRules.Decide("title", [new string('a', 21)])));
        Assert.Equal("accepted:title:1", EntryRules.Describe(EntryRules.Decide("title", ["５"])));
        Assert.Throws<ArgumentNullException>(() => EntryRules.Decide(null, ["a"]));
        Assert.Throws<ArgumentNullException>(() => EntryRules.Decide("title", null));
    }
}
