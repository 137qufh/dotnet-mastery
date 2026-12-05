namespace DotNetMastery.Chapter02.Tests;

public class CopyTests
{
    [Fact]
    public void Struct_assignment_keeps_the_original()
    {
        Assert.Equal(1, Copies.StructOriginalAfterCopySet(1, 9));
    }

    [Fact]
    public void Class_assignment_shares_the_mutation()
    {
        Assert.Equal(9, Copies.ClassOriginalAfterCopySet(1, 9));
    }

    [Fact]
    public void Replacing_a_class_local_does_not_move_the_caller()
    {
        Assert.Equal(4, Copies.CallerAfterReplace(4));
    }

    [Fact]
    public void Mutating_a_class_is_visible_to_the_caller()
    {
        Assert.Equal(7, Copies.CallerAfterMutate(4, 7));
    }

    [Fact]
    public void In_parameter_call_does_not_change_the_value()
    {
        Assert.Equal(3, Copies.ValueSeenThroughIn(3));
        Assert.Equal(0, Copies.ValueSeenThroughIn(0));
    }

    [Fact]
    public void Copying_a_struct_array_element_does_not_write_back()
    {
        Assert.Equal(1, Copies.CopiedStructArrayElement(1, 8));
    }

    [Fact]
    public void Setting_a_struct_array_element_in_place_writes_through()
    {
        Assert.Equal(8, Copies.StoredStructArrayElement(1, 8));
    }

    [Fact]
    public void Class_array_element_shares_the_object()
    {
        Assert.Equal(8, Copies.ClassArrayElement(1, 8));
    }

    [Fact]
    public void Ref_local_writes_the_struct_array_slot()
    {
        Assert.Equal(8, Copies.RefLocalWritesStructArray(1, 8));
    }

    [Fact]
    public void Property_getter_loses_the_struct_mutation()
    {
        Assert.Equal(1, Copies.PropertySetIsLost(1, 8));
    }

    [Fact]
    public void Span_counts_negatives_and_finds_the_first_index()
    {
        Assert.Equal(2, SpanSums.CountNegative([-1, 0, -2, 3]));
        Assert.Equal(0, SpanSums.CountNegative([]));
        Assert.Equal(0, SpanSums.IndexOf([1, 2, 1], 1));
        Assert.Equal(2, SpanSums.IndexOf([1, 5, 4], 4));
        Assert.Equal(-1, SpanSums.IndexOf([1, 2, 1], 3));
        Assert.Equal(-1, SpanSums.IndexOf([], 1));
    }
}
