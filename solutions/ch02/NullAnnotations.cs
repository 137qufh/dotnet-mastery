using System.Diagnostics.CodeAnalysis;

namespace DotNetMastery.Chapter02;

public static class NullAnnotations
{
    public static bool TryParsePort([NotNullWhen(true)] string? text, out int port)
    {
        port = 0;
        if (text is null)
        {
            return false;
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0 || trimmed.Length > 5)
        {
            return false;
        }

        int value = 0;
        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];
            if (c < '0' || c > '9')
            {
                return false;
            }

            value = checked(value * 10 + (c - '0'));
        }

        if (value > 65535)
        {
            return false;
        }

        port = value;
        return true;
    }

    public static int ParsedLength(string? text)
    {
        if (!TryParsePort(text, out _))
        {
            return -1;
        }

        // NotNullWhen(true) is what makes text.Length legal here.
        return text.Length;
    }

    [return: NotNullIfNotNull(nameof(text))]
    public static string? Trimmed(string? text)
    {
        if (text is null)
        {
            return null;
        }

        return text.Trim();
    }

    public static int TrimmedLength(string text)
    {
        return Trimmed(text).Length;
    }
}

public sealed class LoadedName
{
    public string? Name { get; private set; }

    [MemberNotNull(nameof(Name))]
    public void Load(string? text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Name is required.", nameof(text));
        }

        Name = trimmed;
    }

    public int LengthAfterLoad(string? text)
    {
        Load(text);
        return Name.Length;
    }
}
