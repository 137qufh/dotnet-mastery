namespace DotNetMastery.Chapter07.Tests;

public class MetadataTests
{
    [Fact]
    public void CoreLib_has_the_ECMA_public_key_token()
    {
        Assert.Equal("7CEC85D7BEA7798E", AssemblyFacts.PublicKeyToken(typeof(object).Assembly));
    }

    [Fact]
    public void System_Linq_uses_the_Microsoft_public_key_token()
    {
        Assert.Equal("B03F5F7F11D50A3A", AssemblyFacts.PublicKeyToken(typeof(Enumerable).Assembly));
    }

    [Fact]
    public void System_Uri_uses_the_same_Microsoft_token()
    {
        Assert.Equal("B03F5F7F11D50A3A", AssemblyFacts.PublicKeyToken(typeof(Uri).Assembly));
    }

    [Fact]
    public void This_chapter_assembly_is_not_strong_named()
    {
        Assert.Equal("", AssemblyFacts.PublicKeyToken(typeof(IlSamples).Assembly));
    }

    [Fact]
    public void A_null_assembly_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => AssemblyFacts.PublicKeyToken(null!));
    }

    [Fact]
    public void CoreLib_carries_a_ReadyToRun_header()
    {
        Assert.True(AssemblyFacts.HasReadyToRun(typeof(object).Assembly.Location));
    }

    [Fact]
    public void A_normal_build_of_this_chapter_is_not_ReadyToRun()
    {
        Assert.False(AssemblyFacts.HasReadyToRun(typeof(IlSamples).Assembly.Location));
    }

    [Fact]
    public void The_trim_library_is_not_ReadyToRun()
    {
        Assert.False(AssemblyFacts.HasReadyToRun(typeof(ProbeCatalog).Assembly.Location));
    }

    [Fact]
    public void An_empty_path_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => AssemblyFacts.HasReadyToRun(""));
        Assert.Throws<ArgumentNullException>(() => AssemblyFacts.HasReadyToRun(null!));
    }

    [Fact]
    public void A_missing_file_throws()
    {
        Assert.Throws<FileNotFoundException>(() => AssemblyFacts.HasReadyToRun(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dll")));
    }

    [Fact]
    public void A_text_file_is_not_a_PE()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "not a pe");
        try
        {
            Assert.Throws<BadImageFormatException>(() => AssemblyFacts.HasReadyToRun(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Defined_type_names_include_the_sample_types_and_skip_the_module()
    {
        string[] names = AssemblyFacts.DefinedTypeNames(typeof(IlSamples).Assembly.Location);
        Assert.Contains("DotNetMastery.Chapter07.IlSamples", names);
        Assert.Contains("DotNetMastery.Chapter07.OpenOp", names);
        Assert.Contains("DotNetMastery.Chapter07.SealedOp", names);
        Assert.Contains("DotNetMastery.Chapter07.ICompute", names);
        Assert.DoesNotContain(names, name => name.Contains('<', StringComparison.Ordinal));
        string[] sorted = names.Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(sorted, names);
    }

    [Fact]
    public void The_host_assembly_mentions_the_reflection_members_it_calls()
    {
        string[] members = AssemblyFacts.ReflectionMembers(typeof(PluginHost).Assembly.Location);
        Assert.Contains("GetMethod", members);
        Assert.Contains("GetType", members);
        Assert.Contains("LoadFromStream", members);
        Assert.Contains("CreateInstance", members);
    }
}
