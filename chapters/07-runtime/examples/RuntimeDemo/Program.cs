using System.Reflection;
using System.Runtime.CompilerServices;
using DotNetMastery.Chapter07;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

string[] add = IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.Add))!);
string[] sealedCall = IlReader.OpCodes(typeof(IlSamples).GetMethod(nameof(IlSamples.CallSealed))!);
Console.WriteLine("add=" + string.Join(' ', add));
Console.WriteLine("sealed-il=" + string.Join(' ', sealedCall));
Expect("add", add is ["Ldarg_0", "Ldarg_1", "Add", "Ret"]);
Expect("sealed-il", sealedCall is ["Ldarg_0", "Ldc_i4_1", "Callvirt", "Ret"]);

string core = typeof(object).Assembly.Location;
string token = AssemblyFacts.PublicKeyToken(typeof(object).Assembly);
bool ready = AssemblyFacts.HasReadyToRun(core);
Console.WriteLine("corelib-token=" + token);
Console.WriteLine("corelib-r2r=" + ready);
Expect("token", token == "7CEC85D7BEA7798E");
Expect("r2r", ready);

const int count = 100_000;
int inlined = IlSamples.RepeatInlined(count);
int noinline = IlSamples.RepeatNoInline(count);
int viaSealed = IlSamples.RepeatSealed(new SealedOp(), count);
int viaInterface = IlSamples.RepeatInterface(new OpenOp(), count);
Console.WriteLine($"repeat inlined={inlined} noinline={noinline} sealed={viaSealed} interface={viaInterface}");
Expect("repeat", inlined == count && noinline == count && viaSealed == count && viaInterface == count);

byte[] plugin = CompilePlugin();
UnloadedPlugin unloaded = PluginHost.ExecuteAndUnload(plugin, "SamplePlugin", "Run", 4);
for (int i = 0; i < 10 && unloaded.Context.IsAlive; i++)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
}

Console.WriteLine("plugin=" + unloaded.Value + " alive=" + unloaded.Context.IsAlive);
Expect("plugin", unloaded.Value == 5 && !unloaded.Context.IsAlive);

Console.WriteLine("known=" + ProbeCatalog.KnownCount());
Console.WriteLine("dynamic=" + RuntimeFeature.IsDynamicCodeSupported);
Expect("known", ProbeCatalog.KnownCount() == 2);
Expect("dynamic", RuntimeFeature.IsDynamicCodeSupported);

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("RuntimeDemo: ok");
return 0;

static byte[] CompilePlugin()
{
    var tree = CSharpSyntaxTree.ParseText("""
        public static class SamplePlugin
        {
            public static int Run(int value) => value + 1;
        }
        """);
    string runtime = Path.Combine(Path.GetDirectoryName(typeof(object).Assembly.Location)!, "System.Runtime.dll");
    var references = new List<MetadataReference>
    {
        MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
    };
    if (File.Exists(runtime))
    {
        references.Add(MetadataReference.CreateFromFile(runtime));
    }

    var compilation = CSharpCompilation.Create(
        "RuntimeDemoPlugin",
        [tree],
        references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    using var pe = new MemoryStream();
    EmitResult emit = compilation.Emit(pe);
    if (!emit.Success)
    {
        throw new InvalidOperationException(string.Join(Environment.NewLine, emit.Diagnostics));
    }

    return pe.ToArray();
}
