using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace DotNetMastery.Chapter06;

public static class TrimSafe
{
    public static MethodInfo? PublicMethod(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type,
        string name)
    {
        throw new NotImplementedException();
    }
}
