namespace Calcseum.CasioCfx400;

/// <summary>
/// The scientific calculator of the CFX-400, without a user interface, a clock, or a sound. The behaviour and its
/// sources are in <c>_bmad-output/epic-casio-cfx400/cfx400-behaviour.md</c>, section Calculator.
/// </summary>
public sealed class Cfx400Calculator
{
    /// <summary>"Up to 12 pairs of parentheses nestable in 4 levels" (p. 9, decided 2026-12-28).</summary>
    private const int MaxOpenBrackets = 4;

    private const int MaxBracketsInCalculation = 12;

    private static readonly Cfx400Number Hundred = Cfx400Number.FromInteger(100);

    /// <summary>The operations that wait for their second number, one list for each open bracket and one outside.</summary>
    /// <remarks>In each list, each operation comes before the others: a lower one was calculated when it came.</remarks>
    private readonly List<List<Pending>> _levels = [[]];

    /// <summary>The number in the display, unless the user is typing one.</summary>
    private Cfx400Number _number;

    private NumberEntry? _entry;

    /// <summary>The number in the display is the first number of the last operation, which came directly before.</summary>
    private bool _isOperand;

    /// <summary>The text of °′″ ←, until a key changes the number.</summary>
    private string? _sexagesimal;

    /// <summary>The brackets opened since the calculation began.</summary>
    private int _bracketCount;

    /// <summary>The operation that was pressed twice, and its constant: the number before it.</summary>
    private (Operation Operation, Cfx400Number Constant)? _constant;

    /// <summary>Directly after <c>a × b %</c>: a, for the next + or −.</summary>
    private Cfx400Number? _percentBase;

    /// <summary>The parts that °′″ → has taken so far; null when the next press takes degrees.</summary>
    private (Cfx400Number Degrees, Cfx400Number Minutes, int Parts)? _sexagesimalParts;

    /// <summary>A number was typed since the last °′″ →.</summary>
    private bool _isNextPartTyped;

    private Cfx400Number _memory;
    private Cfx400AngleUnit _unit = Cfx400AngleUnit.Deg;
    private Cfx400KeyPosition _position = Cfx400KeyPosition.Home;
    private bool _isError;

    public Cfx400Calculator()
    {
    }

    /// <summary>A calculator with the memory and the angle unit that the watch has kept.</summary>
    internal Cfx400Calculator(Cfx400Number memory, Cfx400AngleUnit unit)
    {
        _memory = memory;
        _unit = unit;
    }

    private enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Power,
        Root,
    }

    /// <summary>
    /// The display is cleared: at the start and after C, until a key other than L or A that does something. Then C goes
    /// to the next mode (p. 7); the watch decides that, and this calculator only clears.
    /// </summary>
    internal bool IsCleared { get; private set; } = true;

    /// <summary>The memory, which the watch keeps after the app is closed.</summary>
    internal Cfx400Number Memory => _memory;

    /// <summary>The angle unit, which the watch keeps after the app is closed.</summary>
    internal Cfx400AngleUnit Unit => _unit;

    public Cfx400Display Display
    {
        get
        {
            var (digits, exponent) = _isError ? ("0.", "")
                : _entry is not null ? _entry.Text
                : _sexagesimal is not null ? (_sexagesimal, "")
                : _number.Format();
            return new Cfx400Display(
                digits, exponent, _isError, !_memory.IsZero, _constant is not null, _unit, _position);
        }
    }

    public void Press(Cfx400Key key)
    {
        if (_isError)
        {
            if (key == Cfx400Key.C)
            {
                Clear();
            }

            return;
        }

        switch (key)
        {
            case Cfx400Key.L:
                _position = _position == Cfx400KeyPosition.F1 ? Cfx400KeyPosition.Home : Cfx400KeyPosition.F1;
                return;
            case Cfx400Key.A:
                _position = _position == Cfx400KeyPosition.F2 ? Cfx400KeyPosition.Home : Cfx400KeyPosition.F2;
                return;
            case Cfx400Key.C:
                Clear();
                return;
        }

        if (key == Cfx400Key.B)
        {
            IsCleared = false;
            _position = Cfx400KeyPosition.Home;
            ClearEntry();
            return;
        }

        var function = KeyFunctions.Find(key, _position);
        _position = Cfx400KeyPosition.Home;
        if (DoesNothing(function))
        {
            return;
        }

        IsCleared = false;

        try
        {
            Run(function, key - Cfx400Key.Digit0);
        }
        catch (ArithmeticException)
        {
            _isError = true;
        }
    }

    /// <summary>C clears all but the memory and the angle unit, and ends an error.</summary>
    private void Clear()
    {
        _levels.Clear();
        _levels.Add([]);
        _bracketCount = 0;
        _constant = null;
        _percentBase = null;
        _sexagesimalParts = null;
        _position = Cfx400KeyPosition.Home;
        _isError = false;
        IsCleared = true;
        Show(Cfx400Number.Zero);
    }

    /// <summary>B: the number being typed starts again from 0; the calculation stays.</summary>
    private void ClearEntry()
    {
        _entry = new NumberEntry();
        _isOperand = false;
        _sexagesimal = null;
        _percentBase = null;
        _isNextPartTyped = _sexagesimalParts is not null;
    }

    /// <summary>) without an open bracket does nothing (decided 2026-12-28), and so does % outside a × b or a ÷ b.</summary>
    private bool DoesNothing(KeyFunction function) => function switch
    {
        KeyFunction.CloseBracket => _levels.Count == 1,
        KeyFunction.Percent => _levels.Count > 1 || _levels[0] is not [{ Operation: Operation.Multiply or Operation.Divide }]
            || _isOperand,
        _ => false,
    };

    private void Run(KeyFunction function, int digit)
    {
        var percentBase = _percentBase;
        _percentBase = null;
        var keepsParts = false;
        switch (function)
        {
            case KeyFunction.Digit:
                OpenEntry().AppendDigit(digit);
                keepsParts = true;
                break;
            case KeyFunction.Point:
                OpenEntry().AppendPoint();
                keepsParts = true;
                break;
            case KeyFunction.Exponent:
                if (_entry is null)
                {
                    OpenEntry(NumberEntry.StartWithExponent());
                }
                else
                {
                    _entry.StartExponent();
                }

                keepsParts = true;
                break;
            case KeyFunction.ChangeSign:
                if (_entry is not null)
                {
                    _entry.ChangeSign();
                    keepsParts = true;
                }
                else
                {
                    Show(-_number);
                }

                break;
            case KeyFunction.Add:
                PressOperation(Operation.Add, percentBase);
                break;
            case KeyFunction.Subtract:
                PressOperation(Operation.Subtract, percentBase);
                break;
            case KeyFunction.Multiply:
                PressOperation(Operation.Multiply, null);
                break;
            case KeyFunction.Divide:
                PressOperation(Operation.Divide, null);
                break;
            case KeyFunction.Power:
                PressOperation(Operation.Power, null);
                break;
            case KeyFunction.Root:
                PressOperation(Operation.Root, null);
                break;
            case KeyFunction.Equals:
                Finish();
                break;
            case KeyFunction.OpenBracket:
                OpenBracket();
                break;
            case KeyFunction.CloseBracket:
                Show(CloseLevel());
                break;
            case KeyFunction.Percent:
                TakePercent();
                break;
            case KeyFunction.MemoryRecall:
                Show(_memory);
                break;
            case KeyFunction.Pi:
                Show(Cfx400Functions.Pi);
                break;
            case KeyFunction.MemoryIn:
                FinishForMemory();
                _memory = _number;
                break;
            case KeyFunction.MemoryAdd:
                FinishForMemory();
                _memory += _number;
                break;
            case KeyFunction.MemorySubtract:
                FinishForMemory();
                _memory -= _number;
                break;
            case KeyFunction.Degrees or KeyFunction.Radians or KeyFunction.Grads:
                // Only the unit changes; the number, an entry, and the text of °′″ ← stay.
                _unit = function switch
                {
                    KeyFunction.Degrees => Cfx400AngleUnit.Deg,
                    KeyFunction.Radians => Cfx400AngleUnit.Rad,
                    _ => Cfx400AngleUnit.Gra,
                };
                _percentBase = percentBase;
                return;
            case KeyFunction.ToDecimal:
                ToDecimal();
                keepsParts = _sexagesimalParts is not null;
                break;
            case KeyFunction.ToSexagesimal:
                var shown = TakeNumber();
                var text = Sexagesimal.Format(shown);
                Show(shown);
                _sexagesimal = text;
                break;
            default:
                Show(Calculate(function, TakeNumber()));
                break;
        }

        if (!keepsParts)
        {
            _sexagesimalParts = null;
        }
    }

    private Cfx400Number Calculate(KeyFunction function, Cfx400Number x) => function switch
    {
        KeyFunction.Reciprocal => Cfx400Functions.Reciprocal(x),
        KeyFunction.Factorial => Cfx400Functions.Factorial(x),
        KeyFunction.SquareRoot => Cfx400Functions.SquareRoot(x),
        KeyFunction.Square => Cfx400Functions.Square(x),
        KeyFunction.CommonLogarithm => Cfx400Functions.CommonLogarithm(x),
        KeyFunction.PowerOfTen => Cfx400Functions.PowerOfTen(x),
        KeyFunction.NaturalLogarithm => Cfx400Functions.NaturalLogarithm(x),
        KeyFunction.Exponential => Cfx400Functions.Exponential(x),
        KeyFunction.Sine => Cfx400Functions.Sine(x, _unit),
        KeyFunction.ArcSine => Cfx400Functions.ArcSine(x, _unit),
        KeyFunction.Cosine => Cfx400Functions.Cosine(x, _unit),
        KeyFunction.ArcCosine => Cfx400Functions.ArcCosine(x, _unit),
        KeyFunction.Tangent => Cfx400Functions.Tangent(x, _unit),
        KeyFunction.ArcTangent => Cfx400Functions.ArcTangent(x, _unit),
        _ => throw new ArgumentOutOfRangeException(nameof(function), function, null),
    };

    private NumberEntry OpenEntry(NumberEntry? entry = null)
    {
        if (_entry is null || entry is not null)
        {
            _entry = entry ?? new NumberEntry();
            _isOperand = false;
            _sexagesimal = null;
            _isNextPartTyped = _sexagesimalParts is not null;
        }

        return _entry;
    }

    /// <summary>A result, or a number that a key brings: a digit after it starts a new number.</summary>
    private void Show(Cfx400Number number)
    {
        _number = number;
        _entry = null;
        _isOperand = false;
        _sexagesimal = null;
    }

    /// <summary>The number in the display, as the user typed it or as it is.</summary>
    /// <exception cref="ArithmeticException">The typed number is 10^100 or larger.</exception>
    private Cfx400Number TakeNumber()
    {
        if (_entry is not null)
        {
            _number = _entry.Value;
            _entry = null;
        }

        return _number;
    }

    /// <summary>The second number of the last operation. Directly after an operation key, it drops the operation (own choice).</summary>
    private Cfx400Number TakeOperand()
    {
        if (!_isOperand)
        {
            return TakeNumber();
        }

        var level = _levels[^1];
        var operand = level[^1].Operand;
        level.RemoveAt(level.Count - 1);
        _isOperand = false;
        return operand;
    }

    /// <summary>
    /// + − × ÷ xʸ x^(1/y). Another operation key directly after one replaces it, the same of + − × ÷ twice gives the
    /// constant (decided 2026-12-28); but only while no other operation waits and no bracket is open (own choice).
    /// </summary>
    private void PressOperation(Operation operation, Cfx400Number? percentBase)
    {
        if (percentBase is { } first)
        {
            // a × b % +: a plus its share, a × b % −: a minus it.
            Show(Calculate(operation, first, _number));
            return;
        }

        var hadConstant = _constant is not null;
        _constant = null; // Another operation key ends the constant.
        var level = _levels[^1];
        if (!_isOperand)
        {
            Push(operation, TakeNumber());
            return;
        }

        var last = level[^1];
        level.RemoveAt(level.Count - 1);
        if (last.Operation == operation && operation <= Operation.Divide && !hadConstant
            && _levels.Count == 1 && level.Count == 0)
        {
            _constant = (operation, last.Operand);
            Show(last.Operand);
            return;
        }

        Push(operation, last.Operand);
    }

    /// <summary>Calculates the waiting operations that come first, from the last one, and lets this one wait.</summary>
    private void Push(Operation operation, Cfx400Number number)
    {
        var level = _levels[^1];
        while (level.Count > 0 && Priority(level[^1].Operation) >= Priority(operation))
        {
            number = Calculate(level[^1].Operation, level[^1].Operand, number);
            level.RemoveAt(level.Count - 1);
        }

        level.Add(new Pending(number, operation));
        Show(number);
        _isOperand = true;
    }

    /// <summary>=: with a constant, the number shown and the constant; else all waiting operations, and = closes the brackets.</summary>
    private void Finish()
    {
        _bracketCount = 0; // A new calculation begins, also after a constant.
        if (_constant is var (operation, constant))
        {
            Show(Calculate(operation, TakeNumber(), constant));
            return;
        }

        var number = CloseLevel();
        while (_levels.Count > 1 || _levels[0].Count > 0)
        {
            number = CloseLevel();
        }

        Show(number);
    }

    /// <summary>Calculates the operations of the innermost level, and closes its bracket.</summary>
    private Cfx400Number CloseLevel()
    {
        var number = TakeOperand();
        var level = _levels[^1];
        for (var i = level.Count - 1; i >= 0; i--)
        {
            number = Calculate(level[i].Operation, level[i].Operand, number);
        }

        level.Clear();
        if (_levels.Count > 1)
        {
            _levels.RemoveAt(_levels.Count - 1);
        }

        _number = number;
        return number;
    }

    /// <summary>A 5th open bracket and a 13th in one calculation are errors (own choice). A number before ( is dropped.</summary>
    private void OpenBracket()
    {
        if (_levels.Count > MaxOpenBrackets || _bracketCount == MaxBracketsInCalculation)
        {
            throw new ArithmeticException("Too many brackets.");
        }

        _constant = null;
        _bracketCount++;
        Show(TakeNumber());
        _levels.Add([]);
    }

    /// <summary>Min, M+, and M− finish an open calculation, like = (own choice).</summary>
    private void FinishForMemory()
    {
        _bracketCount = 0;
        if (_levels.Count > 1 || _levels[0].Count > 0 || (_constant is not null && _entry is not null))
        {
            Finish();
        }
        else
        {
            Show(TakeNumber());
        }
    }

    /// <summary>a × b % shows a × b ÷ 100, a ÷ b % shows a ÷ b × 100 (own choice).</summary>
    private void TakePercent()
    {
        var level = _levels[0];
        var (first, operation) = level[0];
        var second = TakeNumber();
        level.Clear();
        if (operation == Operation.Multiply)
        {
            Show(first * second / Hundred);
            _percentBase = first;
        }
        else
        {
            Show(first / second * Hundred);
        }
    }

    /// <summary>
    /// °′″ →: the number shown as degrees; after a newly typed number, as minutes, and then as seconds (decided
    /// 2026-12-28). Each press shows the decimal value.
    /// </summary>
    private void ToDecimal()
    {
        var number = TakeNumber();
        var parts = _isNextPartTyped ? _sexagesimalParts : null;
        _isNextPartTyped = false;
        switch (parts)
        {
            case null:
                _sexagesimalParts = (number, Cfx400Number.Zero, 1);
                Show(number);
                break;
            case { Parts: 1 } degrees:
                _sexagesimalParts = (degrees.Degrees, number, 2);
                Show(Sexagesimal.ToDecimal(degrees.Degrees, number, Cfx400Number.Zero));
                break;
            case var (degrees, minutes, _):
                _sexagesimalParts = null;
                Show(Sexagesimal.ToDecimal(degrees, minutes, number));
                break;
        }
    }

    private static int Priority(Operation operation) => operation switch
    {
        Operation.Add or Operation.Subtract => 1,
        Operation.Multiply or Operation.Divide => 2,
        _ => 3, // xʸ and x^(1/y) before × ÷ (decided 2026-12-28).
    };

    private static Cfx400Number Calculate(Operation operation, Cfx400Number first, Cfx400Number second) =>
        operation switch
        {
            Operation.Add => first + second,
            Operation.Subtract => first - second,
            Operation.Multiply => first * second,
            Operation.Divide => first / second,
            Operation.Power => Cfx400Functions.Power(first, second),
            _ => Cfx400Functions.Root(first, second),
        };

    private readonly record struct Pending(Cfx400Number Operand, Operation Operation);
}
