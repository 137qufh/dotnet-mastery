using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DotNetMastery.Chapter06;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ResultCodeFix))]
public sealed class ResultCodeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds { get; } = ImmutableArray.Create(ResultAnalyzer.Id);

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        return RegisterCoreAsync(context);
    }

    private async Task RegisterCoreAsync(CodeFixContext context)
    {
        SyntaxNode? root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null || root.FindNode(context.Span).Parent is not MemberAccessExpressionSyntax access)
        {
            return;
        }

        if (access.FirstAncestorOrSelf<MethodDeclarationSyntax>() is null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                "Await the task instead of reading Result",
                cancellationToken => RewriteAsync(context.Document, access, cancellationToken),
                nameof(ResultCodeFix)),
            context.Diagnostics);
    }

    private static async Task<Document> RewriteAsync(Document document, MemberAccessExpressionSyntax access, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        MethodDeclarationSyntax original = access.Ancestors().OfType<MethodDeclarationSyntax>().First();
        string methodName = original.Identifier.ValueText;
        var awaited = SyntaxFactory.AwaitExpression(access.Expression.WithoutTrivia()).WithTriviaFrom(access);
        SyntaxNode replaced = root!.ReplaceNode(access, awaited);
        MethodDeclarationSyntax method = replaced.DescendantNodes().OfType<MethodDeclarationSyntax>()
            .First(candidate => candidate.Identifier.ValueText == methodName);
        if (!method.Modifiers.Any(static modifier => modifier.IsKind(SyntaxKind.AsyncKeyword)))
        {
            SyntaxToken asyncToken = SyntaxFactory.Token(SyntaxKind.AsyncKeyword).WithTrailingTrivia(SyntaxFactory.Space);
            replaced = replaced.ReplaceNode(method, method.AddModifiers(asyncToken));
        }

        return document.WithSyntaxRoot(replaced);
    }
}
