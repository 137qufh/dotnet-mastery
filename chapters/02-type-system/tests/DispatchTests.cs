namespace DotNetMastery.Chapter02.Tests;

public class DispatchTests
{
    [Fact]
    public void Virtual_call_uses_the_override()
    {
        Notice notice = new Alert();
        Assert.Equal("alert", Dispatch.KindOf(notice));
        Assert.Equal("alert", notice.Kind());
    }

    [Fact]
    public void Base_call_uses_the_base_implementation()
    {
        Assert.Equal("notice", Dispatch.KindOf(new Notice()));
    }

    [Fact]
    public void New_hides_the_method_without_overriding_it()
    {
        var hidden = new HiddenNotice();
        Notice notice = hidden;
        Assert.Equal("hidden", hidden.Kind());
        Assert.Equal("notice", Dispatch.KindOf(notice));
        Assert.Equal("notice", notice.Kind());
    }

    [Fact]
    public void Dispatch_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => Dispatch.KindOf(null!));
    }
}
