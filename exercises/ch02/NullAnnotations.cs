using System.Diagnostics.CodeAnalysis;

namespace DotNetMastery.Chapter02;

public static class NullAnnotations
{
    public static bool TryParsePort([NotNullWhen(true)] string? text, out int port)
    {
        throw new NotImplementedException();
    }

    public static int ParsedLength(string? text)
    {
        throw new NotImplementedException();
    }

    [return: NotNullIfNotNull(nameof(text))]
    public static string? Trimmed(string? text)
    {
        throw new NotImplementedException();
    }

    public static int TrimmedLength(string text)
    {
        throw new NotImplementedException();
    }
}

public sealed class LoadedName
{
    public string? Name { get; private set; }

    [MemberNotNull(nameof(Name))]
    public void Load(string? text)
    {
        throw new NotImplementedException();
    }

    public int LengthAfterLoad(string? text)
    {
        throw new NotImplementedException();
    }
}
