using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DotNetMastery.SelfCheck;

internal static class Surface
{
    public static IReadOnlyList<string> PublicApi(string source, string path)
    {
        CompilationUnitSyntax root = Parse(source, path);
        var items = new List<string>();
        foreach (BaseTypeDeclarationSyntax type in root.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        {
            if (!IsPublic(type.Modifiers))
            {
                continue;
            }

            string prefix = Prefix(type);
            items.Add(DescribeType(type, prefix));
            if (type is TypeDeclarationSyntax typed)
            {
                foreach (MemberDeclarationSyntax member in typed.Members)
                {
                    if (member is BaseTypeDeclarationSyntax)
                    {
                        continue;
                    }

                    string described = DescribeMember(member, prefix + type.Identifier.ValueText + ".");
                    if (described.Length > 0)
                    {
                        items.Add(described);
                    }
                }
            }
        }

        items.Sort(StringComparer.Ordinal);
        return items;
    }

    public static List<string> StubViolations(string source, string path, bool mustBeStub)
    {
        CompilationUnitSyntax root = Parse(source, path);
        var failures = new List<string>();
        foreach (BaseMethodDeclarationSyntax method in root.DescendantNodes().OfType<BaseMethodDeclarationSyntax>())
        {
            if (method.Body is null && method.ExpressionBody is null)
            {
                continue;
            }

            bool stub = IsStub(method);
            if (mustBeStub && !stub)
            {
                failures.Add($"{path}: {MethodName(method)} must throw new NotImplementedException() and do nothing else.");
            }

            if (!mustBeStub && stub)
            {
                failures.Add($"{path}: {MethodName(method)} is still a NotImplementedException stub.");
            }
        }

        if (mustBeStub)
        {
            foreach (AccessorDeclarationSyntax accessor in root.DescendantNodes().OfType<AccessorDeclarationSyntax>())
            {
                if (accessor.Body is not null || accessor.ExpressionBody is not null)
                {
                    failures.Add($"{path}: exercise property accessors stay auto-properties; put behavior in methods or the solution.");
                }
            }
        }

        return failures;
    }

    private static CompilationUnitSyntax Parse(string source, string path)
    {
        SyntaxTree tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp15), path);
        Diagnostic[] errors = tree.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (errors.Length > 0)
        {
            throw new InvalidOperationException(path + ": " + errors[0].ToString());
        }

        return tree.GetCompilationUnitRoot();
    }

    private static bool IsPublic(SyntaxTokenList modifiers) =>
        modifiers.Any(m => m.IsKind(SyntaxKind.PublicKeyword));

    private static string Prefix(SyntaxNode node)
    {
        var names = new Stack<string>();
        for (SyntaxNode? current = node.Parent; current is not null; current = current.Parent)
        {
            if (current is BaseTypeDeclarationSyntax type)
            {
                names.Push(type.Identifier.ValueText);
            }
        }

        return names.Count == 0 ? string.Empty : string.Join('.', names) + ".";
    }

    private static string DescribeType(BaseTypeDeclarationSyntax type, string prefix)
    {
        string kind = type switch
        {
            RecordDeclarationSyntax record when record.ClassOrStructKeyword.IsKind(SyntaxKind.StructKeyword) => "record struct",
            RecordDeclarationSyntax => "record",
            StructDeclarationSyntax => "struct",
            InterfaceDeclarationSyntax => "interface",
            EnumDeclarationSyntax => "enum",
            _ => "class",
        };
        string parameters = string.Empty;
        if (type is RecordDeclarationSyntax recordType && recordType.ParameterList is not null)
        {
            parameters = Parameters(recordType.ParameterList);
        }
        string enums = type is EnumDeclarationSyntax enumType ? " " + EnumMembers(enumType) : string.Empty;
        return Join(Modifiers(type.Modifiers), kind, prefix + type.Identifier.ValueText + parameters) + enums;
    }

    private static string EnumMembers(EnumDeclarationSyntax enumType)
    {
        var parts = new List<string>();
        foreach (EnumMemberDeclarationSyntax member in enumType.Members)
        {
            string value = member.EqualsValue is null ? string.Empty : member.EqualsValue.Value.ToString();
            parts.Add(value.Length == 0 ? member.Identifier.ValueText : member.Identifier.ValueText + "=" + value);
        }

        return "{" + string.Join(",", parts) + "}";
    }

    private static string DescribeMember(MemberDeclarationSyntax member, string prefix)
    {
        switch (member)
        {
            case MethodDeclarationSyntax method when IsPublic(method.Modifiers):
                return Join(Modifiers(method.Modifiers), method.ReturnType.ToString(), prefix + method.Identifier.ValueText + Parameters(method.ParameterList));
            case ConstructorDeclarationSyntax ctor when IsPublic(ctor.Modifiers):
                return Join(Modifiers(ctor.Modifiers), prefix.TrimEnd('.') + Parameters(ctor.ParameterList));
            case OperatorDeclarationSyntax op when IsPublic(op.Modifiers):
                return Join(Modifiers(op.Modifiers), op.ReturnType.ToString(), prefix + "operator " + op.OperatorToken.Text + Parameters(op.ParameterList));
            case ConversionOperatorDeclarationSyntax conversion when IsPublic(conversion.Modifiers):
                string word = conversion.ImplicitOrExplicitKeyword.Text;
                return Join(Modifiers(conversion.Modifiers), word, "operator", conversion.Type.ToString(), Parameters(conversion.ParameterList));
            case PropertyDeclarationSyntax property when IsPublic(property.Modifiers):
                return Join(Modifiers(property.Modifiers), property.Type.ToString(), prefix + property.Identifier.ValueText, "{ " + Accessors(property) + " }");
            default:
                return string.Empty;
        }
    }

    private static string Accessors(PropertyDeclarationSyntax property)
    {
        if (property.ExpressionBody is not null)
        {
            return "get";
        }

        if (property.AccessorList is null)
        {
            return string.Empty;
        }

        var words = new List<string>();
        foreach (AccessorDeclarationSyntax accessor in property.AccessorList.Accessors)
        {
            words.Add(accessor.Keyword.ValueText);
        }

        return string.Join(' ', words);
    }

    private static string Parameters(ParameterListSyntax list)
    {
        var parts = new List<string>();
        foreach (ParameterSyntax parameter in list.Parameters)
        {
            string mods = Modifiers(parameter.Modifiers);
            string type = parameter.Type?.ToString() ?? string.Empty;
            string name = parameter.Identifier.ValueText;
            string head = Join(mods, type, name);
            if (parameter.Default is not null)
            {
                head = head + " = " + parameter.Default.Value;
            }

            parts.Add(head);
        }

        return "(" + string.Join(", ", parts) + ")";
    }

    private static string Modifiers(SyntaxTokenList modifiers)
    {
        var words = new List<string>();
        foreach (SyntaxToken modifier in modifiers)
        {
            words.Add(modifier.ValueText);
        }

        return string.Join(' ', words);
    }

    private static string Join(params string[] parts)
    {
        var kept = new List<string>();
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
            {
                kept.Add(parts[i]);
            }
        }

        return string.Join(' ', kept);
    }

    private static bool IsStub(BaseMethodDeclarationSyntax method)
    {
        if (method.Body is { } body)
        {
            return body.Statements.Count == 1 && IsThrow(body.Statements[0]);
        }

        if (method.ExpressionBody is { } arrow && arrow.Expression is ThrowExpressionSyntax thrown)
        {
            return IsCreation(thrown.Expression);
        }

        return false;
    }

    private static bool IsThrow(StatementSyntax statement) =>
        statement is ThrowStatementSyntax thrown && IsCreation(thrown.Expression);

    private static bool IsCreation(ExpressionSyntax? expression)
    {
        if (expression is not ObjectCreationExpressionSyntax creation)
        {
            return false;
        }

        if (creation.ArgumentList is { Arguments.Count: > 0 })
        {
            return false;
        }

        string type = creation.Type.ToString();
        return type is "NotImplementedException" or "System.NotImplementedException" or "global::System.NotImplementedException";
    }

    private static string MethodName(BaseMethodDeclarationSyntax method) =>
        method switch
        {
            MethodDeclarationSyntax named => named.Identifier.ValueText,
            ConstructorDeclarationSyntax ctor => ctor.Identifier.ValueText + Parameters(ctor.ParameterList),
            _ => method.Kind().ToString(),
        };
}
