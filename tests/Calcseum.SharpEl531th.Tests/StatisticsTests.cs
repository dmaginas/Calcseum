namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// The statistics mode by its keys. "M [n]" is an example of the manual, "G p." a page of the guide, "own choice" a case of
/// the section Own choices for story 4 in el531th-behaviour.md, and "Mathematics" is calculated.
/// </summary>
public class StatisticsTests
{
    /// <summary>Suitable for each regression mode.</summary>
    private const string Pairs = "1(x,y)2 DATA 2(x,y)3 DATA 3(x,y)5 DATA";

    /// <summary>y = −1 + 4x − x²</summary>
    private const string Parabola = "MODE 1 2 1(x,y)2 DATA 2(x,y)3 DATA 3(x,y)2 DATA ON/C";

    /// <summary>The data of the calculated table.</summary>
    private const string TestData = "1(x,y)2.5 DATA 2(x,y)4 DATA 3(x,y)7(x,y)2 DATA 5(x,y)18 DATA";

    private static readonly string[] AllValues =
        ["n", "x̄", "sx", "σx", "Σx", "Σx²", "ȳ", "sy", "σy", "Σy", "Σy²", "Σxy", "r", "a", "b", "c"];

    [Theory]
    [InlineData("MODE 1 0[Stat 0|0.]{DEG STAT} 95 DATA[DATA SET=|1.] 80 DATA[DATA SET=|2.] DATA[DATA SET=|3.] 75(x,y)3[75,_|3.] DATA[DATA SET=|4.] 50 DATA[DATA SET=|5.]"
        + " RCL x̄[x̄=|75.71428571] RCL σx[σx=|12.37179148] RCL n[n=|7.] RCL Σx[Σx=|530.] RCL Σx²[Σx²=|41'200.] RCL sx[sx=|13.3630621]"
        + " x²=[sx²=|178.5714286] (95−ALPHA x̄)÷ALPHA sx×10+50=[(95−x̄)÷sx×10→|64.43210706]")]
    [InlineData("MODE 1 1[Stat 1|0.] 2(x,y)5 DATA[1.] DATA[2.] 12(x,y)24 DATA[3.] 21(x,y)40(x,y)3 DATA[4.] 15(x,y)25 DATA[5.]"
        + " RCL a[a=|1.050261097] RCL b[b=|1.826044386] RCL r[r=|0.995176343] RCL sx[8.541216597] RCL sy[sy=|15.67223812]"
        + " 3 y'[3y'|6.528394256] 46 x'[46x'|24.61590706]")]
    [InlineData("MODE 1 2[Stat 2|0.] 12(x,y)41 DATA[1.] 8(x,y)13 DATA[2.] 5(x,y)2 DATA[3.] 23(x,y)200 DATA[4.] 15(x,y)71 DATA[5.]"
        + " RCL a[a=|5.357506761] RCL b[b=|-3.120289663] RCL c[c=|0.503334057]"
        + " 10 y'[10y'|24.4880159] 22 x'[22x'|9.63201409] ←,→[22x'|-3.432772026] ←,→[22x'|9.63201409]")]
    public void ExamplesOfTheManual(string steps) => Keys.Check("M [13]; upper lines: own choice", steps);

    [Fact]
    public void ExampleOfDataCorrection() => Keys.Check(
        "M [14], G p. 29 and 30; at the end mathematics",
        "MODE 1 0[Stat 0|0.] 30 DATA[1.] 40(x,y)2 DATA[2.] 50 DATA[DATA SET=|3.]{DEG STAT} ▼▼▼[X2=|40.]{DEG ▲ ▼ STAT} 45(x,y)3 DATA[X2=|45.]{DEG ▲ ▼ STAT}"
        + " ▼[N2=|3.]{DEG ▲ ▼ STAT} ▼ 60 DATA[X3=|60.]{DEG ▲ ▼ STAT} ON/C[|0.] RCL Σx[225.] RCL n[5.]");

    [Theory]
    [InlineData("G p. 27, 28", "MODE 1 0[Stat 0|0.]{DEG STAT} 30(x,y)2 DATA[DATA SET=|1.]{DEG STAT} 40(x,y)4 DATA[DATA SET=|2.]{DEG STAT} 50(x,y)5 DATA[DATA SET=|3.]{DEG STAT} 60(x,y)7 DATA[DATA SET=|4.]{DEG STAT} 70(x,y)12 DATA[DATA SET=|5.]{DEG STAT}"
        + " 80(x,y)10 DATA[DATA SET=|6.]{DEG STAT} 90(x,y)8 DATA[DATA SET=|7.]{DEG STAT} 100(x,y)2 DATA[DATA SET=|8.]{DEG STAT} RCL x̄[69.] RCL sx[17.75686128] RCL σx[17.57839583] RCL n[50.] RCL Σx[3'450.]{DEG STAT}")]
    [InlineData("G p. 31, 32", "MODE 1 1[Stat 1|0.]{DEG STAT} 6.2(x,y)13 DATA[DATA SET=|1.]{DEG STAT} 7(x,y)9 DATA[DATA SET=|2.]{DEG STAT} 6.8(x,y)11 DATA[DATA SET=|3.]{DEG STAT} 8.7(x,y)5 DATA[DATA SET=|4.]{DEG STAT} 7.9(x,y)7 DATA[DATA SET=|5.]{DEG STAT}"
        + " 6.5(x,y)12 DATA[DATA SET=|6.]{DEG STAT} 6.1(x,y)15 DATA[DATA SET=|7.]{DEG STAT} 8.2(x,y)7 DATA[DATA SET=|8.]{DEG STAT} RCL x̄[7.175] RCL sx[0.973579551] RCL σx[0.91070028] RCL ȳ[9.875] RCL sy[3.440826313]"
        + " RCL σy[3.218598297] RCL n[8.] RCL Σx[57.4] RCL Σx²[418.48] RCL Σxy[544.1] RCL Σy[79.] RCL Σy²[863.]")]
    public void ExamplesOfTheGuide(string source, string steps) => Keys.Check(source, steps);

    /// <summary>The calculated table in the section Statistics.</summary>
    [Theory]
    [InlineData(3, "1.527593357", "0.497593536", "0.999249763", "11.1793427", "3.775956534", "2.8", "29.81619914")]
    [InlineData(4, "-0.123490477", "8.693134877", "0.856569719", "11.92775338", "3.204443775", "0.899961934", "47.12304319")]
    [InlineData(5, "2.102216408", "1.193342928", "0.967713429", "10.99363855", "3.694742613", "0.899961934", "9.888381521")]
    [InlineData(6, "14.2888322", "-13.92006803", "-0.716881171", "10.80881519", "3.245654616", "0.473333333", "12.76666667")]
    public void CalculatedRegressions(int mode, string a, string b, string r, string y, string x, string mean, string sum) =>
        Keys.Check("Mathematics", $"MODE 1 {mode}[Stat {mode}|0.] {TestData}[DATA SET=|4.] RCL a[{a}] RCL b[{b}] RCL r[{r}]"
            + $" 4 y'[4y'|{y}] 10 x'[10x'|{x}] ←,→[10x'|{x}] RCL x̄[{mean}] RCL Σxy[{sum}]");

    [Theory]
    [InlineData("M Mode Selection, own choice: menu", "MODE 1[_SD LINE QUAD|0  1    2]{DEG ▼} ▼[_EXP LOG PWR|3   4   5]{DEG ▲ ▼} ▶[EXP _LOG PWR|3   4   5] ▼[_INV|6]{DEG ▲} ▼[_INV|6] ▲[_EXP LOG PWR|3   4   5] ▲[_SD LINE QUAD|0  1    2] ▲[_SD LINE QUAD|0  1    2] 6[Stat 6|0.]{DEG STAT}")]
    [InlineData("Own choice: menu", "MODE ▶ ENT ▶ ENT[Stat 1|0.] MODE 1 7[_SD LINE QUAD|0  1    2] ▼▼ ENT[Stat 6|0.] MODE 1 ▼▼◀[EXP LOG _PWR|3   4   5] ENT[Stat 5|0.]")]
    [InlineData("Own choice: ON/C leaves the menu, and everything stays", "7+5=[12.] MODE 1 ON/C[7+5=|12.]{DEG} MODE 1 0 5 DATA 7 MODE 1 ON/C[_|7.]{DEG STAT} DATA[2.] RCL Σx[12.]")]
    [InlineData("Own choice: decimal numbers", "▶HEX A[_|A]{DEG H} MODE 1 0[Stat 0|0.]{DEG STAT} 1.5 DATA RCL Σx[1.5]")]
    [InlineData("Own choice: the choice ends the constant", "34+57= MODE 1 0 45=[45=|45.]")]
    [InlineData("M Mode Selection: the choice clears", "5 STO A MODE 1 0 +1=[ANS+1=|1.] 5 DATA MODE 1 0[Stat 0|0.] ▼[Stat 0|0.] RCL n[0.] MODE 0 RCL A[0.] ▲[A=|0.]")]
    [InlineData("Own choice: Stat 0 until the next entry or ON/C", "MODE 1 3 SETUP ON/C DATA ◀ ▼ ▲ = 2ndF DATA 2ndF ▲[Stat 3|0.] ON/C[|0.] MODE 1 3 5[_|5.] DEL[|0.] MODE 1 0 5÷0=[Error 2|] ON/C[|0.] MODE 1 0 RCL n ON/C[|0.]")]
    [InlineData("Own choice: CA and M-CLR 0 keep the mode; M", "5 STO M MODE 1 0{DEG M STAT} 7 DATA CA[|0.]{DEG M STAT} RCL n[0.] 7 DATA HOME[|0.]{DEG M} RCL M[5.]")]
    [InlineData("Own choice: CA and M-CLR 0 keep the mode", "5 STO M MODE 1 1 7(x,y)1 DATA M-CLR 0 0[|0.]{DEG STAT} ▼[|0.] 7(x,y)1 DATA[1.] +0=[1.] CA +0=[0.]")]
    [InlineData("Own choice: MODE 0, OFF, RESET, and M-CLR 1 end the mode", "MODE 1 0 7 DATA MODE 0[|0.]{DEG} MODE 1 0 7 DATA OFF{} ON/C[|0.]{DEG} MODE 1 0 7 DATA RESET[|0.]{DEG} MODE 1 0 7 DATA M-CLR 1 0[|0.]{DEG}")]
    public void ModeAndClearing(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: upper line", "MODE 1 0 75(x,y)[75,_|0.] 3[75,_|3.] ON/C 75,3 DATA[DATA SET=|1.] RCL n[3.]")]
    [InlineData("M [11]; own choice: →rθ and →xy", "MODE 1 1 6(x,y)4→rθ[r=|7.211102551] ←,→[θ=|33.69006753] DATA[Error 1|] ON/C 14(x,y)36→xy[x=|11.32623792] ←,→[y=|8.228993532] ←,→[x=|11.32623792]{DEG STAT}")]
    [InlineData("Own choice: each value can be an equation", "MODE 1 0 2+3 DATA RCL Σx[5.] ON/C (1+1)×3(x,y)1+1 DATA RCL Σx[17.] RCL n[3.]")]
    [InlineData("Own choice: each value can be an equation", "MODE 1 0 1ab/c2 DATA 1D°M'S30 DATA ▼[X1=|0.5] ▼▼[X2=|1.5] RCL Σx[2.]")]
    [InlineData("Own choice: DATA after a result", "MODE 1 0 6×7= DATA[DATA SET=|1.] RCL Σx DATA[DATA SET=|2.] RCL Σx[84.] ON/C 9= (x,y)[ANS,_|0.] 2 DATA RCL Σx[102.] √ DATA RCL Σx[103.7320508]")]
    [InlineData("Own choice: number of values", "MODE 1 1 2 DATA[Error 1|] ◀[2_|0.] ON/C RCL n[0.] 1(x,y)2(x,y)3(x,y)4 DATA[Error 1|] ◀[1,2,3_,4|0.] ON/C 1(x,y)2=[Error 1|] ◀[1_,2|0.]")]
    [InlineData("Own choice: number of values", "MODE 1 0 1(x,y)2(x,y)3 DATA[Error 1|] ◀[1,2_,3|0.] ON/C 1(x,y) DATA[Error 1|] ◀[1,_|0.] ON/C (1(x,y)2 DATA[Error 1|] ON/C RCL n[0.] ON/C 1(x,y)2%[Error 1|]")]
    [InlineData("Own choice: DATA again", "MODE 1 0 75(x,y)3 DATA[1.] DATA[2.] RCL n[6.] ON/C DATA[|0.] RCL n[6.]")]
    [InlineData("Own choice: DATA again", "MODE 1 0 DATA[Stat 0|0.] 5 DATA ▼ 2ndF DATA[DATA SET=|0.] DATA[DATA SET=|0.] ▼[DATA SET=|0.]")]
    [InlineData("Own choice: unsuitable data", "MODE 1 0 5(x,y)0 DATA[Error 2|]{DEG STAT} ON/C RCL n[0.] ON/C 5(x,y)2.5 DATA[Error 2|] ◀[5,2.5_|0.] DEL DEL DATA[DATA SET=|1.] RCL n[2.]")]
    [InlineData("Own choice: unsuitable data", "MODE 1 4 0(x,y)1 DATA[Error 2|] ▶[0,1_|0.] ON/C RCL n[0.] 1(x,y)1 DATA ▼ 0 DATA[Error 2|] ON/C ▼[X1=|1.]")]
    [InlineData("Own choice: place of an error in a value", "MODE 1 1 1÷0(x,y)2 DATA[Error 2|] ◀[1_÷0,2|0.]")]
    [InlineData("Own choice: almost whole frequency", "MODE 1 0 5(x,y)1÷3×3 DATA[1.] RCL n[1.]")]
    [InlineData("Own choice: ANS", "MODE 1 0 5 DATA 6 DATA +10=[ANS+10=|12.] ▼ ×3=[ANS×3=|15.] ▼▼▼ 2ndF DATA[DATA SET=|1.] +5=[6.]")]
    [InlineData("Own choice: the constant stays", "MODE 1 0 3+4= 5 DATA RCL Σx[5.] 1+6 DATA RCL Σx[12.] 2=[2+K=|6.]")]
    [InlineData("Own choice: FIX, SCI, and ENG", "MODE 1 0 5 DATA SETUP 0 0 SETUP 1 2[DATA SET=|1.00] ▼[X1=|5.00] RCL x̄[5.00] SETUP 0 1[5.00 00]{SCI DEG STAT}")]
    public void EnteringData(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: ▲ and ▼", "MODE 1 0 1 DATA 2 DATA{DEG STAT} ▲[N2=|1.]{DEG ▲ STAT} ▲[X2=|2.] ▼[N2=|1.] ▼[N2=|1.] 2ndF ▲[X1=|1.]{DEG ▼ STAT} ▲[X1=|1.]")]
    [InlineData("Own choice: ▲ and ▼", "MODE 1 0 1 DATA 2 DATA ▼[X1=|1.] ▼▼[X2=|2.] ON/C ▼[X1=|1.] ON/C 7▼[X1=|1.] 7▼[N1=|1.] ▼▼ 7▼[_|7.] ON/C 7▲[N2=|1.]")]
    [InlineData("Own choice: ▲ and ▼ without data", "MODE 1 0 7▼[_|7.] ▲[_|7.] 2ndF ▲[_|7.] =[7.] ▼▲ 2ndF ▲[7=|7.]{DEG STAT} ON/C{DEG STAT} ▲[|0.]")]
    [InlineData("Own choice: ▲ and ▼ after an error and in a menu", "MODE 1 0 5 DATA 1÷0= ▼▲[Error 2|] ON/C SETUP 0 ▼[_NORM1 NORM2|3     4] ON/C RANDOM 1 ENT ▼[DICE|1.] ON/C ▼[X1=|5.]")]
    [InlineData("Own choice: ▼ after a result and after RCL", "MODE 1 0 5 DATA 1+1= ▼[X1=|5.] RCL n ▼[X1=|5.] ALPHA n ▼[N1=|1.]")]
    [InlineData("Own choice: order", "MODE 1 1 1(x,y)2 DATA 3(x,y)4(x,y)5 DATA ▼[X1=|1.] ▼[Y1=|2.] ▼[N1=|1.] ▼[X2=|3.] ▼[Y2=|4.] ▼[N2=|5.]{DEG ▲ STAT}")]
    [InlineData("Own choice: selected item", "MODE 1 0 5 DATA ▼ 7[_|7.] DATA[X1=|7.] 8 MODE ON/C DATA[X1=|8.] 9+ALPHA n DATA[X1=|10.] 1+RCL n DATA[X1=|2.] RCL n[1.]")]
    [InlineData("Own choice: end of the selection", "MODE 1 0 5 DATA ▼ ON/C 7 DATA[DATA SET=|2.] ▼ 7= DATA[DATA SET=|3.] ▼ 7% DATA[DATA SET=|4.] ▼ RCL n[4.] DATA[DATA SET=|5.] ▼ 7 MODE 1 0 7 DATA[DATA SET=|1.]")]
    [InlineData("Own choice: an error keeps the selection", "MODE 1 0 5 DATA ▼ 6(x,y)0 DATA[Error 2|] ◀[6,0_|0.] DEL 2 DATA[X1=|6.] ▼[N1=|2.]")]
    [InlineData("Own choice: correcting", "MODE 1 0 5(x,y)4 DATA ▼ 6 DATA[X1=|6.] ▼[N1=|4.] 3 DATA[N1=|3.] DATA[N1=|3.] 1(x,y)2 DATA[Error 1|] ◀[1_,2|0.] ON/C RCL n[3.] RCL Σx[18.]")]
    [InlineData("M Data Correction: the values after it too", "MODE 1 1 1(x,y)2 DATA ▼▼ 7(x,y)3 DATA[Y1=|7.] ▼[N1=|3.] ▲▲ 4(x,y)5(x,y)6 DATA[X1=|4.] RCL Σxy[120.]")]
    [InlineData("Own choice: ANS", "MODE 1 0 30 DATA 40(x,y)2 DATA 50 DATA ▼▼▼[X2=|40.] +5[ANS+_|5.] DATA[X2=|45.]")]
    [InlineData("Own choice: CD", "MODE 1 0 1 DATA 2 DATA 3 DATA ▼▼▼ 2ndF DATA[DATA SET=|2.]{DEG STAT} RCL Σx[4.] ▼▼▼[X2=|3.]{DEG ▲ ▼ STAT} ▼ 2ndF DATA[DATA SET=|1.] 2ndF DATA[DATA SET=|1.] ▼ 2ndF DATA[DATA SET=|0.]")]
    [InlineData("Own choice: CD without an item in the display", "MODE 1 0 5 DATA 2ndF DATA[DATA SET=|1.] ▼ 7 2ndF DATA[_|7.] = 2ndF DATA[7=|7.] ON/C 2ndF DATA[|0.] RCL n[1.]")]
    public void BrowsingAndCorrecting(string source, string steps) => Keys.Check(source, steps);

    /// <summary>Own choice: too many items; M Data Entry: 100 items.</summary>
    [Theory]
    [InlineData(0, "7", 100)]
    [InlineData(0, "7(x,y)1", 50)]
    [InlineData(1, "7(x,y)8", 50)]
    [InlineData(1, "7(x,y)8(x,y)2", 33)]
    public void DataAreLimited(int mode, string set, int count)
    {
        var calculator = Keys.Create();
        Keys.Press(calculator, $"MODE 1 {mode}");
        for (var i = 0; i < count; i++)
        {
            Keys.Press(calculator, $"{set} DATA");
        }

        var n = set.EndsWith('2') ? 2 * count : count;
        var entry = set.Replace("(x,y)", ",");
        Keys.Check(calculator, "M Data Entry", $"[DATA SET=|{count}.] {set} DATA[Error 3|] ◀[{entry}_|0.] ON/C RCL n[{n}.]");
        Keys.Check(calculator, "Own choice: DATA again leads to the cleared display", $"▼ 2ndF DATA {set} DATA[{count}.] DATA[Error 3|] ◀[|0.] ▼[X1=|7.]");
    }

    /// <summary>Own choice; the item stays selected.</summary>
    [Theory]
    [InlineData("5 DATA[DATA SET=|1.]", 0, 1)]
    [InlineData("5 DATA 6 DATA ▲ 2ndF DATA[DATA SET=|1.]", 0, 1)]
    [InlineData("5(x,y)4 DATA ▼[X1=|5.]", 1, 1)]
    public void OtherKeysDoNothingAtData(string situation, int selected, int count)
    {
        foreach (var key in new[] { "◀", "▶", "DEL", "=", "ab/c", "d/c", "↔DEG", "MDF", "←,→", "ALPHA◀", "D°M'S" })
        {
            var start = $"MODE 1 0 {situation}";
            var expected = Keys.Check("Own choice", start).Display;
            var calculator = Keys.Check("Own choice: ◀, ▶, DEL …", $"{start} {key}{situation[situation.LastIndexOf('[')..]}");
            Assert.Equal(expected, calculator.Display);
            Keys.Check(calculator, $"Own choice: {key}", selected == 1 ? "9 DATA[X1=|9.]" : $"9 DATA[DATA SET=|{count + 1}.]");
        }
    }

    /// <summary>
    /// Own choice: forms and available values. A value that the mode does not have changes nothing, and neither does any in the
    /// normal mode after ALPHA.
    /// </summary>
    [Theory]
    [InlineData(0, 6, "")]
    [InlineData(1, 15, "")]
    [InlineData(2, 16, "r")]
    [InlineData(3, 15, "")]
    [InlineData(4, 15, "")]
    [InlineData(5, 15, "")]
    [InlineData(6, 15, "")]
    public void AvailableValues(int mode, int count, string missing)
    {
        var data = mode == 0 ? "1 DATA 2 DATA 4 DATA" : Pairs;
        for (var i = 0; i < AllValues.Length; i++)
        {
            var name = AllValues[i];
            var start = $"MODE 1 {mode} {data} ON/C";
            if (i < count && name != missing)
            {
                Keys.Check("Own choice: forms", $"{start} ALPHA {name}[{name}_|0.]{{DEG STAT}} DEL[|0.] 2 RCL {name}[2{name}_|0.] ◀[2_{name}|0.]");
                var calculator = Keys.Check("Own choice: forms", $"{start} RCL {name}{{DEG STAT}}");
                Assert.Equal($"{name}=", Keys.ReadBothLines(calculator).Split('|')[0]);
                continue;
            }

            Keys.Check("Own choice: available values", $"{start} RCL{{ALPHA DEG STAT}}{name}[|0.]{{DEG STAT}} 7 RCL {name}[_|7.] ALPHA {name}[_|7.] 1=[71=|71.]");
        }
    }

    [Theory]
    [InlineData("Own choice: RCL and ALPHA", "MODE 1 0 3 DATA 5 DATA 9= ON/C RCL x̄[x̄=|4.] ×2=[x̄×2=|8.] ON/C 9= RCL x̄ ON/C RCL ANS[ANS=|9.] ALPHA ANS+ALPHA n=[ANS+n=|11.]")]
    [InlineData("Own choice: multiplies without ×", "MODE 1 0 3 DATA 5 DATA 16÷2ALPHA x̄=[16÷2x̄=|2.] ALPHA n ALPHA x̄=[nx̄=|8.] 1ab/c ALPHA n+1ab/c2=[1rn+1r2=|1.] ALPHA n ab/c 4 +1ab/c4=[nr4+1r4=|3r4.]")]
    [InlineData("Own choice: memories", "MODE 1 0 5 ALPHA yˣ[5^_|0.] 2=[25.] 5 RCL√[5√_|0.] ON/C 5 ALPHA (x,y)[5,_|0.] ON/C 5 RCL DATA[DATA SET=|1.] ALPHA RCL{ALPHA DEG STAT} n[n=|1.]")]
    [InlineData("Mathematics; own choice: two values", Parabola + " 2 x'[2x'|1.] ←,→[2x'|3.] +1=[ANS+1=|4.] 3 x'[3x'|2.] ←,→[3x'|2.] 4 x'[Error 2|] ◀[4_|0.]")]
    [InlineData("Own choice: precision", "MODE 1 2 1(x,y)0 DATA 4(x,y)3 DATA +/−2(x,y)3 DATA 0 x'[0x'|1.] ←,→[0x'|1.]")]
    [InlineData("Own choice: x' and y'", Parabola + " 2= ON/C y'[ANSy'|3.] y'[ANSy'|2.] 1+1 y'[1+1y'|3.] 5+6= 2 y' 1=[1+K=|7.] RCL n y'[ny'|2.] √ y'[√ANSy'|2.656854249]")]
    [InlineData("Own choice: missing data", "MODE 1 0 RCL x̄[Error 2|] ◀[_x̄|0.] ON/C 5 DATA RCL sx[Error 2|] ▶[_sx|0.] ON/C RCL σx[0.]")]
    [InlineData("Own choice: missing data", "MODE 1 1 3(x,y)1 DATA 3(x,y)2 DATA RCL b[Error 2|] ON/C 5 x'[Error 2|] ◀[5_|0.] ON/C MODE 1 2 1(x,y)1 DATA 2(x,y)2 DATA RCL a[Error 2|] ON/C 1 y'[Error 2|]")]
    [InlineData("Own choice: too large in between", "MODE 1 0 1 Exp 60 DATA RCL Σx²[Error 2|] ON/C 2 Exp 60 DATA[DATA SET=|2.] RCL sx[Error 2|] ON/C RCL x̄[1.5 60]")]
    [InlineData("Own choice: place of the error", "MODE 1 0 1+RCL x̄=[Error 2|] ◀[1+_x̄|0.]")]
    [InlineData("Own choice: limits of y'", "MODE 1 5 1(x,y)2 DATA 2(x,y)3 DATA 0 y'[Error 2|] ◀[0_|0.] ON/C 0 x'[Error 2|]")]
    [InlineData("M Errors; own choice: 5 numbers can wait", "MODE 1 0 1+(1+(1+(1+(1+(1+1=[1+(1+(1+(1+(→|7.] 1+(1+(1+(1+(1+(1+(1+1=[Error 3|] ◀[←(1+(1+(1+(1_+→|0.]")]
    [InlineData("Own choice: one number in QUAD", Parabola + " 1+2×ALPHA a=[1+2×a=|-1.] 1+2×ALPHA a x²=[Error 3|] ON/C 1+2×ALPHA n x²=[1+2×n²=|19.] 1+2×3x²+ALPHA c=[Error 3|]")]
    [InlineData("Own choice: other functions", "MODE 1 0 √49=[7.] 1ab/c2+1ab/c4=[3r4.] ON/C 2D°M'S30=[2°30'0\"] ↔DEG[2.5] 500×25%[125.] 90 DRG▶[90▶RAD|1.570796327]{RAD STAT} DRG{GRAD STAT} RANDOM 0 ENT[RAN|0.] ON/C[|0.]")]
    [InlineData("M [4]; own choice: other functions, π", "MODE 1 0 DRG cos(π÷4)=[cos(π÷4)=|0.707106781]{RAD STAT}")]
    [InlineData("M [12]; own choice: other functions, MDF", "MODE 1 0 SETUP 0 0 SETUP 1 1 5÷9=[0.6] ×9=[5.0] 5÷9= MDF[0.6] ×9=[5.4]{FIX DEG STAT}")]
    [InlineData("Own choice: STAT VAR", "MODE 1 0 5 2ndF ALPHA[_|5.]{DEG STAT} n[_|50.]")]
    public void Values(string source, string steps) => Keys.Check(source, steps);

    /// <summary>Own choice, REQ-20: the keys for number bases, and in SD x' and y'.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void KeysWithoutMeaningChangeNothing(int mode)
    {
        string[] keys = ["▶BIN", "▶PEN", "▶OCT", "▶HEX", "▶DEC", .. mode == 0 ? new[] { "x'", "y'" } : []];
        string[] situations =
        [
            $"[Stat {mode}|0.]", "7+[7+_|0.]", "7+8[7+_|8.]", "7+8=[7+8=|15.]", "RCL n[n=|0.]", "1÷0=[Error 2|]", "SETUP[_FSE TAB|0   1]",
            mode == 0 ? "5 DATA[DATA SET=|1.]" : "5(x,y)1 DATA[DATA SET=|1.]", mode == 0 ? "5 DATA ▼[X1=|5.]" : "5(x,y)1 DATA ▼[X1=|5.]",
        ];
        foreach (var situation in situations)
        {
            foreach (var key in keys)
            {
                var start = $"MODE 1 {mode} {situation}";
                var expected = Keys.Check("Own choice", start).Display;
                var calculator = Keys.Check("Own choice: number bases", $"{start} {key}{situation[situation.LastIndexOf('[')..]}");
                Assert.True(expected == calculator.Display, $"{key} after {start}");
            }
        }
    }

    /// <summary>Own choice: in the normal mode, RCL is cancelled, and x' and y' have no effect.</summary>
    [Fact]
    public void NormalModeHasNoStatistics()
    {
        Keys.Check("Own choice: available values", "7 RCL n[_|70.] RCL a[70(_|0.] ON/C 7 ALPHA n[_|7.] ALPHA c[_|7.] ALPHA r[_|7.]");
        Keys.Check("Own choice: x' and y'", "7 x'[_|7.] y'[_|7.] =[7.] x'[7=|7.] y'[7=|7.]{DEG}");
    }

    /// <summary>M Error 4; own choice: length. x' counts as two characters.</summary>
    [Fact]
    public void EstimateCountsAsTwoCharacters()
    {
        var calculator = Keys.Create();
        Keys.Check(calculator, "Preparation", $"{Parabola} 1+0[0.] ◀▶");
        for (var i = 3; i < 141; i++)
        {
            calculator.Press(El531thKey.Digit0);
        }

        Keys.Check(calculator, "Own choice: length", "y'[Error 4|] ◀ DEL y'[1+0000000000→|2.]");
    }
}
