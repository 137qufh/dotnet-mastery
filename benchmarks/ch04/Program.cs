using BenchmarkDotNet.Running;

if (args.Contains("--run"))
{
    BenchmarkRunner.Run<DotNetMastery.Chapter04.Benchmarks.ParseBench>();
    return 0;
}

Console.WriteLine("Benchmarks are not part of CI. BenchmarkDotNet 0.15.8 cannot name the .NET 11 runtime; this project uses 0.16.0-preview.2.");
Console.WriteLine("  dotnet run -c Release --project benchmarks/ch04 -- --run");
return 0;
