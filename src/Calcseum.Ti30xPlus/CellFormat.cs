using System.Globalization;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The value of a cell of the data editor in seven characters and the point (p. 41; own choice of story 3, Shown value of
/// a cell). It always starts from the 13 digits of the value, so that nothing is rounded twice.
/// </summary>
internal static class CellFormat
{
    /// <summary>The characters of a cell; the point does not count, the signs and E do.</summary>
    public const int Characters = 7;

    /// <summary>A decimal number below it takes an exponent if it does not fit.</summary>
    private static readonly Rational SmallestFixed = Rational.PowerOfTen(-3);

    /// <returns>The characters as the dot font has them, with <c>⁻</c> and <c>ᴇ</c>.</returns>
    public static string Of(Ti30xResult result, NumberFormat format)
    {
        if (!result.IsExact)
        {
            return Format(result.Answer.Number, format).Replace('-', '⁻').Replace('E', 'ᴇ');
        }

        var text = Screens.OneLine(result.Shown, Symbol.FractionSlash);
        return text.Length > Characters ? $"{text[..(Characters - 1)]}▸" : text;
    }

    private static string Format(Rational number, NumberFormat format)
    {
        var text = format.Format(number);
        if (text.Count(character => character != '.') <= Characters)
        {
            return text;
        }

        var isFixed = format.Notation == Notation.Normal && (number.IsZero || number.Abs() >= SmallestFixed);
        return (isFixed ? WithoutExponent(number, format.Decimals) : null)
            ?? (format.Notation == Notation.Engineering ? WithExponent(number, format.Decimals, 3) : null)
            ?? WithExponent(number, format.Decimals, 1)
            ?? throw new InvalidOperationException("One digit and an exponent always fit.");
    }

    /// <returns>Null if the digits before the point do not fit.</returns>
    private static string? WithoutExponent(Rational number, int? decimals)
    {
        var room = Characters - (number.Sign < 0 ? 1 : 0);
        for (var before = Math.Max(Magnitude(number), 0) + 1; before <= room; before++)
        {
            var places = Math.Min(room - before, decimals ?? int.MaxValue);
            var rounded = Ti30xNumber.RoundToPlaces(number, places);
            if (rounded.FirstExponent < before)
            {
                return Write(rounded, decimals is null ? 0 : places);
            }

            // Rounding gave a further digit before the point.
        }

        return null;
    }

    /// <param name="step">The exponent is a multiple of it, and up to so many digits stand before the point.</param>
    /// <returns>Null if the digits before the point do not fit.</returns>
    private static string? WithExponent(Rational number, int? decimals, int step)
    {
        for (var magnitude = Magnitude(number); ; magnitude++)
        {
            var before = (((magnitude % step) + step) % step) + 1;
            var exponent = magnitude - before + 1;
            var end = $"E{exponent.ToString(CultureInfo.InvariantCulture)}";
            var room = Characters - (number.Sign < 0 ? 1 : 0) - end.Length;
            if (before > room)
            {
                return null;
            }

            var places = Math.Min(room - before, decimals ?? int.MaxValue);
            var mantissa = number / Rational.PowerOfTen(exponent);
            var rounded = Ti30xNumber.RoundToPlaces(mantissa, places);
            if (rounded.FirstExponent < before)
            {
                // Zeros at the end stay with FIX, and where digits were cut off (p. 41).
                var isCut = rounded.ToRational() != mantissa;
                return Write(rounded, decimals is not null || isCut ? places : 0) + end;
            }

            // Rounding gave 10, 100, or 1000.
        }
    }

    private static int Magnitude(Rational number) => number.IsZero ? 0 : number.Magnitude();

    /// <summary>The digits, filled with zeros up to this number of decimals.</summary>
    private static string Write(Ti30xNumber number, int places)
    {
        var text = Ti30xResult.FormatFixed(number);
        if (places == 0)
        {
            return text;
        }

        var point = text.IndexOf('.', StringComparison.Ordinal);
        return point < 0 ? $"{text}.{new string('0', places)}" : text.PadRight(point + 1 + places, '0');
    }
}
