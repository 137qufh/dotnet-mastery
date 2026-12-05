using System.Runtime.CompilerServices;
using DotNetMastery.Chapter07;

int known = ProbeCatalog.KnownCount();
Console.WriteLine("known=" + known);
Console.WriteLine("dynamic=" + RuntimeFeature.IsDynamicCodeSupported);
if (known != 2)
{
    return 1;
}

Console.WriteLine("AotProbe: ok");
return 0;
