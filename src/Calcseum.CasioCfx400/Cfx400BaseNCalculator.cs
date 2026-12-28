using System.Globalization;

namespace Calcseum.CasioCfx400;

/// <summary>
/// The base-n calculator of the CFX-400: integers in DEC, BIN, OCT, and HEX, the four operations, AND, OR, XOR, and NEG.
/// No user interface, no clock, no sound. The behaviour and its sources are in
/// <c>_bmad-output/epic-casio-cfx400/cfx400-behaviour.md</c>, section Base-n calculator, and its own choices under Base-n.
/// </summary>
internal sealed class Cfx400BaseNCalculator
{
    /// <summary>The display has 8 digits (decided 2026-12-28).</summary>
    private const int EntryDigits = 8;

    private const long DecimalLimit = 99_999_999;

    /// <summary>The operations that wait for their second number; each comes before the ones before it.</summary>
    private readonly List<Pending> _pending = [];

    /// <summary>The number in the display, unless the user is typing one.</summary>
    private long _number;

    /// <summary>The digits being typed, read as an unsigned number of the base; null when no number is typed.</summary>
    private long? _entry;

    /// <summary>The number in the display is the first number of the last operation, which came directly before.</summary>
    private bool _isOperand;

    /// <summary>The operation that was pressed twice, and its constant: the number before it.</summary>
    private (Operation Operation, long Constant)? _constant;

    private Cfx400Base _base = Cfx400Base.Dec;
    private Cfx400KeyPosition _position = Cfx400KeyPosition.Home;
    private bool _isError;

    /// <summary>In the order of their priority, the lowest first (decided 2026-12-28).</summary>
    private enum Operation
    {
        Or,
        Xor,
        And,
        Add,
        Subtract,
        Multiply,
        Divide,
    }

    /// <summary>
    /// The display is cleared: at the start and after C, until a key other than L or A, or than a key that does
    /// nothing. Then C goes to the next mode; the watch decides that.
    /// </summary>
    public bool IsCleared { get; private set; } = true;

    /// <summary>No memory sign and no angle unit in base-n; the unit of the record is not shown.</summary>
    public Cfx400Display Display => new(
        _isError ? "0." : Format(_entry is { } entry ? ToSigned(entry, _base) : _number, _base),
        "",
        _isError,
        false,
        _constant is not null,
        Cfx400AngleUnit.Deg,
        _position,
        _base);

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
                return; // L does nothing in base-n (decided 2026-12-28).
            case Cfx400Key.A:
                _position = _position == Cfx400KeyPosition.Inv ? Cfx400KeyPosition.Home : Cfx400KeyPosition.Inv;
                return;
            case Cfx400Key.C:
                Clear();
                return;
            case Cfx400Key.B:
                IsCleared = false;
                _position = Cfx400KeyPosition.Home;
                _entry = 0;
                _isOperand = false;
                return;
        }

        var (function, digit) = BaseNFunctions.Find(key, _position);
        if (function == BaseNFunction.None || (function == BaseNFunction.Digit && digit >= Radix(_base)))
        {
            return; // Nothing changes, not even the indicator (own choice).
        }

        IsCleared = false;
        _position = Cfx400KeyPosition.Home;
        try
        {
            Run(function, digit);
        }
        catch (ArithmeticException)
        {
            _isError = true;
        }
    }

    /// <summary>C clears all but the base, and ends an error.</summary>
    private void Clear()
    {
        _pending.Clear();
        _constant = null;
        _position = Cfx400KeyPosition.Home;
        _isError = false;
        IsCleared = true;
        Show(0);
    }

    private void Run(BaseNFunction function, int digit)
    {
        switch (function)
        {
            case BaseNFunction.Digit:
                AppendDigit(digit);
                break;
            case BaseNFunction.Add:
                PressOperation(Operation.Add);
                break;
            case BaseNFunction.Subtract:
                PressOperation(Operation.Subtract);
                break;
            case BaseNFunction.Multiply:
                PressOperation(Operation.Multiply);
                break;
            case BaseNFunction.Divide:
                PressOperation(Operation.Divide);
                break;
            case BaseNFunction.And:
                PressOperation(Operation.And);
                break;
            case BaseNFunction.Or:
                PressOperation(Operation.Or);
                break;
            case BaseNFunction.Xor:
                PressOperation(Operation.Xor);
                break;
            case BaseNFunction.Equals:
                Finish();
                break;
            case BaseNFunction.Negate:
                // NEG is the negative of the number shown; after an operation key, it becomes the second number.
                Show(Check(-TakeNumber(), _base));
                break;
            case BaseNFunction.ToDecimal:
                ChangeBase(Cfx400Base.Dec);
                break;
            case BaseNFunction.ToBinary:
                ChangeBase(Cfx400Base.Bin);
                break;
            case BaseNFunction.ToOctal:
                ChangeBase(Cfx400Base.Oct);
                break;
            default:
                ChangeBase(Cfx400Base.Hex);
                break;
        }
    }

    /// <summary>Up to 8 digits of the base; leading zeros do not count. A digit after a result starts a new number.</summary>
    private void AppendDigit(int digit)
    {
        if (_entry is null)
        {
            _entry = 0;
            _isOperand = false;
        }

        var radix = Radix(_base);
        var value = _entry.Value * radix + digit;
        if (Format(value, radix).Length <= EntryDigits)
        {
            _entry = value;
        }
    }

    /// <summary>
    /// A base key converts the number shown, an entry or an operand, and ends the entry (own choice, after examples 2
    /// and 4 on p. 12, p. 13). A number that does not fit the new base is an error, and the base stays.
    /// </summary>
    private void ChangeBase(Cfx400Base target)
    {
        var isOperand = _isOperand;
        var number = Check(TakeNumber(), target);
        _base = target;
        Show(number);
        _isOperand = isOperand;
    }

    /// <summary>The number shown, as typed or as it is.</summary>
    private long TakeNumber()
    {
        if (_entry is { } entry)
        {
            _number = Check(ToSigned(entry, _base), _base);
            _entry = null;
        }

        return _number;
    }

    /// <summary>The second number of the last operation. Directly after an operation key, it drops the operation.</summary>
    private long TakeOperand()
    {
        if (!_isOperand)
        {
            return TakeNumber();
        }

        var operand = _pending[^1].Operand;
        _pending.RemoveAt(_pending.Count - 1);
        _isOperand = false;
        return operand;
    }

    private void Show(long number)
    {
        _number = number;
        _entry = null;
        _isOperand = false;
    }

    /// <summary>
    /// As in the scientific mode: another operation key directly after one replaces it, and the same of + − × ÷ twice
    /// gives the constant, but only while no other operation waits (decided 2026-12-28).
    /// </summary>
    private void PressOperation(Operation operation)
    {
        var hadConstant = _constant is not null;
        _constant = null; // Another operation key ends the constant.
        if (!_isOperand)
        {
            Push(operation, TakeNumber());
            return;
        }

        var last = _pending[^1];
        _pending.RemoveAt(_pending.Count - 1);
        if (last.Operation == operation && operation >= Operation.Add && !hadConstant && _pending.Count == 0)
        {
            _constant = (operation, last.Operand);
            Show(last.Operand);
            return;
        }

        Push(operation, last.Operand);
    }

    /// <summary>Calculates the waiting operations that come first, from the last one, and lets this one wait.</summary>
    private void Push(Operation operation, long number)
    {
        while (_pending.Count > 0 && Priority(_pending[^1].Operation) >= Priority(operation))
        {
            number = Calculate(_pending[^1].Operation, _pending[^1].Operand, number);
            _pending.RemoveAt(_pending.Count - 1);
        }

        _pending.Add(new Pending(number, operation));
        Show(number);
        _isOperand = true;
    }

    /// <summary>=: with a constant, the number shown and the constant; else all waiting operations.</summary>
    private void Finish()
    {
        if (_constant is var (operation, constant))
        {
            Show(Calculate(operation, TakeNumber(), constant));
            return;
        }

        var number = TakeOperand();
        for (var i = _pending.Count - 1; i >= 0; i--)
        {
            number = Calculate(_pending[i].Operation, _pending[i].Operand, number);
        }

        _pending.Clear();
        Show(number);
    }

    /// <summary>× ÷ before + −, these before AND, AND before OR and XOR (decided 2026-12-28).</summary>
    private static int Priority(Operation operation) => operation switch
    {
        Operation.Or or Operation.Xor => 0,
        Operation.And => 1,
        Operation.Add or Operation.Subtract => 2,
        _ => 3,
    };

    /// <summary>Division cuts toward zero; the logical operations work on the two's complement (own choice).</summary>
    /// <exception cref="ArithmeticException">A division by zero, or a result outside the range of the base.</exception>
    private long Calculate(Operation operation, long first, long second) => Check(
        operation switch
        {
            Operation.Add => first + second,
            Operation.Subtract => first - second,
            Operation.Multiply => first * second,
            Operation.Divide => second == 0 ? throw new DivideByZeroException() : first / second,
            Operation.And => first & second,
            Operation.Or => first | second,
            _ => first ^ second,
        },
        _base);

    /// <summary>
    /// DEC: −99999999 to 99999999; HEX, OCT, BIN: 32, 24, 8 bits as two's complement (decided 2026-12-28, figure on p. 12).
    /// </summary>
    /// <exception cref="ArithmeticException">The number is outside the range.</exception>
    private static long Check(long number, Cfx400Base numberBase)
    {
        var fits = numberBase == Cfx400Base.Dec
            ? Math.Abs(number) <= DecimalLimit
            : number >= -(1L << (Bits(numberBase) - 1)) && number < 1L << (Bits(numberBase) - 1);
        return fits ? number : throw new ArithmeticException("Out of the range of the base.");
    }

    /// <summary>Typed digits with the highest bit set are a negative number, except in DEC.</summary>
    private static long ToSigned(long digits, Cfx400Base numberBase) =>
        numberBase != Cfx400Base.Dec && digits >= 1L << (Bits(numberBase) - 1) ? digits - (1L << Bits(numberBase)) : digits;

    /// <summary>With a minus sign in DEC, as the two's complement in the other bases, and with a point.</summary>
    private static string Format(long number, Cfx400Base numberBase) =>
        numberBase == Cfx400Base.Dec
            ? number.ToString(CultureInfo.InvariantCulture) + "."
            : Format(number < 0 ? number + (1L << Bits(numberBase)) : number, Radix(numberBase)) + ".";

    /// <summary>The digits of a number that is not negative, with the hex digits of a seven-segment display (decided 2026-12-28).</summary>
    private static string Format(long number, int radix)
    {
        const string Digits = "0123456789AbCdEF";
        var text = "";
        do
        {
            text = Digits[(int)(number % radix)] + text;
            number /= radix;
        }
        while (number > 0);
        return text;
    }

    private static int Radix(Cfx400Base numberBase) => numberBase switch
    {
        Cfx400Base.Dec => 10,
        Cfx400Base.Bin => 2,
        Cfx400Base.Oct => 8,
        _ => 16,
    };

    private static int Bits(Cfx400Base numberBase) => numberBase switch
    {
        Cfx400Base.Bin => 8,
        Cfx400Base.Oct => 24,
        _ => 32,
    };

    private readonly record struct Pending(long Operand, Operation Operation);
}
