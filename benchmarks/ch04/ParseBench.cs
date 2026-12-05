using System.Globalization;
using BenchmarkDotNet.Attributes;
using DotNetMastery.Chapter04;

namespace DotNetMastery.Chapter04.Benchmarks;

[MemoryDiagnoser]
#pragma warning disable CA1822 // BenchmarkDotNet invokes instance methods.
public class ParseBench
{
    private const string Line = "fix parser,bug,12";

    [Benchmark(Baseline = true)]
    public int Split()
    {
        string[] parts = Line.Split(',');
        return int.Parse(parts[2], CultureInfo.InvariantCulture);
    }

    [Benchmark]
    public int Span()
    {
        Span<char> title = stackalloc char[32];
        Span<char> tag = stackalloc char[16];
        LineParser.TryParse(Line, title, tag, out _, out _, out int minutes);
        return minutes;
    }
}
#pragma warning restore CA1822
