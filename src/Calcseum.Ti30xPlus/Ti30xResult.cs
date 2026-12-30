using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The result of an entry as the screen shows it: a reduced improper fraction (section Fractions), an exact root or
/// multiple of π (section Exact results), or a decimal number of at most 10 digits (section Digits).
/// </summary>
/// <param name="Value">The whole value with its exact form, which the toggle shows in the other form.</param>
/// <param name="Answer">What <c>ans</c> gets: an exact result stays exact, a decimal one gets 13 digits.</param>
/// <param name="Shown">The result in the notation of the entry, which the screen lays out and enter in the history
/// pastes: <c>{41/9}</c>, <c>2√{2}</c>, <c>{5π/6}</c>, <c>0.625</c>, <c>6.67E⁻11</c>.</param>
/// <param name="IsExact">A fraction, a root, or a multiple of π is shown; false for a decimal or whole number.</param>
internal sealed record Ti30xResult(Value Value, Value Answer, Row Shown, bool IsExact)
{
    /// <summary>The reduced denominator is at most 1000 (D5d).</summary>
    private const int LargestDenominator = 1000;

    /// <summary>The value is below 1000 (D5f).</summary>
    private static readonly Rational FractionLimit = Rational.FromInteger(1000);

    private static readonly Rational LargestWholeAnswer = Rational.PowerOfTen(Ti30xNumber.Digits);

    /// <summary>False for <c>i</c>, which has no other form (own choice until story 5).</summary>
    public bool CanToggle { get; private init; } = true;

    /// <summary>The text form, with <c>-</c> for the negative sign: <c>-{2/3}</c>, <c>6.67E-11</c>.</summary>
    public string Text => Shown.ToText().Replace(Symbol.Negative, "-", StringComparison.Ordinal);

    /// <param name="mayBeFraction">The entry has no ÷ or %, or it has a fraction template (D6, D12).</param>
    /// <param name="converts">The entry ends with ▸f◂▸d, which changes between fraction and decimal.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Choose(Value value, bool mayBeFraction, bool converts)
    {
        if (value.Form is { } form)
        {
            // ▸f◂▸d leaves an exact root or multiple of π as it is (D24, D24b).
            return form.Fits(mayBeFraction) ? Exact(value) : Decimal(value);
        }

        var number = value.Number;
        var isFraction = value.IsRational && !number.IsWhole && mayBeFraction && Fits(number);
        if (converts && !number.IsWhole)
        {
            return !isFraction && FindFraction(value) is { } fraction ? Exact(Value.Exact(fraction)) : Decimal(value);
        }

        return isFraction ? Exact(value) : Decimal(value);
    }

    /// <summary>
    /// ◂▸≈: an exact result becomes decimal; a decimal one becomes its exact form if it fits, else the fraction that
    /// ▸f◂▸d finds; a whole number stays (p. 8, D18).
    /// </summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Toggle(Ti30xResult shown)
    {
        var value = shown.Value;
        if (!shown.CanToggle)
        {
            return shown;
        }

        if (shown.IsExact)
        {
            return Decimal(value);
        }

        if (value.Form is { } form)
        {
            return form.Fits(mayBeFraction: true) ? Exact(value) : Decimal(value);
        }

        if (value.Number.IsWhole)
        {
            return Decimal(value);
        }

        return FindFraction(value.IsRational ? value : value.ToDecimal()) is { } fraction
            ? Exact(Value.Exact(fraction))
            : Decimal(value);
    }

    /// <summary><c>i</c> alone (D25); <c>ans</c> stays as it was (own choice until story 5).</summary>
    public static Ti30xResult Imaginary(Value answer) =>
        new(answer, answer, new Row(new Symbol(Symbol.Imaginary)), IsExact: false) { CanToggle = false };

    /// <summary>
    /// The result as the modes show it: a decimal or whole number in this form, from its 13 digits; an exact result and
    /// <c>i</c> stay (REQ-11). The values stay in full.
    /// </summary>
    public Ti30xResult In(NumberFormat format) =>
        IsExact || !CanToggle ? this : this with { Shown = DigitRow(format.Format(Answer.Number)) };

    private static Ti30xResult Exact(Value value)
    {
        if (value.Form is { } form)
        {
            return new(value, value, form.ToRow(), IsExact: true);
        }

        var number = value.Number;
        var row = new Row();
        if (number.Sign < 0)
        {
            row.Add(new Symbol(Symbol.Negative));
        }

        row.Add(new FractionTemplate(DigitRow($"{BigInteger.Abs(number.Numerator)}"), DigitRow($"{number.Denominator}")));
        return new(value, value, row, IsExact: true);
    }

    private static Ti30xResult Decimal(Value value)
    {
        var number = value.Number;
        var answer = value.IsRational && number.IsWhole && number.Abs() < LargestWholeAnswer
            ? value
            : Value.Decimal(number);
        return new(value, answer, DigitRow(FormatDecimal(answer.Number)), IsExact: false);
    }

    private static Row DigitRow(string text) =>
        new(text.Select(character => new Symbol(character == '-' ? Symbol.Negative : $"{character}")));

    private static bool Fits(Rational number) =>
        number.Denominator <= LargestDenominator && number.Abs() < FractionLimit;

    /// <summary>A fraction for ▸f◂▸d: the value itself, or the simplest one with the same 13 digits.</summary>
    private static Rational? FindFraction(Value value)
    {
        if (value.IsRational)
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

    /// <summary>All digits without an exponent.</summary>
    internal static string FormatFixed(Ti30xNumber number)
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
