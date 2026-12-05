using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace DotNetMastery.Chapter06.Tests;

internal static class RoslynHost
{
    public static CSharpCompilation Compile(params string[] sources)
    {
        var trees = new List<SyntaxTree>();
        for (int i = 0; i < sources.Length; i++)
        {
            trees.Add(CSharpSyntaxTree.ParseText(sources[i], path: "File" + i + ".cs"));
        }

        return CSharpCompilation.Create(
            "User",
            trees,
            References(),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    }

    public static ImmutableArray<Diagnostic> Analyze(string source)
    {
        CompilationWithAnalyzers withAnalyzers = Compile(source).WithAnalyzers([new ResultAnalyzer()]);
        return withAnalyzers.GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
    }

    private static IEnumerable<MetadataReference> References()
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var references = new List<MetadataReference>();
        foreach (Assembly assembly in new[]
        {
            typeof(object).Assembly,
            typeof(Attribute).Assembly,
            typeof(Enumerable).Assembly,
            typeof(Task).Assembly,
            typeof(AuditDescribeAttribute).Assembly,
            typeof(Console).Assembly,
        })
        {
            if (seen.Add(assembly.Location))
            {
                references.Add(MetadataReference.CreateFromFile(assembly.Location));
            }
        }

        string directory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        foreach (string name in new[] { "System.Runtime.dll", "System.Console.dll", "System.Linq.dll", "System.Collections.dll" })
        {
            string path = Path.Combine(directory, name);
            if (File.Exists(path) && seen.Add(path))
            {
                references.Add(MetadataReference.CreateFromFile(path));
            }
        }

        return references;
    }
}
