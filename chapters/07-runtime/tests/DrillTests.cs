namespace DotNetMastery.Chapter07.Tests;

public class DrillTests
{
    [Fact]
    public void Checked_add_overflows() =>
        Assert.Throws<OverflowException>(() => IlSamples.CheckedAdd(int.MaxValue, 1));

    [Fact]
    public void Unchecked_add_wraps() =>
        Assert.Equal(int.MinValue, IlSamples.Add(int.MaxValue, 1));

    [Fact]
    public void Concat_treats_null_as_empty()
    {
        Assert.Equal("", IlSamples.Concat(null!, null!));
        Assert.Equal("a", IlSamples.Concat(null!, "a"));
    }

    [Fact]
    public void ArrayGet_rejects_a_null_array() =>
        Assert.Throws<NullReferenceException>(() => IlSamples.ArrayGet(null!, 0));

    [Fact]
    public void ArrayGet_rejects_a_bad_index() =>
        Assert.Throws<IndexOutOfRangeException>(() => IlSamples.ArrayGet([1], 3));

    [Fact]
    public void CallVirtual_rejects_null() =>
        Assert.Throws<NullReferenceException>(() => IlSamples.CallVirtual(null!));

    [Fact]
    public void CallSealed_rejects_null() =>
        Assert.Throws<NullReferenceException>(() => IlSamples.CallSealed(null!));

    [Fact]
    public void OpenOp_compute_adds_one() =>
        Assert.Equal(6, new OpenOp().Compute(5));

    [Fact]
    public void SealedOp_compute_adds_one() =>
        Assert.Equal(6, new SealedOp().Compute(5));

    [Fact]
    public void Zero_repeats_stay_at_zero()
    {
        Assert.Equal(0, IlSamples.RepeatInlined(0));
        Assert.Equal(0, IlSamples.RepeatNoInline(0));
        Assert.Equal(0, IlSamples.RepeatSealed(new SealedOp(), 0));
        Assert.Equal(0, IlSamples.RepeatInterface(new OpenOp(), 0));
    }

    [Fact]
    public void Add_does_not_call_another_method()
    {
        string[] codes = IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.Add))!);
        Assert.DoesNotContain("Call", codes);
        Assert.DoesNotContain("Callvirt", codes);
    }

    [Fact]
    public void Box_does_not_call_another_method()
    {
        string[] codes = IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.Box))!);
        Assert.DoesNotContain("Call", codes);
        Assert.Equal(3, codes.Length);
    }

    [Fact]
    public void CallStatic_names_call_and_not_callvirt()
    {
        string[] codes = IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.CallStatic))!);
        Assert.Contains("Call", codes);
        Assert.DoesNotContain("Callvirt", codes);
    }

    [Fact]
    public void RepeatNoInline_contains_call() =>
        Assert.Contains("Call", IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.RepeatNoInline))!));

    [Fact]
    public void RepeatInterface_contains_callvirt() =>
        Assert.Contains("Callvirt", IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.RepeatInterface))!));

    [Fact]
    public void ICompute_is_an_interface()
    {
        Assert.True(typeof(ICompute).IsInterface);
        Assert.True(typeof(ICompute).IsAssignableFrom(typeof(OpenOp)));
        Assert.True(typeof(ICompute).IsAssignableFrom(typeof(SealedOp)));
    }

    [Fact]
    public void Defined_type_names_include_the_report_and_the_host()
    {
        string[] names = AssemblyFacts.DefinedTypeNames(typeof(IlSamples).Assembly.Location);
        Assert.Contains("DotNetMastery.Chapter07.ProbeReport", names);
        Assert.Contains("DotNetMastery.Chapter07.PluginHost", names);
        Assert.Contains("DotNetMastery.Chapter07.UnloadedPlugin", names);
        Assert.Contains("DotNetMastery.Chapter07.AssemblyFacts", names);
        Assert.Contains("DotNetMastery.Chapter07.IlReader", names);
    }

    [Fact]
    public void The_trim_assembly_names_its_catalog()
    {
        string[] names = AssemblyFacts.DefinedTypeNames(typeof(ProbeCatalog).Assembly.Location);
        Assert.Equal(
            ["DotNetMastery.Chapter07.ProbeCatalog", "DotNetMastery.Chapter07.ProbeTarget"],
            names);
    }

    [Fact]
    public void Whitespace_paths_are_rejected()
    {
        Assert.Throws<ArgumentException>(() => AssemblyFacts.DefinedTypeNames(" "));
        Assert.Throws<ArgumentException>(() => AssemblyFacts.ReflectionMembers(" "));
        Assert.Throws<ArgumentException>(() => ProbeReport.Describe(" "));
    }

    [Fact]
    public void CoreLib_type_list_is_nonempty_and_sorted()
    {
        string[] names = AssemblyFacts.DefinedTypeNames(typeof(object).Assembly.Location);
        Assert.NotEmpty(names);
        Assert.Equal(names.Order(StringComparer.Ordinal).ToArray(), names);
        Assert.Contains("System.Object", names);
    }

    [Fact]
    public void A_plugin_report_has_no_reflection_members()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dll");
        File.WriteAllBytes(path, PluginImage.Increment());
        try
        {
            Assert.Equal("reflection=", ProbeReport.Describe(path)[4]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void UnloadedPlugin_keeps_the_weak_reference_it_was_given()
    {
        var weak = new WeakReference(new object());
        var unloaded = new UnloadedPlugin(9, weak, "plugin-test");
        Assert.Equal(9, unloaded.Value);
        Assert.Same(weak, unloaded.Context);
    }

    [Fact]
    public void UnloadedPlugin_rejects_a_null_context() =>
        Assert.Throws<ArgumentNullException>(() => new UnloadedPlugin(1, null!, "plugin-test"));

    [Fact]
    public void ProbeTarget_add_and_negate_do_what_they_say()
    {
        Assert.Equal(5, ProbeTarget.Add(2, 3));
        Assert.Equal(-3, ProbeTarget.Negate(3));
    }

    [Fact]
    public void PublicMethodNames_skips_property_accessors()
    {
        string[] names = ProbeCatalog.PublicMethodNames(typeof(WithProperty));
        Assert.Equal(["Value"], names);
    }

    private sealed class WithProperty
    {
        public int Value() => 1;

        public int Ignored { get; set; }
    }
}
