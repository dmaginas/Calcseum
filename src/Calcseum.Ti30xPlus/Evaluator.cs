using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Evaluates the entry tree in the order of the section Order of operations of ti30x-behaviour.md: parentheses and
/// templates, functions, then x², xⁿ, %, !, and the unit signs of angles from left to right, negation, nCr and nPr, ×, ÷, and implied multiplication, + and −, then the operators of LOGIC. The
/// symbols of Classic have their own levels (Own choices of story 12), whatever mode is set, because both kinds can stand
/// in one entry. Each step keeps the exact form where the section Exact results allows it (<see cref="Arithmetic"/>).
/// Complex values go through the operations of Own choices of story 5; every other function or power refuses them with
/// Invalid data type.
/// </summary>
internal sealed class Evaluator
{
    /// <summary>e with 40 places; 13 digits give 2.718281828459 (p. 29).</summary>
    private static readonly Rational Euler = Rational.Create(
        BigInteger.Parse("27182818284590452353602874713526624977572", System.Globalization.CultureInfo.InvariantCulture),
        BigInteger.Pow(10, 40));

    /// <summary>Parentheses and functions nest up to here (own choice), so that no entry exhausts the stack.</summary>
    private const int LargestNesting = 50;

    /// <summary>The work of +, −, ×, ÷, and every other short step, see <see cref="TermCount"/>.</summary>
    private const int WorkOfStep = 4;

    /// <summary>What a decimal result costs more than an exact one: it is rounded to 13 digits.</summary>
    private const int WorkOfRounding = 4;

    /// <summary>The work of a function, a power, or a root, that of the digits of one root, and that of a sum of roots as an argument, see <see cref="TermCount"/>.</summary>
    private const int WorkOfFunction = 100;
    private const int WorkOfRoot = 15;
    private const int WorkOfRootArgument = 300;

    /// <summary>The factors of a factorial that take one unit of work; each step of nCr and nPr takes one.</summary>
    private const int FactorsOfFactorial = 8;

    /// <summary>The work of two roots that are multiplied.</summary>
    private const int WorkOfPair = 3;

    /// <summary>The digits of a coefficient that take one more unit for each pair, and the longest one of an exact power.</summary>
    private const int DigitsOfPair = 20;
    private const int LongestCoefficient = 300;

    /// <summary>
    /// The bits of a long exact fraction that take one unit of work in a step and in a power, and the longest power that is
    /// calculated exactly.
    /// </summary>
    private const int BitsOfStep = 250;
    private const int BitsOfPower = 20;
    private const int LongestPower = 20_000;

    /// <summary>expression, variable, lower bound, and upper bound (p. 21).</summary>
    private const int ArgumentsOfSeries = 4;

    private readonly IReadOnlyList<Item> _items;
    private readonly Surroundings _surroundings;
    private readonly AngleUnit _unit;
    private int _place;

    private Evaluator(IReadOnlyList<Item> items, Surroundings surroundings)
    {
        _items = items;
        _surroundings = surroundings;
        _unit = surroundings.Unit;
    }

    /// <summary>What all fields and arguments of one evaluation see.</summary>
    /// <param name="Variables">The values of the variables; the running one of a sum hides the stored one.</param>
    /// <param name="Random">The random numbers of the calculator; each rand and randint( takes the next one.</param>
    /// <param name="Statistics">The values of the last statistics; null if there are none.</param>
    /// <param name="Terms">The terms of all sums and products of the evaluation.</param>
    /// <param name="Elements">The element of each list in the row of a formula; null outside of a formula.</param>
    /// <param name="IsCheck">Only the syntax is checked: every value is 1, and no function is calculated, so that no step fails.</param>
    /// <param name="Functions">The texts of f(x) and g(x), already checked for all that the entry uses; null while only the syntax is checked.</param>
    /// <param name="Term">The term of the innermost sum or product around the field, if there is one.</param>
    /// <param name="Complex">The set format of complex results: under REAL, √ of a negative number gives Domain.</param>
    /// <param name="Base">The base in which a number without a sign of TYPE is read.</param>
    private sealed record Surroundings(
        Value Answer, Func<char, Value> Variables, AngleUnit Unit, RandomSequence Random, Statistics? Statistics, TermCount Terms,
        Func<int, Value>? Elements = null, bool IsCheck = false, Functions? Functions = null, TermCount.Term? Term = null,
        ComplexFormat Complex = ComplexFormat.Real, NumberBase Base = NumberBase.Decimal);

    private static readonly Value One = Value.Exact(Rational.One);

    /// <summary>Evaluates the whole entry and chooses the form of its result.</summary>
    /// <param name="variables">The value of each variable, as its result gave it to <c>ans</c>.</param>
    /// <param name="unit">The set unit, in which angles go in and come out (p. 23).</param>
    /// <param name="random">The random numbers of the calculator. An error does not give them back (own choice).</param>
    /// <param name="isAnswerMixed">The last result is shown as a mixed number, for ▸n/d◂▸Un/d.</param>
    /// <param name="isCell">The entry is that of a cell of the data editor, which ignores ▸DMS, ▸Pfactor, and the conversions of CONVR (p. 10).</param>
    /// <param name="statistics">The values of the last statistics, which their names in the entry stand for; null if there are none.</param>
    /// <param name="elements">For the formula of a list, the element of each list in the row; without it, a name of a list gives Syntax.</param>
    /// <param name="terms">Counts the terms of several evaluations together, as those of the rows of a formula.</param>
    /// <param name="functions">The texts of f(x) and g(x); without them, f( and g( give Invalid function.</param>
    /// <param name="complex">The set format of complex results, in which a complex result is shown (p. 4, 59).</param>
    /// <param name="base">The set base, in which numbers are read and the result of the home screen is shown (p. 5, 53).</param>
    /// <returns>The result, and the variable or rand behind → at the end of the entry, which stores it, if there is one.</returns>
    /// <exception cref="Ti30xException">The entry cannot be evaluated.</exception>
    public static (Ti30xResult Result, Symbol? Store) Evaluate(
        Row entry, Value answer, Func<char, Value> variables, AngleUnit unit, RandomSequence random, bool isAnswerMixed = false,
        bool isCell = false, Statistics? statistics = null, Func<int, Value>? elements = null, TermCount? terms = null,
        Functions? functions = null, ComplexFormat complex = ComplexFormat.Real, NumberBase @base = NumberBase.Decimal) => Evaluate(
        entry,
        new Surroundings(answer, variables, unit, random, statistics, terms ?? new TermCount(), elements, Functions: functions ?? new Functions(), Complex: complex, Base: @base),
        isAnswerMixed,
        isCell);

    /// <summary>Checks the formula of a list or a field of a sequence without its values, so that Syntax comes before all other errors (own choices of the stories 18 and 20).</summary>
    /// <exception cref="Ti30xException">Syntax, or Expression is too long.</exception>
    public static void CheckSyntax(Row formula)
    {
        var surroundings = new Surroundings(
            One, _ => One, AngleUnit.Degree, new RandomSequence(0), Statistics: null, new TermCount(), _ => One, IsCheck: true);
        Evaluate(formula, surroundings, isAnswerMixed: false, isCell: true);
    }

    private static (Ti30xResult Result, Symbol? Store) Evaluate(Row entry, Surroundings surroundings, bool isAnswerMixed, bool isCell)
    {
        if (Nesting(entry, 0, _ => 0) > LargestNesting)
        {
            throw new Ti30xException(Ti30xError.ExpressionTooLong);
        }

        var all = entry.Descendants().ToList();
        var store = FindStore(entry, all);
        var items = store is null ? entry.Items : entry.Items.Take(entry.Count - 2).ToList();

        Symbol? conversion = null;
        foreach (var symbol in all.OfType<Symbol>().Where(symbol => symbol.IsConversion))
        {
            // A conversion stands only at the end of the entry (section Order of operations, level 12), before →v if
            // there is one (own choice: level 12 before 13); typed inside a root, ▸f◂▸d and ◂▸ are syntax errors (D19,
            // D24), and so are the others (own choice; p. 21 for ▸Pfactor).
            if (items.Count == 0 || symbol != items[^1] || conversion is not null)
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            conversion = symbol;
        }

        // The functions are checked before anything is evaluated, so that a circle needs no limit of its own.
        var counted = all;
        if (surroundings.Functions is { } functions && functions.UsedBy(all) is { Length: > 0 } used)
        {
            functions.Check(used);
            CheckNesting(entry, functions);

            // The form is chosen as if the texts stood in the entry: f(2) of x÷4 is no fraction.
            counted = [.. all, .. used.SelectMany(function => functions[function].Descendants())];
        }

        var row = new Row(items.Take(items.Count - (conversion is null ? 0 : 1)).Select(item => item.Clone()));
        var value = EvaluateRow(row.Items, surroundings);

        // Of the conversions, only ◂▸, ▸r∠θ, and ▸a+bi take a complex value (Own choices of story 5); those that a cell
        // ignores do not count there.
        if (value.IsComplex && conversion?.Text is { } text
            && text is not (Symbol.Toggle or Symbol.ConvertToPolar or Symbol.ConvertToRectangular)
            && !(isCell && (text is Symbol.ConvertToDms or Symbol.ConvertToFactors || conversion.BaseConversion is not null)))
        {
            throw new Ti30xException(Ti30xError.InvalidDataType);
        }

        if (conversion?.UnitConversion is { } units)
        {
            // The value of the whole entry (p. 10, 56), which is decimal from here on.
            value = units.Convert(value);
        }

        // Only here the result takes the form of a base, so that all steps keep their values. Any other conversion has no
        // effect on this form; ▸Dec in DEC shows the result as it is (Own choices of story 24).
        var shownBase = conversion?.BaseConversion ?? surroundings.Base;
        if (!isCell && (shownBase, surroundings.Base) is not (NumberBase.Decimal, NumberBase.Decimal))
        {
            return (Ti30xResult.InBase(value, shownBase), store);
        }

        // ′ and ″ count like ÷ (own choice): 1°30′ gives 1.5.
        var hasDivision = counted.OfType<Symbol>().Any(symbol =>
            symbol.Text is Symbol.Divide or Symbol.Percent or Symbol.Minute or Symbol.Second);
        var hasFraction = counted.Any(item => item is FractionTemplate or MixedTemplate or ReciprocalTemplate
            or Symbol { Text: Symbol.FractionSlash or Symbol.MixedSpace or Symbol.Reciprocal });
        // ▸r∠θ and ▸a+bi count only on the home screen (p. 8, 60); else a complex result takes the set format.
        var format = conversion?.Text switch
        {
            Symbol.ConvertToPolar when !isCell => ComplexFormat.Polar,
            Symbol.ConvertToRectangular when !isCell => ComplexFormat.Rectangular,
            _ => surroundings.Complex,
        };
        var result = !isCell && conversion?.Text == Symbol.ConvertToPolar
            ? Ti30xResult.Polar(value, surroundings.Unit)
            : Ti30xResult.Choose(
                value, mayBeFraction: !hasDivision || hasFraction, converts: conversion?.Text == Symbol.Convert, format, surroundings.Unit);
        return (conversion?.Text switch
        {
            Symbol.Toggle => Ti30xResult.Toggle(result),
            Symbol.ConvertToDms when !isCell => result.ToDms(surroundings.Unit),
            Symbol.ConvertToMixed => IsShownMixed(row, isAnswerMixed) ? result : result.ToMixed(),
            Symbol.ConvertToFactors when !isCell => result.ToFactors(),
            _ => result,
        }, store);
    }

    /// <summary>
    /// Whether the entry before ▸n/d◂▸Un/d is nothing but a mixed number, which then becomes an improper fraction, or
    /// nothing but <c>ans</c> after a result shown as one (own choice). The sign belongs to the mixed number, and the
    /// parentheses that enter puts around it do not count.
    /// </summary>
    private static bool IsShownMixed(Row row, bool isAnswerMixed)
    {
        var (start, end) = (0, row.Count);
        while (start < end)
        {
            if (row[start] is Symbol { Text: Symbol.Negative })
            {
                start++;
            }
            else if (row[start] is Symbol { Text: Symbol.Open } && PlaceOfClose(start) is var close && close >= end - 1)
            {
                // The parenthesis encloses the rest, or enter closes it at the end.
                (start, end) = (start + 1, close);
            }
            else
            {
                break;
            }
        }

        var parts = new Row(row.Items.Take(end).Skip(start).Select(item => item.Clone()));
        if (parts.Items is [MixedTemplate])
        {
            return true;
        }

        if (start == 0 && parts.Items is [Symbol { Text: Symbol.Answer }])
        {
            return isAnswerMixed;
        }

        // w␣n⁄d of Classic, each part one operand.
        var space = PlaceOf(Symbol.MixedSpace);
        var slash = PlaceOf(Symbol.FractionSlash);
        return space > 0 && slash > space && IsOperand(0, space) && IsOperand(space + 1, slash) && IsOperand(slash + 1, parts.Count);

        int PlaceOfClose(int open)
        {
            var depth = 0;
            for (var place = open; place < end; place++)
            {
                depth += row[place] is Symbol { IsOpen: true } ? 1 : row[place] is Symbol { Text: Symbol.Close } ? -1 : 0;
                if (depth == 0)
                {
                    return place;
                }
            }

            return end;
        }

        // Only outside of parentheses: 4␣(1⁄2)⁄2 has one ⁄.
        int PlaceOf(string text)
        {
            var depth = 0;
            for (var place = 0; place < parts.Count; place++)
            {
                if (depth == 0 && parts[place] is Symbol symbol && symbol.Text == text)
                {
                    return place;
                }

                depth += parts[place] is Symbol { IsOpen: true } ? 1 : parts[place] is Symbol { Text: Symbol.Close } ? -1 : 0;
            }

            return -1;
        }

        bool IsOperand(int from, int to)
        {
            while (from > 0 && from < to && parts[from] is Symbol { Text: Symbol.Negative })
            {
                from++;
            }

            return to > from && Entry.CountOperand(parts, to) == to - from;
        }
    }

    /// <summary>
    /// What is open in the text of f or g comes on top of what is open around its call, so that both together exhaust no
    /// stack either (own choice). There is no circle, so each function needs at most the other one.
    /// </summary>
    /// <exception cref="Ti30xException">Expression is too long.</exception>
    internal static void CheckNesting(Row entry, Functions functions)
    {
        var known = new Dictionary<int, int>();
        if (Nesting(entry, 0, OfText) > LargestNesting)
        {
            throw new Ti30xException(Ti30xError.ExpressionTooLong);
        }

        // A long entry can call a function many times, but its text is searched only once.
        int OfText(int function)
        {
            if (!known.TryGetValue(function, out var nesting))
            {
                nesting = Nesting(functions[function], 0, OfText);
                known[function] = nesting;
            }

            return nesting;
        }
    }

    /// <summary>The most parentheses and functions that are open at one place, those around a template counted in it.</summary>
    /// <param name="ofText">How many are open in the text of f or g, which stands for its call.</param>
    private static int Nesting(Row row, int open, Func<int, int> ofText)
    {
        var deepest = open;
        foreach (var item in row.Items)
        {
            open += item is Symbol { IsOpen: true } ? 1 : item is Symbol { Text: Symbol.Close } ? -1 : 0;
            deepest = Math.Max(deepest, open + (item is Symbol { TableFunction: { } function } ? ofText(function) : 0));
            if (item is Template template)
            {
                deepest = Math.Max(deepest, template.Fields.Max(field => Nesting(field, open, ofText)));
            }
        }

        return deepest;
    }

    /// <summary>
    /// sto→ has level 13, after all operations: → and one variable, or rand (p. 43), end the entry, outside of parentheses and
    /// templates, and only once (p. 10, 12, D30).
    /// </summary>
    /// <returns>The variable or rand, or null if the entry has no →.</returns>
    /// <exception cref="Ti30xException">Syntax: → stands anywhere else.</exception>
    private static Symbol? FindStore(Row entry, List<Item> all)
    {
        var arrows = all.Count(item => item is Symbol { Text: Symbol.Store });
        if (arrows == 0)
        {
            return null;
        }

        var items = entry.Items;
        var isAtEnd = arrows == 1 && items is [.., Symbol { Text: Symbol.Store }, Symbol { IsVariable: true } or Symbol { Text: Symbol.Random }]
            && items.Take(items.Count - 2).OfType<Symbol>().Count(symbol => symbol.IsOpen)
                == items.Take(items.Count - 2).OfType<Symbol>().Count(symbol => symbol.Text == Symbol.Close);
        return isAtEnd ? (Symbol)items[^1] : throw new Ti30xException(Ti30xError.Syntax);
    }

    private static Value EvaluateRow(IReadOnlyList<Item> items, Surroundings surroundings)
    {
        var evaluator = new Evaluator(items, surroundings);
        var value = evaluator.Logic();
        if (evaluator._place < evaluator._items.Count)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        return value;
    }

    /// <summary>A field of a template; an empty one is a syntax error.</summary>
    private Value Field(Row row) => EvaluateRow(row.Items, _surroundings);

    private Item? Next => _place < _items.Count ? _items[_place] : null;

    private bool NextIs(string text) => Next is Symbol symbol && symbol.Text == text;

    /// <summary>Level 11: or, xor, and xnor, from left to right.</summary>
    private Value Logic()
    {
        var value = Conjunction();
        while (Next is Symbol { Text: Symbol.Or or Symbol.Xor or Symbol.Xnor } sign)
        {
            _place++;
            value = Combine(sign, value, Conjunction());
        }

        return value;
    }

    /// <summary>Level 10: and and nand, from left to right.</summary>
    private Value Conjunction()
    {
        var value = Sum();
        while (Next is Symbol { Text: Symbol.And or Symbol.Nand } sign)
        {
            _place++;
            value = Combine(sign, value, Sum());
        }

        return value;
    }

    private Value Combine(Symbol sign, Value left, Value right) =>
        Spend(BitwiseLogic.Combine(sign.Text, Real(left), Real(right), IsLogicLimited));

    /// <summary>In DEC, LOGIC has the range of HEX; in the other bases, only the result of the entry has a range (own choice).</summary>
    private bool IsLogicLimited => _surroundings.Base == NumberBase.Decimal;

    /// <summary>Level 9: + and −.</summary>
    private Value Sum()
    {
        var value = Product();
        while (true)
        {
            if (NextIs(Symbol.Add))
            {
                _place++;
                value = Spend(Arithmetic.Add(value, Product()));
            }
            else if (NextIs(Symbol.Subtract))
            {
                _place++;
                value = Spend(Arithmetic.Subtract(value, Product()));
            }
            else
            {
                return value;
            }
        }
    }

    /// <summary>Level 8: ×, ÷, ∠, and implied multiplication, which have the level of ×.</summary>
    private Value Product()
    {
        var value = Choice();
        while (true)
        {
            if (NextIs(Symbol.Multiply))
            {
                _place++;
                value = Multiply(value, Choice());
            }
            else if (NextIs(Symbol.Divide))
            {
                _place++;
                value = Divide(value, Choice());
            }
            else if (NextIs(Symbol.Angle))
            {
                // r∠θ (p. 60): 1+2∠0 is 3, and the angle takes the operands that follow it without a sign, so that 5∠3{π/2}
                // has the angle 3π/2 (own choices).
                _place++;
                var angle = Choice();
                while (StartsOperand(Next))
                {
                    angle = Multiply(angle, Choice());
                }

                value = Spend(ComplexNumbers.Polar(Real(value), Real(angle), _unit), WorkOfFunction);
            }
            else if (StartsOperand(Next))
            {
                value = Multiply(value, Choice());
            }
            else
            {
                return value;
            }
        }
    }

    private static bool StartsOperand(Item? item) => item switch
    {
        Symbol symbol => symbol.StartsNumber || symbol.IsConstant || symbol.IsOpen || symbol.Text == Symbol.Negative,
        PowerTemplate => false,
        Template => true,
        _ => false,
    };

    /// <summary>Level 7: nCr and nPr, from left to right among each other (p. 10, own choice).</summary>
    private Value Choice()
    {
        var value = Fraction();
        while (Next is Symbol { IsChoice: true } sign)
        {
            _place++;
            var chosen = Real(Fraction());
            value = Real(value);
            value = Spend(
                sign.Text == Symbol.Combinations ? Probability.Combinations(value, chosen) : Probability.Permutations(value, chosen),
                WorkOfStep + Probability.StepsOf(sign.Text, value, chosen));
        }

        return value;
    }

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
            value = Mixed(Real(value), Real(Divide(Real(numerator), Real(Negation()))));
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
                value = Raise(value, SignedPostfix());
            }
            else if (NextIs(Symbol.Root))
            {
                _place++;
                value = Spend(Powers.Root(Real(value), Real(SignedPostfix())), WorkOfFunction);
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

        return isNegative && !_surroundings.IsCheck;
    }

    /// <summary>
    /// Level 3 and 4: x², xⁿ as a template, %, !, the unit signs of angles, and <c>⁻¹</c> of Classic after their argument,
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
                    value = Raise(value, Field(power.Exponent));
                    break;
                case Symbol { Text: Symbol.Square }:
                    _place++;
                    value = Raise(value, Value.Exact(Rational.FromInteger(2)));
                    break;
                case Symbol { Text: Symbol.Reciprocal }:
                    _place++;
                    value = Divide(Value.Exact(Rational.One), value);
                    break;
                case Symbol { Text: Symbol.Percent }:
                    _place++;
                    value = Divide(value, Value.Exact(Rational.FromInteger(100)));
                    break;
                case Symbol { Text: Symbol.Factorial }:
                    _place++;
                    value = Real(value);
                    value = Spend(Probability.Factorial(value), WorkOfStep + ((int)value.Number.Numerator / FactorsOfFactorial));
                    break;
                case Symbol { Text: Symbol.Radian }:
                    _place++;
                    value = Spend(Trigonometry.Convert(Real(value), AngleUnit.Radian, _unit));
                    break;
                case Symbol { Text: Symbol.Gradian }:
                    _place++;
                    value = Spend(Trigonometry.Convert(Real(value), AngleUnit.Gradian, _unit));
                    break;
                case Symbol { IsUnit: true }:
                    value = Spend(Trigonometry.Convert(Degrees(Real(value)), AngleUnit.Degree, _unit));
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
            var part = Real(Number());
            _place++;
            degrees = Spend(Arithmetic.Add(degrees, InDegrees(part, next)));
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
        var end = EndOfNumber();
        return end > _place && end < _items.Count && _items[end] is Symbol next && Entry.ContinuesAngle(sign, next.Text)
            ? next.Text
            : null;
    }

    /// <summary>The place behind the number that stands here with its sign of TYPE, or this place if there is no number.</summary>
    private int EndOfNumber()
    {
        var end = _place;
        while (end < _items.Count && _items[end] is Symbol part
            && (part.IsNumberPart || (part.Text == Symbol.Negative && end > _place && _items[end - 1] is Symbol { Text: Symbol.Exponent })))
        {
            end++;
            if (part.BaseSign is not null)
            {
                break;
            }
        }

        return end;
    }

    /// <summary>Level 1: numbers, ans, π and e, rand, the variables, the elements of the lists, the values of the statistics, the physical constants, parentheses, functions, and the templates before their argument.</summary>
    private Value Primary()
    {
        var item = Next ?? throw new Ti30xException(Ti30xError.Syntax);
        switch (item)
        {
            case Symbol { StartsNumber: true }:
                return Number();
            case Symbol { Text: Symbol.Answer }:
                _place++;
                return _surroundings.Answer;
            case Symbol { IsVariable: true } variable:
                // A variable stands for its value (p. 13, 14).
                _place++;
                return _surroundings.Variables(variable.Text[0]);
            case Symbol { List: { } list }:
                // Only a formula has the elements, so that a name can never work in another entry.
                _place++;
                return _surroundings.Elements is { } elements ? elements(list) : throw new Ti30xException(Ti30xError.Syntax);
            case Symbol { Text: Symbol.Pi }:
                _place++;
                return Spend(Value.OfPi(Rational.One));
            case Symbol { Text: Symbol.Imaginary }:
                // i calculates from story 5 on (p. 59).
                _place++;
                return Spend(_surroundings.IsCheck ? One : Value.I);
            case Symbol { Text: Symbol.Euler }:
                // e is never exact (D25).
                _place++;
                return Spend(Value.Decimal(Euler));
            case Symbol { Text: Symbol.Random }:
                _place++;
                return Spend(Probability.Random(_surroundings.Random));
            case Symbol { IsEstimate: true, StatisticsName: { } name } symbol:
                _place++;
                return Function(symbol, (arguments, _) => Statistics.Estimate(_surroundings.Statistics, name, arguments[0]), 1);
            case Symbol { StatisticsName: { } name }:
                _place++;
                return Spend(Statistics.ValueOf(_surroundings.Statistics, name));
            case Symbol { PhysicalConstant: { } constant }:
                _place++;
                return Spend(constant.Value);
            case Symbol { Text: Symbol.Open }:
                _place++;
                return InParentheses();
            case Symbol { Text: Symbol.SquareRoot }:
                _place++;
                return SquareRoot(InParentheses());
            case Symbol { Function: { } function } symbol:
                _place++;
                return Function(symbol, function.Calculate, function.Arguments);
            case Symbol { Text: Symbol.RandomInteger } symbol:
                _place++;
                return Function(symbol, (arguments, _) => Probability.RandomInteger(arguments[0], arguments[1], _surroundings.Random), 2);
            case Symbol { IsComplement: true } symbol:
                _place++;
                return Function(symbol, (arguments, _) => BitwiseLogic.Complement(symbol.Text, arguments[0], IsLogicLimited), 1);
            case Symbol { TableFunction: { } function } symbol:
                _place++;
                return Function(symbol, (arguments, _) => ValueOf(function, arguments[0]), 1);
            case Symbol { IsSeries: true } series:
                _place++;
                return SeriesOfClassic(isProduct: series.Text == Symbol.Product);
            case FractionTemplate fraction:
                _place++;
                return Divide(Field(fraction.Numerator), Field(fraction.Denominator));
            case MixedTemplate mixed:
                _place++;
                return Mixed(Real(Field(mixed.Whole)), Real(Divide(Real(Field(mixed.Numerator)), Real(Field(mixed.Denominator)))));
            case RootTemplate root:
                _place++;
                return root.Index is null
                    ? SquareRoot(Field(root.Radicand))
                    : Spend(Powers.Root(Real(Field(root.Index)), Real(Field(root.Radicand))), WorkOfFunction);
            case ReciprocalTemplate reciprocal:
                _place++;
                return Divide(Value.Exact(Rational.One), Field(reciprocal.Denominator));
            case ExponentialTemplate power:
                _place++;
                return Spend(
                    power.IsTen ? Logarithms.PowerOfTen(Real(Field(power.Exponent))) : Logarithms.PowerOfE(Real(Field(power.Exponent))), WorkOfFunction);
            case LogarithmTemplate logarithm:
                // The value first, as in Classic, so that of two errors both show the same.
                _place++;
                var (value, @base) = (Real(Field(logarithm.Value)), Real(Field(logarithm.Base)));
                return SpendOnLogarithm(Logarithms.ToBase(value, @base), @base);
            case AbsoluteTemplate absolute:
                _place++;
                return Spend(NumberFunctions.Abs(Field(absolute.Value)));
            case SeriesTemplate series:
                _place++;
                return EvaluateSeries(
                    series.IsProduct, series.Expression.Items, Symbol.RunningVariable[0], series.Lower.Items, series.Upper.Items);
            default:
                throw new Ti30xException(Ti30xError.Syntax);
        }
    }

    /// <summary>A function with its arguments up to its <c>)</c>. An empty argument is a syntax error (own choice).</summary>
    /// <param name="symbol">The function.</param>
    /// <param name="calculate">Its calculation.</param>
    /// <param name="count">The number of arguments that it must have.</param>
    /// <exception cref="Ti30xException">Argument, Syntax, or what the function itself throws.</exception>
    private Value Function(Symbol symbol, Symbol.Calculation calculate, int count)
    {
        var arguments = new List<Value> { Logic() };
        for (; NextIs(Symbol.Comma); arguments.Add(Logic()))
        {
            _place++;
        }

        Close();
        if (_surroundings.IsCheck)
        {
            return One;
        }

        if (arguments.Count != count)
        {
            throw new Ti30xException(Ti30xError.Argument);
        }

        // The one place where every function refuses a complex argument, unless it is one of those that take it (p. 64).
        if (!symbol.TakesComplex && arguments.Exists(argument => argument.IsComplex))
        {
            throw new Ti30xException(Ti30xError.InvalidDataType);
        }

        var value = calculate(arguments, _unit);
        return symbol.Text == Symbol.LogarithmToBase
            ? SpendOnLogarithm(value, arguments[1])
            : Spend(value, WorkOfFunction + (arguments.Count(argument => argument.Form is Surd) * WorkOfRootArgument));
    }

    /// <summary>
    /// The value of f or g as if its text stood here in parentheses, with the argument for x; all other variables are the
    /// same as outside. Its numbers are read in DEC (own choice of story 24). Its steps count as those of a term, so that a long calculation ends, but a call outside of a sum is
    /// no term itself: a sum in the text does not take its place.
    /// </summary>
    private Value ValueOf(int function, Value x) => EvaluateRow(_surroundings.Functions![function].Items, _surroundings with
    {
        Variables = name => name == Symbol.RunningVariable[0] ? x : _surroundings.Variables(name),
        Term = _surroundings.Term ?? new TermCount.Term { HoldsLoop = true },
        Base = NumberBase.Decimal,
    });

    /// <summary>
    /// <c>sum(</c> or <c>prod(</c> of Classic with its arguments up to its <c>)</c>. The expression stands first, but the
    /// bounds are evaluated before it, so the commas are searched first.
    /// </summary>
    /// <exception cref="Ti30xException">
    /// Syntax for an empty argument or another one than a variable in the second place, Argument for a wrong number of
    /// them, or what the sum itself throws.
    /// </exception>
    private Value SeriesOfClassic(bool isProduct)
    {
        var arguments = new List<IReadOnlyList<Item>>();
        var start = _place;
        for (var open = 1; open > 0; _place++)
        {
            open += Next is Symbol { IsOpen: true } ? 1 : NextIs(Symbol.Close) ? -1 : 0;

            // enter closes open parentheses (D11).
            if (Next is null || open == 0 || (open == 1 && NextIs(Symbol.Comma)))
            {
                arguments.Add(_items.Skip(start).Take(_place - start).ToList());
                start = _place + 1;
                if (Next is null)
                {
                    break;
                }
            }
        }

        if (arguments.Exists(argument => argument.Count == 0))
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        if (arguments.Count != ArgumentsOfSeries)
        {
            if (!_surroundings.IsCheck)
            {
                throw new Ti30xException(Ti30xError.Argument);
            }

            // The wrong number is no matter of the syntax, but the arguments themselves are.
            foreach (var argument in arguments)
            {
                EvaluateRow(argument, _surroundings);
            }

            return One;
        }

        return arguments[1] is [Symbol { IsVariable: true } variable]
            ? EvaluateSeries(isProduct, arguments[0], variable.Text[0], arguments[2], arguments[3])
            : throw new Ti30xException(Ti30xError.Syntax);
    }

    /// <summary>
    /// The loop of the template and of the function of Classic. The variable stands for the running number in the
    /// expression only; nothing is stored (own choice).
    /// </summary>
    private Value EvaluateSeries(
        bool isProduct, IReadOnlyList<Item> expression, char variable, IReadOnlyList<Item> lower, IReadOnlyList<Item> upper)
    {
        if (expression.Count == 0 || lower.Count == 0 || upper.Count == 0)
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        // A sum or a product takes only real numbers, also as its terms (own choice of story 5).
        return Series.Evaluate(
            isProduct,
            Real(EvaluateRow(lower, _surroundings)),
            Real(EvaluateRow(upper, _surroundings)),
            terms => _surroundings.Terms.Take(terms, _surroundings.Term),
            number => Real(EvaluateRow(expression, _surroundings with
            {
                Variables = name => name == variable ? number : _surroundings.Variables(name),
                Term = new TermCount.Term(),
            })));
    }

    /// <summary>
    /// A whole power is multiplied out; any other one takes a logarithm and a power of e. A complex base takes only the
    /// exponent 2 or 3, and no exponent may be complex (own choice of story 5).
    /// </summary>
    private Value Raise(Value @base, Value exponent)
    {
        if (@base.IsComplex)
        {
            return Spend(ComplexNumbers.Power(@base, exponent), WorkOfStep * 2);
        }

        exponent = Real(exponent);
        return Spend(
            Powers.Power(@base, exponent),
            WorkOfStep + (exponent.Form is null && exponent.Number.IsWhole ? WorkOfPower(@base, exponent.Number.Abs()) : WorkOfFunction));
    }

    /// <summary>
    /// A long radicand takes many divisions in the search for its square factors. Under a+bi and r∠θ, √ of a negative real
    /// number is imaginary (p. 6); a complex radicand is refused (own choice of story 5).
    /// </summary>
    private Value SquareRoot(Value radicand)
    {
        radicand = Real(radicand);
        if (_surroundings.Complex != ComplexFormat.Real && radicand.Number.Sign < 0)
        {
            return Value.Complex(Value.Exact(Rational.Zero), SquareRoot(Arithmetic.Negate(radicand)));
        }

        return Spend(
            Powers.SquareRoot(radicand),
            radicand.IsRational && radicand.Number.Numerator * radicand.Number.Denominator > ulong.MaxValue ? 6 * WorkOfFunction : WorkOfFunction / 2);
    }

    /// <summary>The value itself if it is real.</summary>
    /// <exception cref="Ti30xException">Invalid data type for a complex value (p. 64).</exception>
    private static Value Real(Value value) => ComplexNumbers.RealOnly(value);

    private static long LengthOf(Value value) => Powers.BitLength(value.Number.Numerator) + Powers.BitLength(value.Number.Denominator)
        + (value.Imaginary is { } imaginary ? LengthOf(imaginary.Value) : 0);

    /// <summary>
    /// An exact fraction gets as many times longer as the exponent says. A sum of roots is multiplied out as often, and gets
    /// more roots by it.
    /// </summary>
    private static long WorkOfPower(Value @base, Rational exponent)
    {
        const int largestExponent = 1000;
        if (@base.Form is null)
        {
            var length = LengthOf(@base) * Trigonometry.Nearest(exponent);
            return length > LongestPower ? WorkOfFunction : (long)length / BitsOfPower;
        }

        if (@base.Form is not Surd surd || exponent > Rational.FromInteger(largestExponent))
        {
            return 0;
        }

        // Each squaring multiplies every root with every other one, and the coefficients get as long as the exponent says.
        var times = Trigonometry.Nearest(exponent);
        var roots = Math.Min(1L << Math.Min(surd.Terms.Count(term => !term.Radicand.IsOne), 10), Surd.MostRoots);
        var digits = surd.Terms.Max(term => Rational.CountDigits(term.Coefficient.Numerator) + Rational.CountDigits(term.Coefficient.Denominator) - 1);
        return times.GetBitLength() * roots * roots * (WorkOfPair + ((long)BigInteger.Min(digits * times, LongestCoefficient) / DigitsOfPair));
    }

    /// <summary>A base with roots is raised to the logarithm to check whether it is whole.</summary>
    private Value SpendOnLogarithm(Value logarithm, Value @base) =>
        Spend(logarithm, WorkOfFunction + WorkOfPower(@base, logarithm.Number.Abs()));

    /// <summary>Counts the work of a step, if it belongs to a term of a sum or a product: a result with roots or long numbers costs their digits too.</summary>
    /// <returns>The value of the step; 1 while only the syntax is checked.</returns>
    /// <exception cref="Ti30xException">Break.</exception>
    private Value Spend(Value value, long work = WorkOfStep)
    {
        if (_surroundings.IsCheck)
        {
            return One;
        }

        if (_surroundings.Term is not null)
        {
            _surroundings.Terms.Spend(work + (value.IsDecimal ? WorkOfRounding : 0)
                + (value.Form is Surd surd ? surd.Terms.Count * WorkOfRoot : LengthOf(value) / BitsOfStep));
        }

        return value;
    }

    /// <summary>The rest of a parenthesis that <c>(</c> or <c>√(</c> opened. A comma in it is a syntax error.</summary>
    private Value InParentheses()
    {
        var value = Logic();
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
    private Value Mixed(Value whole, Value part) =>
        Spend(whole.Number.Sign < 0 ? Arithmetic.Subtract(whole, part) : Arithmetic.Add(whole, part));

    private Value Divide(Value numerator, Value denominator) => Spend(Arithmetic.Divide(numerator, denominator));

    /// <summary>Two sums of roots have a root for each pair of their terms.</summary>
    private Value Multiply(Value left, Value right) => Spend(
        Arithmetic.Multiply(left, right),
        WorkOfStep + (left.Form is Surd a && right.Form is Surd b ? a.Terms.Count * b.Terms.Count * WorkOfPair : 0));

    /// <summary>
    /// A number, read in the base of the sign of TYPE behind it, else in the set base (p. 52, 53). Nothing of a further number
    /// may follow the sign (own choice).
    /// </summary>
    private Value Number()
    {
        var end = EndOfNumber();
        var sign = ((Symbol)_items[end - 1]).BaseSign;
        var @base = sign ?? _surroundings.Base;
        var value = @base == NumberBase.Decimal ? DecimalNumber() : WholeNumber(@base, sign is null ? end : end - 1);
        _place += sign is null ? 0 : 1;
        return Next is Symbol { IsNumberPart: true } ? throw new Ti30xException(Ti30xError.Syntax) : value;
    }

    /// <summary>A whole number in HEX, BIN, or OCT; a point or E gives Syntax there (own choice).</summary>
    private Value WholeNumber(NumberBase @base, int end)
    {
        var digits = "";
        for (; _place < end; _place++)
        {
            digits += _items[_place] is Symbol symbol && (symbol.IsDigit || symbol.HexDigit is not null)
                ? symbol.ToText()
                : throw new Ti30xException(Ti30xError.Syntax);
        }

        if (_surroundings.IsCheck)
        {
            // The range is no matter of the syntax.
            NumberBases.CheckDigits(@base, digits);
            return One;
        }

        return Value.Exact(Rational.FromInteger(NumberBases.Read(@base, digits)));
    }

    /// <summary>A number of digits, a point, and an exponent after E with its negative sign.</summary>
    private Value DecimalNumber()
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

        if (Next is Symbol { IsNumberPart: true, BaseSign: null })
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        if (_surroundings.IsCheck)
        {
            return One;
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
