using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DotNetMastery.Chapter06.Tests;

public class InterceptorTests
{
    [Fact]
    public void Interceptors_are_off_until_the_namespace_is_opted_in()
    {
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            namespace Interceptors
            {
                public static class Hook
                {
                    [InterceptsLocation("File0.cs", 1, 1)]
                    public static void Replacement() { }
                }
            }
            namespace System.Runtime.CompilerServices
            {
                [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
                sealed class InterceptsLocationAttribute : Attribute
                {
                    public InterceptsLocationAttribute(string filePath, int line, int column) { }
                }
            }
            """;
        CSharpCompilation compilation = RoslynHost.Compile(source);
        Assert.Contains(compilation.GetDiagnostics(), diagnostic => diagnostic.Id == "CS9137");
    }
}
