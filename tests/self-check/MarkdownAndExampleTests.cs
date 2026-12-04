using System.Text.RegularExpressions;

namespace DotNetMastery.SelfCheck;

public class MarkdownAndExampleTests
{
    [Fact]
    public void MarkdownRelativeLinksResolve()
    {
        string[] files = Directory.EnumerateFiles(Repo.Root, "*.md", SearchOption.AllDirectories)
            .Where(path => !Repo.IsBuildOutput(path) && !path.Contains($"{Path.DirectorySeparatorChar}.git{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToArray();
        Assert.NotEmpty(files);
        var broken = new List<string>();
        foreach (string file in files)
        {
            string visible = StripNonProse(File.ReadAllText(file));
            foreach (Match match in Regex.Matches(visible, @"\[[^\]]*\]\(([^)\s]+)"))
            {
                string target = match.Groups[1].Value;
                if (IsExternal(target))
                {
                    continue;
                }

                string pathPart = target.Split('#')[0];
                if (pathPart.Length == 0)
                {
                    continue;
                }

                pathPart = Uri.UnescapeDataString(pathPart);
                string full = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, pathPart));
                string relative = Path.GetRelativePath(Repo.Root, full);
                if (relative.StartsWith("..", StringComparison.Ordinal))
                {
                    broken.Add($"{file} -> {target} leaves the repository");
                    continue;
                }

                if (!File.Exists(full) && !Directory.Exists(full))
                {
                    broken.Add($"{file} -> {target}");
                }
            }
        }

        Assert.True(broken.Count == 0, string.Join("\n", broken));
    }

    [Fact]
    public async Task ExamplesBuildAndRun()
    {
        string[] projects = Directory.EnumerateFiles(Path.Combine(Repo.Root, "chapters"), "*.csproj", SearchOption.AllDirectories)
            .Where(path => !Repo.IsBuildOutput(path)
                && path.Contains($"{Path.DirectorySeparatorChar}examples{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
        Assert.NotEmpty(projects);
        foreach (string project in projects)
        {
            (int code, string output) = await DotnetCli.RunAsync(
                Repo.Root,
                "run",
                "--project",
                project,
                "--configuration",
                "Release",
                "--nologo");
            Assert.True(code == 0, project + Environment.NewLine + output);
        }
    }

    private static bool IsExternal(string target) =>
        target.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
        || target.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        || target.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase);

    private static string StripNonProse(string markdown)
    {
        string withoutComments = Regex.Replace(markdown, "<!--.*?-->", string.Empty, RegexOptions.Singleline);
        string withoutFences = Regex.Replace(withoutComments, "```.*?```", string.Empty, RegexOptions.Singleline);
        return Regex.Replace(withoutFences, "`[^`\\n]+`", string.Empty);
    }
}
