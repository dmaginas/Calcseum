namespace Calcseum.CasioMg880;

/// <summary>The calculator of the MG-880 (mg880-behaviour.md, Calculator).</summary>
internal sealed class Mg880Calculator
{
    /// <summary>The number in the display, unless the user is typing one.</summary>
    private Mg880Number _number;

    private NumberEntry? _entry;

    private State _state = State.Finished;

    /// <summary>The operation that waits for its second number, and its first number.</summary>
    private (Mg880Key Operation, Mg880Number First)? _pending;

    /// <summary>The operation that was pressed twice, and its second number.</summary>
    private (Mg880Key Operation, Mg880Number Second)? _constant;

    /// <summary>Directly after <c>a × b %</c> or <c>a + b %</c>: this operation and a, for the next + or −.</summary>
    private (Mg880Key Operation, Mg880Number First)? _percent;

    private Mg880Number _memory;

    /// <summary>What the number in the display is.</summary>
    private enum State
    {
        /// <summary>A result, or the zero at the start.</summary>
        Finished,

        /// <summary>Typed, or called from the memory.</summary>
        Entered,

        /// <summary>The first number after an operation key, or the constant.</summary>
        AfterOperation,

        /// <summary>The zero that C leaves in place of an entered number.</summary>
        Cleared,
    }

    /// <summary>Only AC ends an error.</summary>
    public bool IsError { get; private set; }

    public bool HasConstant => _constant is not null;

    public bool HasMemory => !_memory.IsZero;

    /// <summary>
    /// The 8 positions, right-justified; the decimal point belongs to the digit before it. An error shows <c>E</c> in
    /// the first position.
    /// </summary>
    public string Display
    {
        get
        {
            const int length = Mg880Number.Positions + 1;
            var text = (_entry?.Value ?? _number).Text;
            return IsError ? "E" + text.PadLeft(length - 1) : text.PadLeft(length);
        }
    }

    public void Press(Mg880Key key)
    {
        if (IsError && key != Mg880Key.AllClear)
        {
            return;
        }

        switch (key)
        {
            case >= Mg880Key.Digit0 and <= Mg880Key.Digit9:
                OpenEntry().AppendDigit(key - Mg880Key.Digit0);
                break;
            case Mg880Key.DecimalPoint:
                OpenEntry().AppendPoint();
                break;
            case Mg880Key.Add or Mg880Key.Subtract or Mg880Key.Multiply or Mg880Key.Divide:
                PressOperation(key);
                break;
            case Mg880Key.Percent:
                TakePercent();
                break;
            case Mg880Key.Equals:
                Finish();
                break;
            case Mg880Key.MemoryRecall:
                Enter(_memory);
                break;
            case Mg880Key.MemoryAdd or Mg880Key.MemorySubtract:
                ChangeMemory(key);
                break;
            case Mg880Key.Clear:
                Clear();
                break;
            case Mg880Key.AllClear:
                ClearCalculation();
                _memory = default;
                IsError = false;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, null);
        }
    }

    /// <summary>Clears everything but the memory.</summary>
    public void ClearCalculation()
    {
        _pending = null;
        _constant = null;
        Show(default, State.Finished);
    }

    private NumberEntry OpenEntry()
    {
        if (_entry is null)
        {
            Enter(default);
            _entry = new NumberEntry();
        }

        return _entry;
    }

    private void Enter(Mg880Number number) => Show(number, State.Entered);

    private void Show(Mg880Number number, State state)
    {
        _number = number;
        _entry = null;
        _percent = null;
        _state = state;
    }

    private void Show(Mg880Number.Result result)
    {
        Show(result.Number, State.Finished);
        IsError = result.IsError;
    }

    /// <summary>The number in the display, without the zeros at the end of an entry.</summary>
    private Mg880Number TakeNumber() => _entry?.Value.Trim() ?? _number;

    private void PressOperation(Mg880Key key)
    {
        if (_percent is var (operation, first)
            && (key == Mg880Key.Subtract || (key == Mg880Key.Add && operation == Mg880Key.Multiply)))
        {
            CompletePercent(key, operation, first);
        }
        else if (_constant is { } constant)
        {
            if (_state is State.Entered or State.Finished)
            {
                Start(key, TakeNumber());
            }
            else if (key != constant.Operation)
            {
                Start(key, constant.Second);
            }
        }
        else if (_pending is not { } pending)
        {
            Start(key, TakeNumber());
        }
        else if (_state == State.Entered)
        {
            Show(Calculate(pending.Operation, pending.First, TakeNumber()));
            if (!IsError)
            {
                Start(key, _number);
            }
        }
        else if (_state == State.AfterOperation && key == pending.Operation)
        {
            _constant = (key, pending.First);
            _pending = null;
        }
        else
        {
            Start(key, pending.First);
        }
    }

    private void Start(Mg880Key operation, Mg880Number first)
    {
        _constant = null;
        _pending = (operation, first);
        Show(first, State.AfterOperation);
    }

    private void Finish()
    {
        if (_constant is var (operation, second))
        {
            Show(Calculate(operation, TakeNumber(), second));
        }
        else if (_pending is not { } pending)
        {
            Show(TakeNumber(), State.Finished);
        }
        else
        {
            _pending = null;
            if (_state == State.Entered)
            {
                Show(Calculate(pending.Operation, pending.First, TakeNumber()));
            }
            else
            {
                Show(pending.First, State.Finished);
            }
        }
    }

    private void TakePercent()
    {
        if (_pending is not var (operation, first) || _state != State.Entered)
        {
            return;
        }

        var second = TakeNumber();
        _pending = null;
        Show(operation switch
        {
            Mg880Key.Add => Mg880Number.MarkUp(first, second),
            Mg880Key.Subtract => Mg880Number.FindChange(first, second),
            Mg880Key.Multiply => Mg880Number.TakePercent(first, second),
            _ => Mg880Number.DivideToPercent(first, second),
        });
        if (operation is Mg880Key.Add or Mg880Key.Multiply)
        {
            _percent = (operation, first);
        }
    }

    /// <summary>
    /// <c>a × b % +</c> and <c>a × b % −</c> add the share to a or take it from a. <c>a + b % −</c> shows how much
    /// higher the price is than a.
    /// </summary>
    private void CompletePercent(Mg880Key key, Mg880Key operation, Mg880Number first) =>
        Show(operation == Mg880Key.Add ? Calculate(key, _number, first) : Calculate(key, first, _number));

    private void ChangeMemory(Mg880Key key)
    {
        // Without a new number, the constant has nothing to calculate: the result of = counts once.
        if (_constant is null || _state == State.Entered)
        {
            Finish();
        }

        if (IsError)
        {
            return;
        }

        var operation = key == Mg880Key.MemoryAdd ? Mg880Key.Add : Mg880Key.Subtract;
        var memory = Calculate(operation, _memory, _number);
        if (memory.IsError)
        {
            Show(memory);
        }
        else
        {
            _memory = memory.Number;
            Show(_number, State.Finished);
        }
    }

    private void Clear()
    {
        if (_state == State.Entered)
        {
            Show(default, State.Cleared);
        }
        else
        {
            ClearCalculation();
        }
    }

    private static Mg880Number.Result Calculate(Mg880Key operation, Mg880Number first, Mg880Number second) =>
        operation switch
        {
            Mg880Key.Add => Mg880Number.Add(first, second),
            Mg880Key.Subtract => Mg880Number.Add(first, -second),
            Mg880Key.Multiply => Mg880Number.Multiply(first, second),
            Mg880Key.Divide => Mg880Number.Divide(first, second),
            _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null),
        };
}
