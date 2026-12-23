using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.SharpEl531th;

/// <summary>Error 1 to 4 and the symbol of the equation where the cursor goes.</summary>
internal sealed record EquationError(int Number, int Place);

/// <summary>The operation that was calculated last, with the number that stays for the next calculation.</summary>
internal sealed record Constant(SymbolKind Operation, El531thValue Number)
{
    /// <summary>Completes a number to an equation: × keeps its first number, the other operations their second one.</summary>
    public Equation Complete(Equation number)
    {
        var constant = new Symbol(SymbolKind.Constant, Value: Number);
        var operation = new Symbol(Operation);
        return Operation == SymbolKind.Multiply
            ? Equation.Empty.Append([constant, operation, .. number.Symbols])
            : number.Append([operation, constant]);
    }
}

/// <param name="Other">Only after a conversion of coordinates, θ or y, and with two values x' in QUAD, the second one.</param>
/// <param name="LastOperation">Null if + − × ÷ was not the last thing that was calculated.</param>
/// <param name="Data">Only with DATA: its values.</param>
/// <param name="Error">If it is not null, there is no value.</param>
internal sealed record Evaluation(
    El531thValue Value, El531thValue? Other, Constant? LastOperation, IReadOnlyList<El531thNumber>? Data = null,
    EquationError? Error = null);

/// <summary>
/// Calculates an equation with its ending from left to right in one pass. What has to wait for a parenthesis or a higher level is
/// pending; its number is limited.
/// </summary>
internal sealed class Evaluator
{
    private const int MaxPendingNumbers = 10;
    private const int MaxPendingNumbersInStatistics = 5;

    /// <summary>In QUAD, if the equation contains a, b, or c.</summary>
    private const int MaxPendingNumbersWithCoefficients = 1;
    private const int MaxPendingOperations = 24;

    /// <summary>The exponents of edited numbers can be longer than two digits. All above this are equally too large.</summary>
    private const int LargestExponent = 9999;

    private readonly IReadOnlyList<Symbol> _symbols;
    private readonly Ending _ending;
    private readonly Memories _memories;
    private readonly AngularUnit _unit;
    private readonly NumberBase? _base;
    private readonly Statistics? _statistics;
    private readonly int _maxPendingNumbers;
    private readonly List<Waiting> _waiting = [];
    private readonly Stack<El531thValue> _numbers = [];
    private Constant? _lastOperation;
    private int _place;

    private Evaluator(
        IReadOnlyList<Symbol> symbols, Ending ending, Memories memories, AngularUnit unit, NumberBase? numberBase,
        Statistics? statistics)
    {
        _symbols = symbols;
        _ending = ending;
        _memories = memories;
        _unit = unit;
        _base = numberBase;
        _statistics = statistics;
        _maxPendingNumbers = statistics is null ? MaxPendingNumbers
            : statistics.Mode == StatisticsMode.Quadratic && symbols.Any(symbol => symbol.IsCoefficient)
                ? MaxPendingNumbersWithCoefficients
                : MaxPendingNumbersInStatistics;
    }

    /// <summary>The levels of the priority; a higher one comes first.</summary>
    private enum Level
    {
        Parenthesis,

        /// <summary>OR, XOR, and XNOR.</summary>
        Or,
        And,
        Sum,
        Product,

        /// <summary>nPr and nCr.</summary>
        Selection,

        /// <summary>A multiplication without × before a function.</summary>
        ImpliedProductOfFunction,

        /// <summary>A function before its argument, or a sign.</summary>
        Prefix,

        /// <summary>A multiplication without × before a value or a parenthesis.</summary>
        ImpliedProduct,

        /// <summary>yˣ and ˣ√.</summary>
        Power,
        SignOfExponent,

        /// <summary>The sign <c>r</c>.</summary>
        Fraction,
    }

    /// <summary>The keys enter logical operations, NOT, and NEG only in a base.</summary>
    private NumberBase CurrentBase => _base ?? throw new InvalidOperationException("Decimal numbers have no bits.");

    /// <summary>The keys enter statistics values, x', and y' only in the statistics mode.</summary>
    private Statistics CurrentStatistics => _statistics ?? throw new InvalidOperationException("There are no statistics.");

    private SymbolKind? Current => _place < _symbols.Count ? _symbols[_place].Kind : null;

    /// <param name="unit">The angular unit of the calculator, before a conversion.</param>
    /// <param name="numberBase">The base of the calculator, before a conversion; null with decimal numbers.</param>
    /// <param name="statistics">Null in the normal mode.</param>
    public static Evaluation Evaluate(
        IReadOnlyList<Symbol> symbols, Ending ending, Memories memories, AngularUnit unit, NumberBase? numberBase,
        Statistics? statistics)
    {
        try
        {
            var evaluator = new Evaluator(symbols, ending, memories, unit, numberBase, statistics);
            evaluator.Run();
            return evaluator.Finish();
        }
        catch (EquationException e)
        {
            return new(default, null, null, Error: e.Error);
        }
    }

    /// <summary>Reads all symbols. Afterwards, some operations can still wait.</summary>
    private void Run()
    {
        ReadValue();
        while (Current is { } kind)
        {
            switch (kind)
            {
                case SymbolKind.Add or SymbolKind.Subtract:
                    ReadOperation(kind, Level.Sum);
                    break;
                case SymbolKind.Multiply or SymbolKind.Divide:
                    ReadOperation(kind, Level.Product);
                    break;
                case SymbolKind.And:
                    ReadOperation(kind, Level.And);
                    break;
                case SymbolKind.Or or SymbolKind.Xor or SymbolKind.Xnor:
                    ReadOperation(kind, Level.Or);
                    break;
                case SymbolKind.Permutations or SymbolKind.Combinations:
                    ReadOperation(kind, Level.Selection);
                    break;
                case SymbolKind.Power or SymbolKind.Root:
                    ReadOperation(kind, Level.Power);
                    break;
                case SymbolKind.Fraction:
                    ReadFractionSign();
                    break;
                case SymbolKind.Close:
                    CloseParenthesis();
                    break;
                case SymbolKind.Comma:
                    ReadComma();
                    break;
                case var _ when _symbols[_place].IsFunctionAfterArgument:
                    CalculateDownTo(Level.Fraction);
                    CheckPending(_waiting.Count);
                    CalculateFunction(kind, _place);
                    _place++;
                    break;
                case var _ when _symbols[_place].IsFunctionBeforeArgument:
                    Push(new(SymbolKind.Multiply, Level.ImpliedProductOfFunction, _place));
                    ReadValue();
                    break;
                case SymbolKind.Open or SymbolKind.Memory or SymbolKind.Statistics or SymbolKind.Pi or SymbolKind.Constant:
                case SymbolKind.Digit or SymbolKind.Point when !_symbols[_place - 1].IsPartOfNumber:
                    Push(new(SymbolKind.Multiply, Level.ImpliedProduct, _place));
                    ReadValue();
                    break;
                default:
                    throw Invalid();
            }
        }
    }

    /// <summary>Calculates what still waits, and then the ending. Parentheses that are still open end here.</summary>
    private Evaluation Finish()
    {
        if (_ending.Kind == EndingKind.Percent)
        {
            return new(new(CalculatePercent()), null, null);
        }

        CalculateDownTo(Level.Parenthesis);
        if (_ending.Kind == EndingKind.Data)
        {
            return new(default, null, null, _numbers.Reverse().Select(number => number.Number).ToList());
        }

        var result = _numbers.Pop();
        var value = result.Number;
        if (_base is not null)
        {
            return new(new(CheckRange(() => _base.Convert(value), _place)), null, _lastOperation);
        }

        if (_ending.Kind == EndingKind.ConvertAngle)
        {
            return new(new(CheckRange(() => El531thFunctions.ConvertToNextUnit(value, _unit), _place)), null, null);
        }

        if (_ending.Kind == EndingKind.EstimateX)
        {
            var (shown, second) = CheckRange(() => CurrentStatistics.EstimateX(value), _place);
            return new(new(shown), second is { } number ? new El531thValue(number) : null, null);
        }

        if (_ending.Kind == EndingKind.EstimateY)
        {
            return new(new(CheckRange(() => CurrentStatistics.EstimateY(value), _place)), null, null);
        }

        if (!_ending.TakesPair)
        {
            return new(result.ToResult(), null, _lastOperation);
        }

        if (!_numbers.TryPop(out var x)) // There was no comma.
        {
            throw Invalid();
        }

        var first = x.Number;

        var (left, right) = CheckRange(
            () => _ending.Kind == EndingKind.ToPolar
                ? El531thFunctions.ToPolar(first, value, _unit)
                : El531thFunctions.ToRectangular(first, value, _unit),
            _place);
        return new(new(left), new El531thValue(right), null);
    }

    /// <summary>The percentage belongs to the last operation + − × ÷ outside all parentheses.</summary>
    private El531thNumber CalculatePercent()
    {
        while (_waiting.Exists(operation => operation.Kind == SymbolKind.Open))
        {
            CalculateDownTo(Level.Sum);
            _waiting.RemoveAt(_waiting.Count - 1);
        }

        CalculateDownTo(Level.Selection);
        var percentage = _numbers.Pop().Number;
        if (_waiting.Count == 0)
        {
            return El531thFunctions.TakePercent(El531thNumber.Create(1, 0), percentage);
        }

        var last = _waiting[^1];
        _waiting.RemoveAt(_waiting.Count - 1);
        var value = _numbers.Pop().Number;
        _numbers.Push(new(CheckRange(
            () => last.Kind switch
            {
                SymbolKind.Add => El531thFunctions.AddPercent(value, percentage),
                SymbolKind.Subtract => El531thFunctions.AddPercent(value, -percentage),
                SymbolKind.Multiply => El531thFunctions.TakePercent(value, percentage),
                SymbolKind.Divide => El531thFunctions.DivideByPercent(value, percentage),
                _ => throw new InvalidOperationException($"{last.Kind} takes no percentage."),
            },
            last.Place)));
        CalculateDownTo(Level.Sum);
        return _numbers.Pop().Number;
    }

    /// <summary>Outside all parentheses, a comma separates two coordinates or the values of DATA. The earlier ones stay below.</summary>
    private void ReadComma()
    {
        CalculateDownTo(Level.Sum);
        if (_waiting.Count > 0 || _numbers.Count >= _ending.MaxValues)
        {
            throw Invalid();
        }

        _place++;
        ReadValue();
    }

    private void ReadOperation(SymbolKind kind, Level level)
    {
        Push(new(kind, level, _place));
        _place++;
        ReadValue();
    }

    /// <summary>
    /// Reads the <c>r</c> of a fraction and the value after it. The parts wait together until something else follows, so
    /// that a second <c>r</c> can make a mixed number of them.
    /// </summary>
    private void ReadFractionSign()
    {
        if (_symbols[_place - 1].IsFunctionAfterArgument)
        {
            throw Invalid();
        }

        if (_waiting.Count == 0 || _waiting[^1].Kind != SymbolKind.Fraction)
        {
            Push(new(SymbolKind.Fraction, Level.Fraction, _place));
        }
        else if (!_waiting[^1].HasWholePart)
        {
            _waiting[^1] = _waiting[^1] with { Place = _place, HasWholePart = true };
        }
        else
        {
            throw Invalid();
        }

        _place++;
        if (Current is not (SymbolKind.Digit or SymbolKind.Point or SymbolKind.Memory or SymbolKind.Statistics
            or SymbolKind.Pi or SymbolKind.Constant or SymbolKind.Open))
        {
            throw Invalid();
        }

        ReadValue();
    }

    /// <summary>Reads a number, π, a memory, a statistics value, or K, with all parentheses, signs, and functions before it.</summary>
    private void ReadValue()
    {
        while (true)
        {
            if (Current == SymbolKind.Sign)
            {
                var isInExponent = _place > 0 && _symbols[_place - 1].Kind is SymbolKind.Power or SymbolKind.Root;
                _waiting.Add(new(SymbolKind.Sign, isInExponent ? Level.SignOfExponent : Level.Prefix, _place));
                _place++;
            }

            switch (Current)
            {
                case SymbolKind.Digit or SymbolKind.Point:
                    _numbers.Push(ReadNumber());
                    return;
                case SymbolKind.Memory or SymbolKind.Statistics or SymbolKind.Pi or SymbolKind.Constant:
                    var symbol = _symbols[_place];
                    _numbers.Push(symbol.Kind switch
                    {
                        SymbolKind.Memory => _memories[symbol.Memory].ToOperand(),
                        SymbolKind.Statistics => CheckRange(
                            () => new El531thValue(CurrentStatistics.Calculate(symbol.Statistic)).ToOperand(), _place),
                        SymbolKind.Pi => new(El531thFunctions.Pi),
                        _ => symbol.Value, // K is still the operand that it was, with its exact fraction.
                    });
                    _place++;
                    return;
                case SymbolKind.Open:
                    _waiting.Add(new(SymbolKind.Open, Level.Parenthesis, _place));
                    CheckPending(_waiting.Count);
                    _place++;
                    break;
                case { } kind when _symbols[_place].IsFunctionBeforeArgument:
                    CheckPending(_waiting.Count); // The function itself does not wait yet.
                    _waiting.Add(new(kind, Level.Prefix, _place));
                    _place++;
                    break;
                default:
                    throw Invalid();
            }
        }
    }

    private El531thValue ReadNumber()
    {
        var start = _place;
        if (_base is not null)
        {
            var baseDigits = ReadDigits();
            return CheckRange(() => new El531thValue(_base.Read(baseDigits)).ToOperand(), start);
        }

        var (significand, places) = ReadDecimal();
        if (Current == SymbolKind.Sexagesimal)
        {
            return ReadTime(start, significand, places);
        }

        var exponent = 0;
        if (Current == SymbolKind.Exponent)
        {
            _place++;
            var isNegative = Current == SymbolKind.Sign;
            if (isNegative)
            {
                _place++;
            }

            var digits = ReadDigits();
            if (digits.Length == 0)
            {
                throw Invalid();
            }

            exponent = (int)BigInteger.Min(BigInteger.Parse(digits, CultureInfo.InvariantCulture), LargestExponent);
            exponent = isNegative ? -exponent : exponent;
        }

        return CheckRange(
            () => new El531thValue(El531thNumber.Create(significand, exponent - (places ?? 0))).ToOperand(), start);
    }

    /// <summary>Reads the rest of a time. Behind a number with a decimal point, only the seconds can have a °.</summary>
    /// <param name="start">The place of the degrees, which are read already.</param>
    private El531thValue ReadTime(int start, BigInteger degrees, int? places)
    {
        var (sum, power, unit) = (degrees, 0, 1);
        for (; Current == SymbolKind.Sexagesimal && unit < 3600; unit *= 60)
        {
            if (places is not null)
            {
                throw Invalid();
            }

            _place++;
            if (Current is not (SymbolKind.Digit or SymbolKind.Point))
            {
                return CreateTime();
            }

            (var part, places) = ReadDecimal();
            power = places ?? 0;
            sum = (sum * 60 * BigInteger.Pow(10, power)) + part;
        }

        if (Current == SymbolKind.Sexagesimal)
        {
            _place++;
        }

        return CreateTime();

        El531thValue CreateTime() => CheckRange(
            () =>
            {
                var number = El531thNumber.FromRatio(sum, unit, -power);
                return Sexagesimal.IsInRange(number)
                    ? new El531thValue(number, ValueForm.Time)
                    : throw new ArithmeticException("The time is outside the range.");
            },
            start);
    }

    /// <summary>Reads digits with or without a decimal point.</summary>
    /// <returns>All digits, and the number of those behind the decimal point; null without one.</returns>
    private (BigInteger Significand, int? Places) ReadDecimal()
    {
        var digits = ReadDigits();
        int? places = null;
        if (Current == SymbolKind.Point)
        {
            _place++;
            var rest = ReadDigits();
            digits += rest;
            places = rest.Length;
        }

        return digits.Length > 0 ? (BigInteger.Parse(digits, CultureInfo.InvariantCulture), places) : throw Invalid();
    }

    private string ReadDigits()
    {
        var digits = new StringBuilder();
        for (; Current == SymbolKind.Digit; _place++)
        {
            digits.Append(NumberBase.ToCharacter(_symbols[_place].Digit));
        }

        return digits.ToString();
    }

    private void CloseParenthesis()
    {
        CalculateDownTo(Level.Or);
        if (_waiting.Count == 0)
        {
            throw Invalid();
        }

        _waiting.RemoveAt(_waiting.Count - 1);
        _place++;
    }

    /// <summary>Equal levels are calculated from left to right. The new operation itself does not wait yet.</summary>
    private void Push(Waiting operation)
    {
        CalculateDownTo(operation.Level);
        _waiting.Add(operation);
        CheckPending(_waiting.Count - 1);
    }

    /// <summary>Calculates the last operations as long as they have at least this level.</summary>
    private void CalculateDownTo(Level level)
    {
        while (_waiting.Count > 0 && _waiting[^1].Level >= level)
        {
            var operation = _waiting[^1];
            _waiting.RemoveAt(_waiting.Count - 1);
            if (operation.Kind == SymbolKind.Sign)
            {
                _numbers.Push(-_numbers.Pop());
            }
            else if (operation.Level == Level.Prefix)
            {
                CalculateFunction(operation.Kind, operation.Place);
            }
            else if (operation.Kind == SymbolKind.Fraction)
            {
                CalculateFraction(operation);
            }
            else if (operation.Kind != SymbolKind.Open)
            {
                Calculate(operation);
            }
        }
    }

    private void CalculateFraction(Waiting sign)
    {
        var denominator = _numbers.Pop();
        var numerator = _numbers.Pop();
        El531thValue? whole = sign.HasWholePart ? _numbers.Pop() : null;
        _numbers.Push(CheckRange(() => El531thValue.CreateFraction(whole, numerator, denominator), sign.Place));
        _lastOperation = null;
    }

    private void Calculate(Waiting operation)
    {
        var right = _numbers.Pop();
        var left = _numbers.Pop();
        _numbers.Push(CheckRange(
            () => operation.Kind switch
            {
                SymbolKind.Add => left + right,
                SymbolKind.Subtract => left - right,
                SymbolKind.Multiply => left * right,
                SymbolKind.Divide => left / right,
                SymbolKind.Power => El531thValue.Power(left, right),
                SymbolKind.Root => El531thValue.Root(left, right),
                SymbolKind.Permutations => new(El531thFunctions.Permutations(left.Number, right.Number)),
                SymbolKind.Combinations => new(El531thFunctions.Combinations(left.Number, right.Number)),
                _ => new(CurrentBase.Combine(operation.Kind, left.Number, right.Number)),
            },
            operation.Place));
        _lastOperation = new Symbol(operation.Kind).IsArithmeticOperation
            ? new(operation.Kind, operation.Kind == SymbolKind.Multiply ? left : right)
            : null;
    }

    /// <summary>Calculates a function of one argument.</summary>
    private void CalculateFunction(SymbolKind function, int place)
    {
        var value = _numbers.Pop();
        _numbers.Push(CheckRange(
            () => function switch
            {
                SymbolKind.Square => value.Square(),
                SymbolKind.Cube => value.Cube(),
                SymbolKind.Reciprocal => value.Reciprocal(),
                SymbolKind.SquareRoot => value.SquareRoot(),
                SymbolKind.CubeRoot => value.CubeRoot(),
                SymbolKind.Not => new(CurrentBase.Not(value.Number)),
                SymbolKind.Negate => new(CurrentBase.Negate(value.Number)),
                _ => new(CalculateDecimalFunction(function, value.Number)),
            },
            place));
        _lastOperation = null;
    }

    /// <summary>These functions take no fraction and give none.</summary>
    private El531thNumber CalculateDecimalFunction(SymbolKind function, El531thNumber x) => function switch
    {
        SymbolKind.Factorial => El531thFunctions.Factorial(x),
        SymbolKind.CommonLogarithm => El531thFunctions.CommonLogarithm(x),
        SymbolKind.NaturalLogarithm => El531thFunctions.NaturalLogarithm(x),
        SymbolKind.PowerOfTen => El531thFunctions.PowerOfTen(x),
        SymbolKind.Exponential => El531thFunctions.Exponential(x),
        SymbolKind.Sine => El531thFunctions.Sine(x, _unit),
        SymbolKind.Cosine => El531thFunctions.Cosine(x, _unit),
        SymbolKind.Tangent => El531thFunctions.Tangent(x, _unit),
        SymbolKind.ArcSine => El531thFunctions.ArcSine(x, _unit),
        SymbolKind.ArcCosine => El531thFunctions.ArcCosine(x, _unit),
        SymbolKind.ArcTangent => El531thFunctions.ArcTangent(x, _unit),
        SymbolKind.HyperbolicSine => El531thFunctions.HyperbolicSine(x),
        SymbolKind.HyperbolicCosine => El531thFunctions.HyperbolicCosine(x),
        SymbolKind.HyperbolicTangent => El531thFunctions.HyperbolicTangent(x),
        SymbolKind.ArcHyperbolicSine => El531thFunctions.ArcHyperbolicSine(x),
        SymbolKind.ArcHyperbolicCosine => El531thFunctions.ArcHyperbolicCosine(x),
        SymbolKind.ArcHyperbolicTangent => El531thFunctions.ArcHyperbolicTangent(x),
        _ => throw new InvalidOperationException($"{function} is not a function of one argument."),
    };

    /// <summary>Error 3 points to the first operation that is too many. A number waits together with its operation.</summary>
    /// <param name="count">So many operations are pending, from the first one on.</param>
    private void CheckPending(int count)
    {
        var numbers = 0;
        for (var i = 0; i < count; i++)
        {
            if (_waiting[i].Level is not (Level.Parenthesis or Level.Prefix or Level.SignOfExponent))
            {
                numbers++;
            }

            if (i >= MaxPendingOperations || numbers > _maxPendingNumbers)
            {
                throw new EquationException(new(3, _waiting[i].Place));
            }
        }
    }

    /// <summary>A result from 10^100 on, a division by zero, and an argument outside its range are Error 2.</summary>
    private static T CheckRange<T>(Func<T> calculate, int place)
    {
        try
        {
            return calculate();
        }
        catch (ArithmeticException)
        {
            throw new EquationException(new(2, place));
        }
    }

    /// <summary>Error 1: the current symbol, or the end of the equation, does not fit.</summary>
    private EquationException Invalid() => new(new(1, _place));

    /// <summary>An operation, a function, a sign, or an open parenthesis that is not finished.</summary>
    /// <param name="HasWholePart">Only for a mixed number, whose two signs <c>r</c> wait as one; the place is that of the second.</param>
    private readonly record struct Waiting(SymbolKind Kind, Level Level, int Place, bool HasWholePart = false);

    private sealed class EquationException(EquationError error) : Exception
    {
        public EquationError Error => error;
    }
}
