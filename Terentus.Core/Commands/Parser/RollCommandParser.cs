using System.Globalization;
using System.Text.RegularExpressions;

namespace Terentus.Core.Commands.Parser
{
    internal sealed class RollCommandParser : ExpressionParser
    {
        private const int MaxDice = 1000;
        private const int MaxMessageLength = 2000;
        private readonly List<string> _rolls = new();
        private int _diceRolled;
        private long _sum;

        private RollCommandParser(string expression) : base(expression)
        {
        }

        internal static bool IsDiceExpression(string expression)
        {
            return Regex.IsMatch(expression, @"\A[0-9dD+*/()\s-]+\z") &&
                Regex.IsMatch(expression, @"[dD]\s*[0-9]");
        }

        internal static string Parse(string expression)
        {
            try
            {
                var parser = new RollCommandParser(expression);
                var total = parser.Evaluate();
                return parser.FormatResult(expression, total);
            }
            catch (FormatException ex)
            {
                return $"Invalid roll expression: {ex.Message}";
            }
            catch (DivideByZeroException)
            {
                return "Invalid roll expression: division by zero.";
            }
            catch (OverflowException)
            {
                return "Invalid roll expression: the result is too large.";
            }
        }

        protected override decimal ParseValue()
        {
            if (MatchDice())
                return RollDice(1, ReadInteger());

            var number = ReadInteger();
            return MatchDice() ? RollDice(number, ReadInteger()) : number;
        }

        private bool MatchDice()
        {
            return Match('d') || Match('D');
        }

        private decimal RollDice(decimal count, decimal sides)
        {
            if (count < 1 || count > MaxDice - _diceRolled)
                throw new FormatException($"Roll between 1 and {MaxDice} dice per expression.");

            if (sides < 1 || sides > int.MaxValue)
                throw new FormatException($"Dice must have between 1 and {int.MaxValue} sides.");

            int diceCount = (int)count;
            _diceRolled += diceCount;

            var results = new List<string>(diceCount);
            long sum = 0;

            for (int i = 0; i < diceCount; i++)
            {
                var roll = Random.Shared.NextInt64(1, (long)sides + 1);
                results.Add((roll == sides) ? $"**{roll.ToString()}**" : roll.ToString());
                sum += roll;
            }

            _rolls.Add($": [{string.Join(", ", results)}] = {sum}");
            _sum += sum;
            return sum;
        }

        private string FormatResult(string expression, decimal total)
        {
            var totalText = total.ToString("G29", CultureInfo.InvariantCulture);
            var headerMessage = $"`{expression.Trim()}`";
            string? message;

            if (_rolls.Count == 1 && total == _sum) message = string.Join("", new[] { headerMessage }.Concat(_rolls));
            else message = string.Join("", new[] { headerMessage }.Concat(_rolls).Append($" (**{totalText}**)"));

            if (message.Length > MaxMessageLength)
                return $"Summary: Expression({headerMessage}) Average({(decimal)_sum / _diceRolled}) Total: (**{totalText}**)";
            return message;
        }
    }
}
