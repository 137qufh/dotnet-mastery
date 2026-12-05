namespace DotNetMastery.Chapter04.Tests;

public class DrillTests
{
    [Fact]
    public void Missing_minutes_field_fails() => Assert.False(Ok("a,b"));

    [Fact]
    public void Non_digit_minutes_fail() => Assert.False(Ok("a,b,x"));

    [Fact]
    public void Signed_minutes_fail() => Assert.False(Ok("a,b,-1"));

    [Fact]
    public void Trailing_comma_fails() => Assert.False(Ok("a,b,"));

    [Fact]
    public void Empty_title_fails() => Assert.False(Ok(",b,1"));

    [Fact]
    public void Empty_tag_fails() => Assert.False(Ok("a,,1"));

    [Fact]
    public void Empty_line_fails() => Assert.False(Ok(""));

    [Fact]
    public void Minutes_past_int_max_fail() => Assert.False(Ok("a,b,2147483648"));

    [Fact]
    public void Plain_title_round_trips()
    {
        Assert.True(Read("alpha,beta,9", out string title, out string tag, out int minutes));
        Assert.Equal("alpha", title);
        Assert.Equal("beta", tag);
        Assert.Equal(9, minutes);
    }

    [Fact]
    public void Doubled_quotes_in_the_tag_unescape()
    {
        Assert.True(Read("t,\"a\"\"b\",4", out _, out string tag, out int minutes));
        Assert.Equal("a\"b", tag);
        Assert.Equal(4, minutes);
    }

    [Fact]
    public void Generation_slots_are_stable()
    {
        Assert.Equal(GcModes.GenerationSlotCount(), GcModes.GenerationSlotCount());
    }

    [Fact]
    public void Server_gc_flag_is_readable()
    {
        bool first = GcModes.IsServerGc();
        Assert.Equal(first, GcModes.IsServerGc());
    }

    [Fact]
    public void Dispose_calls_stay_at_one_after_three_calls()
    {
        var resource = new CounterResource();
        resource.Dispose();
        resource.Dispose();
        resource.Dispose();
        Assert.Equal(1, resource.DisposeCalls);
    }

    [Fact]
    public async Task Async_dispose_starts_at_zero()
    {
        var counter = new AsyncCounter();
        Assert.Equal(0, counter.DisposeCalls);
        await counter.DisposeAsync();
        Assert.Equal(1, counter.DisposeCalls);
    }

    [Fact]
    public void Sum_of_an_empty_span_is_zero()
    {
        Assert.Equal(0, Spans.Sum(ReadOnlySpan<int>.Empty));
    }

    [Fact]
    public void Trim_drops_only_ends()
    {
        Assert.True(Spans.EqualsOrdinal(Spans.TrimAscii(" a b "), "a b"));
    }

    [Fact]
    public void Index_of_a_missing_character_is_minus_one()
    {
        Assert.Equal(-1, Spans.IndexOf("abc", 'z'));
    }

    [Fact]
    public void SumFirst_of_ten_is_fifty_five()
    {
        Assert.Equal(55, StackAlloc.SumFirst(10));
    }

    [Fact]
    public void The_stack_cap_is_128()
    {
        Assert.Equal(128, StackAlloc.MaxCount);
    }

    [Fact]
    public void Pair_of_zeros_is_stable()
    {
        Assert.Equal("0:0", TextFormat.Pair(0, 0));
    }

    [Fact]
    public void TryWritePair_round_trips_a_negative_right_hand_side()
    {
        Span<char> buffer = stackalloc char[16];
        Assert.True(TextFormat.TryWritePair(buffer, 3, -4, out int written));
        Assert.Equal("3:-4", new string(buffer[..written]));
    }

    [Fact]
    public void Packed_size_is_ten()
    {
        Assert.Equal(10, Layouts.SizeOfPacked());
    }

    [Fact]
    public void Grouped_size_is_sixteen()
    {
        Assert.Equal(16, Layouts.SizeOfGrouped());
    }

    [Fact]
    public void Split_size_is_twenty_four()
    {
        Assert.Equal(24, Layouts.SizeOfSplit());
    }

    [Fact]
    public void CopyWritten_rejects_a_short_destination()
    {
        var buffer = new PooledBuffer(4, new RentOnly());
        buffer.Write([1, 2, 3]);
        Assert.Throws<ArgumentException>(() => buffer.CopyWritten(new byte[2]));
        buffer.Dispose();
    }

    [Fact]
    public void Replacing_a_weak_value_hides_the_old_one()
    {
        var cache = new WeakCache();
        var key = new object();
        cache.Set(key, "old");
        cache.Set(key, "new");
        Assert.True(cache.TryGet(key, out object? value));
        Assert.Equal("new", value);
    }

    [Fact]
    public void A_document_of_only_newlines_sums_to_zero()
    {
        Assert.Equal(0, ReportText.SumForTag("\n\r\n", "bug"));
    }

    [Fact]
    public void Quoted_commas_do_not_change_the_tag()
    {
        Assert.Equal(5, ReportText.SumForTag("\"x,y\",bug,5", "bug"));
    }

    [Fact]
    public void Sum_of_three_matching_lines()
    {
        Assert.Equal(6, ReportText.SumForTag("a,bug,1\nb,bug,2\nc,bug,3", "bug"));
    }

    [Fact]
    public void Pinned_and_ordinary_generations_differ_at_length_32()
    {
        Assert.Equal(0, Heaps.GenerationOfOrdinaryBytes(32));
        Assert.Equal(2, Heaps.GenerationOfPinnedBytes(32));
    }

    [Fact]
    public void Large_heap_growth_is_positive()
    {
        Assert.True(GcModes.LargeHeapGrowth() > 0);
    }

    private static bool Ok(string line) => Read(line, out _, out _, out _);

    private static bool Read(string line, out string title, out string tag, out int minutes)
    {
        Span<char> titleBuffer = stackalloc char[64];
        Span<char> tagBuffer = stackalloc char[64];
        bool ok = LineParser.TryParse(line, titleBuffer, tagBuffer, out int titleWritten, out int tagWritten, out minutes);
        title = ok ? new string(titleBuffer[..titleWritten]) : "";
        tag = ok ? new string(tagBuffer[..tagWritten]) : "";
        return ok;
    }

    private sealed class RentOnly : System.Buffers.ArrayPool<byte>
    {
        public override byte[] Rent(int minimumLength) => new byte[minimumLength];

        public override void Return(byte[] array, bool clearArray = false)
        {
        }
    }
}
