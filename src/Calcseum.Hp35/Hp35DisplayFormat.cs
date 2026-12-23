using System.Globalization;

namespace Calcseum.Hp35;

/// <summary>Writes numbers into the 15 positions of the display.</summary>
internal static class Hp35DisplayFormat
{
    /// <summary>Ten digits and the decimal point, which has its own position.</summary>
    private const int MantissaWidth = Hp35Number.Digits + 1;

    /// <summary>The usual form of a result.</summary>
    public static string Format(Hp35Number number)
    {
        if (number.IsZero)
        {
            return Compose(number.IsNegative, "0.", null);
        }

        var digits = number.Mantissa.ToString(CultureInfo.InvariantCulture);
        return number.Exponent switch
        {
            >= 0 and < Hp35Number.Digits => Compose(
                number.IsNegative, WithPoint(digits, number.Exponent + 1), null),
            -1 => Compose(number.IsNegative, WithPoint(digits, 0), null),

            // Only ten places fit after the point, so the last digit is cut off.
            -2 => Compose(number.IsNegative, WithPoint("0" + digits[..^1], 0), null),
            _ => Compose(
                number.IsNegative,
                WithPoint(digits, 1),
                (Math.Sign(number.Exponent), Math.Abs(number.Exponent))),
        };
    }

    /// <summary>
    /// Puts the parts at their positions: sign, mantissa, exponent sign, two exponent digits.
    /// The exponent carries its sign separately, because an entry can show <c>-00</c>.
    /// </summary>
    public static string Compose(bool isNegative, string mantissa, (int Sign, int Magnitude)? exponent)
    {
        var exponentText = exponent is var (sign, magnitude)
            ? (sign < 0 ? "-" : " ") + magnitude.ToString("00", CultureInfo.InvariantCulture)
            : "   ";
        return (isNegative ? "-" : " ") + mantissa.PadRight(MantissaWidth) + exponentText;
    }

    private static string WithPoint(string digits, int pointIndex) =>
        digits[..pointIndex] + "." + digits[pointIndex..].TrimEnd('0');
}
