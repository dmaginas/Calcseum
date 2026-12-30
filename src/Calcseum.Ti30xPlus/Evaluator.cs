using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Evaluates the entry tree in the order of the section Order of operations of ti30x-behaviour.md: parentheses and
/// templates, functions, then x², xⁿ, %, and the unit signs of angles from left to right, negation, ×, ÷, and implied multiplication, then + and −. The
/// symbols of Classic have their own levels (Own choices of story 12), whatever mode is set, because both kinds can stand
/// in one entry. Each step keeps the exact form where the section Exact results allows it (<see cref="Arithmetic"/>).
/// </summary>
internal sealed class Evaluator
{
    /// <summary>e with 40 places; 13 digits give 2.718281828459 (p. 29).</summary>
    private static readonly Rational Euler = Rational.Create(
        BigInteger.Parse("27182818284590452353602874713526624977572", System.Globalization.CultureInfo.InvariantCulture),
        BigInteger.Pow(10, 40));

    /// <summary>Parentheses and functions nest up to here (own choice), so that no entry exhausts the stack.</summary>
    private const int LargestNesting = 50;

    private readonly IReadOnlyList<Item> _items;
    private readonly Value _answer;
    private readonly Func<char, Value> _variables;
    private readonly AngleUnit _unit;
    private int _place;

    private Evaluator(Row row, Value answer, Func<char, Value> variables, AngleUnit unit)
    {
        _items = row.Items;
        _answer = answer;
        _variables = variables;
        _unit = unit;
    }

    /// <summary>Evaluates the whole entry and chooses the form of its result.</summary>
    /// <param name="variables">The value of each variable, as its result gave it to <c>ans</c>.</param>
    /// <param name="unit">The set unit, in which angles go in and come out (p. 23).</param>
    /// <returns>The result, and the variable that <c>→v</c> at the end of the entry stores it into, if there is one.</returns>
    /// <exception cref="Ti30xException">The entry cannot be evaluated.</exception>
    public static (Ti30xResult Result, char? Store) Evaluate(
        Row entry, Value answer, Func<char, Value> variables, AngleUnit unit)
    {
        if (Nesting(entry, 0) > LargestNesting)
        {
            throw new Ti30xException(Ti30xError.ExpressionTooLong);
        }

        var all = entry.Descendants().ToList();
        var store = FindStore(entry, all);
        var items = store is null ? entry.Items : entry.Items.Take(entry.Count - 2).ToList();

        // Until story 5, i alone gives i, and any other entry with i is a syntax error (decision of 2026-12-29); so is
        // i stored into a variable (own choice).
        if (all.Any(item => item is Symbol { Text: Symbol.Imaginary }))
        {
            return store is null && items is [Symbol { Text: Symbol.Imaginary }]
                ? (Ti30xResult.Imaginary(answer), null)
                : throw new Ti30xException(Ti30xError.Syntax);
        }

        string? conversion = null;
        foreach (var symbol in all.OfType<Symbol>().Where(symbol => symbol.IsConversion))
        {
            // A conversion stands only at the end of the entry (section Order of operations, level 12), before →v if
            // there is one (own choice: level 12 before 13); typed inside a root, ▸f◂▸d and ◂▸ are syntax errors (D19,
            // D24), and so is ▸DMS (own choice).
            if (items.Count == 0 || symbol != items[^1] || conversion is not null)
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            conversion = symbol.Text;
        }

        var row = new Row(items.Take(items.Count - (conversion is null ? 0 : 1)).Select(item => item.Clone()));
        var value = EvaluateRow(row, answer, variables, unit);

        // ′ and ″ count like ÷ (own choice): 1°30′ gives 1.5.
        var hasDivision = all.OfType<Symbol>().Any(symbol =>
            symbol.Text is Symbol.Divide or Symbol.Percent or Symbol.Minute or Symbol.Second);
        var hasFraction = all.Any(item => item is FractionTemplate or MixedTemplate or ReciprocalTemplate
            or Symbol { Text: Symbol.FractionSlash or Symbol.MixedSpace or Symbol.Reciprocal });
        var result = Ti30xResult.Choose(value, mayBeFraction: !hasDivision || hasFraction, converts: conversion == Symbol.Convert);
        return (conversion switch
        {
            Symbol.Toggle => Ti30xResult.Toggle(result),
            Symbol.ConvertToDms => result.ToDms(unit),
            _ => result,
        }, store);
    }

    /// <summary>The most parentheses and functions that are open at one place, those around a template counted in it.</summary>
    private static int Nesting(Row row, int open)
    {
        var deepest = open;
        foreach (var item in row.Items)
        {
            open += item is Symbol { IsOpen: true } ? 1 : item is Symbol { Text: Symbol.Close } ? -1 : 0;
            deepest = Math.Max(deepest, open);
            if (item is Template template)
            {
                deepest = Math.Max(deepest, template.Fields.Max(field => Nesting(field, open)));
            }
        }

        return deepest;
    }

    /// <summary>
    /// sto→ has level 13, after all operations: → and one variable end the entry, outside of parentheses and
    /// templates, and only once (p. 10, 12, D30).
    /// </summary>
    /// <returns>The variable, or null if the entry has no →.</returns>
    /// <exception cref="Ti30xException">Syntax: → stands anywhere else.</exception>
    private static char? FindStore(Row entry, List<Item> all)
    {
        var arrows = all.Count(item => item is Symbol { Text: Symbol.Store });
        if (arrows == 0)
        {
            return null;
        }

        var items = entry.Items;
        var isAtEnd = arrows == 1 && items is [.., Symbol { Text: Symbol.Store }, Symbol { IsVariable: true } variable]
            && items.Take(items.Count - 2).OfType<Symbol>().Count(symbol => symbol.IsOpen)
                == items.Take(items.Count - 2).OfType<Symbol>().Count(symbol => symbol.Text == Symbol.Close);
        return isAtEnd ? ((Symbol)items[^1]).Text[0] : throw new Ti30xException(Ti30xError.Syntax);
    }

    private static Value EvaluateRow(Row row, Value answer, Func<char, Value> variables, AngleUnit unit)
    {
        var evaluator = new Evaluator(row, answer, variables, unit);
        var value = evaluator.Sum();
        if (evaluator._place < evaluator._items.Count)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        return value;
    }

    private Value Field(Row row) =>
        row.Count == 0 ? throw new Ti30xException(Ti30xError.Syntax) : EvaluateRow(row, _answer, _variables, _unit);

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
                value = Arithmetic.Add(value, Product());
            }
            else if (NextIs(Symbol.Subtract))
            {
                _place++;
                value = Arithmetic.Subtract(value, Product());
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
        var value = Fraction();
        while (true)
        {
            if (NextIs(Symbol.Multiply))
            {
                _place++;
                value = Arithmetic.Multiply(value, Fraction());
            }
            else if (NextIs(Symbol.Divide))
            {
                _place++;
                value = Arithmetic.Divide(value, Fraction());
            }
            else if (StartsOperand(Next))
            {
                value = Arithmetic.Multiply(value, Fraction());
            }
            else
            {
                return value;
            }
        }
    }

    private static bool StartsOperand(Item? item) => item switch
    {
        Symbol symbol => symbol.IsDigit || symbol.IsConstant || symbol.IsOpen || symbol.Text is Symbol.Point or Symbol.Negative,
        PowerTemplate => false,
        Template => true,
        _ => false,
    };

    /// <summary>
    /// Level 6, only for the symbols of Classic: <c>⁄</c> from left to right, or one mixed number <c>w␣n⁄d</c>. The sign
    /// before its whole number belongs to the whole mixed number, also before 0 (own choice).
    /// </summary>
    private Value Fraction()
    {
        var isNegative = SkipSigns();
        var value = Power();
        if (NextIs(Symbol.MixedSpace))
        {
            _place++;
            var numerator = Negation();
            if (!NextIs(Symbol.FractionSlash))
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            _place++;
            value = Mixed(value, Divide(numerator, Negation()));
            return isNegative ? Arithmetic.Negate(value) : value;
        }

        value = isNegative ? Arithmetic.Negate(value) : value;
        while (NextIs(Symbol.FractionSlash))
        {
            _place++;
            value = Divide(value, Negation());
        }

        return value;
    }

    /// <summary>Level 5: the negative sign.</summary>
    private Value Negation()
    {
        var isNegative = SkipSigns();
        var value = Power();
        return isNegative ? Arithmetic.Negate(value) : value;
    }

    /// <summary>
    /// Level 4, only for the symbols of Classic: <c>^</c> and <c>ˣ√</c> from left to right (p. 9). Their second operand
    /// may have a negative sign (own choice).
    /// </summary>
    private Value Power()
    {
        var value = Postfix();
        while (true)
        {
            if (NextIs(Symbol.Power))
            {
                _place++;
                value = Powers.Power(value, SignedPostfix());
            }
            else if (NextIs(Symbol.Root))
            {
                _place++;
                value = Powers.Root(value, SignedPostfix());
            }
            else
            {
                return value;
            }
        }

        Value SignedPostfix()
        {
            var isNegative = SkipSigns();
            var operand = Postfix();
            return isNegative ? Arithmetic.Negate(operand) : operand;
        }
    }

    /// <summary>Passes the negative signs.</summary>
    /// <returns>True for an odd number of them.</returns>
    private bool SkipSigns()
    {
        var isNegative = false;
        for (; NextIs(Symbol.Negative); _place++)
        {
            isNegative = !isNegative;
        }

        return isNegative;
    }

    /// <summary>
    /// Level 3 and 4: x², xⁿ as a template, %, the unit signs of angles, and <c>⁻¹</c> of Classic after their argument,
    /// from left to right.
    /// </summary>
    private Value Postfix()
    {
        var value = Primary();
        while (true)
        {
            switch (Next)
            {
                case PowerTemplate power:
                    _place++;
                    value = Powers.Power(value, Field(power.Exponent));
                    break;
                case Symbol { Text: Symbol.Square }:
                    _place++;
                    value = Powers.Power(value, Value.Exact(Rational.FromInteger(2)));
                    break;
                case Symbol { Text: Symbol.Reciprocal }:
                    _place++;
                    value = Divide(Value.Exact(Rational.One), value);
                    break;
                case Symbol { Text: Symbol.Percent }:
                    _place++;
                    value = Arithmetic.Divide(value, Value.Exact(Rational.FromInteger(100)));
                    break;
                case Symbol { Text: Symbol.Radian }:
                    _place++;
                    value = Trigonometry.Convert(value, AngleUnit.Radian, _unit);
                    break;
                case Symbol { Text: Symbol.Gradian }:
                    _place++;
                    value = Trigonometry.Convert(value, AngleUnit.Gradian, _unit);
                    break;
                case Symbol { IsUnit: true }:
                    value = Trigonometry.Convert(Degrees(value), AngleUnit.Degree, _unit);
                    break;
                default:
                    return value;
            }
        }
    }

    /// <summary>
    /// The angle before °, ′, or ″ in degrees, together with the numbers behind it that go on with ′ and ″: 1°30′ is 1.5
    /// (p. 24). Any other value behind the sign is multiplied (own choice).
    /// </summary>
    private Value Degrees(Value value)
    {
        var sign = ((Symbol)Next!).Text;
        _place++;
        var degrees = InDegrees(value, sign);
        while (NextPartOfAngle(sign) is { } next)
        {
            var part = Number();
            _place++;
            degrees = Arithmetic.Add(degrees, InDegrees(part, next));
            sign = next;
        }

        return degrees;

        static Value InDegrees(Value value, string sign) => sign == Symbol.Degree
            ? value
            : Arithmetic.Divide(value, Value.Exact(Rational.FromInteger(sign == Symbol.Minute ? 60 : 3600)));
    }

    /// <summary>The sign behind a number that stands here and goes on with the angle, or null if there is none.</summary>
    private string? NextPartOfAngle(string sign)
    {
        var end = _place;
        while (end < _items.Count && _items[end] is Symbol part
            && (part.IsNumberPart || (part.Text == Symbol.Negative && end > _place && _items[end - 1] is Symbol { Text: Symbol.Exponent })))
        {
            end++;
        }

        return end > _place && end < _items.Count && _items[end] is Symbol next && Entry.ContinuesAngle(sign, next.Text)
            ? next.Text
            : null;
    }

    /// <summary>Level 1: numbers, ans, π and e, the variables, parentheses, functions, and the templates before their argument.</summary>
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
            case Symbol { IsVariable: true } variable:
                // A variable stands for its value (p. 13, 14).
                _place++;
                return _variables(variable.Text[0]);
            case Symbol { Text: Symbol.Pi }:
                _place++;
                return Value.OfPi(Rational.One);
            case Symbol { Text: Symbol.Euler }:
                // e is never exact (D25).
                _place++;
                return Value.Decimal(Euler);
            case Symbol { Text: Symbol.Open }:
                _place++;
                return InParentheses();
            case Symbol { Text: Symbol.SquareRoot }:
                _place++;
                return Powers.SquareRoot(InParentheses());
            case Symbol { Function: { } function }:
                _place++;
                return Function(function.Calculate, function.Arguments);
            case FractionTemplate fraction:
                _place++;
                return Divide(Field(fraction.Numerator), Field(fraction.Denominator));
            case MixedTemplate mixed:
                _place++;
                return Mixed(Field(mixed.Whole), Divide(Field(mixed.Numerator), Field(mixed.Denominator)));
            case RootTemplate root:
                _place++;
                return root.Index is null
                    ? Powers.SquareRoot(Field(root.Radicand))
                    : Powers.Root(Field(root.Index), Field(root.Radicand));
            case ReciprocalTemplate reciprocal:
                _place++;
                return Divide(Value.Exact(Rational.One), Field(reciprocal.Denominator));
            case ExponentialTemplate power:
                _place++;
                return power.IsTen ? Logarithms.PowerOfTen(Field(power.Exponent)) : Logarithms.PowerOfE(Field(power.Exponent));
            case LogarithmTemplate logarithm:
                // The value first, as in Classic, so that of two errors both show the same.
                _place++;
                return Logarithms.ToBase(Field(logarithm.Value), Field(logarithm.Base));
            default:
                throw new Ti30xException(Ti30xError.Syntax);
        }
    }

    /// <summary>A function with its arguments up to its <c>)</c>. An empty argument is a syntax error (own choice).</summary>
    /// <param name="calculate">Its calculation.</param>
    /// <param name="count">The number of arguments that it must have.</param>
    /// <exception cref="Ti30xException">Argument, Syntax, or what the function itself throws.</exception>
    private Value Function(Symbol.Calculation calculate, int count)
    {
        var arguments = new List<Value> { Sum() };
        for (; NextIs(Symbol.Comma); arguments.Add(Sum()))
        {
            _place++;
        }

        Close();
        return arguments.Count == count
            ? calculate(arguments, _unit)
            : throw new Ti30xException(Ti30xError.Argument);
    }

    /// <summary>The rest of a parenthesis that <c>(</c> or <c>√(</c> opened. A comma in it is a syntax error.</summary>
    private Value InParentheses()
    {
        var value = Sum();
        Close();
        return value;
    }

    private void Close()
    {
        // enter closes open parentheses (D11).
        if (NextIs(Symbol.Close))
        {
            _place++;
        }
        else if (Next is not null)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }
    }

    /// <summary>The sign of the whole number belongs to the whole mixed number (own choice).</summary>
    private static Value Mixed(Value whole, Value part) =>
        whole.Number.Sign < 0 ? Arithmetic.Subtract(whole, part) : Arithmetic.Add(whole, part);

    private static Value Divide(Value numerator, Value denominator) => Arithmetic.Divide(numerator, denominator);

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
        if (NextIs(Symbol.Exponent))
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
            return Value.Of(Rational.Zero, hasPoint);
        }

        var power = exponent - places;
        if (power + Rational.CountDigits(mantissa) > Ti30xNumber.MaxExponent + 1)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        // A point makes the number decimal (section Fractions); E does not (D17).
        return power + Rational.CountDigits(mantissa) < -Ti30xNumber.MaxExponent - 1
            ? Value.Decimal(Rational.Zero)
            : Value.Of(Rational.FromInteger(mantissa) * Rational.PowerOfTen(power), hasPoint);
    }
}
