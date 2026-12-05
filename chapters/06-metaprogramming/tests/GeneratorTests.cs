using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DotNetMastery.Chapter06.Tests;

public class GeneratorTests
{
    private const string Entry = """
        using DotNetMastery.Chapter06;
        namespace Sample;
        [AuditDescribe("Entry")]
        public partial class Entry
        {
            [AuditDescribe("Title")]
            public string Title { get; set; } = "";
            public int Ignored { get; set; }
        }
        """;

    [Fact]
    public void A_partial_type_gets_ToString_and_AuditEquals()
    {
        string source = Generated(Entry);
        Assert.Contains("partial class Entry", source, StringComparison.Ordinal);
        Assert.Contains("public override string ToString()", source, StringComparison.Ordinal);
        Assert.Contains("Title=", source, StringComparison.Ordinal);
        Assert.Contains("public bool AuditEquals(Entry? other)", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Ignored", source, StringComparison.Ordinal);
    }

    [Fact]
    public void A_non_partial_type_is_a_diagnostic_and_not_a_source()
    {
        const string source = """
            using DotNetMastery.Chapter06;
            [AuditDescribe("Nope")]
            public class Nope { }
            """;
        GeneratorDriver driver = Run(RoslynHost.Compile(source));
        GeneratorRunResult result = driver.GetRunResult().Results[0];
        Assert.Contains(result.Diagnostics, diagnostic => diagnostic.Id == AuditGenerator.DiagnosticId);
        Assert.Empty(result.GeneratedSources);
    }

    [Fact]
    public void An_unrelated_edit_does_not_rerun_the_audit_output()
    {
        CSharpCompilation compilation = RoslynHost.Compile(Entry, "public class Other { public int X; }");
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            [new AuditGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
        driver = driver.RunGenerators(compilation);
        SyntaxTree unrelated = compilation.SyntaxTrees.Single(tree => tree.FilePath.EndsWith("File1.cs", StringComparison.Ordinal));
        CSharpCompilation edited = compilation.ReplaceSyntaxTree(
            unrelated,
            CSharpSyntaxTree.ParseText("public class Other { public int X; public int Y; }", path: unrelated.FilePath));
        driver = driver.RunGenerators(edited);
        GeneratorRunResult result = driver.GetRunResult().Results[0];
        Assert.Equal(IncrementalStepRunReason.Cached, result.TrackedOutputSteps["SourceOutput"].Single().Outputs.Single().Reason);
        Assert.Equal(IncrementalStepRunReason.Cached, result.TrackedSteps["AuditModels"].Single().Outputs.Single().Reason);
    }

    [Fact]
    public void Editing_the_audit_type_reruns_the_output()
    {
        CSharpCompilation compilation = RoslynHost.Compile(Entry);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            [new AuditGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
        driver = driver.RunGenerators(compilation);
        SyntaxTree tree = compilation.SyntaxTrees.Single();
        CSharpCompilation edited = compilation.ReplaceSyntaxTree(
            tree,
            CSharpSyntaxTree.ParseText(Entry.Replace("Entry", "Record", StringComparison.Ordinal), path: tree.FilePath));
        driver = driver.RunGenerators(edited);
        IncrementalStepRunReason reason = driver.GetRunResult().Results[0].TrackedOutputSteps["SourceOutput"].Single().Outputs.Single().Reason;
        Assert.NotEqual(IncrementalStepRunReason.Cached, reason);
    }

    private static string Generated(string source)
    {
        GeneratorRunResult result = Run(RoslynHost.Compile(source)).GetRunResult().Results[0];
        Assert.Empty(result.Diagnostics);
        return result.GeneratedSources.Single().SourceText.ToString();
    }

    private static GeneratorDriver Run(CSharpCompilation compilation)
    {
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new AuditGenerator().AsSourceGenerator()]);
        return driver.RunGenerators(compilation);
    }
}
