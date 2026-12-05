using System.Linq.Expressions;

namespace DotNetMastery.Chapter06;

public static class Trees
{
    public static Func<int, int, int> CompileAdd()
    {
        throw new NotImplementedException();
    }

    public static Expression<Func<int, int>> ReplaceAdds(Expression<Func<int, int>> body)
    {
        throw new NotImplementedException();
    }
}
