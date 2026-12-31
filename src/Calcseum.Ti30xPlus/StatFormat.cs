using System.Globalization;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// A value of StatVars as its line shows it (section Digits of the values in StatVars; own choice Shown values): S and σ
/// as a result, every other value with its 13 digits, cut off at the end of the line and not rounded.
/// </summary>
internal static class StatFormat
{
    /// <param name="places">The places of the line behind the equals sign.</param>
    /// <returns>The characters as the dot font has them, with <c>⁻</c> and <c>ᴇ</c>.</returns>
    public static string Of(StatValue value, NumberFormat format, int places)
    {
        if (value.Number is not { } number)
        {
            return "Error";
        }

        // Digits before the point are never cut, and a value is not shown as 0 if it is none: then it takes an exponent.
        var isWhole = format == default && !value.IsDeviation;
        var text = (isWhole ? AllDigits(number) : format.Format(number)) is var full && Cut(full, places) is { } cut
            ? cut
            : Cut(isWhole ? WithExponent(number) : (format with { Notation = Notation.Scientific }).Format(number), places)
                ?? throw new InvalidOperationException("One digit and an exponent always fit.");
        return text.Replace('-', '⁻').Replace('E', 'ᴇ');
    }

    /// <summary>All 13 digits, with an exponent where a result has one (own choice); SUM LIST shows them too.</summary>
    internal static string AllDigits(Rational number) =>
        Ti30xResult.FormatDecimal(number).Contains('E', StringComparison.Ordinal)
            ? WithExponent(number)
            : Ti30xResult.FormatFixed(Ti30xNumber.FromRational(number));

    internal static string WithExponent(Rational number)
    {
        var exponent = Ti30xNumber.FromRational(number).FirstExponent;
        var mantissa = Ti30xNumber.FromRational(number / Rational.PowerOfTen(exponent));
        return $"{Ti30xResult.FormatFixed(mantissa)}E{exponent.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>Cuts digits after the point, before the exponent if there is one.</summary>
    /// <returns>Null if a digit before the point would go, or if only zeros would stay of another number.</returns>
    private static string? Cut(string text, int places)
    {
        if (text.Length <= places)
        {
            return text;
        }

        var end = text.IndexOf('E', StringComparison.Ordinal) is >= 0 and var start ? start : text.Length;
        var (digits, exponent) = (text[..end], text[end..]);
        var point = digits.IndexOf('.', StringComparison.Ordinal);
        var room = places - exponent.Length;
        if (room < (point < 0 ? digits.Length : point))
        {
            return null;
        }

        var cut = digits[..Math.Min(room, digits.Length)].TrimEnd('.');
        return HasDigits(digits) && !HasDigits(cut) ? null : cut + exponent;

        static bool HasDigits(string text) => text.AsSpan().IndexOfAnyInRange('1', '9') >= 0;
    }
}
