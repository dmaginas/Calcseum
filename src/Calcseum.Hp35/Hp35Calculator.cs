namespace Calcseum.Hp35;

/// <summary>
/// The HP-35 without a user interface: it takes key presses and reports the display.
/// The behaviour and its sources are in <c>_bmad-output/epic-hp35-simulator/hp35-behaviour.md</c>.
/// </summary>
public sealed class Hp35Calculator
{
    private Hp35Number _x;
    private Hp35Number _y;
    private Hp35Number _z;
    private Hp35Number _t;

    // The typed form of X. ENTER closes the entry but keeps the form visible.
    private NumberEntry? _entry;
    private bool _isEntryOpen;

    // The next number pushes X to Y instead of replacing it.
    private bool _liftsStack;

    // The last key was CHS outside an entry. A number that follows directly is negative, and the
    // old X goes to Y with its sign before that CHS, so after CHS twice with the opposite sign.
    private bool _changedSign;

    /// <summary>
    /// The 15 positions of the display: sign, 11 for the digits and the decimal point, exponent sign,
    /// 2 exponent digits. Dark positions are spaces.
    /// </summary>
    public string Display => _entry?.Display ?? Hp35DisplayFormat.Format(_x);

    /// <summary>The last operation was improper: the display blinks until the next key press.</summary>
    public bool IsBlinking { get; private set; }

    public void Press(Hp35Key key)
    {
        IsBlinking = false;

        switch (key)
        {
            case >= Hp35Key.Digit0 and <= Hp35Key.Digit9:
                Type(entry => entry.AppendDigit(key - Hp35Key.Digit0));
                return;
            case Hp35Key.DecimalPoint:
                Type(entry => entry.AppendPoint());
                return;
            case Hp35Key.EnterExponent:
                Type(entry => entry.StartExponent());
                return;
            case Hp35Key.ChangeSign:
                ChangeSign();
                return;
        }

        _isEntryOpen = false;
        _changedSign = false;

        switch (key)
        {
            case Hp35Key.Enter:
                PushX(_x);
                _liftsStack = false;
                break;
            case Hp35Key.ClearX:
                SetX(Hp35Number.Zero, liftsStack: false);
                break;
            case Hp35Key.Clear:
                _y = _z = _t = Hp35Number.Zero;
                SetX(Hp35Number.Zero, liftsStack: false);
                break;
            case Hp35Key.RollDown:
                var oldX = _x;
                SetX(_y, liftsStack: true);
                (_y, _z, _t) = (_z, _t, oldX);
                break;
            case Hp35Key.ExchangeXY:
                var oldY = _y;
                _y = _x;
                SetX(oldY, liftsStack: true);
                break;
            case Hp35Key.Add:
                Calculate(_y + _x);
                break;
            case Hp35Key.Subtract:
                Calculate(_y - _x);
                break;
            case Hp35Key.Multiply:
                Calculate(_y * _x);
                break;
            case Hp35Key.Divide:
                Calculate(_x.IsZero ? null : _y / _x);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(key), key, null);
        }
    }

    private void Type(Action<NumberEntry> edit)
    {
        if (!_isEntryOpen || _entry is null)
        {
            if (_liftsStack)
            {
                PushX(_changedSign ? -_x : _x);
            }

            _entry = new NumberEntry(isNegative: _changedSign);
            _isEntryOpen = true;
            _changedSign = false;
        }

        edit(_entry);
        TakeEntry(_entry);
    }

    private void ChangeSign()
    {
        if (_isEntryOpen && _entry is not null)
        {
            _entry.ChangeSign();
            TakeEntry(_entry);
            return;
        }

        _changedSign = true;
        _x = -_x;
        _entry?.ChangeNumberSign();
    }

    private void TakeEntry(NumberEntry entry)
    {
        if (entry.IsOutOfRange)
        {
            _isEntryOpen = false;
            SetX(entry.Value, liftsStack: false);
        }
        else
        {
            _x = entry.Value;
        }
    }

    /// <summary>Drops the stack and stores the result; no result means an improper operation.</summary>
    private void Calculate(Hp35Number? result)
    {
        (_y, _z) = (_z, _t);
        SetX(result ?? Hp35Number.Zero, liftsStack: result is not null);
        IsBlinking = result is null;
    }

    private void SetX(Hp35Number value, bool liftsStack)
    {
        _x = value;
        _entry = null;
        _liftsStack = liftsStack;
    }

    private void PushX(Hp35Number value) => (_y, _z, _t) = (value, _y, _z);
}
