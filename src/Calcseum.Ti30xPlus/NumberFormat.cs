using System.Globalization;

namespace Calcseum.Ti30xPlus;

/// <summary>The unit of angles of the MODE menu, in which angles go in and come out (p. 23).</summary>
public enum AngleUnit
{
    Degree,
    Radian,
    Gradian,
}

/// <summary>The notation of the MODE menu.</summary>
public enum Notation
{
    Normal,

    /// <summary>One digit before the point and a power of ten.</summary>
    Scientific,

    /// <summary>One to three digits before the point and an exponent that is a multiple of 3.</summary>
    Engineering,
}

/// <summary>
/// The form in which a decimal result is shown (sections Modes and Own choices of story 11). The default value is NORMAL
/// and FLOAT.
/// </summary>
/// <param name="Decimals">The digits after the point with FIX, 0 to 9; null for FLOAT.</param>
internal readonly record struct NumberFormat(Notation Notation, int? Decimals)
{
    /// <summary>At most 10 digits are shown (section Digits).</summary>
    private const int Shown = 10;

    /// <param name="number">The value of the result with its 13 digits.</param>
    public string Format(Rational number)
    {
        if (Notation == Notation.Normal)
        {
            if (Decimals is null)
            {
                return Ti30xResult.FormatDecimal(number);
            }

            // A value too large for 10 digits gets an exponent; a small one stays in normal notation (own choice).
            return Round(number) is { FirstExponent: < Shown } rounded ? Write(rounded) : FormatWithExponent(number, 1);
        }

        return FormatWithExponent(number, Notation == Notation.Engineering ? 3 : 1);
    }

    /// <param name="step">The exponent is a multiple of it, and up to so many digits stand before the point.</param>
    private string FormatWithExponent(Rational number, int step)
    {
        var magnitude = number.IsZero ? 0 : number.Magnitude();
        var exponent = (int)Math.Floor((double)magnitude / step) * step;
        var mantissa = Round(number / Rational.PowerOfTen(exponent));
        if (mantissa.FirstExponent >= step)
        {
            // Rounding gave 10 or 1000: the exponent grows.
            exponent += step;
            mantissa = Round(Rational.FromInteger(mantissa.Mantissa.Sign));
        }

        return $"{Write(mantissa)}E{exponent.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>Rounded to 10 digits, or with FIX to its decimals as far as 10 digits have room for them.</summary>
    private Ti30xNumber Round(Rational number)
    {
        if (Decimals is null)
        {
            return Ti30xNumber.RoundTo(number, Shown);
        }

        return Ti30xNumber.RoundToPlaces(number, Places(number.IsZero ? 0 : number.Magnitude()));
    }

    /// <summary>With FIX, zeros fill the decimals. Rounding can add a digit before the point, and so take a decimal.</summary>
    private string Write(Ti30xNumber number)
    {
        var text = Ti30xResult.FormatFixed(number);
        if (Decimals is null || Places(number.FirstExponent) is not (> 0 and var places))
        {
            return text;
        }

        var point = text.IndexOf('.', StringComparison.Ordinal);
        return point < 0 ? $"{text}.{new string('0', places)}" : text.PadRight(point + 1 + places, '0');
    }

    /// <summary>The decimals of FIX that fit beside the digits before the point; the 0 of a number below 1 counts.</summary>
    /// <param name="firstExponent">The power of ten of the first digit.</param>
    private int Places(int firstExponent) => Math.Clamp(Shown - 1 - Math.Max(firstExponent, 0), 0, Decimals ?? 0);
}
