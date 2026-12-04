using System.Globalization;
using System.Text;

namespace DotNetMastery.Chapter01;

public static class UnicodeText
{
    public static int CountRunes(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        int count = 0;
        foreach (Rune _ in text.EnumerateRunes())
        {
            count++;
        }

        return count;
    }

    public static int CountGraphemes(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        return Elements(text).Length;
    }

    public static string ReverseGraphemes(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        string[] elements = Elements(text);
        var builder = new StringBuilder(text.Length);
        for (int i = elements.Length - 1; i >= 0; i--)
        {
            builder.Append(elements[i]);
        }

        return builder.ToString();
    }

    private static string[] Elements(string text)
    {
        // StringInfo walks extended grapheme clusters: combining marks, skin tones, ZWJ sequences.
        var found = Array.Empty<string>();
        TextElementEnumerator enumerator = StringInfo.GetTextElementEnumerator(text);
        while (enumerator.MoveNext())
        {
            string element = enumerator.GetTextElement();
            var grown = new string[found.Length + 1];
            for (int i = 0; i < found.Length; i++)
            {
                grown[i] = found[i];
            }

            grown[found.Length] = element;
            found = grown;
        }

        return found;
    }
}
