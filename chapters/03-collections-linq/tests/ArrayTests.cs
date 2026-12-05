namespace DotNetMastery.Chapter03.Tests;

public class ArrayTests
{
    [Fact]
    public void CopyRange_copies_a_slice_and_leaves_the_source()
    {
        int[] source = [1, 2, 3, 4];
        int[] slice = Arrays.CopyRange(source, 1, 2);
        Assert.Equal([2, 3], slice);
        slice[0] = 9;
        Assert.Equal(2, source[1]);
        Assert.Empty(Arrays.CopyRange(source, 4, 0));
    }

    [Fact]
    public void CopyRange_rejects_a_window_outside_the_array()
    {
        Assert.Throws<ArgumentNullException>(() => Arrays.CopyRange(null!, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrays.CopyRange([1], -1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrays.CopyRange([1], 0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrays.CopyRange([1], 1, 1));
    }

    [Fact]
    public void ReverseCopy_does_not_mutate_the_source()
    {
        int[] source = [1, 2, 3];
        Assert.Equal([3, 2, 1], Arrays.ReverseCopy(source));
        Assert.Equal([1, 2, 3], source);
        Assert.Empty(Arrays.ReverseCopy([]));
        Assert.Throws<ArgumentNullException>(() => Arrays.ReverseCopy(null!));
    }

    [Fact]
    public void CountInRange_is_inclusive()
    {
        Assert.Equal(2, Arrays.CountInRange([1, 2, 3, 4], 2, 3));
        Assert.Equal(1, Arrays.CountInRange([-2, -1, 0], -1, -1));
        Assert.Equal(0, Arrays.CountInRange([], 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Arrays.CountInRange([1], 2, 1));
        Assert.Throws<ArgumentNullException>(() => Arrays.CountInRange(null!, 0, 1));
    }

    [Fact]
    public void RotateLeft_normalizes_the_offset()
    {
        int[] source = [1, 2, 3, 4];
        Assert.Equal([2, 3, 4, 1], Arrays.RotateLeft(source, 1));
        Assert.Equal([4, 1, 2, 3], Arrays.RotateLeft(source, -1));
        Assert.Equal([2, 3, 4, 1], Arrays.RotateLeft(source, 5));
        Assert.Equal([1, 2, 3, 4], source);
        Assert.Empty(Arrays.RotateLeft([], 3));
        Assert.Throws<ArgumentNullException>(() => Arrays.RotateLeft(null!, 0));
    }

    [Fact]
    public void Flatten_walks_rows_in_order()
    {
        Assert.Equal([1, 2, 3], Arrays.Flatten([[1, 2], [3], []]));
        Assert.Empty(Arrays.Flatten([]));
        Assert.Throws<ArgumentException>(() => Arrays.Flatten([[1], null!]));
        Assert.Throws<ArgumentNullException>(() => Arrays.Flatten(null!));
    }

    [Fact]
    public void LastIndexOf_scans_from_the_end()
    {
        Assert.Equal(2, Arrays.LastIndexOf([1, 2, 1], 1));
        Assert.Equal(-1, Arrays.LastIndexOf([1, 2, 1], 3));
        Assert.Equal(-1, Arrays.LastIndexOf([], 1));
        Assert.Throws<ArgumentNullException>(() => Arrays.LastIndexOf(null!, 0));
    }
}
