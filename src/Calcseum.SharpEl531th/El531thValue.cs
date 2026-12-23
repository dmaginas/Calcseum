using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>How the display shows a value.</summary>
internal enum ValueForm
{
    Decimal,

    /// <summary>4r5r6; below 1 only 5r6.</summary>
    MixedNumber,

    /// <summary>29r6</summary>
    ImproperFraction,

    /// <summary>Degrees, minutes, and seconds.</summary>
    Time,
}

/// <summary>
/// A number with its form. During a calculation, a decimal number can also carry an exact fraction, which is shown only
/// after a fraction has joined it: 2×3+1r2 is 6r1r2. The rules are in el531th-behaviour.md, Own choices for story 3.
/// </summary>
/// <param name="Exact">Always there for a fraction, never for a time. If a calculation loses it, it does not return.</param>
internal readonly record struct El531thValue(El531thNumber Number, ValueForm Form = ValueForm.Decimal, Fraction? Exact = null)
{
    /// <summary>Digits and signs <c>r</c> of a fraction in the display.</summary>
    public const int FractionPlaces = 10;

    private static readonly Fraction Third = Fraction.Create(1, 3);
    private static readonly Fraction Half = Fraction.Create(1, 2);

    public bool IsFraction => Form is ValueForm.MixedNumber or ValueForm.ImproperFraction;

    private bool IsTime => Form == ValueForm.Time;

    /// <summary>↔DEG is possible.</summary>
    public bool HasOtherTimeForm => IsTime || Sexagesimal.IsInRange(Number);

    public static El531thValue operator -(El531thValue value) => new(-value.Number, value.Form, -value.Exact);

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thValue operator +(El531thValue left, El531thValue right) =>
        Combine(left, right, left.Number + right.Number, (x, y) => x + y, left.IsTime && right.IsTime);

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thValue operator -(El531thValue left, El531thValue right) => left + -right;

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thValue operator *(El531thValue left, El531thValue right) =>
        Combine(left, right, left.Number * right.Number, (x, y) => x * y, left.IsTime != right.IsTime);

    /// <exception cref="ArithmeticException">The divisor is 0, or the result is 10^100 or more.</exception>
    public static El531thValue operator /(El531thValue left, El531thValue right) => Combine(
        left, right, left.Number / right.Number, (x, y) => y.Numerator.IsZero ? null : x / y,
        left.IsTime && !right.IsTime);

    /// <summary>yˣ</summary>
    public static El531thValue Power(El531thValue y, El531thValue x) =>
        Combine(y, x, El531thFunctions.Power(y.Number, x.Number), (number, exponent) => number.Power(exponent));

    /// <summary>ˣ√y</summary>
    public static El531thValue Root(El531thValue x, El531thValue y) => Combine(
        x, y, El531thFunctions.Root(x.Number, y.Number),
        (index, number) => index.Numerator.IsZero
            ? null
            : number.Power(Fraction.Create(index.Denominator, index.Numerator)));

    /// <summary>The sign r: numerator ÷ denominator, after a whole part if there is one.</summary>
    /// <exception cref="ArithmeticException">The denominator is 0, or the result is 10^100 or more.</exception>
    public static El531thValue CreateFraction(El531thValue? whole, El531thValue numerator, El531thValue denominator)
    {
        var fraction = numerator.ExactPart / denominator.ExactPart;
        if (whole is { } part)
        {
            fraction = part.ExactPart + fraction;
        }

        var hasTime = numerator.IsTime || denominator.IsTime || whole is { IsTime: true };
        if (hasTime)
        {
            var isTime = whole is null && !denominator.IsTime;
            return new(fraction.Number, isTime ? ValueForm.Time : ValueForm.Decimal);
        }

        return fraction.OrLost() is { } exact ? FromFraction(exact) : new(fraction.Number);
    }

    /// <summary>A number at the beginning of a calculation: only a whole one is exact.</summary>
    public El531thValue ToOperand() => Form == ValueForm.Decimal
        ? new(Number, ValueForm.Decimal, Fraction.FromNumber(Number) is { IsWhole: true } whole ? whole.OrLost() : null)
        : this;

    /// <summary>
    /// The end of a calculation: what is whole, too long for a fraction, or outside the range of the times becomes a
    /// decimal number.
    /// </summary>
    public El531thValue ToResult()
    {
        if (IsTime)
        {
            return Sexagesimal.IsInRange(Number) ? this : new(Number);
        }

        return !IsFraction ? new(Number) : FindForm(Form) ?? FindForm(ValueForm.MixedNumber)
            ?? FindForm(ValueForm.ImproperFraction) ?? new(Number);
    }

    public El531thValue Square() => Apply(El531thFunctions.Square(Number), Fraction.Create(2, 1));

    public El531thValue Cube() => Apply(El531thFunctions.Cube(Number), Fraction.Create(3, 1));

    public El531thValue Reciprocal() => Apply(El531thFunctions.Reciprocal(Number), Fraction.Create(-1, 1));

    public El531thValue SquareRoot() => Apply(El531thFunctions.SquareRoot(Number), Half);

    public El531thValue CubeRoot() => Apply(El531thFunctions.CubeRoot(Number), Third);

    /// <summary>ab/c after a result: from a fraction to the decimal number, and from there to a fraction if there is one.</summary>
    public El531thValue ExchangeFraction() => Form switch
    {
        ValueForm.Time => this,
        ValueForm.Decimal => FindForm(ValueForm.MixedNumber) ?? FindForm(ValueForm.ImproperFraction) ?? this,
        _ => new(Number),
    };

    /// <summary>d/c after a result: to the improper fraction, and from there to the mixed number.</summary>
    public El531thValue ExchangeImproperFraction() => Form switch
    {
        ValueForm.Time => this,
        ValueForm.ImproperFraction => FindForm(ValueForm.MixedNumber) ?? this,
        _ => FindForm(ValueForm.ImproperFraction) ?? this,
    };

    /// <summary>↔DEG, only with <see cref="HasOtherTimeForm"/>.</summary>
    public El531thValue ExchangeTime() => new(Number, IsTime ? ValueForm.Decimal : ValueForm.Time);

    /// <summary>The parts of a fraction from left to right, without its sign.</summary>
    public string FractionText
    {
        get
        {
            var fraction = Exact!.Value;
            var numerator = BigInteger.Abs(fraction.Numerator);
            if (Form == ValueForm.ImproperFraction || numerator < fraction.Denominator)
            {
                return $"{numerator}r{fraction.Denominator}";
            }

            var whole = BigInteger.DivRem(numerator, fraction.Denominator, out var rest);
            return $"{whole}r{rest}r{fraction.Denominator}";
        }
    }

    /// <summary>A part of a fraction counts as it stands, also a decimal number.</summary>
    private Fraction ExactPart => Exact ?? Fraction.FromNumber(Number);

    /// <summary>The number has no error from the steps before, because it is calculated from the fraction.</summary>
    private static El531thValue FromFraction(Fraction fraction) => new(fraction.Number, ValueForm.MixedNumber, fraction);

    /// <param name="number">The result as a decimal number.</param>
    private static El531thValue Combine(
        El531thValue left, El531thValue right, El531thNumber number, Func<Fraction, Fraction, Fraction?> calculate,
        bool isTime = false)
    {
        if (isTime)
        {
            return new(number, ValueForm.Time);
        }

        if (left.Exact is not { } x || right.Exact is not { } y || calculate(x, y)?.OrLost() is not { } exact)
        {
            return new(number);
        }

        return left.IsFraction || right.IsFraction ? FromFraction(exact) : new(number, ValueForm.Decimal, exact);
    }

    /// <summary>A function that is a power with this exponent.</summary>
    private El531thValue Apply(El531thNumber number, Fraction exponent) =>
        Combine(this, this, number, (x, _) => x.Power(exponent));

    /// <summary>This value as a fraction in this form; null if it is whole or does not fit into the display.</summary>
    private El531thValue? FindForm(ValueForm form)
    {
        if (Number.IsZero)
        {
            return null;
        }

        var exact = IsFraction ? Exact!.Value : Fraction.FindSimplest(Number);
        var value = new El531thValue(Number, form, exact);
        return exact.IsWhole || value.FractionText.Length > FractionPlaces ? null : value;
    }
}
