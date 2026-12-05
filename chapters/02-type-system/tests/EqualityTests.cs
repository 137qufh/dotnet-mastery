namespace DotNetMastery.Chapter02.Tests;

public class EqualityTests
{
    [Theory]
    [InlineData(1, "kg", 1, " kg ")]
    [InlineData(0, "g", 0, "g")]
    [InlineData(-2, "mg", -2, " mg ")]
    [InlineData(5, "kg", 5, "kg")]
    [InlineData(1, "g", 1, " g ")]
    [InlineData(0, "kg", 0, "kg")]
    [InlineData(3, "m", 3, "m")]
    [InlineData(-1, "kg", -1, "kg")]
    public void Quantity_equality_is_symmetric_and_hashes_match(int leftAmount, string leftUnit, int rightAmount, string rightUnit)
    {
        var left = new Quantity(leftAmount, leftUnit);
        var right = new Quantity(rightAmount, rightUnit);
        Assert.True(left == right);
        Assert.True(right == left);
        Assert.True(left.Equals(right));
        Assert.True(right.Equals((object)left));
        Assert.Equal(left.GetHashCode(), right.GetHashCode());
        Assert.Equal(0, left.CompareTo(right));
        Assert.False(left < right);
        Assert.True(left <= right);
    }

    [Theory]
    [InlineData(1, "g", 1, "kg")]
    [InlineData(1, "g", 2, "g")]
    [InlineData(0, "mg", -2, "kg")]
    [InlineData(5, "kg", 5, "g")]
    [InlineData(0, "g", 0, "kg")]
    [InlineData(-1, "kg", 1, "kg")]
    [InlineData(2, "m", 2, "kg")]
    [InlineData(3, "g", 4, "g")]
    public void Quantity_inequality_is_symmetric(int leftAmount, string leftUnit, int rightAmount, string rightUnit)
    {
        var left = new Quantity(leftAmount, leftUnit);
        var right = new Quantity(rightAmount, rightUnit);
        Assert.True(left != right);
        Assert.True(right != left);
        Assert.False(left.Equals(right));
        Assert.NotEqual(0, left.CompareTo(right));
        Assert.Equal(Math.Sign(left.CompareTo(right)), -Math.Sign(right.CompareTo(left)));
    }

    [Theory]
    [InlineData(2, "g", 1, "kg", -1)]
    [InlineData(1, "kg", 2, "g", 1)]
    [InlineData(1, "g", 2, "g", -1)]
    [InlineData(2, "g", 1, "g", 1)]
    [InlineData(1, " kg ", 1, "kg", 0)]
    [InlineData(0, "a", 0, "b", -1)]
    [InlineData(10, "z", 0, "a", 1)]
    [InlineData(5, "kg", 9, "kg", -1)]
    [InlineData(9, "kg", 5, "kg", 1)]
    [InlineData(-3, "m", -1, "m", -1)]
    public void Quantity_orders_by_unit_then_amount(int leftAmount, string leftUnit, int rightAmount, string rightUnit, int sign)
    {
        var left = new Quantity(leftAmount, leftUnit);
        var right = new Quantity(rightAmount, rightUnit);
        Assert.Equal(sign, Math.Sign(left.CompareTo(right)));
        Assert.Equal(sign < 0, left < right);
        Assert.Equal(sign > 0, left > right);
        Assert.Equal(sign <= 0, left <= right);
        Assert.Equal(sign >= 0, left >= right);
    }

    [Fact]
    public void Quantity_comparison_obeys_the_ordering_laws()
    {
        Quantity[] items =
        [
            new(0, "g"),
            new(0, " g "),
            new(1, "g"),
            new(2, "g"),
            new(2, " g"),
            new(0, "kg"),
            new(2, "kg"),
            new(-1, "kg"),
        ];

        for (int i = 0; i < items.Length; i++)
        {
            Assert.True(items[i].Equals(items[i]));
            Assert.Equal(0, items[i].CompareTo(items[i]));
            Assert.Equal(items[i].GetHashCode(), items[i].GetHashCode());
            for (int j = 0; j < items.Length; j++)
            {
                bool equal = items[i].Equals(items[j]);
                Assert.Equal(equal, items[j].Equals(items[i]));
                Assert.Equal(equal, items[i] == items[j]);
                Assert.Equal(equal, items[i].CompareTo(items[j]) == 0);
                if (equal)
                {
                    Assert.Equal(items[i].GetHashCode(), items[j].GetHashCode());
                }

                Assert.Equal(Math.Sign(items[i].CompareTo(items[j])), -Math.Sign(items[j].CompareTo(items[i])));
                for (int k = 0; k < items.Length; k++)
                {
                    if (items[i].Equals(items[j]) && items[j].Equals(items[k]))
                    {
                        Assert.True(items[i].Equals(items[k]));
                    }

                    if (items[i].CompareTo(items[j]) <= 0 && items[j].CompareTo(items[k]) <= 0)
                    {
                        Assert.True(items[i].CompareTo(items[k]) <= 0);
                    }
                }
            }
        }
    }

    [Fact]
    public void Label_dictionary_and_laws()
    {
        var key = new Label(" a ");
        var map = new Dictionary<Label, string> { [key] = "yes" };
        Assert.Equal("yes", map[new Label("a")]);
        Assert.False(map.ContainsKey(new Label("A")));
        Assert.True(new Label("A") < new Label("a"));
        Assert.Throws<ArgumentNullException>(() => new Label(null!));
        Assert.Throws<ArgumentException>(() => new Label(" "));

        Label[] labels = [new("a"), new(" a "), new("A"), new("b"), new(" b ")];
        for (int i = 0; i < labels.Length; i++)
        {
            Assert.Equal(0, labels[i].CompareTo(labels[i]));
            for (int j = 0; j < labels.Length; j++)
            {
                bool equal = labels[i].Equals(labels[j]);
                Assert.Equal(equal, labels[j].Equals(labels[i]));
                Assert.Equal(equal, labels[i].CompareTo(labels[j]) == 0);
                if (equal)
                {
                    Assert.Equal(labels[i].GetHashCode(), labels[j].GetHashCode());
                }

                Assert.Equal(Math.Sign(labels[i].CompareTo(labels[j])), -Math.Sign(labels[j].CompareTo(labels[i])));
            }
        }
    }

    [Fact]
    public void Label_comparer_allocates_less_than_boxing()
    {
        var left = new Label("a");
        var right = new Label(" a ");
        _ = EqualityComparer<Label>.Default.Equals(left, right);
        _ = Comparer<Label>.Default.Compare(left, right);
        _ = ((object)left).Equals(right);
        _ = ((IComparable<Label>)left).CompareTo(right);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = EqualityComparer<Label>.Default.Equals(left, right);
            _ = Comparer<Label>.Default.Compare(left, right);
        }

        long afterComparer = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = ((object)left).Equals(right);
            _ = ((IComparable<Label>)left).CompareTo(right);
        }

        long afterBox = GC.GetAllocatedBytesForCurrentThread();
        Assert.True(afterBox - afterComparer > afterComparer - start);
    }
}
