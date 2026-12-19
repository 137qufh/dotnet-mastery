namespace DotNetMastery.Chapter12;

public sealed class DockerfileReport
{
    public bool MultiStage { get; init; }

    public bool NonRoot { get; init; }

    public bool Chiseled { get; init; }

    public bool HasDotnetSettings { get; init; }

    public bool HasHealthProbe { get; init; }

    public IReadOnlyList<string> Problems { get; init; } = [];
}

public static class DockerfileValidator
{
    public static DockerfileReport Validate(string text)
    {
        throw new NotImplementedException();
    }
}
