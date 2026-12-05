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
}
