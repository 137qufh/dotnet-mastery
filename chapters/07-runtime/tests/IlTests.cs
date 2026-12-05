using System.Reflection;

namespace DotNetMastery.Chapter07.Tests;

public class IlTests
{
    [Fact]
    public void Add_is_two_loads_an_add_and_a_return()
    {
        Assert.Equal(["Ldarg_0", "Ldarg_1", "Add", "Ret"], Op(nameof(IlSamples.Add)));
    }

    [Fact]
    public void Checked_add_uses_the_overflow_opcode()
    {
        Assert.Equal(["Ldarg_0", "Ldarg_1", "Add_ovf", "Ret"], Op(nameof(IlSamples.CheckedAdd)));
    }

    [Fact]
    public void Boxing_an_int_is_a_box_instruction()
    {
        Assert.Equal(["Ldarg_0", "Box", "Ret"], Op(nameof(IlSamples.Box)));
    }

    [Fact]
    public void A_static_call_uses_call()
    {
        Assert.Equal(["Ldarg_0", "Ldc_i4_1", "Call", "Ret"], Op(nameof(IlSamples.CallStatic)));
    }

    [Fact]
    public void A_virtual_call_uses_callvirt()
    {
        Assert.Equal(["Ldarg_0", "Ldc_i4_1", "Callvirt", "Ret"], Op(nameof(IlSamples.CallVirtual)));
    }

    [Fact]
    public void A_sealed_override_is_still_callvirt_in_IL()
    {
        Assert.Equal(["Ldarg_0", "Ldc_i4_1", "Callvirt", "Ret"], Op(nameof(IlSamples.CallSealed)));
    }

    [Fact]
    public void String_concat_is_a_direct_call()
    {
        Assert.Equal(["Ldarg_0", "Ldarg_1", "Call", "Ret"], Op(nameof(IlSamples.Concat)));
    }

    [Fact]
    public void An_int_array_load_is_ldelem_i4()
    {
        Assert.Equal(["Ldarg_0", "Ldarg_1", "Ldelem_i4", "Ret"], Op(nameof(IlSamples.ArrayGet)));
    }

    [Fact]
    public void Inlining_attributes_do_not_change_the_IL()
    {
        Assert.Equal(Op(nameof(IlSamples.InlinedAdd)), Op(nameof(IlSamples.NoInlineAdd)));
    }

    [Fact]
    public void An_instance_method_loads_the_argument_after_this()
    {
        string[] codes = IlReader.OpCodes(typeof(OpenOp).GetMethod(nameof(OpenOp.Compute))!);
        Assert.Equal(["Ldarg_1", "Ldc_i4_1", "Add", "Ret"], codes);
    }

    [Fact]
    public void The_sealed_override_has_the_same_IL_as_the_open_method()
    {
        string[] open = IlReader.OpCodes(typeof(OpenOp).GetMethod(nameof(OpenOp.Compute))!);
        string[] sealedMethod = IlReader.OpCodes(typeof(SealedOp).GetMethod(nameof(SealedOp.Compute))!);
        Assert.Equal(open, sealedMethod);
    }

    [Fact]
    public void RepeatInlined_still_contains_call_in_IL()
    {
        Assert.Contains("Call", Op(nameof(IlSamples.RepeatInlined)));
    }

    [Fact]
    public void RepeatSealed_contains_callvirt()
    {
        Assert.Contains("Callvirt", Op(nameof(IlSamples.RepeatSealed)));
    }

    [Fact]
    public void Max_compares_with_a_short_branch()
    {
        Assert.Contains("Bgt_s", Op(nameof(IlSamples.Max)));
    }

    [Fact]
    public void An_interface_method_has_no_IL_body()
    {
        MethodInfo method = typeof(ICompute).GetMethod(nameof(ICompute.Compute))!;
        Assert.Throws<InvalidOperationException>(() => IlReader.OpCodes(method));
    }

    [Fact]
    public void A_null_method_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => IlReader.OpCodes(null!));
    }

    private static string[] Op(string name) =>
        IlReader.OpCodes(typeof(IlSamples).GetMethod(name)!);
}
