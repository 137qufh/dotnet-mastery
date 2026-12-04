namespace DotNetMastery.Chapter01;

public static class ExpressionEvaluator
{
    public static bool TryEvaluate(string expression, out int value)
    {
        if (expression is null)
        {
            throw new ArgumentNullException(nameof(expression));
        }

        var parser = new Parser(expression);
        return parser.TryParse(out value);
    }

    private sealed class Parser
    {
        private readonly string _text;
        private int _index;

        public Parser(string text)
        {
            _text = text;
        }

        public bool TryParse(out int value)
        {
            value = 0;
            if (!TryParseExpr(out int result))
            {
                return false;
            }

            Skip();
            if (_index != _text.Length)
            {
                return false;
            }

            value = result;
            return true;
        }

        private bool TryParseExpr(out int value)
        {
            value = 0;
            if (!TryParseTerm(out int left))
            {
                return false;
            }

            while (true)
            {
                Skip();
                char op = Peek();
                if (op != '+' && op != '-')
                {
                    break;
                }

                _index++;
                if (!TryParseTerm(out int right))
                {
                    return false;
                }

                if (!TryCombine(left, op, right, out left))
                {
                    return false;
                }
            }

            value = left;
            return true;
        }

        private bool TryParseTerm(out int value)
        {
            value = 0;
            if (!TryParseUnary(out int left))
            {
                return false;
            }

            while (true)
            {
                Skip();
                char op = Peek();
                if (op != '*' && op != '/')
                {
                    break;
                }

                _index++;
                if (!TryParseUnary(out int right))
                {
                    return false;
                }

                if (!TryCombine(left, op, right, out left))
                {
                    return false;
                }
            }

            value = left;
            return true;
        }

        private bool TryParseUnary(out int value)
        {
            Skip();
            char op = Peek();
            if (op == '+')
            {
                _index++;
                return TryParseUnary(out value);
            }

            if (op == '-')
            {
                _index++;
                Skip();
                if (IsDigit(Peek()))
                {
                    // The token -2147483648 is one literal. Negating a parsed MaxValue would be a different overflow.
                    return TryParseNumber(negative: true, out value);
                }

                if (!TryParseUnary(out int inner))
                {
                    value = 0;
                    return false;
                }

                return TryNegate(inner, out value);
            }

            return TryParsePrimary(out value);
        }

        private bool TryParsePrimary(out int value)
        {
            Skip();
            char current = Peek();
            if (IsDigit(current))
            {
                return TryParseNumber(negative: false, out value);
            }

            if (current == '(')
            {
                _index++;
                if (!TryParseExpr(out value))
                {
                    return false;
                }

                Skip();
                if (Peek() != ')')
                {
                    value = 0;
                    return false;
                }

                _index++;
                return true;
            }

            value = 0;
            return false;
        }

        private bool TryParseNumber(bool negative, out int value)
        {
            value = 0;
            long magnitude = 0;
            int digits = 0;
            while (IsDigit(Peek()))
            {
                int digit = _text[_index] - '0';
                _index++;
                digits++;
                magnitude = (magnitude * 10) + digit;
                long limit = negative ? (long)int.MaxValue + 1 : int.MaxValue;
                if (magnitude > limit)
                {
                    return false;
                }
            }

            if (digits == 0)
            {
                return false;
            }

            if (negative && magnitude == (long)int.MaxValue + 1)
            {
                value = int.MinValue;
                return true;
            }

            value = negative ? (int)(-magnitude) : (int)magnitude;
            return true;
        }

        private static bool TryNegate(int inner, out int value)
        {
            try
            {
                checked
                {
                    value = -inner;
                }

                return true;
            }
            catch (OverflowException)
            {
                value = 0;
                return false;
            }
        }

        private static bool TryCombine(int left, char op, int right, out int result)
        {
            result = 0;
            try
            {
                checked
                {
                    result = op switch
                    {
                        '+' => left + right,
                        '-' => left - right,
                        '*' => left * right,
                        '/' => left / right,
                        _ => 0,
                    };
                }

                return op is '+' or '-' or '*' or '/';
            }
            catch (OverflowException)
            {
                return false;
            }
            catch (DivideByZeroException)
            {
                return false;
            }
        }

        private void Skip()
        {
            while (_index < _text.Length && char.IsWhiteSpace(_text[_index]))
            {
                _index++;
            }
        }

        private char Peek()
        {
            return _index < _text.Length ? _text[_index] : '\0';
        }

        private static bool IsDigit(char value)
        {
            return value is >= '0' and <= '9';
        }
    }
}
