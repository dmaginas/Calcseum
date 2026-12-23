using System.Globalization;
using System.Numerics;

namespace Calcseum.Hp35;

/// <summary>A number under entry, exactly as the user typed it.</summary>
internal sealed class NumberEntry(bool isNegative)
{
    private string _mantissa = "";
    private bool _isNegative = isNegative;
    private bool _hasExponent;
    private bool _isExponentNegative;
    private int _exponent;

    public Hp35Number Value
    {
        get
        {
            var pointIndex = _mantissa.IndexOf('.');
            var decimals = pointIndex < 0 ? 0 : _mantissa.Length - pointIndex - 1;
            var digits = _mantissa.Replace(".", "");
            var significand = digits.Length == 0
                ? BigInteger.Zero
                : BigInteger.Parse(digits, CultureInfo.InvariantCulture);
            var value = Hp35Number.Create(significand, (_isExponentNegative ? -_exponent : _exponent) - decimals);

            // The sign counts for a zero that was typed, but not for a number that fell below the range.
            return _isNegative && (significand.IsZero || !value.IsZero) ? -value : value;
        }
    }

    public string Display => Hp35DisplayFormat.Compose(
        _isNegative,
        HasPoint ? _mantissa : _mantissa + ".",
        _hasExponent ? (_isExponentNegative ? -1 : 1, _exponent) : null);

    /// <summary>The value left the range of the calculator, which ends the entry.</summary>
    public bool IsOutOfRange
    {
        get
        {
            if (!HasNonZeroDigit)
            {
                return false;
            }

            // Without the exponent every entry is inside the range, so the exponent of the first digit decides.
            var pointIndex = HasPoint ? _mantissa.IndexOf('.') : _mantissa.Length;
            var firstDigitIndex = _mantissa.IndexOfAny(['1', '2', '3', '4', '5', '6', '7', '8', '9']);
            var magnitude = firstDigitIndex < pointIndex
                ? pointIndex - firstDigitIndex - 1
                : pointIndex - firstDigitIndex;
            return Math.Abs(magnitude + (_isExponentNegative ? -_exponent : _exponent)) > 99;
        }
    }

    private bool HasPoint => _mantissa.Contains('.');

    private bool HasNonZeroDigit => _mantissa.Any(c => c is >= '1' and <= '9');

    private bool IsFull => _mantissa.Count(char.IsAsciiDigit) >= Hp35Number.Digits;

    public void AppendDigit(int digit)
    {
        if (_hasExponent)
        {
            // A third digit pushes out the first.
            _exponent = ((_exponent * 10) + digit) % 100;
        }
        else if (!IsFull)
        {
            _mantissa += (char)('0' + digit);
        }
    }

    public void AppendPoint()
    {
        if (_hasExponent)
        {
            _exponent = 0;
            _isExponentNegative = false;
        }
        else if (!HasPoint)
        {
            _mantissa += '.';
        }
    }

    public void StartExponent()
    {
        if (_hasExponent)
        {
            return;
        }

        if (!HasNonZeroDigit)
        {
            if (IsFull)
            {
                return;
            }

            _mantissa += '1';
        }

        _hasExponent = true;
    }

    /// <summary>CHS while the entry is open: it changes the part that the user is typing.</summary>
    public void ChangeSign()
    {
        if (_hasExponent)
        {
            _isExponentNegative = !_isExponentNegative;
        }
        else
        {
            ChangeNumberSign();
        }
    }

    /// <summary>CHS after ENTER: it changes the sign of the whole number.</summary>
    public void ChangeNumberSign() => _isNegative = !_isNegative;
}
