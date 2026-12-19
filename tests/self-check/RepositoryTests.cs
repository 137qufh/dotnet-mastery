using System.Text.RegularExpressions;

namespace DotNetMastery.SelfCheck;

public class RepositoryTests
{
    private static readonly string[] LinqTokens =
    [
        ".Where(",
        ".Select(",
        ".SelectMany(",
        ".OrderBy(",
        ".OrderByDescending(",
        ".GroupBy(",
        ".ToList(",
        ".ToArray(",
        ".Any(",
        ".All(",
        ".First(",
        ".FirstOrDefault(",
        ".Single(",
        ".SingleOrDefault(",
        ".Sum(",
        ".Distinct(",
        ".Aggregate(",
    ];

    [Fact]
    public void EveryExerciseFileHasAMatchingSolution()
    {
        string exercises = Path.Combine(Repo.Root, "exercises");
        string solutions = Path.Combine(Repo.Root, "solutions");
        string[] exerciseFiles = SourceFiles(exercises);
        string[] solutionFiles = SourceFiles(solutions);
        Assert.Equal(exerciseFiles, solutionFiles);
        Assert.NotEmpty(exerciseFiles);
    }

    [Fact]
    public void PublicSurfaceMatchesBetweenExerciseAndSolution()
    {
        var mismatches = new List<string>();
        foreach (string relative in SourceFiles(Path.Combine(Repo.Root, "exercises")))
        {
            string exercisePath = Path.Combine(Repo.Root, "exercises", relative);
            string solutionPath = Path.Combine(Repo.Root, "solutions", relative);
            IReadOnlyList<string> exerciseApi = Surface.PublicApi(File.ReadAllText(exercisePath), exercisePath);
            IReadOnlyList<string> solutionApi = Surface.PublicApi(File.ReadAllText(solutionPath), solutionPath);
            if (!exerciseApi.SequenceEqual(solutionApi, StringComparer.Ordinal))
            {
                mismatches.Add(relative
                    + "\nexercise:\n  "
                    + string.Join("\n  ", exerciseApi)
                    + "\nsolution:\n  "
                    + string.Join("\n  ", solutionApi));
            }
        }

        Assert.True(mismatches.Count == 0, string.Join("\n\n", mismatches));
    }

    [Fact]
    public void ExerciseMembersAreStubsAndSolutionsAreNot()
    {
        var failures = new List<string>();
        foreach (string relative in SourceFiles(Path.Combine(Repo.Root, "exercises")))
        {
            string exercisePath = Path.Combine(Repo.Root, "exercises", relative);
            string solutionPath = Path.Combine(Repo.Root, "solutions", relative);
            failures.AddRange(Surface.StubViolations(File.ReadAllText(exercisePath), exercisePath, mustBeStub: true));
            failures.AddRange(Surface.StubViolations(File.ReadAllText(solutionPath), solutionPath, mustBeStub: false));
        }

        Assert.True(failures.Count == 0, string.Join("\n", failures));
    }

    [Fact]
    public void ExerciseAndSolutionProjectsShareAssemblyIdentity()
    {
        foreach (string chapter in Directory.EnumerateDirectories(Path.Combine(Repo.Root, "exercises")))
        {
            string name = Path.GetFileName(chapter);
            string exerciseProject = Directory.EnumerateFiles(chapter, "*.csproj").Single();
            string solutionProject = Directory.EnumerateFiles(Path.Combine(Repo.Root, "solutions", name), "*.csproj").Single();
            string exercise = File.ReadAllText(exerciseProject);
            string solution = File.ReadAllText(solutionProject);
            Assert.Equal(MsBuildProperty(exercise, "AssemblyName"), MsBuildProperty(solution, "AssemblyName"));
            Assert.Equal(MsBuildProperty(exercise, "RootNamespace"), MsBuildProperty(solution, "RootNamespace"));
        }
    }

    [Fact]
    public void ChapterTestProjectsCanSwitchCourseMode()
    {
        string[] projects = Directory.EnumerateFiles(Path.Combine(Repo.Root, "chapters"), "*.csproj", SearchOption.AllDirectories)
            .Concat(Directory.EnumerateFiles(Path.Combine(Repo.Root, "capstone", "tests"), "*.csproj"))
            .Where(path => !Repo.IsBuildOutput(path) && path.Contains($"{Path.DirectorySeparatorChar}tests{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToArray();
        Assert.NotEmpty(projects);
        foreach (string project in projects)
        {
            string text = File.ReadAllText(project);
            Assert.Contains("CourseMode", text, StringComparison.Ordinal);
            Assert.Contains("exercises", text, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("solutions", text, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void EarlySolutionsDoNotCallLinq()
    {
        string[] chapters = ["ch00", "ch01"];
        var hits = new List<string>();
        foreach (string chapter in chapters)
        {
            string root = Path.Combine(Repo.Root, "solutions", chapter);
            foreach (string relative in SourceFiles(root))
            {
                string path = Path.Combine(root, relative);
                string text = File.ReadAllText(path);
                foreach (string token in LinqTokens)
                {
                    if (text.Contains(token, StringComparison.Ordinal))
                    {
                        hits.Add(path + " contains " + token);
                    }
                }
            }
        }

        Assert.True(hits.Count == 0, string.Join("\n", hits));
    }

    private static string[] SourceFiles(string root)
    {
        if (!Directory.Exists(root))
        {
            return [];
        }

        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Repo.IsBuildOutput(path))
            .Select(path => Path.GetRelativePath(root, path))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
    }

    private static string MsBuildProperty(string project, string name)
    {
        Match match = Regex.Match(project, "<" + name + ">([^<]+)</" + name + ">");
        Assert.True(match.Success, name + " is missing.");
        return match.Groups[1].Value.Trim();
    }
}
