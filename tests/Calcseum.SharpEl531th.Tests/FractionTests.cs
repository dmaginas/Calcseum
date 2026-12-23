namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// REQ-18. "M [n]" is an example of the manual, "G p." a page of the guide, and "own choice" a case of the section Own
/// choices for story 3 in el531th-behaviour.md.
/// </summary>
public class FractionTests
{
    /// <summary>Table [8]. The decimal point at the end of a fraction is an own choice from the guide.</summary>
    [Theory]
    [InlineData("M [8]", "3ab/c1ab/c2+4ab/c3=[3r1r2+4r3=|4r5r6.] ab/c[3r1r2+4r3=|4.833333333] d/c[3r1r2+4r3=|29r6.]")]
    [InlineData("M [8]", "10ˣ2ab/c3=[10^2r3=|4.641588834]")]
    [InlineData("M [8]", "7ab/c5yˣ5=[7r5^5=|16807r3125.]")]
    [InlineData("M [8]", "1ab/c8yˣ1ab/c3=[1r8^1r3=|1r2.]")]
    [InlineData("M [8]", "√64ab/c225=[√64r225=|8r15.]")]
    [InlineData("M [8]", "(2yˣ3)ab/c(3yˣ4)=[(2^3)r(3^4)=|8r81.]")]
    [InlineData("M [8]", "1.2ab/c2.3=[1.2r2.3=|12r23.]")]
    [InlineData("M [8]", "1D°M'S2D°M'S3ab/c2=[1°2°3°r2=|0°31'1.5\"]")]
    [InlineData("M [8]", "1 Exp 3ab/c2 Exp 3=[1E03r2E03=|1r2.]")]
    [InlineData("M [8]", "7 STO A[7.] 4ab/c ALPHA A=[4rA=|4r7.]")]
    [InlineData("M [8]", "1.25+2ab/c5=[1.25+2r5=|1.65] ab/c[1.25+2r5=|1r13r20.]")]
    [InlineData("M [8]", "1.65=[1.65] ab/c[1r13r20.] d/c[33r20.] ab/c[1.65]")]
    [InlineData("G p. 19", "3ab/c1ab/c2[3r1r2.] +5ab/c7=[3r1r2+5r7=|4r3r14.] ab/c[3r1r2+5r7=|4.214285714] ab/c[3r1r2+5r7=|4r3r14.] d/c[3r1r2+5r7=|59r14.] d/c[3r1r2+5r7=|4r3r14.]")]
    public void Examples(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: places", "7ab/c5yˣ5= d/c[16807r3125.] ab/c[5.37824] ab/c[16807r3125.] ab/c d/c[16807r3125.]")]
    [InlineData("Own choice: places", "99ab/c1ab/c100+0=[99r1r100.] d/c[9901r100.] ON/C 999ab/c1ab/c999+0=[999r1r999.] d/c[998002r999.] ON/C 999ab/c1ab/c9999+0=[999r1r9999.] d/c[999r1r9999.] ab/c[999.0001] d/c[999.0001] ab/c[999r1r9999.]")]
    [InlineData("Own choice: places", "1ab/c99999+0=[1r99999.] 1ab/c99999÷10=[1r999990.] 1ab/c999999÷1000=[0.000000001] ab/c[0.000000001]")]
    [InlineData("Own choice: large fractions", "1ab/c99999999×1ab/c99999999=[1.00000002 -16]")]
    [InlineData("Own choice: large fractions", "1ab/c99999×1ab/c99999=[1.00002 -10] ON/C 1ab/c99999999÷1000×1000=[0.00000001]")]
    [InlineData("Own choice: large fractions", "1ab/c99999×1ab/c99999×99999=[1r99999.]")]
    [InlineData("Own choice: large fractions", "(1ab/c2)yˣ33×2yˣ33=[1.] (1ab/c2)yˣ34×2yˣ34=[1.] ab/c[1.] (1ab/c2)yˣ34×2yˣ33=[0.5]")]
    [InlineData("Own choice: result as a fraction", "2×3+1ab/c2=[2×3+1r2=|6r1r2.] 2 Exp 3+1ab/c2=[2000r1r2.] 1÷3+1ab/c3=[2r3.]")]
    [InlineData("Own choice: result as a fraction", "1÷3×3+1ab/c2=[1r1r2.] 1ab/c3×3−1=[0.] 1ab/c2−2ab/c3=[-1r6.] 1ab/c2÷1ab/c3=[1r1r2.] 1ab/c2(3)=[1r1r2.]")]
    [InlineData("Own choice: result as a fraction", "2ab/c3x²=[2r3²=|4r9.] 2ab/c3x³=[8r27.] 2ab/c3x⁻¹=[1r1r2.] ³√8ab/c27=[2r3.] 3ˣ√8ab/c27=[2r3.] 4ab/c9yˣ+/−3ab/c2=[4r9^-3r2=|3r3r8.]")]
    [InlineData("Own choice: result as a fraction", "(+/−8ab/c27)yˣ1ab/c3=[-2r3.] (+/−1ab/c2)yˣ3=[-1r8.] 2yˣ1ab/c2=[1.414213562] √2ab/c3=[0.81649658] 1ab/c2yˣ0=[1.]")]
    [InlineData("Own choice: result as a fraction", "0.5+1ab/c2=[1.] 0.5+1ab/c4=[0.75] 0.5+0.5+1ab/c2=[1.5] π+1ab/c2=[3.641592654] sin90+1ab/c2=[1.5] 3n!+1ab/c2=[6.5]")]
    [InlineData("Own choice: result as a fraction", "1ab/c2×50%[0.25] 5nCr2+1ab/c2=[10.5] ln(1ab/c2)=[-0.69314718]")]
    [InlineData("Own choice: parts of a fraction", "1.5 STO A ALPHA Aab/c2=[Ar2=|3r4.] (1.5+1)ab/c2=[1r1r4.] (sin30)ab/c2=[1r4.] πab/c2=[πr2=|1.570796327] 1ab/cπ=[0.318309886]")]
    [InlineData("Own choice: lowest terms", "1ab/c2+1ab/c2=[1.] ON/C 6ab/c4=[1r1r2.] 6ab/c3=[2.] 0ab/c5=[0.]")]
    [InlineData("Own choice: constant", "1ab/c2+1ab/c2=[1.] 2ab/c4=[2r4+K=|1.] ON/C 2ab/c4=[2r4=|1r2.]")]
    [InlineData("Own choice: constant", "3×1ab/c2= 1ab/c3=[K×1r3=|1.] 2−1ab/c2=[1r1r2.] 1=[1−K=|1r2.]")]
    [InlineData("Own choice: constant", "1ab/c2+1÷3=[1r2+1÷3=|5r6.] 1ab/c2=[1r2+K=|5r6.]")]
    [InlineData("Own choice: constant", "1÷3×1ab/c2=[1÷3×1r2=|1r6.] 1ab/c2=[K×1r2=|1r6.]")]
    [InlineData("Own choice: mixed numbers", "+/−3ab/c1ab/c2=[-3r1r2=|-3r1r2.] ab/c[-3.5] d/c[-7r2.] 1ab/c7ab/c2=[4r1r2.] (+/−3)ab/c1ab/c2=[-2r1r2.]")]
    [InlineData("M Priority: fractions first", "2ab/c3yˣ2=[4r9.] 1ab/c2×4=[2.] 6÷1ab/c2=[12.] 2yˣ1ab/c1=[2.]")]
    [InlineData("M Priority: fractions first", "4 STO A 2ALPHA Aab/c3=[2Ar3=|2r2r3.] 1ab/c2ALPHA A=[1r2A=|2.] 1ab/c2 1=ON/C 1ab/c1ab/c2ALPHA A=[6.]")]
    [InlineData("M Errors: Error 2; place: own choice", "1ab/c0=[Error 2|] ◀[1_r0|0.] ON/C 3ab/c1ab/c0=[Error 2|] ◀[3r1_r0|0.]")]
    [InlineData("M Errors: Error 2; place: own choice", "9 Exp 99ab/c1 Exp +/−9=[Error 2|] ◀[9E99_r1E-09|0.]")]
    public void Calculating(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: entry of a fraction", "1[1.] ab/c[1r.] 2[1r2.] ab/c[1r2r.] ab/c[1r2r.] 3[1r2r3.] ab/c[1r2r3.] D°M'S[1r2r3.]")]
    [InlineData("Own choice: entry of a fraction", "12345678ab/c[12345678r.] 9[12345678r9.] 1ab/c[12345678r9.] ON/C 1234567890ab/c[1'234'567'890.] ON/C 123456789ab/c[123456789r.] 1[123456789r.]")]
    [InlineData("Own choice: entry of a fraction", "1.2ab/c[1.2r_|0.] 2.3[1.2r_|2.3] ab/c[1.2r2.3r_|0.] 5[1.2r2.3r_|5.] ab/c[1.2r2.3r_|5.] =[1r33r50.]")]
    [InlineData("Own choice: entry of a fraction", "1.2ab/c5ab/c[1.2r5r_|0.] 2=[3r7r10.]")]
    [InlineData("Own choice: entry of a fraction", "1 Exp 3ab/c[1E03r_|0.] ON/C 3D°M'S45ab/c[3°45°r_|0.]")]
    [InlineData("Own choice: entry of a fraction", "3ab/c1.[3r_|1.] 5[3r_|1.5] ab/c2=[3r1.5r2=|3r3r4.] 3ab/c.5=[3r0.5=|6.] 3ab/c2 Exp[3r_|2. 00] 1=[3r20.]")]
    [InlineData("Own choice: entry of a fraction", "+/−3ab/c1ab/c2.[-3r1r_|2.] =[-3r1r2.=|-3r1r2.]")]
    [InlineData("Own choice: leading zeros", "0ab/c05[0r5.]")]
    [InlineData("Own choice: +/−", "3ab/c1+/−[-3r1.] ab/c2[-3r1r2.] +/−[3r1r2.]")]
    [InlineData("Own choice: ab/c in the equation", "ab/c[|0.] d/c[|0.] 2+ab/c[2+_|0.] ON/C 5x²ab/c[5²_|0.] ON/C (2)ab/c3=[(2)r3=|2r3.] +/−ab/c[-0.]")]
    [InlineData("Own choice: ab/c in the equation", "12+3=▶▶ab/c[1r_2+3|0.] =[3r1r2.] ▶▶▶▶ab/c[1r2r_+3|0.] 4ab/c[1r2r4_+3|0.] =[4r1r2.]")]
    [InlineData("Own choice: ab/c in the equation", "(1ab/c2)ab/c3=[(1r2)r3=|1r6.] 1ab/c(2+3)ab/c(4)ab/c[1r(2+3)r(4)_|0.] =[2r1r4.]")]
    [InlineData("Own choice: a third r", "1ab/c2ab/c3=▶ 4ab/c[4r_1r2r3|0.] =[Error 1|] ◀[4r1r2_r3|0.]")]
    [InlineData("Own choice: after r", "1ab/csin30=[Error 1|] ◀[1r_sin30|0.] ON/C 1ab/c=[Error 1|] ◀[1r_|0.] ON/C 1.5ab/c+/−2=[Error 1|] ◀[1.5r_-2|0.]")]
    [InlineData("Own choice: after r", "2+3=◀◀◀ab/c DEL DEL[2r_|0.] x²=[Error 1|] ◀[2r_²|0.]")]
    [InlineData("Own choice: ab/c in the equation", "2x²3=◀ab/c4=[2²3r4=|3.] ▶▶▶ DEL[2²_r4|0.] =[Error 1|] ◀[2²_r4|0.]")]
    [InlineData("Own choice: DEL and cursor", "1ab/c2ab/c DEL[1r2.] DEL[1r.] DEL[1.] ab/c2◀[1r_2|0.] ◀[1_r2|0.] DEL[1_2|0.]")]
    [InlineData("M: overwriting changes the data under the cursor", "INS 1+2=▶▶ab/c[1r_2|0.] =[1r2+K=|2r1r2.]")]
    public void Entering(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: number to fraction", "1÷3=[0.333333333] ab/c[1÷3=|1r3.] √2=[1.414213562] ab/c[1.414213562] d/c[1.414213562]")]
    [InlineData("Own choice: number to fraction", "+/−0.125=ab/c[-1r8.] 1 Exp +/−7=ab/c[1r10000000.] 1 Exp +/−8=ab/c[0.00000001] 1 Exp +/−9=ab/c[0.000000001] 1 Exp +/−50=ab/c[1. -50] 1 Exp 50=ab/c[1. 50]")]
    [InlineData("Own choice: a whole value", "4=ab/c[4.] d/c[4.] 0=ab/c[0.] d/c[0.]")]
    [InlineData("Own choice: d/c from a decimal number", "1.65=d/c[33r20.] d/c[1r13r20.] 1ab/c2=d/c[1r2.] ab/c[0.5]")]
    [InlineData("Own choice: d/c during an entry", "3ab/c1ab/c2 d/c[3r1r2.] +d/c[3r1r2+_|0.]")]
    [InlineData("Own choice: going on", "1ab/c2=[1r2.] ab/c[0.5] +1ab/c3=[ANS+1r3=|0.833333333] 1÷3=ab/c+1ab/c3=[2r3.]")]
    [InlineData("Own choice: going on", "1.65=d/c[33r20.] ALPHA ANS=[33r20.] ALPHA ANS+0=[1r13r20.] 1.65=d/c STO A[ANS⇒A|33r20.] RCL A[33r20.]")]
    [InlineData("Own choice: memories", "1ab/c2 STO A[1r2⇒A|1r2.] RCL A[A=|1r2.] ab/c[A=|0.5] +1ab/c3=[A+1r3=|5r6.] RCL A[1r2.]")]
    [InlineData("Own choice: after RCL", "1ab/c2 STO A 5= RCL A ab/c d/c[1r2.] ON/C +1=[6.]")]
    [InlineData("Own choice: memories", "1ab/c2 M+[1r2.] 1ab/c3 M+ RCL M[5r6.] 5ab/c6 M− RCL M[0.] 0.5 M+ RCL M[0.5] 1ab/c4 M+ RCL M[0.75]")]
    [InlineData("Own choice: memories", "1ab/c3 M− RCL M[-1r3.] 2ab/c3 M+ RCL M[1r3.] 1 M+ RCL M[1r1r3.]")]
    [InlineData("Own choice: playback", "1ab/c2+1ab/c3= ab/c 2+3= ▲[1r2+1r3=|5r6.] ab/c[0.833333333] ▼▲[5r6.] ab/c ON/C +1=[6.]")]
    [InlineData("Own choice: MDF", "2ab/c3=MDF[2r3.] ×3=[2.] ON/C 2ab/c3=ab/c MDF ×3=[1.999999998]")]
    [InlineData("Own choice: DRG▶ and coordinates", "1ab/c2 DRG▶[1r2▶RAD|0.008726646] 3ab/c1,4ab/c1→rθ[5.] ON/C 1ab/c2,0→xy[0.5]")]
    [InlineData("Own choice: FIX, SCI, and ENG", "SETUP 1 2 SETUP 0 0 1ab/c2=[1r2.] SETUP 0 1[1r2.] SETUP 0 2[1r2.] ab/c[500.00 -03] SETUP 1 1 3ab/c3=[1.0 00]")]
    [InlineData("M Playback", "1ab/c2= 1D°M'S30= ON/C▲[1°30°=|1°30'0\"] ▲[1r2=|1r2.]")]
    public void Converting(string source, string steps) => Keys.Check(source, steps);

    /// <summary>Error 3: the parts of a fraction wait only for a parenthesis, and a mixed number is one number.</summary>
    [Fact]
    public void PartsOfAFractionCanWait()
    {
        const string source = "M Error 3; count: own choice";
        var ten = string.Concat(Enumerable.Repeat("1+(", 10));
        Keys.Check(source, ten + "1ab/c2ab/c3=[11r2r3.]");
        Keys.Check(source, ten + "1ab/c(2=[Error 3|]");
        Keys.Check(source, new string('(', 24) + "1ab/c2ab/c3=[1r2r3.]");
        Keys.Check(source, new string('(', 22) + "1ab/c2ab/c(3=[1r2r3.]");
        Keys.Check(source, new string('(', 23) + "1ab/c2ab/c(3=[Error 3|]");
    }

    /// <summary>The search is exact at the limits of the rounding to 14 digits.</summary>
    [Fact]
    public void EachFractionIsFoundAgain()
    {
        // Own choice: the simplest fraction that equals the value, rounded to 14 digits.
        foreach (var (whole, numerator, denominator) in new[]
        {
            (0, 1, 99_999_999), (0, 12_345, 67_891), (9, 1, 999_999), (1, 999_998, 999_999), (99_999, 1, 97), (999, 9_998, 9_999),
            (0, 1, 10), (0, 1, 1_000), (0, 999, 1_000), (0, 99_999, 100_000),
        })
        {
            var fraction = Fraction.Create(((long)whole * denominator) + numerator, denominator);
            Assert.Equal(fraction, Fraction.FindSimplest(fraction.Number));
            Assert.Equal(-fraction, Fraction.FindSimplest(-fraction.Number));
        }
    }

    [Theory]
    [InlineData(9_999_999_999, 1, true)] // Own choice: 10 digits
    [InlineData(10_000_000_000, 1, false)]
    [InlineData(-1, 9_999_999_999, true)]
    [InlineData(-1, 10_000_000_000, false)]
    public void LongFractionIsLost(long numerator, long denominator, bool isKept) =>
        Assert.Equal(isKept, Fraction.Create(numerator, denominator).OrLost() is not null);
}
