namespace Calcseum.SharpEl531th.Tests;

/// <summary>Priorities, digits, limits, and errors. "M" and "own choice" as in <see cref="EntryTests"/>.</summary>
public class CalculationTests
{
    /// <summary>REQ-03.</summary>
    [Theory]
    [InlineData("Own choice: implied multiplication", "6÷2(1+2)=[1.]")]
    [InlineData("Own choice: implied multiplication", "(1+2)(3+4)=[21.] ON/C (1+2)3=[9.] ON/C 18÷(1+2)3=[2.] ON/C 2(3)(4)=[24.]")]
    [InlineData("M Priority: equal levels from left to right", "10−4−3=[3.] 100÷10÷5=[2.] 100÷10×5=[50.]")]
    [InlineData("M Priority: × before +", "1+2×3−4÷2=[5.] 2×3+4×5=[26.]")]
    [InlineData("M Priority: parentheses", "2×(3+4)×5=[70.] ((2+3)×(4+5))=[45.] 20−(3−(4−5))=[16.]")]
    [InlineData("M: ) before = may be left out", "2×(3+(4×5=[46.]")]
    [InlineData("Own choice: +/− before a parenthesis or ANS", "2−+/−(3+4)=[9.] +/−(2)(3)=[-6.] +1= DEL DEL ◀◀◀ +/−[-_ANS|0.] =[5.]")]
    public void Priorities(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-08.</summary>
    [Theory]
    [InlineData("M [2], digits of the result", "24÷7=[3.428571429]")]
    [InlineData("M: below 1 the rest is cut off", "1÷6=[0.166666666] 1÷60=[0.016666666]")]
    [InlineData("M: below 1 the rest is cut off", "0.123456789+0.0000000009=[0.123456789]")]
    [InlineData("Own choice: first rounded to 10 digits", "1÷3×3=[1.] −1=[-1. -14]")]
    [InlineData("Own choice: the 14th digit is rounded", "2÷3=[0.666666666] −0.666666666=[6.6667 -10]")]
    [InlineData("M: 14 digits", "1+1 Exp +/−13=[1.] −1=[1. -13] 1+1 Exp +/−14=−1=[0.]")]
    [InlineData("M: 14 digits", "9999999999×9999999999=[9.999999998 19]")]
    public void Precision(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-07.</summary>
    [Theory]
    [InlineData("M: limits of NORM1", "1÷1000000000=[0.000000001] ÷10=[1. -10] 9999999999=ON/C 9999999999+0=[9'999'999'999.] +1=[1. 10]")]
    [InlineData("M: limits of NORM2", "SETUP 0 4 1÷100=[0.01] ON/C 0.99÷100=[9.9 -03] ON/C 9999999999+0=[9'999'999'999.] +1=[1. 10]")]
    [InlineData("M: FIX, SCI, ENG round", "SETUP 0 0 SETUP 1 1 5÷9=[0.6] ×9=[5.0]")]
    [InlineData("M: FIX, SCI, ENG round", "SETUP 0 0 SETUP 1 2 0.995+0=[1.00] 99.995+0=[100.00] 0.004+0=[0.00] +/−0.005+0=[-0.01] 0.00004+0=[0.00]")]
    [InlineData("Own choice: no minus sign for zero in FIX", "SETUP 0 0 SETUP 1 2 +/−0.004+0=[0.00]")]
    [InlineData("Own choice: zero in SCI and ENG", "SETUP 0 1 SETUP 1 2 0+0=[0.00 00] SETUP 0 2[0.00 00] SETUP 1 1[0.0 00]")]
    [InlineData("Own choice: TAB 9 after RESET", "SETUP 0 0 5+0=[5.000000000] 50+0=[50.00000000] 9.999999999+9 Exp +/−10=[10.00000000] 1234567890+0=[1'234'567'890.]")]
    [InlineData("Own choice: too large for FIX", "SETUP 0 0 SETUP 1 2 9999999999.6+0=[9'999'999'999.] 9999999999+0.6=[1.00 10] 12 Exp 20+0=[1.20 21]")]
    [InlineData("M: FIX, SCI, ENG round", "SETUP 0 1 SETUP 1 2 9.996+0=[1.00 01] 1÷800=[1.25 -03] SETUP 1 0[1. -03]")]
    [InlineData("M: FIX, SCI, ENG round", "SETUP 0 2 SETUP 1 1 999.96+0=[1.0 03] 99.96+0=[100.0 00] 1÷800=[1.3 -03] 1÷80=[12.5 -03] 1÷8=[125.0 -03]")]
    [InlineData("Own choice: TAB 9 after RESET", "SETUP 0 2 12345+0=[12.34500000 03] SETUP 0 1[1.234500000 04]")]
    public void Notations(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("M: range", "1 Exp +/−99+0=[1. -99] ÷2=[0.] 9.999999999 Exp 99+0=[9.999999999 99]")]
    [InlineData("Own choice: above the largest number of the display", "1 Exp 99−1 Exp 86=×9.999999999=[9.999999999 99] 9.999999999 Exp 99+9.999 Exp 89=[9.999999999 99] SETUP 0 1 SETUP 1 2[9.99 99] SETUP 0 2[9.99 99]")]
    public void Range(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-09 and REQ-10. The place is an own choice: the operation, or the first character that does not fit.</summary>
    [Theory]
    [InlineData("1+5÷0=[Error 2|] ◀[1+5_÷0|0.]")]
    [InlineData("1+5÷0=[Error 2|] ▶[1+5_÷0|0.] ▶ DEL 2=[3.5]")]
    [InlineData("1+5÷0= ON/C[|0.] ◀[|0.]")]
    [InlineData("9 Exp 99×10=[Error 2|] ◀[9E99_×10|0.]")]
    [InlineData("1+90 Exp 99=[Error 2|] ◀[1+_90E99|0.]")]
    [InlineData("5 Exp 99(2)=[Error 2|] ◀[5E99_(2)|0.]")]
    [InlineData("2+)=[Error 1|] ◀[2+_)|0.]")]
    [InlineData("2+=[Error 1|] ◀[2+_|0.]")]
    [InlineData("2)+3=[Error 1|] ◀[2_)+3|0.]")]
    [InlineData("()=[Error 1|] ◀[(_)|0.]")]
    [InlineData("(×2=[Error 1|] ◀[(_×2|0.]")]
    [InlineData("5×+/−=[Error 1|] ◀[5×-_|0.]")]
    [InlineData("1.2+3=▶ Exp[E_1.2+3|0.] =[Error 1|] ◀[_E1.2+3|0.]")]
    [InlineData("1.2=▶ .[._1.2|0.] =[Error 1|] ◀[.1_.2|0.]")]
    [InlineData("12=▶▶ +/−[1-_2|0.] =[Error 1|] ◀[1_-2|0.]")]
    [InlineData("1+2=▶▶ Exp[1E_+2|0.] =[Error 1|] ◀[1E_+2|0.]")]
    [InlineData("1.+2=▶ DEL =[Error 1|] ◀[._+2|0.]")]
    [InlineData("1 Exp 23=▶▶▶ 4[1E4_23|0.] =[Error 2|] ◀[_1E423|0.]")]
    public void ErrorHasItsPlace(string steps) => Keys.Check("M Errors; case and place: own choice", steps);

    /// <summary>An edited exponent can be longer than two digits; it counts as it stands.</summary>
    [Fact]
    public void LongExponentOfAnEditedNumber()
    {
        const string source = "Own choice: numbers in the equation count as they stand";
        Keys.Check(source, "1 Exp +/−23=▶▶▶▶ 4[1E-4_23|0.] =[0.]");
        Keys.Check(source, "0 Exp 23=▶▶▶ 4=[0E423=|0.]");
        Keys.Check(source, "1 Exp 23=▶▶▶ 99999999999999999999=[Error 2|]");
    }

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
