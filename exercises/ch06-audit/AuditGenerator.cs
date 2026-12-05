using System;
using Microsoft.CodeAnalysis;

namespace DotNetMastery.Chapter06;

public sealed class AuditGenerator : IIncrementalGenerator
{
    public const string DiagnosticId = "AUDIT001";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        throw new NotImplementedException();
    }
}
