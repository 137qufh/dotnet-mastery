using System.Reflection;

namespace DotNetMastery.Chapter07.Tests;

public class InliningTests
{
    [Fact]
    public void InlinedAdd_asks_the_JIT_to_inline()
    {
        // MethodImpl is a pseudo-custom attribute. GetCustomAttribute does not see it.
        MethodImplAttributes flags = typeof(IlSamples).GetMethod(nameof(IlSamples.InlinedAdd))!.MethodImplementationFlags;
        Assert.True(flags.HasFlag(MethodImplAttributes.AggressiveInlining));
    }

    [Fact]
    public void NoInlineAdd_forbids_inlining()
    {
        MethodImplAttributes flags = typeof(IlSamples).GetMethod(nameof(IlSamples.NoInlineAdd))!.MethodImplementationFlags;
        Assert.True(flags.HasFlag(MethodImplAttributes.NoInlining));
    }

    [Fact]
    public void Repeat_methods_are_marked_noinline_so_the_loop_stays_visible()
    {
        Assert.True(Impl(nameof(IlSamples.RepeatInlined)).HasFlag(MethodImplAttributes.NoInlining));
        Assert.True(Impl(nameof(IlSamples.RepeatNoInline)).HasFlag(MethodImplAttributes.NoInlining));
        Assert.True(Impl(nameof(IlSamples.RepeatSealed)).HasFlag(MethodImplAttributes.NoInlining));
        Assert.True(Impl(nameof(IlSamples.RepeatInterface)).HasFlag(MethodImplAttributes.NoInlining));
    }

    [Fact]
    public void SealedOp_is_sealed_and_OpenOp_is_not()
    {
        Assert.True(typeof(SealedOp).IsSealed);
        Assert.False(typeof(OpenOp).IsSealed);
        Assert.True(typeof(OpenOp).IsAssignableFrom(typeof(SealedOp)));
    }

    [Fact]
    public void Both_repeat_paths_return_the_iteration_count()
    {
        Assert.Equal(20, IlSamples.RepeatInlined(20));
        Assert.Equal(20, IlSamples.RepeatNoInline(20));
    }

    [Fact]
    public void Sealed_and_interface_repeats_return_the_iteration_count()
    {
        Assert.Equal(7, IlSamples.RepeatSealed(new SealedOp(), 7));
        Assert.Equal(7, IlSamples.RepeatInterface(new OpenOp(), 7));
        Assert.Equal(7, IlSamples.RepeatInterface(new SealedOp(), 7));
    }

    [Fact]
    public void A_negative_repeat_count_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => IlSamples.RepeatInlined(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => IlSamples.RepeatNoInline(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => IlSamples.RepeatSealed(new SealedOp(), -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => IlSamples.RepeatInterface(new OpenOp(), -1));
    }

    [Fact]
    public void A_null_receiver_is_rejected_before_the_loop()
    {
        Assert.Throws<ArgumentNullException>(() => IlSamples.RepeatSealed(null!, 1));
        Assert.Throws<ArgumentNullException>(() => IlSamples.RepeatInterface(null!, 1));
    }

    private static MethodImplAttributes Impl(string name) =>
        typeof(IlSamples).GetMethod(name)!.MethodImplementationFlags;
}
