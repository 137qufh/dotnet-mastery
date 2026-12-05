using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter06;

public sealed class Vault
{
    private int _total;

    private int Add(int amount)
    {
        _total += amount;
        return _total;
    }

    public int Total => _total;
}

public static class VaultAccess
{
    public static int Add(Vault vault, int amount)
    {
        ArgumentNullException.ThrowIfNull(vault);
        return CallAdd(vault, amount);
    }

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = nameof(Add))]
    private static extern int CallAdd(Vault vault, int amount);
}
