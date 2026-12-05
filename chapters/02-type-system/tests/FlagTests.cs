namespace DotNetMastery.Chapter02.Tests;

public class FlagTests
{
    [Fact]
    public void Toggle_flips_named_bits_and_ignores_none()
    {
        AccessRight value = AccessRight.Read | AccessRight.Write;
        Assert.Equal(AccessRight.Read, AccessRights.Toggle(value, AccessRight.Write));
        Assert.Equal(value, AccessRights.Toggle(AccessRights.Toggle(value, AccessRight.Write), AccessRight.Write));
        Assert.Equal(AccessRight.Read, AccessRights.Toggle(AccessRight.Read, AccessRight.None));
        Assert.Equal(AccessRight.Read, AccessRights.Toggle(AccessRight.None, AccessRight.Read));
    }

    [Fact]
    public void Intersect_keeps_only_shared_bits()
    {
        Assert.Equal(AccessRight.Write, AccessRights.Intersect(AccessRight.Read | AccessRight.Write, AccessRight.Write | AccessRight.Execute));
        Assert.Equal(AccessRight.None, AccessRights.Intersect(AccessRight.Read, AccessRight.Write));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(3, 2)]
    [InlineData(7, 3)]
    [InlineData(8, 1)]
    [InlineData(15, 4)]
    public void BitCount_counts_set_bits_including_unnamed_ones(int raw, int expected)
    {
        Assert.Equal(expected, AccessRights.BitCount((AccessRight)raw));
    }
}
