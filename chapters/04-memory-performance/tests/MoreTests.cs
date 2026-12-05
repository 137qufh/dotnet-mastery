namespace DotNetMastery.Chapter04.Tests;

public class MoreTests
{
    [Fact]
    public void Minutes_may_be_zero()
    {
        Assert.True(Read("a,b,0", out _, out _, out int minutes));
        Assert.Equal(0, minutes);
    }

    [Fact]
    public void Minutes_keep_leading_zeros_as_a_number()
    {
        Assert.True(Read("a,b,007", out _, out _, out int minutes));
        Assert.Equal(7, minutes);
    }

    [Fact]
    public void Quoted_title_keeps_internal_spaces()
    {
        Assert.True(Read("\" a b \",t,1", out string title, out _, out _));
        Assert.Equal(" a b ", title);
    }

    [Fact]
    public void An_extra_field_is_rejected()
    {
        Assert.False(Read("a,b,1,2", out _, out _, out _));
    }

    [Fact]
    public void An_unclosed_quote_is_rejected()
    {
        Assert.False(Read("\"ab,t,1", out _, out _, out _));
    }

    [Fact]
    public void A_short_tag_buffer_is_rejected()
    {
        Span<char> title = stackalloc char[8];
        Span<char> tag = stackalloc char[1];
        Assert.False(LineParser.TryParse("a,bug,1", title, tag, out _, out _, out _));
    }

    [Fact]
    public void One_byte_is_generation_zero()
    {
        Assert.True(Heaps.GenerationOfBytes(1) < 2);
    }

    [Fact]
    public void A_thousand_bytes_stay_off_the_large_object_heap()
    {
        Assert.True(Heaps.GenerationOfBytes(1_000) < 2);
    }

    [Fact]
    public void A_one_character_string_is_generation_zero()
    {
        Assert.True(Heaps.GenerationOfString(1) < 2);
    }

    [Fact]
    public void A_fresh_resource_has_not_been_disposed()
    {
        var resource = new CounterResource();
        Assert.False(resource.IsDisposed);
        Assert.Equal(0, resource.DisposeCalls);
    }

    [Fact]
    public void A_fresh_gate_has_released_nothing()
    {
        var gate = new Gate();
        Assert.False(gate.IsDisposed);
        Assert.Equal(0, gate.ManagedReleases);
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
    public void SumFirst_of_one_is_one()
    {
        Assert.Equal(1, StackAlloc.SumFirst(1));
    }

    [Fact]
    public void SumFirst_of_two_is_three()
    {
        Assert.Equal(3, StackAlloc.SumFirst(2));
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

    [Fact]
    public void Split_fields_are_larger_than_grouped_fields()
    {
        Assert.True(Layouts.SizeOfSplit() > Layouts.SizeOfGrouped());
        Assert.True(Layouts.SizeOfGrouped() > Layouts.SizeOfPacked());
    }

    [Fact]
    public void ReadSecond_does_not_return_the_first_field()
    {
        var pair = new Pair(4, 9);
        Assert.NotEqual(pair.First, Layouts.ReadSecond(in pair));
    }

    [Fact]
    public void Writing_nothing_does_not_grow_the_buffer()
    {
        var pool = new ExactPool();
        var buffer = new PooledBuffer(8, pool);
        buffer.Write([]);
        Assert.Equal(0, buffer.WrittenLength);
        Assert.Equal(8, buffer.Capacity);
        buffer.Dispose();
    }

    [Fact]
    public void Capacity_is_at_least_the_requested_minimum()
    {
        var buffer = new PooledBuffer(8, new ExactPool());
        Assert.True(buffer.Capacity >= 8);
        buffer.Dispose();
    }

    [Fact]
    public void A_missing_key_is_not_in_the_weak_cache()
    {
        var cache = new WeakCache();
        Assert.False(cache.TryGet(new object(), out object? value));
        Assert.Null(value);
    }

    [Fact]
    public void Two_keys_do_not_share_a_value()
    {
        var cache = new WeakCache();
        var first = new object();
        var second = new object();
        cache.Set(first, "a");
        cache.Set(second, "b");
        Assert.True(cache.TryGet(first, out object? left));
        Assert.True(cache.TryGet(second, out object? right));
        Assert.Equal("a", left);
        Assert.Equal("b", right);
    }

    [Fact]
    public void Tag_matching_is_ordinal()
    {
        Assert.Equal(0, ReportText.SumForTag("a,Bug,4", "bug"));
        Assert.Equal(4, ReportText.SumForTag("a,bug,4", "bug"));
    }

    [Fact]
    public void A_line_without_a_trailing_newline_still_counts()
    {
        Assert.Equal(6, ReportText.SumForTag("title,bug,6", "bug"));
    }

    [Fact]
    public void Large_minute_totals_fit_in_a_long()
    {
        string max = int.MaxValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string document = "a,bug," + max + "\nb,bug," + max;
        Assert.Equal(2L * int.MaxValue, ReportText.SumForTag(document, "bug"));
    }

    [Fact]
    public void Tabs_are_trimmed_around_plain_fields()
    {
        Assert.True(Read("\ta\t,\tb\t,\t3\t", out string title, out string tag, out int minutes));
        Assert.Equal("a", title);
        Assert.Equal("b", tag);
        Assert.Equal(3, minutes);
    }

    [Fact]
    public void A_quoted_empty_field_is_rejected()
    {
        Assert.False(Read("\"\",b,1", out _, out _, out _));
    }

    private static bool Read(string line, out string title, out string tag, out int minutes)
    {
        Span<char> titleBuffer = stackalloc char[64];
        Span<char> tagBuffer = stackalloc char[64];
        bool ok = LineParser.TryParse(line, titleBuffer, tagBuffer, out int titleWritten, out int tagWritten, out minutes);
        title = ok ? new string(titleBuffer[..titleWritten]) : "";
        tag = ok ? new string(tagBuffer[..tagWritten]) : "";
        return ok;
    }

    private sealed class ExactPool : System.Buffers.ArrayPool<byte>
    {
        public override byte[] Rent(int minimumLength) => new byte[minimumLength];

        public override void Return(byte[] array, bool clearArray = false)
        {
        }
    }
}
