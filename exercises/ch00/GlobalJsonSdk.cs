namespace DotNetMastery.Chapter00;

public static class GlobalJsonSdk
{
    // A subset reader: first "version" string and first "rollForward" string.
    // No comments, no escapes. Missing either key returns false.
    public static bool TryRead(string json, out string version, out string rollForward)
    {
        throw new NotImplementedException();
    }
}
