namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-21: the arithmetic of complex values, their polar form, and the rows of a complex result (section Complex numbers and
/// Own choices of story 5 of ti30x-behaviour.md).
/// </summary>
public class ComplexNumberTests
{
    private static Value Complex(string real, string imaginary) => Value.Complex(Values.Parse(real), Values.Parse(imaginary));

    private static void AssertComplex(string real, string imaginary, Value actual)
    {
        Assert.True(actual.IsComplex);
        Values.AssertSame(Values.Parse(real), actual.Real);
        Values.AssertSame(Values.Parse(imaginary), actual.ImaginaryValue);
    }

    /// <summary>Own choice Real result: an imaginary part of 0 leaves a real value.</summary>
    [Fact]
    public void ZeroImaginaryPartIsReal()
    {
        var value = Complex("2", "0");

        Assert.False(value.IsComplex);
        Values.AssertSame(Values.Parse("2"), value);
    }

    /// <summary>p. 59: (1+2i)(3−i) is 5+5i, (1+2i)÷(1−i) is −1/2+3/2 i, i·i is −1.</summary>
    [Fact]
    public void PartsAreCalculatedExactly()
    {
        AssertComplex("4", "1", Arithmetic.Add(Complex("1", "2"), Complex("3", "-1")));
        AssertComplex("5", "5", Arithmetic.Multiply(Complex("1", "2"), Complex("3", "-1")));
        AssertComplex("-1/2", "3/2", Arithmetic.Divide(Complex("1", "2"), Complex("1", "-1")));
        Values.AssertSame(Values.Parse("-1"), Arithmetic.Multiply(Value.I, Value.I));
        AssertComplex("5", "6", Arithmetic.Conjugate(Complex("5", "-6")));
    }

    /// <summary>Own choice Exact parts: a part that cannot be exact makes the other one decimal too.</summary>
    [Fact]
    public void DecimalPartMakesBothDecimal()
    {
        var value = Arithmetic.Add(Values.Parse("1/3"), Arithmetic.Multiply(Values.Parse("0.5"), Value.I));

        Assert.True(value.Real.IsDecimal && value.ImaginaryValue.IsDecimal);
    }

    /// <summary>Own choice Division by 0: also a complex value divided by 0.</summary>
    [Fact]
    public void DivisionByZeroIsAnError() =>
        Values.AssertError(Ti30xError.DivisionByZero, () => Arithmetic.Divide(Complex("1", "1"), Values.Parse("0")));

    /// <summary>p. 60, 61: 5∠π/2 is 5i; |3+4i| is 5; its angle in RADIAN is 0.927295218.</summary>
    [Fact]
    public void PolarFormHasItsParts()
    {
        AssertComplex("0", "5", ComplexNumbers.Polar(Values.Parse("5"), Values.Parse("π/2"), AngleUnit.Radian));
        Values.AssertSame(Values.Parse("5"), ComplexNumbers.Abs(Complex("3", "4")));
        Assert.Equal("0.927295218", Ti30xResult.Choose(ComplexNumbers.Angle(Complex("3", "4"), AngleUnit.Radian), true, false).Shown.ToText());
        Values.AssertError(Ti30xError.Domain, () => ComplexNumbers.Polar(Values.Parse("-2"), Values.Parse("0"), AngleUnit.Degree));
    }

    /// <summary>Own choice Powers: a complex base takes only the exponents 2 and 3.</summary>
    [Fact]
    public void ComplexPowerTakesTwoOrThree()
    {
        AssertComplex("-2", "2", ComplexNumbers.Power(Complex("1", "1"), Values.Parse("3")));
        Values.AssertError(Ti30xError.InvalidDataType, () => ComplexNumbers.Power(Complex("1", "1"), Values.Parse("4")));
        Values.AssertError(Ti30xError.InvalidDataType, () => ComplexNumbers.RealOnly(Value.I));
    }

    /// <summary>Own choices Shown row and r∠θ: the rows of complex results.</summary>
    [Theory]
    [InlineData("0", "1", false, "i")]
    [InlineData("0", "-1", false, "⁻i")]
    [InlineData("2", "-1", false, "2-i")]
    [InlineData("-1/2", "3/2", false, "⁻{1/2}+{3/2}i")]
    [InlineData("1", "√2", false, "1+√{2}i")]
    [InlineData("3", "4", true, "5∠53.13010235")]
    public void ComplexResultHasItsRow(string real, string imaginary, bool isPolar, string row) =>
        Assert.Equal(row, Ti30xResult.Choose(Complex(real, imaginary), true, false, isPolar ? ComplexFormat.Polar : ComplexFormat.Rectangular, AngleUnit.Degree).Shown.ToText());

    /// <summary>Own choice Digits: ◂▸≈ turns both parts at once.</summary>
    [Fact]
    public void ToggleTurnsBothParts() =>
        Assert.Equal(
            "1.414213562+1.414213562i",
            Ti30xResult.Toggle(Ti30xResult.Choose(Complex("√2", "√2"), true, false)).Shown.ToText());

    /// <summary>The text of a value for a test message ends, also for a complex one.</summary>
    [Fact]
    public void ValueHasAText() => Assert.Contains("Imaginary = ImaginaryPart", Value.I.ToString(), StringComparison.Ordinal);
}
