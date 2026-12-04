namespace DotNetMastery.SelfCheck;

internal static class Repo
{
    public static string Root { get; } = FindRoot();

    public static bool IsBuildOutput(string path)
    {
        string[] parts = path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] is "bin" or "obj")
            {
                return true;
            }
        }

        return false;
    }

    private static string FindRoot()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string candidate = dir.FullName;
            if (File.Exists(Path.Combine(candidate, "global.json"))
                && File.Exists(Path.Combine(candidate, "Directory.Build.props")))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new InvalidOperationException($"Repository root not found from {AppContext.BaseDirectory}.");
    }
}
