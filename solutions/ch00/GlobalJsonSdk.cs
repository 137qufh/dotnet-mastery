namespace DotNetMastery.Chapter00;

public static class GlobalJsonSdk
{
    public static bool TryRead(string json, out string version, out string rollForward)
    {
        if (json is null)
        {
            throw new ArgumentNullException(nameof(json));
        }

        version = string.Empty;
        rollForward = string.Empty;
        // First match wins. A second "version" later in the file cannot replace it.
        if (!TryFindString(json, "version", out version))
        {
            return false;
        }

        if (!TryFindString(json, "rollForward", out rollForward))
        {
            return false;
        }

        return true;
    }

    private static bool TryFindString(string json, string key, out string value)
    {
        value = string.Empty;
        string needle = "\"" + key + "\"";
        int start = 0;
        while (start < json.Length)
        {
            int at = json.IndexOf(needle, start, StringComparison.Ordinal);
            if (at < 0)
            {
                return false;
            }

            int i = at + needle.Length;
            while (i < json.Length && char.IsWhiteSpace(json[i]))
            {
                i++;
            }

            if (i >= json.Length || json[i] != ':')
            {
                // `"version"` inside another token. Keep scanning.
                start = at + 1;
                continue;
            }

            i++;
            while (i < json.Length && char.IsWhiteSpace(json[i]))
            {
                i++;
            }

            if (i >= json.Length || json[i] != '"')
            {
                return false;
            }

            i++;
            int begin = i;
            while (i < json.Length && json[i] != '"')
            {
                if (json[i] == '\\')
                {
                    // Escapes are outside this subset. Refuse rather than guess.
                    return false;
                }

                i++;
            }

            if (i >= json.Length)
            {
                return false;
            }

            value = json.Substring(begin, i - begin);
            return true;
        }

        return false;
    }
}
