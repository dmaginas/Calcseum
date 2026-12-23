using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.SharpEl531th;

/// <summary>Error 1 to 4 and the symbol of the equation where the cursor goes.</summary>
internal sealed record EquationError(int Number, int Place);

/// <summary>The operation that was calculated last, with the number that stays for the next calculation.</summary>
internal sealed record Constant(SymbolKind Operation, El531thNumber Number)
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

/// <param name="Other">Only after a conversion of coordinates: θ or y.</param>
/// <param name="LastOperation">Null if + − × ÷ was not the last thing that was calculated.</param>
/// <param name="Error">If it is not null, there is no value.</param>
internal sealed record Evaluation(
    El531thNumber Value, El531thNumber? Other, Constant? LastOperation, EquationError? Error = null);

/// <summary>
/// Calculates an equation with its ending from left to right in one pass. What has to wait for a parenthesis or a higher level is
/// pending; its number is limited.
/// </summary>
internal sealed class Evaluator
{
    private const int MaxPendingNumbers = 10;
    private const int MaxPendingOperations = 24;

    /// <summary>The exponents of edited numbers can be longer than two digits. All above this are equally too large.</summary>
    private const int LargestExponent = 9999;

    private readonly IReadOnlyList<Symbol> _symbols;
    private readonly Ending _ending;
    private readonly Memories _memories;
    private readonly AngularUnit _unit;
    private readonly List<Waiting> _waiting = [];
    private readonly Stack<El531thNumber> _numbers = [];
    private Constant? _lastOperation;
    private int _place;

    private Evaluator(IReadOnlyList<Symbol> symbols, Ending ending, Memories memories, AngularUnit unit)
    {
        _symbols = symbols;
        _ending = ending;
        _memories = memories;
        _unit = unit;
    }

    /// <summary>The levels of the priority; a higher one comes first.</summary>
    private enum Level
    {
        Parenthesis,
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
    }

    private SymbolKind? Current => _place < _symbols.Count ? _symbols[_place].Kind : null;

    /// <param name="unit">The angular unit of the calculator, before a conversion.</param>
    public static Evaluation Evaluate(
        IReadOnlyList<Symbol> symbols, Ending ending, Memories memories, AngularUnit unit)
    {
        try
        {
            var evaluator = new Evaluator(symbols, ending, memories, unit);
            evaluator.Run();
            return evaluator.Finish();
        }
        catch (EquationException e)
        {
            return new(default, null, null, e.Error);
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
                case SymbolKind.Permutations or SymbolKind.Combinations:
                    ReadOperation(kind, Level.Selection);
                    break;
                case SymbolKind.Power or SymbolKind.Root:
                    ReadOperation(kind, Level.Power);
                    break;
                case SymbolKind.Close:
                    CloseParenthesis();
                    break;
                case SymbolKind.Comma:
                    ReadComma();
                    break;
                case var _ when _symbols[_place].IsFunctionAfterArgument:
                    CheckPending(_waiting.Count);
                    CalculateFunction(kind, _place);
                    _place++;
                    break;
                case var _ when _symbols[_place].IsFunctionBeforeArgument:
                    Push(new(SymbolKind.Multiply, Level.ImpliedProductOfFunction, _place));
                    ReadValue();
                    break;
                case SymbolKind.Open or SymbolKind.Memory or SymbolKind.Pi or SymbolKind.Constant:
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
            return new(CalculatePercent(), null, null);
        }

        CalculateDownTo(Level.Parenthesis);
        var value = _numbers.Pop();
        if (_ending.Kind == EndingKind.ConvertAngle)
        {
            return new(CheckRange(() => El531thFunctions.ConvertToNextUnit(value, _unit), _place), null, null);
        }

        if (!_ending.TakesPair)
        {
            return new(value, null, _lastOperation);
        }

        if (!_numbers.TryPop(out var first)) // There was no comma.
        {
            throw Invalid();
        }

        var (left, right) = CheckRange(
            () => _ending.Kind == EndingKind.ToPolar
                ? El531thFunctions.ToPolar(first, value, _unit)
                : El531thFunctions.ToRectangular(first, value, _unit),
            _place);
        return new(left, right, null);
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
        var percentage = _numbers.Pop();
        if (_waiting.Count == 0)
        {
            return El531thFunctions.TakePercent(El531thNumber.Create(1, 0), percentage);
        }

        var last = _waiting[^1];
        _waiting.RemoveAt(_waiting.Count - 1);
        var value = _numbers.Pop();
        _numbers.Push(CheckRange(
            () => last.Kind switch
            {
                SymbolKind.Add => El531thFunctions.AddPercent(value, percentage),
                SymbolKind.Subtract => El531thFunctions.AddPercent(value, -percentage),
                SymbolKind.Multiply => El531thFunctions.TakePercent(value, percentage),
                SymbolKind.Divide => El531thFunctions.DivideByPercent(value, percentage),
                _ => throw new InvalidOperationException($"{last.Kind} takes no percentage."),
            },
            last.Place));
        CalculateDownTo(Level.Sum);
        return _numbers.Pop();
    }

    /// <summary>One comma, outside all parentheses, separates two coordinates. The first one stays below the second.</summary>
    private void ReadComma()
    {
        CalculateDownTo(Level.Sum);
        if (!_ending.TakesPair || _waiting.Count > 0 || _numbers.Count > 1)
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

    /// <summary>Reads a number, π, a memory, or K, with all parentheses, signs, and functions before it.</summary>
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
                case SymbolKind.Memory or SymbolKind.Pi or SymbolKind.Constant:
                    var symbol = _symbols[_place];
                    _numbers.Push(symbol.Kind switch
                    {
                        SymbolKind.Memory => _memories[symbol.Memory],
                        SymbolKind.Pi => El531thFunctions.Pi,
                        _ => symbol.Value,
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

    private El531thNumber ReadNumber()
    {
        var start = _place;
        var whole = ReadDigits();
        var places = "";
        if (Current == SymbolKind.Point)
        {
            _place++;
            places = ReadDigits();
        }

        if (whole.Length + places.Length == 0)
        {
            throw Invalid();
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

        var significand = BigInteger.Parse(whole + places, CultureInfo.InvariantCulture);
        return CheckRange(() => El531thNumber.Create(significand, exponent - places.Length), start);
    }

    private string ReadDigits()
    {
        var digits = new StringBuilder();
        for (; Current == SymbolKind.Digit; _place++)
        {
            digits.Append(_symbols[_place].Digit);
        }

        return digits.ToString();
    }

    private void CloseParenthesis()
    {
        CalculateDownTo(Level.Sum);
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
            else if (operation.Kind != SymbolKind.Open)
            {
                Calculate(operation);
            }
        }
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
                SymbolKind.Power => El531thFunctions.Power(left, right),
                SymbolKind.Root => El531thFunctions.Root(left, right),
                SymbolKind.Permutations => El531thFunctions.Permutations(left, right),
                SymbolKind.Combinations => El531thFunctions.Combinations(left, right),
                _ => throw new InvalidOperationException($"{operation.Kind} is not an operation."),
            },
            operation.Place));
        _lastOperation = new Symbol(operation.Kind).IsOperation
            ? new(operation.Kind, operation.Kind == SymbolKind.Multiply ? left : right)
            : null;
    }

    /// <summary>Calculates a function of one argument.</summary>
    private void CalculateFunction(SymbolKind function, int place)
    {
        var x = _numbers.Pop();
        _numbers.Push(CheckRange(
            () => function switch
            {
                SymbolKind.Factorial => El531thFunctions.Factorial(x),
                SymbolKind.Square => El531thFunctions.Square(x),
                SymbolKind.Cube => El531thFunctions.Cube(x),
                SymbolKind.Reciprocal => El531thFunctions.Reciprocal(x),
                SymbolKind.SquareRoot => El531thFunctions.SquareRoot(x),
                SymbolKind.CubeRoot => El531thFunctions.CubeRoot(x),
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
            },
            place));
        _lastOperation = null;
    }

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

            if (i >= MaxPendingOperations || numbers > MaxPendingNumbers)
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
    private readonly record struct Waiting(SymbolKind Kind, Level Level, int Place);

    private sealed class EquationException(EquationError error) : Exception
    {
        public EquationError Error => error;
    }
}
