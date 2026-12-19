using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace DotNetMastery.Capstone.Audit;

[Generator]
public sealed class AuditGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(static production =>
        {
            const string source = """
                namespace DotNetMastery.Capstone;

                public static class AuditCatalog
                {
                    public static string Describe(string title)
                    {
                        return "audit:" + title;
                    }
                }
                """;
            production.AddSource("AuditCatalog.g.cs", SourceText.From(source, Encoding.UTF8));
        });
    }
}
