namespace DotNetMastery.Chapter07.Tests;

public class EdgeTests
{
    [Fact]
    public void Negate_of_zero_is_zero() =>
        Assert.Equal(0, ProbeTarget.Negate(0));

    [Fact]
    public void Negate_of_a_negative_is_positive() =>
        Assert.Equal(4, ProbeTarget.Negate(-4));

    [Fact]
    public void Checked_add_rejects_the_other_end_of_the_range() =>
        Assert.Throws<OverflowException>(() => IlSamples.CheckedAdd(int.MinValue, -1));

    [Fact]
    public void Unchecked_add_wraps_the_minimum() =>
        Assert.Equal(int.MaxValue, IlSamples.Add(int.MinValue, -1));

    [Fact]
    public void Concat_of_two_empty_strings_is_empty() =>
        Assert.Equal("", IlSamples.Concat("", ""));

    [Fact]
    public void CallStatic_matches_Add_of_the_value_and_one() =>
        Assert.Equal(IlSamples.Add(8, 1), IlSamples.CallStatic(8));

    [Fact]
    public void CallVirtual_and_CallSealed_return_the_same_number() =>
        Assert.Equal(IlSamples.CallVirtual(new OpenOp()), IlSamples.CallSealed(new SealedOp()));

    [Fact]
    public void A_plugin_compilation_name_is_not_the_type_name()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dll");
        File.WriteAllBytes(path, PluginImage.Increment());
        try
        {
            string name = ProbeReport.Describe(path)[0];
            Assert.StartsWith("name=Plugin", name, StringComparison.Ordinal);
            Assert.DoesNotContain("SamplePlugin", name, StringComparison.Ordinal);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Null_paths_are_rejected_for_type_and_member_lists()
    {
        Assert.Throws<ArgumentNullException>(() => AssemblyFacts.DefinedTypeNames(null!));
        Assert.Throws<ArgumentNullException>(() => AssemblyFacts.ReflectionMembers(null!));
    }

    [Fact]
    public void RepeatNoInline_IL_contains_call_while_the_callee_is_just_add()
    {
        Assert.Contains("Call", IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.RepeatNoInline))!));
        Assert.Equal(
            ["Ldarg_0", "Ldarg_1", "Add", "Ret"],
            IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.NoInlineAdd))!));
    }

    [Fact]
    public void The_chapter_report_lists_reflection_members_in_ordinal_order()
    {
        string line = ProbeReport.Describe(typeof(PluginHost).Assembly.Location)[4];
        string payload = line["reflection=".Length..];
        string[] parts = payload.Split(',', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(parts.Order(StringComparer.Ordinal).ToArray(), parts);
        Assert.Contains("GetMethod", parts);
    }
}
