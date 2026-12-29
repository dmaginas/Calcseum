using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Evaluates the entry tree in the order of the section Order of operations of ti30x-behaviour.md: parentheses and
/// templates, then x², xⁿ, and % from left to right, negation, ×, ÷, and implied multiplication, then + and −.
/// </summary>
internal sealed class Evaluator
{
    private readonly IReadOnlyList<Item> _items;
    private readonly Value _answer;
    private int _place;

    private Evaluator(Row row, Value answer)
    {
        _items = row.Items;
        _answer = answer;
    }

    /// <summary>Evaluates the whole entry and chooses the form of its result.</summary>
    /// <exception cref="Ti30xException">The entry cannot be evaluated.</exception>
    public static Ti30xResult Evaluate(Row entry, Value answer)
    {
        var items = entry.Items;
        var converts = false;
        foreach (var conversion in entry.Descendants().OfType<Symbol>().Where(symbol => symbol.Text == Symbol.Convert))
        {
            // A conversion stands only at the end of the entry (section Order of operations, level 12).
            if (conversion != items[^1] || converts)
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            converts = true;
        }

        var row = converts ? new Row(items.Take(items.Count - 1).Select(item => item.Clone())) : entry;
        var value = EvaluateRow(row, answer);
        var all = entry.Descendants().ToList();
        var hasDivision = all.OfType<Symbol>().Any(symbol => symbol.Text is Symbol.Divide or Symbol.Percent);
        var hasFraction = all.Any(item => item is FractionTemplate or MixedTemplate or ReciprocalTemplate);
        return Ti30xResult.Choose(value, mayBeFraction: !hasDivision || hasFraction, converts);
    }

    private static Value EvaluateRow(Row row, Value answer)
    {
        var evaluator = new Evaluator(row, answer);
        var value = evaluator.Sum();
        if (evaluator._place < evaluator._items.Count)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        return value;
    }

    private static Value Field(Row row, Value answer) =>
        row.Count == 0 ? throw new Ti30xException(Ti30xError.Syntax) : EvaluateRow(row, answer);

    private Item? Next => _place < _items.Count ? _items[_place] : null;

    private bool NextIs(string text) => Next is Symbol symbol && symbol.Text == text;

    /// <summary>Level 9: + and −.</summary>
    private Value Sum()
    {
        var value = Product();
        while (true)
        {
            if (NextIs(Symbol.Add))
            {
                _place++;
                value = Combine(value, Product(), (a, b) => a + b);
            }
            else if (NextIs(Symbol.Subtract))
            {
                _place++;
                value = Combine(value, Product(), (a, b) => a - b);
            }
            else
            {
                return value;
            }
        }
    }

    /// <summary>Level 8: ×, ÷, and implied multiplication, which has the level of ×.</summary>
    private Value Product()
    {
        var value = Negation();
        while (true)
        {
            if (NextIs(Symbol.Multiply))
            {
                _place++;
                value = Combine(value, Negation(), (a, b) => a * b);
            }
            else if (NextIs(Symbol.Divide))
            {
                _place++;
                value = Combine(value, Negation(), (a, b) => a / b);
            }
            else if (StartsOperand(Next))
            {
                value = Combine(value, Negation(), (a, b) => a * b);
            }
            else
            {
                return value;
            }
        }
    }

    private static bool StartsOperand(Item? item) => item switch
    {
        Symbol symbol => symbol.IsDigit || symbol.Text is Symbol.Point or Symbol.Answer or Symbol.Open or Symbol.Negative,
        PowerTemplate => false,
        Template => true,
        _ => false,
    };

    /// <summary>Level 5: the negative sign.</summary>
    private Value Negation()
    {
        if (!NextIs(Symbol.Negative))
        {
            return Postfix();
        }

        _place++;
        var value = Negation();
        return value with { Number = -value.Number };
    }

    /// <summary>Level 3 and 4: x², xⁿ, and % after their argument, from left to right.</summary>
    private Value Postfix()
    {
        var value = Primary();
        while (true)
        {
            switch (Next)
            {
                case PowerTemplate power:
                    _place++;
                    value = Powers.Power(value, Field(power.Exponent, _answer));
                    break;
                case Symbol { Text: Symbol.Square }:
                    _place++;
                    value = Powers.Power(value, Value.Exact(Rational.FromInteger(2)));
                    break;
                case Symbol { Text: Symbol.Percent }:
                    _place++;
                    value = Value.Of(value.Number / Rational.FromInteger(100), value.IsDecimal);
                    break;
                default:
                    return value;
            }
        }
    }

    /// <summary>Level 1: numbers, ans, parentheses, and the templates before their argument.</summary>
    private Value Primary()
    {
        var item = Next ?? throw new Ti30xException(Ti30xError.Syntax);
        switch (item)
        {
            case Symbol symbol when symbol.IsDigit || symbol.Text == Symbol.Point:
                return Number();
            case Symbol { Text: Symbol.Answer }:
                _place++;
                return _answer;
            case Symbol { Text: Symbol.Open }:
                _place++;
                var value = Sum();

                // enter closes open parentheses (D11).
                if (NextIs(Symbol.Close))
                {
                    _place++;
                }
                else if (Next is not null)
                {
                    throw new Ti30xException(Ti30xError.Syntax);
                }

                return value;
            case FractionTemplate fraction:
                _place++;
                return Divide(Field(fraction.Numerator, _answer), Field(fraction.Denominator, _answer));
            case MixedTemplate mixed:
                _place++;
                var whole = Field(mixed.Whole, _answer);
                var part = Divide(Field(mixed.Numerator, _answer), Field(mixed.Denominator, _answer));

                // The sign of the whole number belongs to the whole mixed number (own choice).
                return Combine(whole, part, (a, b) => a.Sign < 0 ? a - b : a + b);
            case RootTemplate root:
                _place++;
                var index = root.Index is null ? Value.Exact(Rational.FromInteger(2)) : Field(root.Index, _answer);
                return Powers.Root(index, Field(root.Radicand, _answer));
            case ReciprocalTemplate reciprocal:
                _place++;
                return Divide(Value.Exact(Rational.One), Field(reciprocal.Denominator, _answer));
            default:
                throw new Ti30xException(Ti30xError.Syntax);
        }
    }

    private static Value Divide(Value numerator, Value denominator) => Combine(numerator, denominator, (a, b) => a / b);

    /// <summary>A number of digits, a point, and an exponent after E with its negative sign.</summary>
    private Value Number()
    {
        var mantissa = BigInteger.Zero;
        var digits = 0;
        var places = 0;
        var hasPoint = false;
        while (Next is Symbol symbol && (symbol.IsDigit || symbol.Text == Symbol.Point))
        {
            _place++;
            if (symbol.Text == Symbol.Point)
            {
                if (hasPoint)
                {
                    throw new Ti30xException(Ti30xError.Syntax);
                }

                hasPoint = true;
                continue;
            }

            mantissa = (mantissa * 10) + (symbol.Text[0] - '0');
            digits++;
            places += hasPoint ? 1 : 0;
        }

        if (digits == 0)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        var exponent = 0;
        var hasExponent = NextIs(Symbol.Exponent);
        if (hasExponent)
        {
            _place++;
            var isNegative = NextIs(Symbol.Negative);
            _place += isNegative ? 1 : 0;
            var exponentDigits = 0;
            while (Next is Symbol { IsDigit: true } digit)
            {
                _place++;

                // More digits cannot make a number in the range (own choice: they count as they stand).
                exponent = Math.Min((exponent * 10) + (digit.Text[0] - '0'), 10_000);
                exponentDigits++;
            }

            if (exponentDigits == 0)
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            exponent = isNegative ? -exponent : exponent;
        }

        if (Next is Symbol { IsNumberPart: true })
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        if (mantissa.IsZero)
        {
            return Value.Of(Rational.Zero, hasPoint || hasExponent);
        }

        var power = exponent - places;
        if (power + Rational.CountDigits(mantissa) > Ti30xNumber.MaxExponent + 1)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        // A decimal number makes the result decimal (section Fractions); E counts as one (own choice).
        return power + Rational.CountDigits(mantissa) < -Ti30xNumber.MaxExponent - 1
            ? Value.Decimal(Rational.Zero)
            : Value.Of(Rational.FromInteger(mantissa) * Rational.PowerOfTen(power), hasPoint || hasExponent);
    }

    private static Value Combine(Value left, Value right, Func<Rational, Rational, Rational> operation) =>
        Value.Of(operation(left.Number, right.Number), left.IsDecimal || right.IsDecimal);
}
