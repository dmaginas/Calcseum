using System.Globalization;
using System.Numerics;

namespace Calcseum.Datamath;

/// <summary>
/// A number of at most 8 digits: a whole count of units and its decimal places, so 1.070 and 1.07 differ.
/// The zero before the point is one of the digits.
/// </summary>
internal readonly record struct DatamathNumber(long Units, int Places)
{
    public const int Digits = 8;

    private const int MostPlaces = Digits - 1;

    public bool IsZero => Units == 0;

    public bool IsNegative => Units < 0;

    /// <summary>The number without its sign, always with a point: <c>5.</c> or <c>0.05</c>.</summary>
    public string Magnitude
    {
        get
        {
            var digits = Math.Abs(Units).ToString(CultureInfo.InvariantCulture).PadLeft(Places + 1, '0');
            return digits[..^Places] + "." + digits[^Places..];
        }
    }

    public static DatamathNumber operator -(DatamathNumber number) => number with { Units = -number.Units };

    /// <summary>
    /// Adds with the given decimal places, at least as many as both numbers have, and keeps the zeros at the end.
    /// </summary>
    public static Result Add(DatamathNumber left, DatamathNumber right, int places)
    {
        var sum = left.Units * PowerOfTen(places - left.Places) + right.Units * PowerOfTen(places - right.Places);
        return Cut(sum, PowerOfTen(places), places);
    }

    public static Result Multiply(DatamathNumber left, DatamathNumber right) =>
        CutAndTrim((BigInteger)left.Units * right.Units, PowerOfTen(left.Places + right.Places));

    public static Result Divide(DatamathNumber left, DatamathNumber right) => Divide(left, right, factor: 1);

    /// <summary>The given percentage of a number.</summary>
    public static Result TakePercent(DatamathNumber number, DatamathNumber percentage) =>
        CutAndTrim((BigInteger)number.Units * percentage.Units, PowerOfTen(number.Places + percentage.Places + 2));

    /// <summary>How many percent of <paramref name="right"/> the number <paramref name="left"/> is.</summary>
    public static Result DivideToPercent(DatamathNumber left, DatamathNumber right) => Divide(left, right, factor: 100);

    private static Result Divide(DatamathNumber left, DatamathNumber right, int factor)
    {
        if (right.IsZero)
        {
            return new Result(default, IsOverflow: true);
        }

        var numerator = left.Units * PowerOfTen(right.Places) * factor * Math.Sign(right.Units);
        return CutAndTrim(numerator, Math.Abs(right.Units) * PowerOfTen(left.Places));
    }

    private static Result CutAndTrim(BigInteger numerator, BigInteger denominator)
    {
        var result = Cut(numerator, denominator, MostPlaces);
        if (result.IsOverflow)
        {
            return result;
        }

        var (units, places) = result.Number;
        while (places > 0 && units % 10 == 0)
        {
            units /= 10;
            places--;
        }

        return new Result(new DatamathNumber(units, places), IsOverflow: false);
    }

    /// <summary>
    /// Cuts an exact fraction to 8 digits, without rounding. A number that is too large keeps its first 8 digits,
    /// with the point 8 places too far left.
    /// </summary>
    private static Result Cut(BigInteger numerator, BigInteger denominator, int places)
    {
        var whole = BigInteger.Divide(numerator, denominator);
        var wholeDigits = BigInteger.Abs(whole).ToString(CultureInfo.InvariantCulture).Length;
        if (wholeDigits > Digits)
        {
            var firstDigits = (long)(whole / PowerOfTen(wholeDigits - Digits));

            // Only a percentage of a division can have more than 16 digits; it then has no places.
            return new Result(
                new DatamathNumber(firstDigits, Math.Max(0, 2 * Digits - wholeDigits)), IsOverflow: true);
        }

        places = Math.Min(places, Digits - wholeDigits);
        return new Result(
            new DatamathNumber((long)(numerator * PowerOfTen(places) / denominator), places), IsOverflow: false);
    }

    private static BigInteger PowerOfTen(int exponent) => BigInteger.Pow(10, exponent);

    /// <summary>A number that is ready for the display. Overflow also stands for a division by zero.</summary>
    internal readonly record struct Result(DatamathNumber Number, bool IsOverflow);
}
