using System.Globalization;
using System.Numerics;

namespace Calcseum.CasioCfx400;

/// <summary>Degrees, minutes, and seconds (cfx400-behaviour.md, Own choices, Calculator).</summary>
internal static class Sexagesimal
{
    /// <summary>From here on, °′″ ← shows the decimal number unchanged (decided 2026-12-28).</summary>
    private static readonly Cfx400Number DegreeLimit = Cfx400Number.FromInteger(10_000);

    /// <summary>
    /// °′″ →: degrees, minutes, and seconds as a decimal number. The minutes and seconds count in the direction of the
    /// degrees, so −12 and 30 minutes is −12.5 (own choice).
    /// </summary>
    public static Cfx400Number ToDecimal(Cfx400Number degrees, Cfx400Number minutes, Cfx400Number seconds)
    {
        var exponent = Math.Min(degrees.Exponent, Math.Min(minutes.Exponent, seconds.Exponent));
        var parts = Scale(minutes, exponent) * 60 + Scale(seconds, exponent);
        var total = Scale(degrees, exponent) * 3600 + (degrees.IsNegative ? -parts : parts);
        return Cfx400Number.Round(total, 3600, exponent);
    }

    /// <summary>
    /// °′″ ←: the text of the display, as <c>27°17′17</c>, with minutes and seconds of two digits each and the seconds cut
    /// to whole seconds; null from 10 000° on, where the decimal number stays.
    /// </summary>
    /// <exception cref="ArithmeticException">The size is 10^96 or more.</exception>
    public static string? Format(Cfx400Number x)
    {
        Cfx400Functions.RequireSexagesimalRange(x);
        var size = x.Abs();
        if (size.CompareTo(DegreeLimit) >= 0)
        {
            return null;
        }

        // Exact: below 10 000, the last of the 12 digits is not below 10^-11.
        var seconds = (int)(size.ToFixed(Cfx400Number.Digits) * 3600 / BigInteger.Pow(10, Cfx400Number.Digits));
        var text = string.Create(
            CultureInfo.InvariantCulture, $"{seconds / 3600}°{seconds / 60 % 60:00}′{seconds % 60:00}");
        return (x.IsNegative ? "-" : "") + text;
    }

    private static BigInteger Scale(Cfx400Number x, int exponent) => x.Mantissa * BigInteger.Pow(10, x.Exponent - exponent);
}
