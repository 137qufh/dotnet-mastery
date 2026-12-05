using System.Linq.Expressions;

namespace DotNetMastery.Chapter06;

public static class Trees
{
    public static Func<int, int, int> CompileAdd()
    {
        ParameterExpression left = Expression.Parameter(typeof(int), "left");
        ParameterExpression right = Expression.Parameter(typeof(int), "right");
        return Expression.Lambda<Func<int, int, int>>(Expression.Add(left, right), left, right).Compile();
    }

    public static Expression<Func<int, int>> ReplaceAdds(Expression<Func<int, int>> body)
    {
        ArgumentNullException.ThrowIfNull(body);
        Expression rewritten = new AddToSubtract().Visit(body.Body);
        return Expression.Lambda<Func<int, int>>(rewritten, body.Parameters);
    }

    private sealed class AddToSubtract : ExpressionVisitor
    {
        protected override Expression VisitBinary(BinaryExpression node)
        {
            Expression left = Visit(node.Left);
            Expression right = Visit(node.Right);
            if (node.NodeType == ExpressionType.Add)
            {
                return Expression.Subtract(left, right);
            }

            return node.Update(left, node.Conversion, right);
        }
    }
}
