using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using DotNetMastery.Chapter06;

var failures = new List<string>();
void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

var adder = new Adder();
MethodInfo method = typeof(Adder).GetMethod(nameof(Adder.Add))!;
var typed = method.CreateDelegate<Func<Adder, int, int, int>>();
ParameterExpression target = Expression.Parameter(typeof(Adder), "target");
ParameterExpression left = Expression.Parameter(typeof(int), "left");
ParameterExpression right = Expression.Parameter(typeof(int), "right");
Func<Adder, int, int, int> compiled = Expression.Lambda<Func<Adder, int, int, int>>(
    Expression.Call(target, method, left, right), target, left, right).Compile();
const int calls = 100_000;
long invokeUs = Time(() =>
{
    int sink = 0;
    object[] args = [1, 2];
    for (int i = 0; i < calls; i++)
    {
        sink += (int)method.Invoke(adder, args)!;
    }

    return sink;
});
long delegateUs = Time(() =>
{
    int sink = 0;
    for (int i = 0; i < calls; i++)
    {
        sink += typed(adder, 1, 2);
    }

    return sink;
});
long expressionUs = Time(() =>
{
    int sink = 0;
    for (int i = 0; i < calls; i++)
    {
        sink += compiled(adder, 1, 2);
    }

    return sink;
});
object[] reused = [1, 2];
method.Invoke(adder, reused);
typed(adder, 1, 2);
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    _ = method.Invoke(adder, reused);
}

long afterInvoke = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    _ = typed(adder, 1, 2);
}

long afterDelegate = GC.GetAllocatedBytesForCurrentThread();
Console.WriteLine($"calls={calls} invoke-us={invokeUs} delegate-us={delegateUs} expression-us={expressionUs}");
Console.WriteLine($"invoke-1000-bytes={afterInvoke - before} delegate-1000-bytes={afterDelegate - afterInvoke}");
Expect("invoke-slower", invokeUs > delegateUs);
Expect("invoke-allocates", afterInvoke - before > 0 && afterDelegate == afterInvoke);

var vault = new Vault();
int added = VaultAccess.Add(vault, 4);
Console.WriteLine("unsafe-accessor=" + added + " total=" + vault.Total);
Expect("unsafe", added == 4 && vault.Total == 4);

Type closed = Generics.Close(typeof(List<>), typeof(int));
Console.WriteLine("closed=" + closed.Name);
Console.WriteLine("is-definition=" + Generics.IsDefinition(typeof(List<>)));
Expect("generic", closed == typeof(List<int>) && Generics.IsDefinition(typeof(List<>)));

Console.WriteLine("type-inherit=" + AttributeReader.InheritedName(typeof(DerivedMark)));
Console.WriteLine("type-declared=" + (AttributeReader.DeclaredName(typeof(DerivedMark)) ?? "none"));
Expect("attribute", AttributeReader.InheritedName(typeof(DerivedMark)) == "base" && AttributeReader.DeclaredName(typeof(DerivedMark)) is null);

const string interceptor = """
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
CSharpCompilation compilation = CSharpCompilation.Create(
    "Intercept",
    [CSharpSyntaxTree.ParseText(interceptor)],
    [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
string ids = string.Join(",", compilation.GetDiagnostics().Select(diagnostic => diagnostic.Id).Where(id => id is "CS9137" or "CS9270"));
Console.WriteLine("interceptor-ids=" + ids);
Expect("interceptor", ids.Contains("CS9137", StringComparison.Ordinal));

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("MetaDemo: ok");
return 0;

static long Time(Func<int> body)
{
    int warm = body();
    var watch = Stopwatch.StartNew();
    int sink = body();
    watch.Stop();
    if (sink < 0 && sink == warm)
    {
        Console.WriteLine(sink);
    }

    return (long)watch.Elapsed.TotalMicroseconds;
}

sealed class DerivedMark : BaseMark;

[AuditDescribe("base")]
class BaseMark;

sealed class Adder
{
    private int _calls;

    public int Add(int left, int right)
    {
        _calls++;
        return left + right;
    }
}
