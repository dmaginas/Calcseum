namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// The tables of el531th-behaviour.md: "M [n]" is an example of the manual, "G p." a page of the guide. The upper line
/// follows from the display rules there.
/// </summary>
public class ManualTests
{
    /// <summary>REQ-07.</summary>
    [Theory]
    [InlineData("M SET UP, G p. 4", "100000÷3=[33'333.33333]{DEG} SETUP 0 0[33'333.33333]{FIX DEG} SETUP 1 2[33'333.33]{FIX DEG} SETUP 0 1[3.33 04]{SCI DEG} SETUP 0 2[33.33 03]{ENG DEG} SETUP 0 3[33'333.33333]{DEG}")]
    [InlineData("M SET UP, misprint corrected", "3÷1000=[0.003] SETUP 0 4[3. -03]{DEG} SETUP 0 3[0.003]")]
    [InlineData("M SET UP", "10000÷8.1=[1'234.567901] SETUP 0 0 SETUP 1 3[1'234.568] SETUP 0 1[1.235 03] SETUP 0 2[1.235 03]")]
    [InlineData("M SET UP by ◀ ▶ ENT", "100000÷3= SETUP ENT ENT[33'333.33333]{FIX DEG} SETUP ▶ ENT 2[33'333.33] SETUP ▶ ◀ ENT ▶ ENT[3.33 04]{SCI DEG} SETUP ENT ▶▶ ENT[33.33 03]{ENG DEG} SETUP ENT ▼ ENT[33'333.33333]{DEG}")]
    [InlineData("M SET UP by ◀ ▶ ENT", "3÷1000= SETUP ENT ▶▶▶▶ ENT[3. -03] SETUP ENT ▼ ▶ ◀ ENT[0.003]")]
    public void SetUp(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-06.</summary>
    [Fact]
    public void Playback() => Keys.Check(
        "M [1]",
        "3(5+2)=[3(5+2)=|21.] 3×5+2=[3×5+2=|17.] 3×5+3×2=[3×5+3×2=|21.]{DEG ▲}"
        + "2ndF{2ndF DEG ▲} ▲[3(5+2)=|21.]{DEG ▼} ▼[3×5+2=|17.]{DEG ▲ ▼} ▼[3×5+3×2=|21.] ▲[3×5+2=|17.]");

    /// <summary>REQ-03.</summary>
    [Theory]
    [InlineData("45+285÷3=[45+285÷3=|140.]")]
    [InlineData("(18+6)÷(15−8=[(18+6)÷(15−8→|3.428571429]")]
    [InlineData("42×+/−5+120=[42×-5+120=|-90.]")]
    [InlineData("42×5+/−+120=[42×-5+120=|-90.]")]
    [InlineData("5 Exp 3÷4 Exp +/−3=[5E03÷4E-03=|1'250'000.]")]
    public void Arithmetic(string steps) => Keys.Check("M [2]", steps);

    /// <summary>REQ-04.</summary>
    [Theory]
    [InlineData("34+57=[91.] 45=[45+K=|102.]")]
    [InlineData("79−59=[20.] 56=[56−K=|-3.]")]
    [InlineData("56÷8=[7.] 92=[92÷K=|11.5]")]
    [InlineData("68×25=[1'700.] 40=[K×40=|2'720.]")]
    public void ConstantCalculation(string steps) => Keys.Check("M [3]", steps);

    /// <summary>REQ-15, only with operations.</summary>
    [Fact]
    public void Chain() => Keys.Check("M [7]; ANS in the equation: own choice", "6+4=[10.] +5=[ANS+5=|15.]");

    /// <summary>REQ-02.</summary>
    [Fact]
    public void NumberUnderEntryIsOnlyInTheLowerLine() => Keys.Check(
        "G p. 5", "0.32[0.32] ÷[0.32÷_|0.] 1.6 Exp 19[0.32÷_|1.6 19] =[0.32÷1.6E19=|2. -20]");

    /// <summary>REQ-02. The example without its last factor π.</summary>
    [Fact]
    public void ExponentHasTwoDigitsInTheEquation() =>
        Keys.Check("G p. 8", "1.496 Exp 8[1.496 08] ×[1.496E08×_|0.] 2=[1.496E08×2=|299'200'000.]");

    /// <summary>REQ-01.</summary>
    [Fact]
    public void DisplayAfterTheStart() => Keys.Check("M Replacement Procedure", "[|0.]{DEG}");

    /// <summary>REQ-09.</summary>
    [Theory]
    [InlineData("M Errors: Error 2", "5÷0=[Error 2|]")]
    [InlineData("M Errors: Error 2", "9 Exp 99×10=[Error 2|]")]
    [InlineData("M Errors: Error 1; case: own choice", "2+)=[Error 1|]{DEG}")]
    public void Errors(string source, string steps) => Keys.Check(source, steps);
}
