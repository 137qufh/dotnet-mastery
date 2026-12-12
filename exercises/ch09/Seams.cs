namespace DotNetMastery.Chapter09;

public sealed class HoldGate
{
    public Task Arrived()
    {
        throw new NotImplementedException();
    }

    public void Enter()
    {
        throw new NotImplementedException();
    }

    public Task WaitAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public void Release()
    {
        throw new NotImplementedException();
    }
}

public sealed class StreamProbe
{
    public int ReadFrames()
    {
        throw new NotImplementedException();
    }

    public Task First()
    {
        throw new NotImplementedException();
    }

    public void Frame()
    {
        throw new NotImplementedException();
    }

    public void Finish()
    {
        throw new NotImplementedException();
    }

    public Task Done()
    {
        throw new NotImplementedException();
    }
}

public sealed class CatalogCounter
{
    public int Read()
    {
        throw new NotImplementedException();
    }

    public string Next()
    {
        throw new NotImplementedException();
    }
}

public sealed class StatsCounter
{
    public int Read()
    {
        throw new NotImplementedException();
    }

    public int Next()
    {
        throw new NotImplementedException();
    }
}

public static class JournalTokens
{
    public const string Issuer = "dotnet-mastery";

    public const string Audience = "journal";

    public static string Create(string signingKey, string subject)
    {
        throw new NotImplementedException();
    }
}
