namespace DotNetMastery.Chapter07.Tests;

public class TableTests
{
    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(0, 0, 0)]
    [InlineData(-4, 5, 1)]
    [InlineData(int.MaxValue, 0, int.MaxValue)]
    public void Add_returns_the_sum(int left, int right, int expected) =>
        Assert.Equal(expected, IlSamples.Add(left, right));

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(-8, -1, -9)]
    [InlineData(100, -100, 0)]
    public void CheckedAdd_returns_the_sum_when_it_fits(int left, int right, int expected) =>
        Assert.Equal(expected, IlSamples.CheckedAdd(left, right));

    [Theory]
    [InlineData(1, 2, 2)]
    [InlineData(5, 1, 5)]
    [InlineData(4, 4, 4)]
    [InlineData(-3, -1, -1)]
    public void Max_returns_the_larger_input(int left, int right, int expected) =>
        Assert.Equal(expected, IlSamples.Max(left, right));

    [Theory]
    [InlineData(1, 2)]
    [InlineData(0, 1)]
    [InlineData(-2, -1)]
    public void CallStatic_adds_one(int value, int expected) =>
        Assert.Equal(expected, IlSamples.CallStatic(value));

    [Theory]
    [InlineData(1, 2)]
    [InlineData(0, 1)]
    [InlineData(-5, -4)]
    public void Open_compute_adds_one(int value, int expected) =>
        Assert.Equal(expected, new OpenOp().Compute(value));

    [Theory]
    [InlineData(1, 2)]
    [InlineData(8, 9)]
    [InlineData(40, 41)]
    public void Sealed_compute_adds_one(int value, int expected) =>
        Assert.Equal(expected, new SealedOp().Compute(value));

    [Theory]
    [InlineData("a", "b", "ab")]
    [InlineData("", "z", "z")]
    [InlineData("left", "", "left")]
    public void Concat_joins_the_strings(string left, string right, string expected) =>
        Assert.Equal(expected, IlSamples.Concat(left, right));

    [Theory]
    [InlineData(0, 10)]
    [InlineData(2, 30)]
    [InlineData(1, 20)]
    public void ArrayGet_reads_the_index(int index, int expected)
    {
        int[] values = [10, 20, 30];
        Assert.Equal(expected, IlSamples.ArrayGet(values, index));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(6, 6)]
    [InlineData(1000, 1000)]
    public void RepeatInlined_counts(int count, int expected) =>
        Assert.Equal(expected, IlSamples.RepeatInlined(count));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(6, 6)]
    [InlineData(1000, 1000)]
    public void RepeatNoInline_counts(int count, int expected) =>
        Assert.Equal(expected, IlSamples.RepeatNoInline(count));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(15, 15)]
    public void RepeatSealed_counts(int count, int expected) =>
        Assert.Equal(expected, IlSamples.RepeatSealed(new SealedOp(), count));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(15, 15)]
    public void RepeatInterface_counts_for_an_open_object(int count, int expected) =>
        Assert.Equal(expected, IlSamples.RepeatInterface(new OpenOp(), count));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(15, 15)]
    public void RepeatInterface_counts_for_a_sealed_object(int count, int expected) =>
        Assert.Equal(expected, IlSamples.RepeatInterface(new SealedOp(), count));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-4)]
    [InlineData(42)]
    public void Box_preserves_the_int(int value)
    {
        object boxed = IlSamples.Box(value);
        Assert.IsType<int>(boxed);
        Assert.Equal(value, (int)boxed);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(4, 5)]
    [InlineData(-2, -1)]
    public void A_static_plugin_adds_one(int argument, int expected)
    {
        UnloadedPlugin unloaded = PluginHost.ExecuteAndUnload(PluginImage.Increment(), "SamplePlugin", "Run", argument);
        Assert.Equal(expected, unloaded.Value);
    }

    [Theory]
    [InlineData(0, "Ldarg_0")]
    [InlineData(1, "Ldarg_1")]
    [InlineData(2, "Add")]
    [InlineData(3, "Ret")]
    public void Add_opcode_at(int index, string name) =>
        Assert.Equal(name, IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.Add))!)[index]);

    [Theory]
    [InlineData(0, "Ldarg_0")]
    [InlineData(1, "Ldarg_1")]
    [InlineData(2, "Add_ovf")]
    [InlineData(3, "Ret")]
    public void CheckedAdd_opcode_at(int index, string name) =>
        Assert.Equal(name, IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.CheckedAdd))!)[index]);

    [Theory]
    [InlineData(0, "Ldarg_0")]
    [InlineData(1, "Box")]
    [InlineData(2, "Ret")]
    public void Box_opcode_at(int index, string name) =>
        Assert.Equal(name, IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.Box))!)[index]);

    [Theory]
    [InlineData(0, "Ldarg_0")]
    [InlineData(1, "Ldc_i4_1")]
    [InlineData(2, "Callvirt")]
    [InlineData(3, "Ret")]
    public void CallSealed_opcode_at(int index, string name) =>
        Assert.Equal(name, IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.CallSealed))!)[index]);

    [Theory]
    [InlineData(0, "Ldarg_0")]
    [InlineData(1, "Ldarg_1")]
    [InlineData(2, "Ldelem_i4")]
    [InlineData(3, "Ret")]
    public void ArrayGet_opcode_at(int index, string name) =>
        Assert.Equal(name, IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.ArrayGet))!)[index]);

    [Theory]
    [InlineData(nameof(IlSamples.Add))]
    [InlineData(nameof(IlSamples.CheckedAdd))]
    [InlineData(nameof(IlSamples.Box))]
    [InlineData(nameof(IlSamples.Concat))]
    public void Every_listed_body_ends_with_ret(string name)
    {
        string[] codes = IlReader.OpCodes(typeof(IlSamples).GetMethod(name)!);
        Assert.Equal("Ret", codes[^1]);
    }

    [Theory]
    [InlineData(nameof(IlSamples.CallVirtual))]
    [InlineData(nameof(IlSamples.CallSealed))]
    [InlineData(nameof(IlSamples.RepeatSealed))]
    [InlineData(nameof(IlSamples.RepeatInterface))]
    public void Instance_dispatch_sites_mention_callvirt(string name) =>
        Assert.Contains("Callvirt", IlReader.OpCodes(typeof(IlSamples).GetMethod(name)!));

    [Theory]
    [InlineData(nameof(IlSamples.Add))]
    [InlineData(nameof(IlSamples.InlinedAdd))]
    [InlineData(nameof(IlSamples.NoInlineAdd))]
    public void Plain_adds_share_one_opcode_list(string name) =>
        Assert.Equal(["Ldarg_0", "Ldarg_1", "Add", "Ret"], IlReader.OpCodes(typeof(IlSamples).GetMethod(name)!));
}
