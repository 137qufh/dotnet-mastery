using System.Linq.Expressions;

namespace DotNetMastery.Chapter06.Tests;

public class ExpressionTests
{
    [Fact]
    public void Compiled_add_matches_the_operator()
    {
        Func<int, int, int> add = Trees.CompileAdd();
        Assert.Equal(7, add(3, 4));
        Assert.Equal(-1, add(1, -2));
    }

    [Fact]
    public void The_visitor_turns_addition_into_subtraction()
    {
        Expression<Func<int, int>> original = value => value + 2 + 3;
        Func<int, int> rewritten = Trees.ReplaceAdds(original).Compile();
        Assert.Equal(10 - 2 - 3, rewritten(10));
    }

    [Fact]
    public void A_null_expression_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => Trees.ReplaceAdds(null!));
    }
}
