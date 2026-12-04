using System.Diagnostics.CodeAnalysis;

namespace DotNetMastery.Chapter02;

public static class NullFlow
{
    public static bool TryPick(
        [NotNullWhen(true)] string? text,
        [NotNullWhen(true)] out string? picked)
    {
        throw new NotImplementedException();
    }
}
