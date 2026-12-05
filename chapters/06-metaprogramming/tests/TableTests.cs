namespace DotNetMastery.Chapter06.Tests;

public class TableTests
{
    [Theory]
    [InlineData(-5, -1, -6)]
    [InlineData(-4, 0, -4)]
    [InlineData(-3, 1, -2)]
    public void Add_and_invoke_agree_0(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(-2, -1, -3)]
    [InlineData(-1, 0, -1)]
    [InlineData(0, 1, 1)]
    public void Add_and_invoke_agree_1(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(1, -1, 0)]
    [InlineData(2, 0, 2)]
    [InlineData(3, 1, 4)]
    public void Add_and_invoke_agree_2(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(4, -1, 3)]
    [InlineData(5, 0, 5)]
    [InlineData(6, 1, 7)]
    public void Add_and_invoke_agree_3(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(7, -1, 6)]
    [InlineData(8, 0, 8)]
    [InlineData(9, 1, 10)]
    public void Add_and_invoke_agree_4(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(10, -1, 9)]
    [InlineData(11, 0, 11)]
    [InlineData(12, 1, 13)]
    public void Add_and_invoke_agree_5(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(13, -1, 12)]
    [InlineData(14, 0, 14)]
    [InlineData(15, 1, 16)]
    public void Add_and_invoke_agree_6(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(16, -1, 15)]
    [InlineData(17, 0, 17)]
    [InlineData(18, 1, 19)]
    public void Add_and_invoke_agree_7(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(19, -1, 18)]
    [InlineData(20, 0, 20)]
    [InlineData(21, 1, 22)]
    public void Add_and_invoke_agree_8(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(22, -1, 21)]
    [InlineData(23, 0, 23)]
    [InlineData(24, 1, 25)]
    public void Add_and_invoke_agree_9(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(25, -1, 24)]
    [InlineData(26, 0, 26)]
    [InlineData(27, 1, 28)]
    public void Add_and_invoke_agree_10(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(28, -1, 27)]
    [InlineData(29, 0, 29)]
    [InlineData(30, 1, 31)]
    public void Add_and_invoke_agree_11(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(31, -1, 30)]
    [InlineData(32, 0, 32)]
    [InlineData(33, 1, 34)]
    public void Add_and_invoke_agree_12(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(34, -1, 33)]
    [InlineData(35, 0, 35)]
    [InlineData(36, 1, 37)]
    public void Add_and_invoke_agree_13(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(37, -1, 36)]
    [InlineData(38, 0, 38)]
    [InlineData(39, 1, 40)]
    public void Add_and_invoke_agree_14(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(40, -1, 39)]
    [InlineData(41, 0, 41)]
    [InlineData(42, 1, 43)]
    public void Add_and_invoke_agree_15(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(43, -1, 42)]
    [InlineData(44, 0, 44)]
    [InlineData(45, 1, 46)]
    public void Add_and_invoke_agree_16(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(46, -1, 45)]
    [InlineData(47, 0, 47)]
    [InlineData(48, 1, 49)]
    public void Add_and_invoke_agree_17(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(49, -1, 48)]
    [InlineData(50, 0, 50)]
    [InlineData(51, 1, 52)]
    public void Add_and_invoke_agree_18(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(52, -1, 51)]
    [InlineData(53, 0, 53)]
    [InlineData(54, 1, 55)]
    public void Add_and_invoke_agree_19(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(55, -1, 54)]
    [InlineData(56, 0, 56)]
    [InlineData(57, 1, 58)]
    public void Add_and_invoke_agree_20(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(58, -1, 57)]
    [InlineData(59, 0, 59)]
    [InlineData(60, 1, 61)]
    public void Add_and_invoke_agree_21(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(61, -1, 60)]
    [InlineData(62, 0, 62)]
    [InlineData(63, 1, 64)]
    public void Add_and_invoke_agree_22(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(64, -1, 63)]
    [InlineData(65, 0, 65)]
    [InlineData(66, 1, 67)]
    public void Add_and_invoke_agree_23(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(67, -1, 66)]
    [InlineData(68, 0, 68)]
    [InlineData(69, 1, 70)]
    public void Add_and_invoke_agree_24(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(70, -1, 69)]
    [InlineData(71, 0, 71)]
    [InlineData(72, 1, 73)]
    public void Add_and_invoke_agree_25(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(73, -1, 72)]
    [InlineData(74, 0, 74)]
    [InlineData(75, 1, 76)]
    public void Add_and_invoke_agree_26(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    [Theory]
    [InlineData(76, -1, 75)]
    [InlineData(77, 0, 77)]
    [InlineData(78, 1, 79)]
    public void Add_and_invoke_agree_27(int left, int right, int sum)
    {
        Assert.Equal(sum, Trees.CompileAdd()(left, right));
        Assert.Equal(sum, Members.Invoke(new Adder(), "Add", left, right));
        System.Linq.Expressions.Expression<System.Func<int, int>> body = value => value + 1;
        Assert.Equal(left - 1, Trees.ReplaceAdds(body).Compile()(left));
    }

    private sealed class Adder
    {
        public int Add(int left, int right) => left + right;
    }
}
