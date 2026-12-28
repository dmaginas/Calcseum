using System.Globalization;
using System.Numerics;

namespace Calcseum.CasioCfx400;

/// <summary>
/// A number that the user is typing: up to 8 digits with a point, and after EXP an exponent of 2 digits
/// (cfx400-behaviour.md, Entry and clearing). The zero before the point is one of the 8 digits.
/// </summary>
internal sealed class NumberEntry
{
    private string _integer = "";
    private string? _decimals;
    private bool _isNegative;
    private int? _exponent;
    private bool _isExponentNegative;

    /// <summary>EXP without a typed number takes 1 (own choice, as on other Casio calculators).</summary>
    public static NumberEntry StartWithExponent()
    {
        var entry = new NumberEntry { _integer = "1" };
        entry.StartExponent();
        return entry;
    }

    public bool HasExponent => _exponent is not null;

    private int DigitCount => Math.Max(_integer.Length, 1) + (_decimals?.Length ?? 0);

    /// <summary>The digits as typed, with the zeros at their end, and the exponent: <c>("0.50", "")</c>, <c>("10.", "-05")</c>.</summary>
    public (string Digits, string Exponent) Text
    {
        get
        {
            var digits = (_isNegative ? "-" : "") + (_integer.Length > 0 ? _integer : "0") + "." + _decimals;
            var exponent = _exponent is { } value
                ? (_isExponentNegative ? "-" : "") + value.ToString("00", CultureInfo.InvariantCulture)
                : "";
            return (digits, exponent);
        }
    }

    /// <exception cref="ArithmeticException">The number is 10^100 or larger.</exception>
    public Cfx400Number Value
    {
        get
        {
            var digits = BigInteger.Parse(_integer + _decimals + "0", CultureInfo.InvariantCulture);
            var exponent = (_isExponentNegative ? -1 : 1) * (_exponent ?? 0) - (_decimals?.Length ?? 0) - 1;
            return Cfx400Number.Round(_isNegative ? -digits : digits, 1, exponent);
        }
    }

    /// <summary>Digits beyond 8 do nothing. In the exponent, a third digit pushes out the first (decided 2026-12-28).</summary>
    public void AppendDigit(int digit)
    {
        if (_exponent is { } exponent)
        {
            _exponent = (exponent * 10 + digit) % 100;
        }
        else if (DigitCount < Cfx400Number.ShownDigits)
        {
            if (_decimals is not null)
            {
                _decimals += digit;
            }
            else if (_integer.Length > 0 || digit != 0)
            {
                _integer += digit;
            }
        }
    }

    /// <summary>A second point does nothing, and so does a point in the exponent.</summary>
    public void AppendPoint()
    {
        if (_exponent is null)
        {
            _decimals ??= "";
        }
    }

    /// <summary>A second EXP does nothing.</summary>
    public void StartExponent() => _exponent ??= 0;

    /// <summary>After EXP, +/− changes the sign of the exponent.</summary>
    public void ChangeSign()
    {
        if (_exponent is not null)
        {
            _isExponentNegative = !_isExponentNegative;
        }
        else
        {
            _isNegative = !_isNegative;
        }
    }
}
