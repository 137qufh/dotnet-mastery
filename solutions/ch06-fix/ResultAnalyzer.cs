using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace DotNetMastery.Chapter06;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ResultAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "CH0601";

    public static readonly DiagnosticDescriptor Rule = new(
        Id,
        "Do not block on Task.Result",
        "Blocking on '{0}.Result' can deadlock a synchronization context or starve the thread pool",
        "Async",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public ResultAnalyzer()
    {
        SupportedDiagnostics = ImmutableArray.Create(Rule);
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; }

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(Analyze, SyntaxKind.SimpleMemberAccessExpression);
    }

    private static void Analyze(SyntaxNodeAnalysisContext context)
    {
        var access = (MemberAccessExpressionSyntax)context.Node;
        if (access.Name is not IdentifierNameSyntax name || name.Identifier.ValueText != "Result")
        {
            return;
        }

        ITypeSymbol? type = context.SemanticModel.GetTypeInfo(access.Expression, context.CancellationToken).Type;
        if (!IsTask(type))
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, name.GetLocation(), access.Expression.ToString()));
    }

    internal static bool IsTask(ITypeSymbol? type)
    {
        if (type is null)
        {
            return false;
        }

        INamedTypeSymbol named = type as INamedTypeSymbol ?? (type.OriginalDefinition as INamedTypeSymbol)!;
        if (named is null)
        {
            return false;
        }

        INamedTypeSymbol definition = named.OriginalDefinition;
        return definition.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks"
            && (definition.Name == "Task" || definition.Name == "ValueTask");
    }
}
