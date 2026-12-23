using System.Globalization;
using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>A time or an angle in degrees, minutes, and seconds, without its sign, as the display shows it.</summary>
/// <param name="Places">The digits of the seconds after the decimal point, without zeros at their end.</param>
public readonly record struct Sexagesimal(int Degrees, int Minutes, int Seconds, string Places)
{
    /// <summary>The most digits of a time in the display.</summary>
    public const int MaxDigits = 8;

    /// <summary>The first time that is too large, in degrees.</summary>
    private const int Limit = 10_000;

    private const int SecondsPerDegree = 3600;

    /// <summary>The last digit of the smallest time is at 10^-22.</summary>
    private const int Scale = 30;

    /// <summary>0°0'0.00001"</summary>
    private static readonly El531thNumber Smallest = El531thNumber.FromRatio(1, SecondsPerDegree, -5);

    /// <summary>The value in degrees, rounded to 14 digits.</summary>
    public El531thNumber Number => El531thNumber.FromRatio(
        BigInteger.Parse($"{(((Degrees * 60) + Minutes) * 60) + Seconds}{Places}", CultureInfo.InvariantCulture),
        SecondsPerDegree, -Places.Length);

    /// <summary>Table [16]; 0 is allowed too.</summary>
    public static bool IsInRange(El531thNumber number)
    {
        if (number.IsZero)
        {
            return true;
        }

        var isTooSmall = number.Exponent < Smallest.Exponent
            || (number.Exponent == Smallest.Exponent && number.Mantissa < Smallest.Mantissa);
        return !isTooSmall && number.Exponent < 4;
    }

    /// <summary>
    /// Splits a number inside the range. The seconds are rounded to the digits that are left, and 60 of them carry; only
    /// just below the limit they are cut.
    /// </summary>
    public static Sexagesimal FromNumber(El531thNumber number)
    {
        var scaled = BigInteger.Abs(number.SignedMantissa) * SecondsPerDegree
            * BigInteger.Pow(10, Scale + number.Exponent - (El531thNumber.Digits - 1));
        var seconds = (int)BigInteger.DivRem(scaled, BigInteger.Pow(10, Scale), out var rest);
        var places = MaxDigits - CountDigits(seconds / SecondsPerDegree) - CountDigits(seconds / 60 % 60)
            - CountDigits(seconds % 60);
        var unit = BigInteger.Pow(10, Scale - places);
        var rounded = (rest + (unit / 2)) / unit;
        if (rounded == BigInteger.Pow(10, places))
        {
            rounded = 0;
            seconds += seconds + 1 < Limit * SecondsPerDegree ? 1 : 0;
        }

        return new(
            seconds / SecondsPerDegree, seconds / 60 % 60, seconds % 60,
            rounded.IsZero ? "" : rounded.ToString(CultureInfo.InvariantCulture).PadLeft(places, '0').TrimEnd('0'));

        static int CountDigits(int value) => value.ToString(CultureInfo.InvariantCulture).Length;
    }
}
