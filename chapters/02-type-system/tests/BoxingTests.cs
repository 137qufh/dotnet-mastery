namespace DotNetMastery.Chapter02.Tests;

public class BoxingTests
{
    [Fact]
    public void Unbox_accepts_only_a_boxed_int()
    {
        object boxed = 42;
        Assert.Equal(42, Boxes.UnboxInt(boxed));
        Assert.Throws<InvalidCastException>(() => Boxes.UnboxInt("42"));
        Assert.Throws<InvalidCastException>(() => Boxes.UnboxInt(1.0));
        Assert.Throws<ArgumentNullException>(() => Boxes.UnboxInt(null!));
    }

    [Fact]
    public void Interface_box_does_not_track_the_local_struct()
    {
        Assert.Equal(1, Boxes.BoxedStaysWhenLocalChanges(1, 9));
        Assert.Equal(1, Boxes.LocalStaysWhenBoxChanges(1, 9));
        Assert.Equal(9, Boxes.BoxFollowsInterfaceSet(1, 9));
    }

    [Fact]
    public void Pin_equality_uses_the_id()
    {
        Assert.True(Pins.Same(new Pin(3), new Pin(3)));
        Assert.False(Pins.Same(new Pin(3), new Pin(4)));
        Assert.True(new Pin(-1) == new Pin(-1));
        Assert.Equal(new Pin(3).GetHashCode(), new Pin(3).GetHashCode());
    }

    [Fact]
    public void Pin_comparer_allocates_less_than_boxing()
    {
        var left = new Pin(1);
        var right = new Pin(1);
        _ = Pins.Same(left, right);
        _ = ((object)left).Equals(right);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = Pins.Same(left, right);
        }

        long afterComparer = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            _ = ((object)left).Equals(right);
        }

        long afterBox = GC.GetAllocatedBytesForCurrentThread();
        Assert.True(afterBox - afterComparer > afterComparer - start);
    }
}
