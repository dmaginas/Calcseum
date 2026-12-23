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

/// <param name="LastOperation">Null if the equation has no operation.</param>
/// <param name="Error">If it is not null, there is no value.</param>
internal sealed record Evaluation(El531thNumber Value, Constant? LastOperation, EquationError? Error = null);

/// <summary>
/// Calculates an equation from left to right in one pass. What has to wait for a parenthesis or a higher level is
/// pending; its number is limited.
/// </summary>
internal sealed class Evaluator
{
    private const int MaxPendingNumbers = 10;
    private const int MaxPendingOperations = 24;

    /// <summary>The exponents of edited numbers can be longer than two digits. All above this are equally too large.</summary>
    private const int LargestExponent = 9999;

    private readonly IReadOnlyList<Symbol> _symbols;
    private readonly El531thNumber _answer;
    private readonly List<Waiting> _waiting = [];
    private readonly Stack<El531thNumber> _numbers = [];
    private Constant? _lastOperation;
    private int _place;

    private Evaluator(IReadOnlyList<Symbol> symbols, El531thNumber answer)
    {
        _symbols = symbols;
        _answer = answer;
    }

    /// <summary>The levels of the priority; a higher one comes first.</summary>
    private enum Level
    {
        Parenthesis,
        Sum,
        Product,
        ImpliedProduct,
        Sign,
    }

    private SymbolKind? Current => _place < _symbols.Count ? _symbols[_place].Kind : null;

    /// <param name="answer">The value of ANS.</param>
    public static Evaluation Evaluate(IReadOnlyList<Symbol> symbols, El531thNumber answer)
    {
        try
        {
            var evaluator = new Evaluator(symbols, answer);
            return new(evaluator.Run(), evaluator._lastOperation);
        }
        catch (EquationException e)
        {
            return new(default, null, e.Error);
        }
    }

    private El531thNumber Run()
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
                case SymbolKind.Close:
                    CloseParenthesis();
                    break;
                case SymbolKind.Open or SymbolKind.Answer or SymbolKind.Constant:
                case SymbolKind.Digit or SymbolKind.Point when !_symbols[_place - 1].IsPartOfNumber:
                    Push(new(SymbolKind.Multiply, Level.ImpliedProduct, _place));
                    ReadValue();
                    break;
                default:
                    throw Invalid();
            }
        }

        CalculateDownTo(Level.Parenthesis); // Parentheses that are still open end here.
        return _numbers.Pop();
    }

    private void ReadOperation(SymbolKind kind, Level level)
    {
        Push(new(kind, level, _place));
        _place++;
        ReadValue();
    }

    /// <summary>Reads a number, ANS, or K, with all parentheses and signs before it.</summary>
    private void ReadValue()
    {
        while (true)
        {
            var isSigned = Current == SymbolKind.Sign;
            if (isSigned)
            {
                _place++;
            }

            switch (Current)
            {
                case SymbolKind.Digit or SymbolKind.Point:
                    var number = ReadNumber();
                    _numbers.Push(isSigned ? -number : number);
                    return;
                case SymbolKind.Answer or SymbolKind.Constant:
                    var value = Current == SymbolKind.Answer ? _answer : _symbols[_place].Value;
                    _numbers.Push(isSigned ? -value : value);
                    _place++;
                    return;
                case SymbolKind.Open:
                    if (isSigned)
                    {
                        _waiting.Add(new(SymbolKind.Sign, Level.Sign, _place - 1));
                    }

                    _waiting.Add(new(SymbolKind.Open, Level.Parenthesis, _place));
                    CheckPending(_waiting.Count);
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
        CalculateDownTo(Level.Sign);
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
                _ => throw new InvalidOperationException($"{operation.Kind} is not an operation."),
            },
            operation.Place));
        _lastOperation = new(operation.Kind, operation.Kind == SymbolKind.Multiply ? left : right);
    }

    /// <summary>Error 3 points to the first operation that is too many. A number waits together with its operation.</summary>
    /// <param name="count">So many operations are pending, from the first one on.</param>
    private void CheckPending(int count)
    {
        var numbers = 0;
        for (var i = 0; i < count; i++)
        {
            if (_waiting[i].Level is Level.Sum or Level.Product or Level.ImpliedProduct)
            {
                numbers++;
            }

            if (i >= MaxPendingOperations || numbers > MaxPendingNumbers)
            {
                throw new EquationException(new(3, _waiting[i].Place));
            }
        }
    }

    /// <summary>A result from 10^100 on and a division by zero are Error 2.</summary>
    private static El531thNumber CheckRange(Func<El531thNumber> calculate, int place)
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

    /// <summary>An operation, a sign, or an open parenthesis that is not finished.</summary>
    private readonly record struct Waiting(SymbolKind Kind, Level Level, int Place);

    private sealed class EquationException(EquationError error) : Exception
    {
        public EquationError Error => error;
    }
}
