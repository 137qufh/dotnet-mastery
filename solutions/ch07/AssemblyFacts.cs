using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace DotNetMastery.Chapter07;

public static class AssemblyFacts
{
    // READYTORUN_SIGNATURE in the runtime headers. The public debug-directory enum does not name it.
    private const uint ReadyToRunSignature = 0x00525452;

    private static readonly HashSet<string> ReflectionNames = new(StringComparer.Ordinal)
    {
        "GetMethod",
        "GetMethods",
        "GetType",
        "LoadFrom",
        "LoadFromStream",
        "DefineDynamicAssembly",
        "CreateInstance",
    };

    public static string PublicKeyToken(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        byte[]? token = assembly.GetName().GetPublicKeyToken();
        return token is null || token.Length == 0 ? "" : Convert.ToHexString(token);
    }

    public static bool HasReadyToRun(string path)
    {
        using PEReader pe = Open(path);
        DirectoryEntry native = pe.PEHeaders.CorHeader?.ManagedNativeHeaderDirectory ?? default;
        if (native.RelativeVirtualAddress == 0 || native.Size < 4)
        {
            return false;
        }

        BlobReader reader = pe.GetSectionData(native.RelativeVirtualAddress).GetReader();
        return reader.RemainingBytes >= 4 && reader.ReadUInt32() == ReadyToRunSignature;
    }

    public static string[] DefinedTypeNames(string path)
    {
        using PEReader pe = Open(path);
        MetadataReader reader = pe.GetMetadataReader();
        var names = new List<string>();
        foreach (TypeDefinitionHandle handle in reader.TypeDefinitions)
        {
            TypeDefinition type = reader.GetTypeDefinition(handle);
            string name = reader.GetString(type.Name);
            if (name.Length == 0 || name[0] == '<' || type.IsNested)
            {
                continue;
            }

            string ns = reader.GetString(type.Namespace);
            names.Add(ns.Length == 0 ? name : ns + "." + name);
        }

        names.Sort(StringComparer.Ordinal);
        return names.ToArray();
    }

    public static string[] ReflectionMembers(string path)
    {
        using PEReader pe = Open(path);
        MetadataReader reader = pe.GetMetadataReader();
        var found = new SortedSet<string>(StringComparer.Ordinal);
        foreach (MemberReferenceHandle handle in reader.MemberReferences)
        {
            MemberReference member = reader.GetMemberReference(handle);
            string name = reader.GetString(member.Name);
            if (ReflectionNames.Contains(name))
            {
                found.Add(name);
            }
        }

        return found.ToArray();
    }

    private static PEReader Open(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (path.Length == 0 || string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path is empty.", nameof(path));
        }

        return new PEReader(File.OpenRead(path));
    }
}
