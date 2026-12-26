namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-19. The sources are written as in <see cref="FractionTests"/>.</summary>
public class TimeTests
{
    /// <summary>The high stroke and the mark for minutes are different characters, so that the drawing can tell them apart.</summary>
    [Fact]
    public void MinutesHaveTheirOwnMark()
    {
        Assert.Equal("1°30′0\"", Keys.Check("Own choice: mark for minutes", "1D°M'S30=[1°30'0\"]").Display.Number);
        Assert.Equal("1'000.", Keys.Check("M [2]", "1000=[1'000.]").Display.Number);
    }

    /// <summary>Table [16], directly at the limits; 14 digits.</summary>
    [Theory]
    [InlineData(27_777_777_777_778, -22, true)]
    [InlineData(27_777_777_777_777, -22, false)]
    [InlineData(99_999_999_999_999, -10, true)]
    [InlineData(1, 4, false)]
    [InlineData(1, -99, false)]
    [InlineData(0, 0, true)]
    public void RangeIsExact(long significand, int power, bool isInRange)
    {
        Assert.Equal(isInRange, Sexagesimal.IsInRange(El531thNumber.Create(significand, power)));
        Assert.Equal(isInRange, Sexagesimal.IsInRange(El531thNumber.Create(-significand, power)));
    }
}
