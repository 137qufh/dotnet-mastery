using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace DotNetMastery.Chapter06.Tests;

public class AnalyzerTests
{
    [Fact]
    public void Result_on_a_task_is_reported()
    {
        const string source = """
            using System.Threading.Tasks;
            class C { Task<int> M() { Task<int> task = Task.FromResult(1); return task.Result; } }
            """;
        Diagnostic diagnostic = RoslynHost.Analyze(source).Single(item => item.Id == ResultAnalyzer.Id);
        Assert.Contains("task.Result", diagnostic.GetMessage(), StringComparison.Ordinal);
        Assert.Equal(DiagnosticSeverity.Warning, diagnostic.Severity);
    }

    [Fact]
    public void Result_on_an_ordinary_property_is_quiet()
    {
        const string source = """
            class Box { public int Result { get; set; } }
            class C { int M() { var box = new Box(); return box.Result; } }
            """;
        Assert.DoesNotContain(RoslynHost.Analyze(source), diagnostic => diagnostic.Id == ResultAnalyzer.Id);
    }

    [Fact]
    public async Task The_code_fix_awaits_and_marks_the_method_async()
    {
        const string source = """
            using System.Threading.Tasks;
            class C { Task<int> M() { Task<int> task = Task.FromResult(1); return task.Result; } }
            """;
        string fixedSource = await ApplyFix(source);
        Assert.Contains("async Task<int> M()", fixedSource, StringComparison.Ordinal);
        Assert.Contains("return await task;", fixedSource, StringComparison.Ordinal);
        Assert.DoesNotContain(".Result", fixedSource, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_already_async_method_is_not_marked_twice()
    {
        const string source = """
            using System.Threading.Tasks;
            class C { async Task M() { Task<int> task = Task.FromResult(1); _ = task.Result; await Task.Yield(); } }
            """;
        string fixedSource = await ApplyFix(source);
        Assert.Contains("await task;", fixedSource, StringComparison.Ordinal);
        Assert.DoesNotContain("async async", fixedSource, StringComparison.Ordinal);
    }

    private static async Task<string> ApplyFix(string source)
    {
        CSharpCompilation compilation = RoslynHost.Compile(source);
        Diagnostic diagnostic = compilation.WithAnalyzers([new ResultAnalyzer()]).GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult()
            .Single(item => item.Id == ResultAnalyzer.Id);
        var workspace = new AdhocWorkspace();
        Project project = workspace.AddProject("User", LanguageNames.CSharp).AddMetadataReferences(compilation.References);
        Document document = project.AddDocument("File0.cs", SourceText.From(source));
        CodeAction? fix = null;
        var context = new CodeFixContext(document, diagnostic, (action, _) => fix = action, CancellationToken.None);
        await new ResultCodeFix().RegisterCodeFixesAsync(context);
        Assert.NotNull(fix);
        ImmutableArray<CodeActionOperation> operations = await fix!.GetOperationsAsync(CancellationToken.None);
        var apply = Assert.IsType<ApplyChangesOperation>(operations.Single());
        Document changed = apply.ChangedSolution.GetDocument(document.Id)!;
        return (await changed.GetTextAsync()).ToString();
    }
}
