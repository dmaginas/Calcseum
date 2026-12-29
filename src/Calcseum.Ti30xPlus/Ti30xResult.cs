using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The result of an entry as the screen shows it: a reduced improper fraction (section Fractions) or a decimal number
/// of at most 10 digits (section Digits).
/// </summary>
/// <param name="Answer">What <c>ans</c> gets: a fraction or a whole number stays exact, else 13 digits.</param>
/// <param name="Fraction">The fraction that is shown, or null for a decimal number.</param>
/// <param name="Text">The text form: <c>{41/9}</c>, <c>-{2/3}</c>, <c>0.625</c>, or <c>6.67E-11</c>.</param>
internal sealed record Ti30xResult(Value Answer, Rational? Fraction, string Text)
{
    /// <summary>The reduced denominator is at most 1000 (D5d).</summary>
    private const int LargestDenominator = 1000;

    /// <summary>The value is below 1000 (D5f).</summary>
    private static readonly Rational FractionLimit = Rational.FromInteger(1000);

    private static readonly Rational LargestWholeAnswer = Rational.PowerOfTen(Ti30xNumber.Digits);

    /// <param name="mayBeFraction">The entry has no ÷ or %, or it has a fraction template (D6, D12).</param>
    /// <param name="converts">The entry ends with ▸f◂▸d, which changes between fraction and decimal.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Choose(Value value, bool mayBeFraction, bool converts)
    {
        var number = value.Number;
        var isFraction = !value.IsDecimal && !number.IsWhole && mayBeFraction && Fits(number);
        if (converts && !number.IsWhole)
        {
            isFraction = !isFraction && FindFraction(value) is not null;
            number = isFraction ? FindFraction(value)!.Value : number;
        }

        if (isFraction)
        {
            var text = $"{{{BigInteger.Abs(number.Numerator)}/{number.Denominator}}}";
            return new(Value.Exact(number), number, number.Sign < 0 ? $"-{text}" : text);
        }

        var answer = !value.IsDecimal && number.IsWhole && number.Abs() < LargestWholeAnswer
            ? value
            : Value.Decimal(number);
        return new(answer, null, FormatDecimal(answer.Number));
    }

    private static bool Fits(Rational number) =>
        number.Denominator <= LargestDenominator && number.Abs() < FractionLimit;

    /// <summary>A fraction for ▸f◂▸d: the value itself, or the simplest one with the same 13 digits.</summary>
    private static Rational? FindFraction(Value value)
    {
        if (!value.IsDecimal)
        {
            return Fits(value.Number) ? value.Number : null;
        }

        // The convergents of the continued fraction are the simplest fractions near the value.
        var target = Ti30xNumber.FromRational(value.Number);
        var rest = value.Number;
        (BigInteger Numerator, BigInteger Denominator) before = (0, 1), current = (1, 0);
        while (current.Denominator <= LargestDenominator)
        {
            var whole = BigInteger.Divide(rest.Numerator - (rest.Sign < 0 ? rest.Denominator - 1 : 0), rest.Denominator);
            (before, current) = (current, ((whole * current.Numerator) + before.Numerator, (whole * current.Denominator) + before.Denominator));
            if (current.Denominator > LargestDenominator)
            {
                break;
            }

            var candidate = Rational.Create(current.Numerator, current.Denominator);
            if (Ti30xNumber.FromRational(candidate) == target)
            {
                return Fits(candidate) ? candidate : null;
            }

            var remainder = rest - Rational.FromInteger(whole);
            if (remainder.IsZero)
            {
                break;
            }

            rest = Rational.One / remainder;
        }

        return null;
    }

    /// <summary>
    /// At most 10 digits; zeros at the end are left out, and a number below 1 has a 0 before the point. More than 10
    /// digits before the point, or a number that would show only zeros, switch to scientific notation (D7, D8; the
    /// limit for small numbers is an own choice).
    /// </summary>
    internal static string FormatDecimal(Rational number)
    {
        if (number.IsZero)
        {
            return "0";
        }

        const int shown = 10;
        var magnitude = number.Magnitude();
        if (magnitude < shown)
        {
            var places = magnitude >= 0 ? shown - 1 - magnitude : shown - 1;
            var fixedNumber = Ti30xNumber.RoundToPlaces(number, places);
            if (!fixedNumber.IsZero && fixedNumber.FirstExponent < shown)
            {
                return FormatFixed(fixedNumber);
            }
        }

        var scientific = Ti30xNumber.RoundTo(number, shown);
        var exponent = scientific.FirstExponent;
        var mantissa = Ti30xNumber.RoundTo(scientific.ToRational() / Rational.PowerOfTen(exponent), shown);
        return $"{FormatFixed(mantissa)}E{exponent.ToString(CultureInfo.InvariantCulture)}";
    }

    private static string FormatFixed(Ti30xNumber number)
    {
        var digits = BigInteger.Abs(number.Mantissa).ToString(CultureInfo.InvariantCulture);
        var text = new StringBuilder(number.Mantissa.Sign < 0 ? "-" : "");
        if (number.Exponent >= 0)
        {
            text.Append(digits).Append('0', number.Exponent);
        }
        else if (-number.Exponent >= digits.Length)
        {
            text.Append("0.").Append('0', -number.Exponent - digits.Length).Append(digits);
        }
        else
        {
            text.Append(digits[..(digits.Length + number.Exponent)]).Append('.').Append(digits[(digits.Length + number.Exponent)..]);
        }

        return text.ToString();
    }
}
