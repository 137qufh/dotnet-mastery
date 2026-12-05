namespace DotNetMastery.Chapter06.Tests;

public class DrillTests
{
    [Fact]
    public void Compiled_add_1()
    {
        Assert.Equal(0, Trees.CompileAdd()(0, 0));
    }

    [Fact]
    public void Compiled_add_2()
    {
        Assert.Equal(3, Trees.CompileAdd()(1, 2));
    }

    [Fact]
    public void Compiled_add_3()
    {
        Assert.Equal(5, Trees.CompileAdd()(2, 3));
    }

    [Fact]
    public void Compiled_add_4()
    {
        Assert.Equal(3, Trees.CompileAdd()(4, -1));
    }

    [Fact]
    public void Compiled_add_5()
    {
        Assert.Equal(-5, Trees.CompileAdd()(-4, -1));
    }

    [Fact]
    public void Compiled_add_6()
    {
        Assert.Equal(25, Trees.CompileAdd()(10, 15));
    }

    [Fact]
    public void Compiled_add_7()
    {
        Assert.Equal(7, Trees.CompileAdd()(7, 0));
    }

    [Fact]
    public void Compiled_add_8()
    {
        Assert.Equal(101, Trees.CompileAdd()(100, 1));
    }

    [Fact]
    public void Compiled_add_9()
    {
        Assert.Equal(-5, Trees.CompileAdd()(-8, 3));
    }

    [Fact]
    public void Compiled_add_10()
    {
        Assert.Equal(18, Trees.CompileAdd()(9, 9));
    }

    [Fact]
    public void Compiled_add_11()
    {
        Assert.Equal(0, Trees.CompileAdd()(6, -6));
    }

    [Fact]
    public void Compiled_add_12()
    {
        Assert.Equal(102, Trees.CompileAdd()(2, 100));
    }

    [Fact]
    public void Compiled_add_13()
    {
        Assert.Equal(100, Trees.CompileAdd()(50, 50));
    }

    [Fact]
    public void Compiled_add_14()
    {
        Assert.Equal(9, Trees.CompileAdd()(8, 1));
    }

    [Fact]
    public void Compiled_add_15()
    {
        Assert.Equal(0, Trees.CompileAdd()(3, -3));
    }

    [Fact]
    public void Compiled_add_16()
    {
        Assert.Equal(15, Trees.CompileAdd()(11, 4));
    }

    [Fact]
    public void Compiled_add_17()
    {
        Assert.Equal(12, Trees.CompileAdd()(12, 0));
    }

    [Fact]
    public void Compiled_add_18()
    {
        Assert.Equal(26, Trees.CompileAdd()(13, 13));
    }

    [Fact]
    public void Compiled_add_19()
    {
        Assert.Equal(15, Trees.CompileAdd()(20, -5));
    }

    [Fact]
    public void Compiled_add_20()
    {
        Assert.Equal(0, Trees.CompileAdd()(1, -1));
    }

    [Fact]
    public void Invoke_add_1()
    {
        Assert.Equal(0, Members.Invoke(new Adder(), "Add", 0, 0));
    }

    [Fact]
    public void Invoke_add_2()
    {
        Assert.Equal(3, Members.Invoke(new Adder(), "Add", 1, 2));
    }

    [Fact]
    public void Invoke_add_3()
    {
        Assert.Equal(5, Members.Invoke(new Adder(), "Add", 2, 3));
    }

    [Fact]
    public void Invoke_add_4()
    {
        Assert.Equal(3, Members.Invoke(new Adder(), "Add", 4, -1));
    }

    [Fact]
    public void Invoke_add_5()
    {
        Assert.Equal(-5, Members.Invoke(new Adder(), "Add", -4, -1));
    }

    [Fact]
    public void Invoke_add_6()
    {
        Assert.Equal(25, Members.Invoke(new Adder(), "Add", 10, 15));
    }

    [Fact]
    public void Invoke_add_7()
    {
        Assert.Equal(7, Members.Invoke(new Adder(), "Add", 7, 0));
    }

    [Fact]
    public void Invoke_add_8()
    {
        Assert.Equal(101, Members.Invoke(new Adder(), "Add", 100, 1));
    }

    [Fact]
    public void Invoke_add_9()
    {
        Assert.Equal(-5, Members.Invoke(new Adder(), "Add", -8, 3));
    }

    [Fact]
    public void Invoke_add_10()
    {
        Assert.Equal(18, Members.Invoke(new Adder(), "Add", 9, 9));
    }

    [Fact]
    public void Invoke_add_11()
    {
        Assert.Equal(0, Members.Invoke(new Adder(), "Add", 6, -6));
    }

    [Fact]
    public void Invoke_add_12()
    {
        Assert.Equal(102, Members.Invoke(new Adder(), "Add", 2, 100));
    }

    [Fact]
    public void Vault_reaches_1()
    {
        var vault = new Vault();
        Assert.Equal(1, VaultAccess.Add(vault, 1));
        Assert.Equal(1, vault.Total);
    }

    [Fact]
    public void Vault_reaches_2()
    {
        var vault = new Vault();
        Assert.Equal(2, VaultAccess.Add(vault, 2));
        Assert.Equal(2, vault.Total);
    }

    [Fact]
    public void Vault_reaches_3()
    {
        var vault = new Vault();
        Assert.Equal(3, VaultAccess.Add(vault, 3));
        Assert.Equal(3, vault.Total);
    }

    [Fact]
    public void Vault_reaches_4()
    {
        var vault = new Vault();
        Assert.Equal(4, VaultAccess.Add(vault, 4));
        Assert.Equal(4, vault.Total);
    }

    [Fact]
    public void Vault_reaches_5()
    {
        var vault = new Vault();
        Assert.Equal(5, VaultAccess.Add(vault, 5));
        Assert.Equal(5, vault.Total);
    }

    [Fact]
    public void Vault_reaches_8()
    {
        var vault = new Vault();
        Assert.Equal(8, VaultAccess.Add(vault, 8));
        Assert.Equal(8, vault.Total);
    }

    [Fact]
    public void Vault_reaches_16()
    {
        var vault = new Vault();
        Assert.Equal(16, VaultAccess.Add(vault, 16));
        Assert.Equal(16, vault.Total);
    }

    [Fact]
    public void Rewrite_add_1()
    {
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(10 - 1, Trees.ReplaceAdds(body).Compile()(10));
    }

    [Fact]
    public void Rewrite_add_2()
    {
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 2;
        Assert.Equal(10 - 2, Trees.ReplaceAdds(body).Compile()(10));
    }

    [Fact]
    public void Rewrite_add_5()
    {
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 5;
        Assert.Equal(10 - 5, Trees.ReplaceAdds(body).Compile()(10));
    }

    [Fact]
    public void Rewrite_add_9()
    {
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 9;
        Assert.Equal(10 - 9, Trees.ReplaceAdds(body).Compile()(10));
    }

    [Fact]
    public void Copy_note_1()
    {
        var source = new Note { Title = "a", Count = 1 };
        var destination = new Note();
        PropertyCopier.Copy(source, destination);
        Assert.Equal("a", destination.Title);
        Assert.Equal(1, destination.Count);
    }

    [Fact]
    public void Copy_note_2()
    {
        var source = new Note { Title = "bug", Count = 2 };
        var destination = new Note();
        PropertyCopier.Copy(source, destination);
        Assert.Equal("bug", destination.Title);
        Assert.Equal(2, destination.Count);
    }

    [Fact]
    public void Copy_note_3()
    {
        var source = new Note { Title = " ", Count = 3 };
        var destination = new Note();
        PropertyCopier.Copy(source, destination);
        Assert.Equal(" ", destination.Title);
        Assert.Equal(3, destination.Count);
    }

    [Fact]
    public void Copy_note_4()
    {
        var source = new Note { Title = "z", Count = 0 };
        var destination = new Note();
        PropertyCopier.Copy(source, destination);
        Assert.Equal("z", destination.Title);
        Assert.Equal(0, destination.Count);
    }

    [Fact]
    public void String_is_not_an_open_generic()
    {
        Assert.False(Generics.IsDefinition(typeof(string)));
    }

    [Fact]
    public void Dictionary_definition_has_two_arguments()
    {
        Assert.Equal(2, typeof(Dictionary<,>).GetGenericArguments().Length);
        Assert.True(Generics.IsDefinition(typeof(Dictionary<,>)));
    }

    [Fact]
    public void Closing_list_of_string_matches_typeof()
    {
        Assert.Equal(typeof(List<string>), Generics.Close(typeof(List<>), typeof(string)));
    }

    [Fact]
    public void Trim_lookup_is_case_sensitive()
    {
        Assert.Null(TrimSafe.PublicMethod(typeof(string), "toupperinvariant"));
    }

    [Fact]
    public void Declared_methods_of_adder_are_just_Add()
    {
        Assert.Equal(["Add"], Members.DeclaredPublicInstanceMethods(typeof(Adder)));
    }

    [Fact]
    public void Private_adder_is_hidden_from_the_public_list()
    {
        Assert.DoesNotContain("Secret", Members.DeclaredPublicInstanceMethods(typeof(Adder)));
        Assert.Equal("Secret", Members.NonPublicInstance(typeof(Adder), "Secret")!.Name);
    }

    private sealed class Adder
    {
        public int Add(int left, int right) => left + right;
        private int Secret(int value) => value;
    }

    private sealed class Note
    {
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }
}
