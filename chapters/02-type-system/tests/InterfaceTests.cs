namespace DotNetMastery.Chapter02.Tests;

public class InterfaceTests
{
    [Fact]
    public void Default_interface_method_appends_to_the_name()
    {
        INamed named = new LogName(" log ");
        Assert.Equal("log", named.Name());
        Assert.Equal("log!", named.Extra());
    }

    [Fact]
    public void Log_name_rejects_null_and_blank()
    {
        Assert.Throws<ArgumentNullException>(() => new LogName(null!));
        Assert.Throws<ArgumentException>(() => new LogName("  "));
    }

    [Fact]
    public void Explicit_implementation_is_reached_through_the_interface()
    {
        IHidden hidden = new Ticket(-3);
        Assert.Equal(-3, hidden.Code());
        Assert.Equal(0, ((IHidden)new Ticket(0)).Code());
    }

    [Fact]
    public void Covariant_array_is_the_same_instance()
    {
        string[] values = ["a", "b"];
        Assert.True(Contracts.WidenIsSameInstance(values));
        Assert.True(Contracts.WidenIsSameInstance([]));
        Assert.Throws<ArgumentNullException>(() => Contracts.WidenIsSameInstance(null!));
    }

    [Fact]
    public void Contravariant_comparer_is_forwarded()
    {
        Assert.True(Contracts.CompareForward(Comparer<object>.Default, "a", "b") < 0);
        IComparer<object> reverse = Comparer<object>.Create((left, right) => Comparer<object>.Default.Compare(right, left));
        Assert.True(Contracts.CompareForward(reverse, "a", "b") > 0);
        Assert.Throws<ArgumentNullException>(() => Contracts.CompareForward(null!, "a", "b"));
    }
}
