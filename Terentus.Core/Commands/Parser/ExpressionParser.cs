using System.Globalization;

namespace Terentus.Core.Commands.Parser
{
    internal abstract class ExpressionParser
    {
        private const int MaxExpressionLength = 200;
        private readonly string _expression;
        private int _position;

        protected ExpressionParser(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression) || expression.Length > MaxExpressionLength)
                throw new FormatException($"Enter an expression between 1 and {MaxExpressionLength} characters.");

            _expression = expression;
        }

        protected decimal Evaluate()
        {
            var result = ParseSum();
            SkipWhitespace();

            if (_position != _expression.Length)
                throw new FormatException($"Unexpected character at position {_position + 1}.");

            return result;
        }

        protected abstract decimal ParseValue();

        protected decimal ReadInteger()
        {
            SkipWhitespace();
            int start = _position;

            while (_position < _expression.Length && char.IsAsciiDigit(_expression[_position]))
                _position++;

            if (start == _position)
                throw new FormatException($"Expected a number at position {_position + 1}.");

            if (!decimal.TryParse(_expression.AsSpan(start, _position - start),
                NumberStyles.None, CultureInfo.InvariantCulture, out var number))
                throw new OverflowException();

            return number;
        }

        protected bool Match(char character)
        {
            SkipWhitespace();
            if (_position >= _expression.Length || _expression[_position] != character)
                return false;

            _position++;
            return true;
        }

        private decimal ParseSum()
        {
            var result = ParseProduct();

            while (true)
            {
                if (Match('+'))
                    result += ParseProduct();
                else if (Match('-'))
                    result -= ParseProduct();
                else
                    return result;
            }
        }

        private decimal ParseProduct()
        {
            var result = ParseOperand();

            while (true)
            {
                if (Match('*'))
                    result *= ParseOperand();
                else if (Match('/'))
                    result /= ParseOperand();
                else
                    return result;
            }
        }

        private decimal ParseOperand()
        {
            if (Match('+')) return ParseOperand();
            if (Match('-')) return -ParseOperand();

            if (Match('('))
            {
                var result = ParseSum();
                if (!Match(')'))
                    throw new FormatException("Missing closing parenthesis.");

                return result;
            }

            return ParseValue();
        }

        private void SkipWhitespace()
        {
            while (_position < _expression.Length && char.IsWhiteSpace(_expression[_position]))
                _position++;
        }
    }
}
