namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-19. The sources are written as in <see cref="FractionTests"/>.</summary>
public class TimeTests
{
    /// <summary>Table [10].</summary>
    [Theory]
    [InlineData("M [10]", "12D°M'S39D°M'S18.05[12°39'18.05\"] ↔DEG[12°39°18.05°→|12.65501389]")]
    [InlineData("M [10]", "123.678↔DEG[123.678=|123°40'40.8\"]")]
    [InlineData("M [10]", "3D°M'S30D°M'S45+6D°M'S45D°M'S36=[3°30°45°+6°4→|10°16'21\"]")]
    [InlineData("M [10]", "1234D°M'S56D°M'S12+0D°M'S0D°M'S34.567=[1234°56'47\"]")]
    [InlineData("M [10]", "3D°M'S45−1.69=[2.06] ↔DEG[3°45°−1.69=|2°3'36\"]")]
    [InlineData("M [10]", "sin62D°M'S12D°M'S24=[sin62°12°24°→|0.884635235]")]
    [InlineData("G p. 18", "24D°M'S28D°M'S35[24°28'35\"] ↔DEG[24°28°35°=|24.47638889] ↔DEG[24°28°35°=|24°28'35\"]")]
    public void Examples(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: kinds of calculation", "3D°M'S45−1=[2.75] 1+3D°M'S45=[4.75] 3D°M'S45−1D°M'S15=[2°30'0\"] 1D°M'S15−3D°M'S45=[-2°30'0\"]")]
    [InlineData("Own choice: kinds of calculation", "3D°M'S30×1.5=[3°30°×1.5=|5°15'0\"] 1.5×3D°M'S30=[5°15'0\"] 3D°M'S30÷2=[1°45'0\"] 2(3D°M'S30)=[7°0'0\"]")]
    [InlineData("Own choice: kinds of calculation", "3D°M'S30÷1D°M'S45=[2.] 7÷3D°M'S30=[2.] 2D°M'S0×3D°M'S0=[6.] 2D°M'S30x²=[6.25] 2D°M'S30x⁻¹=[0.4] 200×1D°M'S30%[3.]")]
    [InlineData("Own choice: kinds of calculation", "+/−(3D°M'S30)=[-3°30'0\"] 1ab/c2×3D°M'S30=[1°45'0\"] 3D°M'S30+1ab/c2=[4.] 3ab/c(1D°M'S30)=[2.] 1ab/c(1D°M'S30)ab/c2=[1.75]")]
    [InlineData("Own choice: large parts", "0D°M'S0D°M'S1500=[0°25'0\"] 1D°M'S90=[2°30'0\"] 0D°M'S0D°M'S3600=[1°0'0\"]")]
    [InlineData("Own choice: carry", "1÷3=↔DEG[0°20'0\"] ON/C 2÷3=↔DEG[0°40'0\"] ON/C 59.99999999÷60=↔DEG[1°0'0\"]")]
    [InlineData("Own choice: carry", "9999.999999↔DEG[9999°59'59\"] MDF +0=[9'999.999722] ON/C +/−9999.999999↔DEG[-9999°59'59\"] 9999.99↔DEG[9999°59'24\"]")]
    [InlineData("Own choice: places", "1.23456789↔DEG[1°14'4.4444\"] 12.3456789↔DEG[12°20'44.44\"] 123.456789↔DEG[123°27'24.4\"] 1234.56789↔DEG[1234°34'4.4\"]")]
    [InlineData("Own choice: ranges, calculated", "9999D°M'S59+0D°M'S1=[10'000.] 9000D°M'S0×2=[18'000.] 9000D°M'S0×2−9000D°M'S0=[9000°0'0\"] 0D°M'S0D°M'S0.0001÷100=[2.777777778 -10]")]
    [InlineData("Own choice: ranges, 0", "0D°M'S0=[0°0'0\"] 1D°M'S30−1D°M'S30=[0°0'0\"] 1D°M'S30×0=[0°0'0\"] ↔DEG[0.] ↔DEG[0°0'0\"]")]
    [InlineData("Own choice: constant", "1D°M'S30+1D°M'S30=[3°0'0\"] 2D°M'S0=[2°0°+K=|3°30'0\"] 1=[1+K=|2.5] 3D°M'S30×2= 3=[K×3=|10°30'0\"]")]
    [InlineData("Own choice: DRG▶ and coordinates", "180D°M'S0 DRG▶[180°0°▶RAD|3.141592654] 3D°M'S0,4D°M'S0→rθ[5.]")]
    public void Calculating(string source, string steps) => Keys.Check(source, steps);

    /// <summary>Table [16]: 0°0'0.00001" ≤ |x| &lt; 10000°. That 0 is allowed is an own choice.</summary>
    [Theory]
    [InlineData("10000D°M'S0=[Error 2|] ◀[_10000°0°|0.]")]
    [InlineData("1+10000D°M'S=[Error 2|] ◀[1+_10000°|0.]")]
    [InlineData("9999D°M'S59D°M'S59=[9999°59'59\"] 9999D°M'S59D°M'S60=[Error 2|]")]
    [InlineData("9999D°M'S=[9999°0'0\"]")]
    [InlineData("0D°M'S0D°M'S0.00001=[0°0'0.00001\"] ↔DEG[0.000000002] ↔DEG[0°0'0.00001\"]")]
    [InlineData("0D°M'S0D°M'S0.00001=◀◀◀ 0=[Error 2|] ◀[_0°0°0.000001→|0.]")]
    [InlineData("10000↔DEG[Error 2|] ◀[10000_|0.] ON/C +/−10000↔DEG[Error 2|]")]
    [InlineData("10000=↔DEG[Error 2|] ◀[10000_|0.]")]
    [InlineData("0.00001÷3600=↔DEG[0°0'0.00001\"] +/−0.00001÷3600=↔DEG[-0°0'0.00001\"]")]
    [InlineData("0.0000099999÷3600=[0.000000002] ↔DEG[Error 2|] ON/C 0.0000099999÷3600↔DEG[Error 2|]")]
    [InlineData("0↔DEG[0°0'0\"] ON/C 0=↔DEG[0°0'0\"]")]
    public void Range(string steps) => Keys.Check("M [16]; 0 and places of the error: own choice", steps);

    [Theory]
    [InlineData("Own choice: entry of a time", "24[24.] D°M'S[24°] D°M'S[24°] 28[24°28'] D°M'S[24°28'] 35[24°28'35\"] D°M'S[24°28'35\"] +[24°28°35°+_|0.]")]
    [InlineData("Own choice: entry of a time", "D°M'S[|0.] +/−D°M'S[-0.] 1.5D°M'S[-1.5] ON/C 1.D°M'S[1.] ON/C 1 Exp 2D°M'S[1. 02]")]
    [InlineData("Own choice: entry of a time", "1234D°M'S56D°M'S789[1234°56'78\"] .[1234°56'78.\"] 5[1234°56'78.\"] Exp[1234°56'78.\"]")]
    [InlineData("Own choice: entry of a time", "123456789D°M'S[123'456'789.] ON/C 12345678D°M'S[12345678°] 1[12345678°] .[12345678°] =[Error 2|]")]
    [InlineData("Own choice: entry of a time", "1D°M'S.5[1°0.5'] D°M'S[1°0.5'] =[1°0.5=|1°0'30\"] 1D°M'S5D°M'S.25=[1°5°0.25°=|1°5'0.25\"]")]
    [InlineData("Own choice: leading zeros", "01D°M'S05[1°5'] ON/C 0D°M'S00[0°0']")]
    [InlineData("Own choice: the seconds, or minutes and seconds, may be left out", "3D°M'S=[3°=|3°0'0\"] 3D°M'S45=[3°45°=|3°45'0\"]")]
    [InlineData("Own choice: +/−", "3D°M'S45+/−[-3°45'] =[-3°45°=|-3°45'0\"]")]
    [InlineData("Own choice: DEL and cursor", "1D°M'S2D°M'S3 DEL[1°2'] DEL[1°2'] DEL[1°] DEL[1.] D°M'S2◀[1°2_°|0.] ◀◀[1_°2°|0.]")]
    [InlineData("Own choice: edited times", "3D°M'S45=◀6[3°45°6_|0.] =[3°45'6\"] ◀D°M'S[3°45°6°_|0.] =[3°45'6\"] ◀ 7=[Error 1|] ◀[3°45°6°_7|0.]")]
    [InlineData("Own choice: edited times", "3D°M'S45=DEL[3°45_|0.] =[3°45=|3°45'0\"] ◀.5=[3°45.5=|3°45'30\"] ◀D°M'S=[Error 1|] ◀[3°45.5_°|0.]")]
    [InlineData("Own choice: edited times", "1.5=◀D°M'S[1.5°_|0.] =[Error 1|] ◀[1.5_°|0.] ON/C 1 Exp 2=◀D°M'S=[Error 1|] ◀[1E02_°|0.]")]
    [InlineData("Own choice: edited times", "3=◀D°M'S D°M'S[3°_|0.] ON/C (3)D°M'S[(3)_|0.] 3+D°M'S[(3)3+_|0.]")]
    [InlineData("Own choice: edited times", "3×5=D°M'S[3×5=|15.] ON/C ▲D°M'S[3×5°_|0.] =[15°0'0\"] ON/C RCL A D°M'S[A=|0.]")]
    public void Entering(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: ↔DEG during an entry", "34+57= 45↔DEG[45=|45°0'0\"] 45=[45+K=|102.]")]
    [InlineData("Own choice: ↔DEG during an entry", "34+57= 1×2↔DEG[2°0'0\"] 45=[45+K=|102.]")]
    [InlineData("Own choice: ↔DEG during an entry", "1÷4↔DEG[1÷4=|0°15'0\"]{DEG} ON/C▲[1÷4=|0.25] ↔DEG[0°15'0\"]")]
    [InlineData("Own choice: ↔DEG during an entry", "1.5= ON/C ↔DEG[ANS=|1°30'0\"] ON/C▲[|0.] 1+2= ON/C 4 STO A ALPHA A÷8↔DEG[A÷8=|0°30'0\"] ON/C▲[|0.]")]
    [InlineData("Own choice: ↔DEG during an entry", "9= 10000↔DEG[Error 2|] ON/C +0=[9.] 1÷0↔DEG[Error 2|] ◀[1_÷0|0.] ON/C (↔DEG[Error 1|]")]
    [InlineData("Own choice: ab/c, d/c, and ↔DEG", "1D°M'S30= ab/c[1°30'0\"] d/c[1°30'0\"] ON/C 1ab/c2=↔DEG[0°30'0\"] ↔DEG[0.5]")]
    [InlineData("Own choice: going on", "1.5=↔DEG +1D°M'S0=[ANS+1°0°=|2°30'0\"] ON/C 1D°M'S30=↔DEG +1D°M'S0=[2.5] ON/C 1D°M'S0D°M'S1=↔DEG ×3600=[3'601.]")]
    [InlineData("Own choice: memories", "3D°M'S45 M+[3°45°M+|3°45'0\"] 1D°M'S15 M+[1°15'0\"] RCL M[M=|5°0'0\"] ↔DEG[M=|5.] RCL M[5°0'0\"] 1 M+ RCL M[6.]")]
    [InlineData("Own choice: memories", "3D°M'S45 M− RCL M[-3°45'0\"] 3D°M'S45 M+ RCL M[0°0'0\"] 5 M+ RCL M[5.]")]
    [InlineData("Own choice: memories", "3D°M'S45 STO A 7= RCL A[A=|3°45'0\"] ↔DEG[3.75] ×2=[A×2=|7°30'0\"] 9999D°M'S STO B ALPHA B+ALPHA B=[19'998.]")]
    [InlineData("Own choice: playback", "3D°M'S45= ↔DEG 1+1= ▲[3°45°=|3°45'0\"] ↔DEG[3.75] ▼▲[3°45'0\"] ON/C +1=[3.]")]
    [InlineData("Own choice: MDF", "1234.56789↔DEG[1234°34'4.4\"] MDF[1234°34'4.4\"] ↔DEG[1'234.567889] ON/C +/−1.23456789=↔DEG MDF ↔DEG[-1.234567889]")]
    [InlineData("Own choice: FIX, SCI, and ENG", "SETUP 1 1 SETUP 0 0 3D°M'S45.25=[3°45'15\"] SETUP 0 1[3°45'15\"] SETUP 0 2[3°45'15\"] ↔DEG[3.8 00]")]
    public void Converting(string source, string steps) => Keys.Check(source, steps);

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
