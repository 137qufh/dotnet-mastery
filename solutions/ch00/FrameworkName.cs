namespace DotNetMastery.Chapter00;

public static class FrameworkName
{
    private const string Prefix = ".NETCoreApp,Version=v";

    public static bool TryParseCoreApp(string targetFrameworkName, out int major, out int minor)
    {
        if (targetFrameworkName is null)
        {
            throw new ArgumentNullException(nameof(targetFrameworkName));
        }

        major = 0;
        minor = 0;
        if (!targetFrameworkName.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return false;
        }

        // Reuse the TFM rules on the numeric tail. "net11.0" is not accepted here on its own.
        // Built by hand so this chapter does not need Span<T>.
        int tail = targetFrameworkName.Length - Prefix.Length;
        var moniker = new char[3 + tail];
        moniker[0] = 'n';
        moniker[1] = 'e';
        moniker[2] = 't';
        for (int i = 0; i < tail; i++)
        {
            moniker[3 + i] = targetFrameworkName[Prefix.Length + i];
        }

        return Tfm.TryParseNetCoreApp(new string(moniker), out major, out minor);
    }
}
