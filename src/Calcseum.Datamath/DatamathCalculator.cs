namespace Calcseum.Datamath;

/// <summary>
/// The Datamath II (TI-2500 II) without a user interface: it takes key presses and reports the display.
/// The behaviour and its sources are in <c>_bmad-output/epic-datamath-plugins/datamath-behaviour.md</c>.
/// </summary>
public sealed class DatamathCalculator
{
    /// <summary>The sign and 8 digits.</summary>
    private const int Positions = DatamathNumber.Digits + 1;

    /// <summary>The last result or the last finished entry; the first number of a pending operation.</summary>
    private DatamathNumber _number;

    /// <summary>The number that the user is typing. CE leaves an empty one, which counts as zero.</summary>
    private NumberEntry? _entry;

    private DatamathKey? _operation;

    /// <summary>+ and − use it when the second number is missing.</summary>
    private DatamathNumber _lastEntered;

    /// <summary>What = does with a number when no operation is pending.</summary>
    private (DatamathKey Operation, DatamathNumber Number)? _constant;

    /// <summary>After % with +, −, or ×: the number to which = or an operation adds the percentage in the display.</summary>
    private DatamathNumber? _percentageBase;

    /// <summary>The decimal places that + and − show at least.</summary>
    private int _places;

    /// <summary>Only C and CE work until one of them removes the sign.</summary>
    private bool _isOverflow;

    /// <summary>
    /// The 9 positions of the display, right-justified. The decimal point belongs to the digit before it, so the text
    /// has 10 characters. Dark positions are spaces. An overflow has its sign in the first position: <c>C</c>, or
    /// <c>E</c> for a negative number.
    /// </summary>
    public string Display
    {
        get
        {
            const int length = Positions + 1;
            if (_isOverflow)
            {
                return (_number.IsNegative ? "E" : "C") + _number.Magnitude.PadLeft(length - 1);
            }

            var text = _entry?.Text ?? (_number.IsNegative ? "-" : "") + _number.Magnitude;
            return text.PadLeft(length);
        }
    }

    public void Press(DatamathKey key)
    {
        if (_isOverflow && key is not (DatamathKey.Clear or DatamathKey.ClearEntry))
        {
            return;
        }

        switch (key)
        {
            case >= DatamathKey.Digit0 and <= DatamathKey.Digit9:
                OpenEntry().AppendDigit(key - DatamathKey.Digit0);
                break;
            case DatamathKey.DecimalPoint:
                OpenEntry().AppendPoint();
                break;
            case DatamathKey.Subtract
                when _entry is null && _operation is DatamathKey.Multiply or DatamathKey.Divide:
                _entry = new NumberEntry(isNegative: true);
                break;
            case DatamathKey.Add or DatamathKey.Subtract or DatamathKey.Multiply or DatamathKey.Divide:
                StartOperation(key);
                break;
            case DatamathKey.Percent:
                TakePercent();
                break;
            case DatamathKey.Equals:
                Finish();
                break;
            case DatamathKey.ClearEntry:
                ClearEntry();
                break;
            case DatamathKey.Clear:
                Clear();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, null);
        }
    }

    private NumberEntry OpenEntry()
    {
        _percentageBase = null;
        return _entry ??= new NumberEntry(isNegative: false);
    }

    private void StartOperation(DatamathKey key)
    {
        if (_percentageBase is { } percentageBase)
        {
            CompleteTotal(percentageBase);
        }
        else if (_operation is not { } pending)
        {
            CloseFirstEntry();
        }
        else if (_entry is not null || (pending == key && key is DatamathKey.Add or DatamathKey.Subtract))
        {
            Calculate(pending, TakeSecondNumber(pending));
        }

        // Of two different operations in a row, the last one counts. Only + and − repeat.
        _operation = key;
    }

    private void Finish()
    {
        if (_percentageBase is { } percentageBase)
        {
            CompleteTotal(percentageBase);
        }
        else if (_operation is { } pending)
        {
            var second = TakeSecondNumber(pending);
            _constant = (pending, pending == DatamathKey.Multiply ? _number : second);
            Calculate(pending, second);
        }
        else
        {
            CloseFirstEntry();
            if (_constant is var (operation, number))
            {
                Calculate(operation, number);
            }
        }

        _operation = null;
    }

    private void TakePercent()
    {
        _percentageBase = null;
        if (_operation is not { } pending)
        {
            CloseFirstEntry();
            ShowScaled(DatamathNumber.TakePercent(_number, new DatamathNumber(1, 0)));
            return;
        }

        var first = _number;
        var second = TakeSecondNumber(pending);
        _operation = null;
        if (pending == DatamathKey.Divide)
        {
            _constant = (pending, second);
            ShowScaled(DatamathNumber.DivideToPercent(first, second));
            return;
        }

        var percentage = DatamathNumber.TakePercent(first, second);
        if (pending == DatamathKey.Multiply)
        {
            ShowScaled(percentage);
        }
        else
        {
            // A discount is a negative number, so the total is a sum in each case.
            Show(pending == DatamathKey.Subtract ? percentage with { Number = -percentage.Number } : percentage);
        }

        // After the total, = adds the percentage again.
        _constant = (DatamathKey.Add, _number);
        _percentageBase = first;
    }

    private void CompleteTotal(DatamathNumber percentageBase)
    {
        _percentageBase = null;
        ShowSum(percentageBase, _number);
    }

    /// <summary>CE removes the sign of an overflow and keeps the number. Else it clears only a number under entry.</summary>
    private void ClearEntry()
    {
        if (_isOverflow)
        {
            _isOverflow = false;
        }
        else if (_entry is not null)
        {
            _entry = new NumberEntry(isNegative: false);
        }
    }

    private void Clear()
    {
        _number = _lastEntered = default;
        _entry = null;
        _operation = null;
        _constant = null;
        _percentageBase = null;
        _places = 0;
        _isOverflow = false;
    }

    /// <summary>An entry without an operation before it replaces the number in the display.</summary>
    private void CloseFirstEntry()
    {
        if (_entry is not null)
        {
            _number = CloseEntry(_entry);
        }
    }

    /// <summary>Without an entry, + and − take the last number entered, × and ÷ the number in the display.</summary>
    private DatamathNumber TakeSecondNumber(DatamathKey operation)
    {
        if (_entry is not null)
        {
            return CloseEntry(_entry);
        }

        return operation is DatamathKey.Add or DatamathKey.Subtract ? _lastEntered : _number;
    }

    private DatamathNumber CloseEntry(NumberEntry entry)
    {
        _entry = null;
        _lastEntered = entry.Value;
        return _lastEntered;
    }

    private void Calculate(DatamathKey operation, DatamathNumber second)
    {
        switch (operation)
        {
            case DatamathKey.Add:
                ShowSum(_number, second);
                break;
            case DatamathKey.Subtract:
                ShowSum(_number, -second);
                break;
            case DatamathKey.Multiply:
                ShowScaled(DatamathNumber.Multiply(_number, second));
                break;
            case DatamathKey.Divide:
                ShowScaled(DatamathNumber.Divide(_number, second));
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    private void ShowSum(DatamathNumber left, DatamathNumber right)
    {
        _places = Math.Max(_places, Math.Max(left.Places, right.Places));
        Show(DatamathNumber.Add(left, right, _places));
    }

    /// <summary>A result of × or ÷ sets the decimal places anew; only a zero leaves them.</summary>
    private void ShowScaled(DatamathNumber.Result result)
    {
        if (!result.Number.IsZero)
        {
            _places = result.Number.Places;
        }

        Show(result);
    }

    private void Show(DatamathNumber.Result result) => (_number, _isOverflow) = result;
}
