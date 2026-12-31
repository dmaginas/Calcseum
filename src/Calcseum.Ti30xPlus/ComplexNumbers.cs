namespace Calcseum.Ti30xPlus;

/// <summary>
/// The operations that only complex numbers have (section Complex numbers and Own choices of story 5): the polar form ∠,
/// the absolute value, the argument, and the powers with the exponent 2 or 3. Each part keeps the exact rules of a real
/// value, through <see cref="Arithmetic"/> and the coordinates of <see cref="Trigonometry"/>.
/// </summary>
internal static class ComplexNumbers
{
    /// <summary>r∠θ = r·cos θ + r·sin θ·i, with θ in the set unit (p. 60); exact where the sine and cosine are.</summary>
    /// <exception cref="Ti30xException">Domain for a negative absolute value (own choice), or Overflow.</exception>
    public static Value Polar(Value radius, Value angle, AngleUnit unit)
    {
        if (Trigonometry.Approximate(radius).Sign < 0)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        return Value.Complex(
            Trigonometry.Evaluate(AngleFunction.PolarToX, [radius, angle], unit),
            Trigonometry.Evaluate(AngleFunction.PolarToY, [radius, angle], unit));
    }

    /// <summary>√(a² + b²), exact where the root is: abs(3+4i) is 5 (p. 60).</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Abs(Value value) =>
        Trigonometry.Evaluate(AngleFunction.RectangularToR, [value.Real, value.ImaginaryValue], AngleUnit.Radian);

    /// <summary>The argument in the set unit, above −π and up to π, or the same in degrees and gradians (own choice); 0 for 0.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Angle(Value value, AngleUnit unit) =>
        Trigonometry.Evaluate(AngleFunction.RectangularToTheta, [value.Real, value.ImaginaryValue], unit);

    /// <summary>A power of a complex value, which takes only the exponent 2 or 3 (own choice), multiplied out.</summary>
    /// <exception cref="Ti30xException">Invalid data type for any other exponent or a complex one, or Overflow.</exception>
    public static Value Power(Value @base, Value exponent)
    {
        if (exponent.IsComplex || exponent.Form is not null || (exponent.Number != Rational.FromInteger(2) && exponent.Number != Rational.FromInteger(3)))
        {
            throw new Ti30xException(Ti30xError.InvalidDataType);
        }

        var square = Arithmetic.Multiply(@base, @base);
        return exponent.Number == Rational.FromInteger(2) ? square : Arithmetic.Multiply(square, @base);
    }

    /// <summary>The value itself if it is real.</summary>
    /// <exception cref="Ti30xException">Invalid data type for a complex value (p. 64).</exception>
    public static Value RealOnly(Value value) =>
        value.IsComplex ? throw new Ti30xException(Ti30xError.InvalidDataType) : value;
}
