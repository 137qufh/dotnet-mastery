namespace DotNetMastery.Chapter04.Tests;

public class SpanTests
{
    [Fact]
    public void Sum_reads_a_span_and_checks_overflow()
    {
        int[] values = [1, 2, 3];
        Assert.Equal(6, Spans.Sum(values));
        Assert.Equal(5, Spans.Sum(values.AsSpan(1)));
        Assert.Equal(0, Spans.Sum([]));
        Assert.Throws<OverflowException>(() => Spans.Sum([int.MaxValue, 1]));
    }

    [Fact]
    public void TrimAscii_returns_a_slice()
    {
        ReadOnlySpan<char> text = "  ab\t".AsSpan();
        ReadOnlySpan<char> trimmed = Spans.TrimAscii(text);
        Assert.True(Spans.EqualsOrdinal(trimmed, "ab"));
        Assert.True(Spans.TrimAscii([]).IsEmpty);
        Assert.Equal(1, Spans.IndexOf("a,b", ','));
        Assert.Equal(-1, Spans.IndexOf("ab", ','));
    }

    [Fact]
    public void Summing_a_stack_span_does_not_allocate()
    {
        Span<int> buffer = stackalloc int[3] { 1, 2, 3 };
        int warm = Spans.Sum(buffer);
        long start = GC.GetAllocatedBytesForCurrentThread();
        int sum = Spans.Sum(buffer);
        long after = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(6, warm);
        Assert.Equal(6, sum);
        Assert.Equal(0, after - start);
    }

    [Fact]
    public void Sum_includes_negatives()
    {
        Assert.Equal(-1, Spans.Sum([-3, 2]));
    }

    [Fact]
    public void Trim_of_an_unpadded_word_is_that_word()
    {
        Assert.True(Spans.EqualsOrdinal(Spans.TrimAscii("ab"), "ab"));
    }

    [Fact]
    public void Empty_spans_are_equal()
    {
        Assert.True(Spans.EqualsOrdinal([], []));
    }

    [Fact]
    public void Index_finds_the_first_character()
    {
        Assert.Equal(0, Spans.IndexOf("abc", 'a'));
    }

    [Fact]
    public void Span_sum_of_one_value_is_that_value()
    {
        Assert.Equal(4, Spans.Sum([4]));
    }

    [Fact]
    public void A_span_over_a_list_goes_stale_when_the_list_grows()
    {
        var list = new List<int>(4) { 1, 2, 3 };
        Span<int> items = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(list);
        items[0] = 9;
        for (int i = 0; i < 8; i++)
        {
            list.Add(i);
        }

        items[0] = 77;
        Assert.Equal(9, list[0]);
        Assert.Equal(77, items[0]);
        Assert.Equal(3, items.Length);
    }
}
