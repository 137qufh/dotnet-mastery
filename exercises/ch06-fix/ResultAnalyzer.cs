using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace DotNetMastery.Chapter06;

public sealed class ResultAnalyzer : DiagnosticAnalyzer
{
    public const string Id = "CH0601";

    public ResultAnalyzer()
    {
        throw new NotImplementedException();
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; }

    public override void Initialize(AnalysisContext context)
    {
        throw new NotImplementedException();
    }
}
