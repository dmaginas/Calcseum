namespace Calcseum.SharpEl531th.Tests;

/// <summary>Priorities, digits, limits, and errors. "M" and "own choice" as in <see cref="EntryTests"/>.</summary>
public class CalculationTests
{
    /// <summary>REQ-09. Each open parenthesis is a pending operation.</summary>
    [Fact]
    public void TwentyFourPendingOperationsGiveAResult()
    {
        const string source = "M Error 3; count and place: own choice";
        Keys.Check(source, new string('(', 24) + "7=[7.]");
        Keys.Check(source, new string('(', 25) + "7=[Error 3|] ◀[←(((((((((((_(→|0.]");
        Keys.Check(source, "1+2×" + new string('(', 22) + "7=[15.]");
        Keys.Check(source, "1+2×" + new string('(', 23) + "7=[Error 3|]");
        Keys.Check(source, new string('(', 23) + "1+(2=[Error 3|]");
        Keys.Check(source, new string('(', 23) + "1+2×3=[7.]");
        Keys.Check(source, new string('(', 24) + "1+2×3=[Error 3|] ◀[←((((((((((1_+→|0.]");
    }

    /// <summary>REQ-09.</summary>
    [Fact]
    public void TenPendingNumbersGiveAResult()
    {
        const string source = "M Error 3; count and place: own choice";
        var ten = string.Concat(Enumerable.Repeat("1+(", 10));
        Keys.Check(source, ten + "1=[11.]");
        Keys.Check(source, ten + "1+2=[13.]");
        Keys.Check(source, ten + "1+2×3=[Error 3|] ◀[←(1+(1+(1+(1_+→|0.]");
        Keys.Check(source, ten + "1+(1=[Error 3|] ◀[←(1+(1+(1+(1_+→|0.]");
        Keys.Check(source, string.Concat(Enumerable.Repeat("(1+1)+", 20)) + "1=[41.]"); // Finished ones do not count.
    }

    /// <summary>The same rounding as in the display tests, at the limits of the number itself.</summary>
    [Fact]
    public void NumberKeepsItsLimits()
    {
        Assert.Equal(66_666_666_666_667, (El531thNumber.Create(2, 0) / El531thNumber.Create(3, 0)).Mantissa); // Own choice
        Assert.Equal(-El531thNumber.Create(5, -20), El531thNumber.Create(-5, -20));
        Assert.False((-El531thNumber.Zero).IsNegative);
        Assert.Equal(El531thNumber.Zero, El531thNumber.Create(9, -100)); // M: range
        Assert.Equal(-99, El531thNumber.Create(1, -99).Exponent);
        Assert.Throws<OverflowException>(() => El531thNumber.Create(1, 100)); // M: Error 2
        Assert.Throws<DivideByZeroException>(() => El531thNumber.Create(1, 0) / El531thNumber.Zero); // M: Error 2
    }
}
