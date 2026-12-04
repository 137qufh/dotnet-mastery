using System.Runtime.InteropServices;

// Example, not an exercise. Exits 1 when a claim below is false.
// Runtime patch and RID differ by machine; only the pinned TFM and major version are fixed.
string? framework = AppContext.TargetFrameworkName;
if (!string.Equals(framework, ".NETCoreApp,Version=v11.0", StringComparison.Ordinal))
{
    Console.Error.WriteLine($"unexpected target framework: {framework}");
    return 1;
}

if (Environment.Version.Major != 11)
{
    Console.Error.WriteLine($"unexpected runtime: {Environment.Version}");
    return 1;
}

string rid = RuntimeInformation.RuntimeIdentifier;
if (string.IsNullOrWhiteSpace(rid))
{
    Console.Error.WriteLine("RuntimeInformation.RuntimeIdentifier was empty.");
    return 1;
}

Console.WriteLine($"framework={framework}");
Console.WriteLine($"runtime={Environment.Version.ToString(3)}");
Console.WriteLine($"rid={rid}");
Console.WriteLine($"description={RuntimeInformation.FrameworkDescription}");
Console.WriteLine("ProbeDemo: ok");
return 0;
