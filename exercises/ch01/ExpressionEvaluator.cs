namespace DotNetMastery.Chapter01;

public static class ExpressionEvaluator
{
    // Integer expression with + - * / and parentheses. Checked arithmetic.
    // False on syntax errors, division by zero, and overflow, including intermediate overflow.
    // On false, value is 0. null throws ArgumentNullException.
    // The literal -2147483648 is int.MinValue. Negating int.MinValue overflows.
    public static bool TryEvaluate(string expression, out int value)
    {
        throw new NotImplementedException();
    }
}
