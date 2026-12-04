using System.Diagnostics.CodeAnalysis;

namespace DotNetMastery.Chapter02;

public static class NullFlow
{
    public static bool TryPick(
        [NotNullWhen(true)] string? text,
        [NotNullWhen(true)] out string? picked)
    {
        if (text is null)
        {
            picked = null;
            return false;
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            picked = null;
            return false;
        }

        picked = trimmed;
        return true;
    }
}
