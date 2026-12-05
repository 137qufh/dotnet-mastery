using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace DotNetMastery.Chapter06;

[Generator]
public sealed class AuditGenerator : IIncrementalGenerator
{
    public const string DiagnosticId = "AUDIT001";

    public static readonly DiagnosticDescriptor NotPartial = new(
        DiagnosticId,
        "Audit type must be partial",
        "Type '{0}' is marked with AuditDescribe but is not a partial class",
        "Audit",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        IncrementalValuesProvider<AuditModel> models = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "DotNetMastery.Chapter06.AuditDescribeAttribute",
                static (node, _) => node is ClassDeclarationSyntax,
                static (syntax, _) => Create(syntax))
            .Where(static model => model.HintName.Length > 0)
            .WithTrackingName("AuditModels");

        context.RegisterSourceOutput(models, static (source, model) =>
        {
            if (model.Diagnostic is not null)
            {
                source.ReportDiagnostic(model.Diagnostic);
                return;
            }

            if (model.HintName.Length == 0)
            {
                return;
            }

            source.AddSource(model.HintName, SourceText.From(model.Source, Encoding.UTF8));
        });
    }

    internal sealed class AuditModel : IEquatable<AuditModel>
    {
        public AuditModel(string hintName, string source, object diagnostic)
        {
            HintName = hintName;
            Source = source;
            Diagnostic = diagnostic as Diagnostic;
        }

        public string HintName { get; }

        public string Source { get; }

        public Diagnostic Diagnostic { get; }

        public bool Equals(AuditModel other)
        {
            if (other is null)
            {
                return false;
            }

            return HintName == other.HintName
                && Source == other.Source
                && (Diagnostic is null) == (other.Diagnostic is null);
        }

        public override bool Equals(object obj) => Equals(obj as AuditModel);

        public override int GetHashCode()
        {
            int hash = HintName.GetHashCode();
            hash = (hash * 31) ^ Source.GetHashCode();
            hash = (hash * 31) ^ (Diagnostic is null ? 0 : 1);
            return hash;
        }
    }

        private static AuditModel Create(GeneratorAttributeSyntaxContext context)
        {
            if (context.TargetSymbol is not INamedTypeSymbol type || context.TargetNode is not ClassDeclarationSyntax declaration)
            {
                return new AuditModel(string.Empty, string.Empty, null);
            }

            if (type.ContainingType is not null)
            {
                return new AuditModel(string.Empty, string.Empty, null);
            }

            string auditName = Argument(context.Attributes[0]) ?? type.Name;
            bool partial = false;
            foreach (SyntaxToken modifier in declaration.Modifiers)
            {
                if (modifier.IsKind(SyntaxKind.PartialKeyword))
                {
                    partial = true;
                    break;
                }
            }

            string hint = Sanitize(type.ToDisplayString()) + ".Audit.g.cs";
            if (!partial)
            {
                return new AuditModel(hint, string.Empty, Diagnostic.Create(NotPartial, declaration.Identifier.GetLocation(), type.Name));
            }

            var properties = new List<(string Label, string Member, string Type)>();
            foreach (ISymbol member in type.GetMembers())
            {
                if (member is not IPropertySymbol property || property.IsStatic || property.IsIndexer || property.GetMethod is null)
                {
                    continue;
                }

                AttributeData attribute = null;
                foreach (AttributeData candidate in property.GetAttributes())
                {
                    if (candidate.AttributeClass?.Name == "AuditDescribeAttribute")
                    {
                        attribute = candidate;
                        break;
                    }
                }

                if (attribute is null)
                {
                    continue;
                }

                properties.Add((Argument(attribute) ?? property.Name, property.Name, property.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
            }

            return new AuditModel(hint, Render(type, auditName, properties), null);
        }

        private static string Argument(AttributeData attribute)
        {
            if (attribute.ConstructorArguments.Length == 0)
            {
                return null;
            }

            return attribute.ConstructorArguments[0].Value as string;
        }

        private static string Render(INamedTypeSymbol type, string auditName, List<(string Label, string Member, string Type)> properties)
        {
            var builder = new StringBuilder();
            builder.AppendLine("// <auto-generated />");
            builder.AppendLine("#nullable enable");
            string ns = type.ContainingNamespace is { IsGlobalNamespace: false } space ? space.ToDisplayString() : string.Empty;
            if (ns.Length > 0)
            {
                builder.Append("namespace ").Append(ns).AppendLine(";");
                builder.AppendLine();
            }

            builder.Append("partial class ").Append(type.Name).AppendLine();
            builder.AppendLine("{");
            builder.Append("    public override string ToString() => ");
            builder.Append(Quote(auditName));
            foreach ((string label, string member, _) in properties)
            {
                builder.Append(" + \" ").Append(Escape(label)).Append("=\" + ");
                builder.Append("global::System.Convert.ToString(this.").Append(member);
                builder.Append(", global::System.Globalization.CultureInfo.InvariantCulture)");
            }

            builder.AppendLine(";");
            builder.Append("    public bool AuditEquals(").Append(type.Name).AppendLine("? other)");
            builder.AppendLine("    {");
            builder.AppendLine("        if (other is null) return false;");
            if (properties.Count == 0)
            {
                builder.AppendLine("        return true;");
            }
            else
            {
                builder.Append("        return ");
                for (int i = 0; i < properties.Count; i++)
                {
                    if (i > 0)
                    {
                        builder.Append(" && ");
                    }

                    (string _, string member, string propertyType) = properties[i];
                    builder.Append("global::System.Collections.Generic.EqualityComparer<").Append(propertyType);
                    builder.Append(">.Default.Equals(this.").Append(member).Append(", other.").Append(member).Append(')');
                }

                builder.AppendLine(";");
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");
            return builder.ToString();
        }

        private static string Quote(string text) => "\"" + Escape(text) + "\"";

        private static string Escape(string text) => text.Replace("\\", "\\\\").Replace("\"", "\\\"");

        private static string Sanitize(string name)
        {
            var builder = new StringBuilder(name.Length);
            foreach (char character in name)
            {
                builder.Append(char.IsLetterOrDigit(character) ? character : '_');
            }

            return builder.ToString();
        }
}
