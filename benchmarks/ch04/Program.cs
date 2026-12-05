using BenchmarkDotNet.Running;

if (args.Contains("--run"))
{
    BenchmarkRunner.Run<DotNetMastery.Chapter04.Benchmarks.ParseBench>();
    return 0;
}

Console.WriteLine("Benchmarks are not part of CI. From the repo root:");
Console.WriteLine("  dotnet run -c Release --project benchmarks/ch04 -- --run");
return 0;
