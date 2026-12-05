namespace DotNetMastery.Chapter07;

public static class ProbeReport
{
    public static string[] Describe(string path)
    {
        bool ready = AssemblyFacts.HasReadyToRun(path);
        string name = System.Reflection.AssemblyName.GetAssemblyName(path).Name ?? "";
        string token = AssemblyNameToken(path);
        string[] types = AssemblyFacts.DefinedTypeNames(path);
        string[] reflection = AssemblyFacts.ReflectionMembers(path);
        return
        [
            "name=" + name,
            "token=" + token,
            "readytorun=" + (ready ? "true" : "false"),
            "types=" + types.Length,
            "reflection=" + string.Join(",", reflection),
        ];
    }

    private static string AssemblyNameToken(string path)
    {
        System.Reflection.AssemblyName name = System.Reflection.AssemblyName.GetAssemblyName(path);
        byte[]? token = name.GetPublicKeyToken();
        return token is null || token.Length == 0 ? "" : Convert.ToHexString(token);
    }
}
