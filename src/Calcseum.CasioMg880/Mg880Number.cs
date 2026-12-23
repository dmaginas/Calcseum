using System.Globalization;
using System.Numerics;

namespace Calcseum.CasioMg880;

/// <summary>
/// A number that fits the display: a whole count of units and its decimal places. The zero before the point is one of
/// the digits, and a minus sign takes the place of one.
/// </summary>
internal readonly record struct Mg880Number(long Units, int Places)
{
    /// <summary>The positions of the display.</summary>
    public const int Positions = 8;

    /// <summary>With an error, the first position shows <c>E</c>.</summary>
    private const int ErrorPositions = Positions - 1;

    /// <summary>With an error, the display shows the result divided by 100 000 000.</summary>
    private const int ErrorPlaces = 8;

    public bool IsZero => Units == 0;

    /// <summary>The digits and the sign, always with a point: <c>5.</c> or <c>-0.05</c>.</summary>
    public string Text
    {
        get
        {
            var digits = Math.Abs(Units).ToString(CultureInfo.InvariantCulture).PadLeft(Places + 1, '0');
            return (Units < 0 ? "-" : "") + digits[..^Places] + "." + digits[^Places..];
        }
    }

    public static Mg880Number operator -(Mg880Number number) => number with { Units = -number.Units };

    /// <summary>Without the zeros at the end of the decimals.</summary>
    public Mg880Number Trim()
    {
        var (units, places) = this;
        while (places > 0 && units % 10 == 0)
        {
            units /= 10;
            places--;
        }

        return new Mg880Number(units, places);
    }

    public static Result Add(Mg880Number left, Mg880Number right) =>
        Cut(left.Units * PowerOfTen(right.Places) + right.Units * PowerOfTen(left.Places),
            PowerOfTen(left.Places + right.Places));

    public static Result Multiply(Mg880Number left, Mg880Number right) =>
        Cut((BigInteger)left.Units * right.Units, PowerOfTen(left.Places + right.Places));

    public static Result Divide(Mg880Number left, Mg880Number right) =>
        Cut(left.Units * PowerOfTen(right.Places), right.Units * PowerOfTen(left.Places));

    /// <summary><c>a × b %</c>: a × b ÷ 100.</summary>
    public static Result TakePercent(Mg880Number number, Mg880Number percentage) =>
        Cut((BigInteger)number.Units * percentage.Units, PowerOfTen(number.Places + percentage.Places + 2));

    /// <summary><c>a ÷ b %</c>: a ÷ b × 100.</summary>
    public static Result DivideToPercent(Mg880Number left, Mg880Number right) =>
        Cut(left.Units * PowerOfTen(right.Places + 2), right.Units * PowerOfTen(left.Places));

    /// <summary><c>a + b %</c>: a ÷ (1 − b ÷ 100), the price of which b % are the profit.</summary>
    public static Result MarkUp(Mg880Number number, Mg880Number percentage) =>
        Cut(number.Units * PowerOfTen(percentage.Places + 2),
            (PowerOfTen(percentage.Places + 2) - percentage.Units) * PowerOfTen(number.Places));

    /// <summary><c>a − b %</c>: (a − b) ÷ b × 100, the change from b to a.</summary>
    public static Result FindChange(Mg880Number number, Mg880Number before)
    {
        var beforeUnits = before.Units * PowerOfTen(number.Places);
        return Cut((number.Units * PowerOfTen(before.Places) - beforeUnits) * 100, beforeUnits);
    }

    /// <summary>
    /// Cuts an exact fraction to the digits that fit, without rounding. A number that is too large, and a division by
    /// zero, are an error.
    /// </summary>
    private static Result Cut(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            return new Result(default, IsError: true);
        }

        return TryFit(numerator, denominator, Positions) is { } number
            ? new Result(number, IsError: false)
            : new Result(CutForError(numerator, denominator * PowerOfTen(ErrorPlaces)), IsError: true);
    }

    /// <summary>If the number still has too many integer digits, as after 99999999 × 99999999, the first ones stay.</summary>
    private static Mg880Number CutForError(BigInteger numerator, BigInteger denominator)
    {
        Mg880Number? number;
        while ((number = TryFit(numerator, denominator, ErrorPositions)) is null)
        {
            denominator *= 10;
        }

        return number.Value;
    }

    private static Mg880Number? TryFit(BigInteger numerator, BigInteger denominator, int positions)
    {
        var digits = numerator.Sign * denominator.Sign < 0 ? positions - 1 : positions;
        var wholeDigits = BigInteger.Abs(numerator / denominator).ToString(CultureInfo.InvariantCulture).Length;
        if (wholeDigits > digits)
        {
            return null;
        }

        var places = digits - wholeDigits;
        return new Mg880Number((long)(numerator * PowerOfTen(places) / denominator), places).Trim();
    }

    private static BigInteger PowerOfTen(int exponent) => BigInteger.Pow(10, exponent);

    /// <summary>A number that is ready for the display.</summary>
    internal readonly record struct Result(Mg880Number Number, bool IsError);
}
