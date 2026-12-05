namespace DotNetMastery.Chapter06.Tests;

public class UnsafeTests
{
    [Fact]
    public void Unsafe_accessor_calls_the_private_adder()
    {
        var vault = new Vault();
        Assert.Equal(2, VaultAccess.Add(vault, 2));
        Assert.Equal(5, VaultAccess.Add(vault, 3));
        Assert.Equal(5, vault.Total);
    }

    [Fact]
    public void A_null_vault_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => VaultAccess.Add(null!, 1));
    }
}
