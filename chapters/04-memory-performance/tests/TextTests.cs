namespace DotNetMastery.Chapter04.Tests;

public class TextTests
{
    [Fact]
    public void Pair_uses_invariant_digits()
    {
        Assert.Equal("-1:2", TextFormat.Pair(-1, 2));
        Assert.Equal("0:0", TextFormat.Pair(0, 0));
    }

    [Fact]
    public void TryWritePair_writes_into_the_caller_span()
    {
        Span<char> buffer = stackalloc char[16];
        Assert.True(TextFormat.TryWritePair(buffer, -1, 20, out int written));
        Assert.Equal("-1:20", buffer[..written].ToString());
        Assert.False(TextFormat.TryWritePair([], 1, 2, out written));
        Assert.Equal(0, written);
    }

    [Fact]
    public void TryWritePair_allocates_nothing_after_warmup()
    {
        Span<char> buffer = stackalloc char[32];
        Assert.True(TextFormat.TryWritePair(buffer, 1, 2, out _));
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 100; i++)
        {
            TextFormat.TryWritePair(buffer, i, i + 1, out _);
        }

        long afterWrite = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 100; i++)
        {
            _ = TextFormat.Pair(i, i + 1);
        }

        long afterPair = GC.GetAllocatedBytesForCurrentThread();
        Assert.True(afterPair - afterWrite > afterWrite - start);
    }

    [Fact]
    public void Pair_formats_the_ends_of_int()
    {
        Assert.Equal(int.MaxValue + ":" + int.MinValue, TextFormat.Pair(int.MaxValue, int.MinValue));
    }

    [Fact]
    public void TryWritePair_fails_when_only_the_colon_fits()
    {
        Span<char> buffer = stackalloc char[1];
        Assert.False(TextFormat.TryWritePair(buffer, 1, 2, out int written));
        Assert.Equal(0, written);
    }
}
