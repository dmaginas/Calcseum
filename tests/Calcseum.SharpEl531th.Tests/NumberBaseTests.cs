namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-20. The sources are written as in <see cref="FractionTests"/>.</summary>
public class NumberBaseTests
{
    private static readonly string[] Bases = ["BIN", "PEN", "OCT", "HEX"];

    /// <summary>
    /// Own choice, for RANDOM manual (Random Function): these keys have no meaning in any base. DRG▶ to eˣ and the like
    /// stand for 2ndF and their key.
    /// </summary>
    private static readonly string[] KeysWithoutMeaning =
    [
        ".", "Exp", "ab/c", "d/c", "D°M'S", "↔DEG", "DRG", "DRG▶", "MDF", "RANDOM", "%", ",", "←,→", "→rθ", "→xy", "n!", "nCr",
        "nPr", "archyp", "sin⁻¹", "cos⁻¹", "tan⁻¹", "ˣ√", "x⁻¹", "³√", "10ˣ", "eˣ", "2ndF.", "2ndF DRG", "2ndF(", "2ndF)",
        "ALPHA.", "ALPHA 1", "ALPHA+/−", "ALPHA×", "ALPHA(", "ALPHA DRG", "STO.", "RCL Exp",
        "2ndF ALPHA", "ALPHA÷", "ALPHA)", "ALPHA Exp", "ALPHA ab/c", "ALPHA D°M'S",
    ];

    /// <summary>Table [9] in one run, on one calculator. A row begins with ON/C unless it says "then".</summary>
    [Fact]
    public void ExamplesOfTheManual()
    {
        var calculator = Keys.Create();
        string[] rows =
        [
            "ON/C ▶DEC 25 ▶BIN[11001]{DEG b}",
            "ON/C ▶HEX 1AC ▶BIN[110101100]{DEG b} ▶PEN[3203]{DEG P} ▶OCT[654]{DEG o} ▶DEC[428.]{DEG}",
            "ON/C ▶BIN(1010−100)×11=[10010]{DEG b}",
            "NEG 111=[1111111001]",
            "ON/C ▶HEX 1FF ▶OCT+512=[1511]{DEG o} ▶HEX[349]{DEG H}",
            "ON/C STO M ▶HEX 2FEC−2C9E M+[34E]{DEG M H}",
            "2000−1901 M+[6FF] RCL M[A4d]{DEG M H}",
            "ON/C ▶BIN 1011 AND 101=[1]{DEG M b}",
            "ON/C ▶HEX 5A OR C3=[db]{DEG M H}",
            "ON/C ▶BIN NOT 10110=[1111101001]",
            "ON/C ▶OCT 24 XOR 4=[20]{DEG M o}",
            "ON/C ▶HEX B3 XNOR 2D=[FFFFFFFF61] ▶DEC[-159.]{DEG M}",
        ];
        foreach (var row in rows)
        {
            Keys.Check(calculator, "M [9]", row);
        }
    }

    [Theory]
    [InlineData("▶HEX 1AC[_|1AC]{DEG H} ▶BIN[1AC▶BIN|110101100]{DEG b} ▶PEN[110101100▶PE→|3203]{DEG P} ▶OCT[3203▶OCT|654]{DEG o} ▶DEC[654▶DEC|428.]{DEG}")]
    [InlineData("▶BIN 1011 AND[1011AND_|0]{DEG b} 101=[1011AND101=|1] ▶DEC[1▶DEC|1.]")]
    public void ExamplesOfTheGuide(string steps) => Keys.Check("G p. 26", steps);

    /// <summary>Table [16]: both limits of each base, and one beyond. The places of the errors are an own choice.</summary>
    [Theory]
    [InlineData("511▶BIN[111111111] ON/C ▶DEC 512▶BIN[Error 2|]{DEG} ◀[512_|0.]{DEG}")]
    [InlineData("+/−512▶BIN[1000000000] ON/C ▶DEC+/−513▶BIN[Error 2|]")]
    [InlineData("4882812▶PEN[2222222222] ON/C ▶DEC 4882813▶PEN[Error 2|]")]
    [InlineData("+/−4882812▶PEN[2222222223] ON/C ▶DEC+/−4882813▶PEN[Error 2|]")]
    [InlineData("536870911▶OCT[3777777777] ON/C ▶DEC 536870912▶OCT[Error 2|]")]
    [InlineData("+/−536870912▶OCT[4000000000] ON/C ▶DEC+/−536870913▶OCT[Error 2|]")]
    [InlineData("9999999999▶HEX[2540bE3FF] ▶DEC[9'999'999'999.] ON/C 1 Exp 10▶HEX[Error 2|]")]
    [InlineData("+/−9999999999▶HEX[FdAbF41C01] ▶DEC[-9'999'999'999.] ON/C+/−1 Exp 10▶HEX[Error 2|]")]
    [InlineData("1 Exp 10▶DEC[Error 2|] ◀[1E10_|0.] ON/C 9999999999▶DEC[9999999999▶D→|9'999'999'999.]")]
    [InlineData("▶BIN 1111111111=[1111111111] ▶DEC[-1.] ON/C ▶PEN 4444444444▶DEC[-1.] ON/C ▶OCT 7777777777▶DEC[-1.] ON/C ▶HEX FFFFFFFFFF▶DEC[-1.]")]
    public void Limits(string steps) => Keys.Check("M [16]", steps);

    /// <summary>Table [16], rows NOT and NEG. Where all numbers with 10 digits are inside, the operand is calculated.</summary>
    [Theory]
    [InlineData("▶BIN NOT 111111111=[1000000000] NOT 1000000000=[111111111] NOT(111111111+1)=[Error 2|] ◀[_NOT(11111111→|0]")]
    [InlineData("▶BIN NOT(1000000000−1)=[Error 2|]")]
    [InlineData("▶PEN NOT 2222222221=[2222222223] NOT 2222222223=[2222222221] NOT 2222222222=[Error 2|]")]
    [InlineData("▶PEN NOT(2222222223−1)=[Error 2|]")]
    [InlineData("▶OCT NOT 3777777777=[4000000000] NOT 4000000000=[3777777777] NOT(3777777777+1)=[Error 2|]")]
    [InlineData("▶OCT NOT(4000000000−1)=[Error 2|]")]
    [InlineData("▶HEX NOT 2540BE3FE=[FdAbF41C01] NOT FDABF41C01=[2540bE3FE] NOT 2540BE3FF=[Error 2|]")]
    [InlineData("▶HEX NOT(FDABF41C01−1)=[Error 2|]")]
    [InlineData("▶BIN NEG 111111111=[1000000001] NEG 1000000001=[111111111] NEG 1000000000=[Error 2|]")]
    [InlineData("▶BIN NEG(111111111+1)=[Error 2|]")]
    [InlineData("▶PEN NEG 2222222222=[2222222223] NEG 2222222223=[2222222222] NEG(2222222222+1)=[Error 2|]")]
    [InlineData("▶PEN NEG(2222222223−1)=[Error 2|]")]
    [InlineData("▶OCT NEG 3777777777=[4000000001] NEG 4000000001=[3777777777] NEG 4000000000=[Error 2|]")]
    [InlineData("▶OCT NEG(3777777777+1)=[Error 2|]")]
    [InlineData("▶HEX NEG 2540BE3FF=[FdAbF41C01] NEG FDABF41C01=[2540bE3FF] NEG(2540BE3FF+1)=[Error 2|]")]
    [InlineData("▶HEX NEG(FDABF41C01−1)=[Error 2|]")]
    public void LimitsOfNotAndNeg(string steps) => Keys.Check("M [16]; place of the error: own choice", steps);

    [Theory]
    [InlineData("Own choice: fractional parts", "▶BIN 111÷10=[111÷10=|11] 111÷10×10=[111] NEG 111÷10=[1111111101] 1÷10=[0] NEG 1÷10=[0]")]
    [InlineData("Own choice: fractional parts, ANS", "▶BIN 111÷10=[11] ×10=[ANS×10=|110] ▶DEC[6.]")]
    [InlineData("Own choice: almost whole", "▶BIN 1÷11×11=[1] NEG 1÷11×11=[1111111111] 1÷111×111 AND 1=[1]")]
    [InlineData("Own choice: ranges", "▶BIN 111111111+1=[Error 2|] ◀[111111111+1_|0] ON/C 111111111+1−1=[111111111]")]
    [InlineData("Own choice: ranges", "▶BIN 111111111+1 OR 1=[Error 2|] ◀[←11111111+1_OR→|0]")]
    [InlineData("Own choice: ranges", "▶PEN 13 XOR 4=[22] 2222222222 OR 1=[Error 2|] ◀[2222222222_OR→|0]")]
    [InlineData("Own choice: ranges", "▶BIN 1+NEG 1000000000−1=[Error 2|] ◀[1+_NEG1000000→|0]")]
    [InlineData("Own choice: ranges", "▶HEX 1+2540BE400=[Error 2|] ◀[1+_2540BE400|0] ON/C FDABF41C00=[Error 2|] ◀[_FDABF41C00|0]")]
    [InlineData("M Errors", "▶OCT 1÷0=[Error 2|] ◀[1_÷0|0]")]
    [InlineData("M Priority", "▶BIN 1011 OR 100 AND 110=[1111] 11+1 AND 1=[0] 1 OR 1 XOR 1 AND 0=[1] 1 AND 10+1=[1]")]
    [InlineData("M Priority: parentheses", "▶BIN(1011 OR 100)AND 110=[110] 10×(1 OR 10 AND 10)=[110] 10((1 XOR 11)XNOR 10)=[1111111110]")]
    [InlineData("Own choice: NOT and NEG", "▶BIN NOT 1011 AND 1101=[NOT1011AND11→|100] 10 NOT 0=[1111111110] NEG(111÷10)×10=[1111111001] NOT(111÷10)=[1111111100]")]
    [InlineData("Own choice: NOT and NEG", "▶BIN 101= NOT=[NOTANS=|1111111010] NEG=[NEGANS=|110] NOT NEG 1=[0] 1+NOT=[Error 1|]")]
    [InlineData("Own choice: cut of operands", "▶BIN 111÷10 OR 0=[11] (111÷10)XOR(111÷10)=[0] ((111÷10)AND 11)×10=[110]")]
    [InlineData("Own choice: negative operands", "▶PEN NEG 1 AND 12=[12] NEG 1 XNOR 0=[0] 0 XNOR 0=[4444444444]")]
    public void Calculating(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: ▶HEX during an entry", "▶BIN 1010+11▶HEX[1010+11▶HEX|d]{DEG H} ◀[D_|0]")]
    [InlineData("Own choice: ▶HEX during an entry", "▶BIN 1010+▶HEX[Error 1|]{DEG b} ◀[1010+_|0]")]
    [InlineData("Own choice: ▶HEX during an entry", "▶BIN 11+1=[100] 101▶HEX[101▶HEX|5] 5=[5+K=|6]")]
    [InlineData("Own choice: ▶HEX during an entry", "▶BIN 11+1= 1×10▶HEX[1×10▶HEX|2] 5=[5+K=|6]")]
    [InlineData("Own choice: ▶HEX during an entry", "9=√▶BIN[√ANS▶BIN|11] NOT▶DEC[NOTANS▶DEC|-4.]")]
    [InlineData("Own choice: ▶HEX during an entry", "▶BIN 111111111+1▶DEC[Error 2|]{DEG b} ON/C 1÷0▶DEC[Error 2|] ◀[1_÷0|0]")]
    [InlineData("Own choice: failed conversion", "2×256=▶BIN[Error 2|]{DEG} ◀[2×256_|0.] ON/C+0=[512.] 600 STO A RCL A▶BIN[Error 2|] ◀[A_|0.]")]
    [InlineData("Own choice: failed conversion", "▶HEX FFF▶BIN[Error 2|]{DEG H} ▶[FFF_|0] =[FFF]")]
    [InlineData("Own choice: displayed value", "SETUP 0 0 SETUP 1 0 2.7▶BIN[2.7▶BIN|11] ON/C ▶DEC 2.7=[3.] ▶BIN[3▶BIN|11]")]
    [InlineData("Own choice: displayed value", "0.9999999999×1=▶BIN[0.999999999▶→|0] ON/C ▶DEC 1ab/c3=▶DEC[1r3▶DEC|0.333333333] ×3=[1.]")]
    [InlineData("Own choice: displayed value", "SETUP 0 1 SETUP 1 0 428=[4. 02] ▶BIN[4E02▶BIN|110010000]")]
    [InlineData("Own choice: displayed value", "SETUP 0 1 SETUP 1 0 ▶HEX 1AC▶DEC[1AC▶DEC|4. 02] ◀[428_|0.] ON/C +0= SETUP 0 3[428.]")]
    [InlineData("Own choice: key of the selected base", "▶BIN 111▶BIN[111▶BIN|111] ▶BIN[111▶BIN|111] ON/C ▶DEC 2.5▶DEC[2.5▶DEC|2.5] ◀[2.5_|0.] ON/C 0.05▶DEC◀[0.05_|0.]")]
    [InlineData("Own choice: key of the selected base", "1.5 Exp+/−12▶DEC[1.5E-12▶DEC|1.5 -12] ◀[1.5E-12_|0.] ON/C 0▶DEC[0▶DEC|0.] ◀[0_|0.]")]
    [InlineData("M [9]; upper line: own choice", "2.5=▶BIN[2.5▶BIN|10] ▶DEC[10▶DEC|2.]")]
    [InlineData("Own choice: upper line of a conversion", "428=▶BIN[428▶BIN|110101100] ON/C ▶DEC+/−159=▶HEX[-159▶HEX|FFFFFFFF61]")]
    [InlineData("Own choice: upper line of a conversion", "2D°M'S30=▶BIN[2°30°0°▶BIN|10] ON/C ▶DEC 2ab/c1ab/c2=▶BIN[2r1r2▶BIN|10] ON/C ▶DEC 1234=▶HEX[1234▶HEX|4d2]")]
    [InlineData("Own choice: upper line of a conversion", "SETUP 0 1 SETUP 1 1 150000=▶HEX[1.5E05▶HEX|249F0]{SCI DEG H}")]
    [InlineData("Own choice: upper line of a conversion", "1+2=ON/C▲▶BIN[3▶BIN|11] ON/C ▶DEC 5 STO A RCL A▶BIN[5▶BIN|101]")]
    [InlineData("Own choice: a fraction and a time count with their value", "2ab/c1ab/c2▶DEC[2r1r2▶DEC|2.5] 2D°M'S30▶DEC[2°30°▶DEC|2.5]")]
    [InlineData("Own choice: going on", "▶HEX 1AC▶OCT◀[654_|0] ▶OCT ▶[_654|0] ON/C ▶HEX 1AC▶OCT DEL[65_|0]")]
    [InlineData("Own choice: going on", "▶HEX 1AC▶OCT 7[_|7] ON/C ▶HEX 1AC▶OCT+1=[ANS+1=|655] ▶BIN AND 1=[ANSAND1=|1]")]
    [InlineData("Own choice: changing the base", "5=ON/C ▶BIN[|0]{DEG b} ▶PEN[|0]{DEG P} ▶DEC[|0.]{DEG} +0=[5.]")]
    [InlineData("Own choice: one symbol without a value", "▶BIN NOT▶NEG[NOTNEG_|0] =[Error 1|]")]
    public void Converting(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("CA")]
    [InlineData("MODE 0")]
    [InlineData("HOME")]
    [InlineData("OFF ON/C")]
    [InlineData("M-CLR 0 0")]
    [InlineData("M-CLR 1 0")]
    [InlineData("RESET")]
    public void ClearingEndsTheBase(string keys) =>
        Keys.Check("Own choice: changing the base", $"▶HEX A= ON/C[|0]{{DEG ▲ H}} {keys}[|0.]{{DEG}} A[ANS^_|0.]");

    [Theory]
    [InlineData("Own choice: digits", "▶BIN 120[_|10] ON/C ▶PEN 4567890[_|40] ON/C ▶OCT 6789[_|67] ON/C ▶HEX 89ABCDEF[_|89AbCdEF]")]
    [InlineData("Own choice: digits", "▶HEX ABCDEF+1[ABCDEF+_|1] ◀▶[ABCDEF+1_|0] F[ABCDEF+1F_|0] =[ABCDEF+1F=|AbCE0E]")]
    [InlineData("Own choice: digits", "▶HEX 0A[_|A] 123456789F[_|A123456789] ON/C 00[_|0]")]
    [InlineData("Own choice: digits, menus", "▶BIN 11=SETUP 1 5 SETUP 0 0[11]{FIX DEG b} SETUP{FIX DEG b} 0 3[11]{DEG b}")]
    [InlineData("Own choice: digits, memories", "▶HEX 1F STO A[1F⇒A|1F] A[_|A] +ALPHA A[A+A_|0] =[29] ON/C RCL A[A=|1F] ▶BIN STO B[ANS⇒B|11111] ALPHA B+1=[100000]")]
    [InlineData("Own choice: edited numbers", "▶BIN 1111111111◀▶0[11111111110_|0] =[Error 2|]")]
    [InlineData("Own choice: edited numbers", "▶BIN 1◀▶00000000000=[Error 2|] ON/C 0◀▶000000000011=[11]")]
    [InlineData("Own choice: negative numbers", "▶BIN 1111111001+1=[1111111010] ▶DEC[-6.]")]
    [InlineData("Own choice: NEG in an entry", "▶BIN 111 NEG[_|1111111001] NEG[_|111] NEG 1[_|1111111001] DEL[_|111111100] ON/C 0 NEG[_|0]")]
    [InlineData("Own choice: NEG in an entry", "▶BIN 1000000000 NEG[_|1000000000] ON/C ▶HEX 2540BE400 NEG[_|2540bE400] ON/C 1+5 NEG[1+_|FFFFFFFFFb] =[FFFFFFFFFC]")]
    [InlineData("Own choice: NEG in an entry", "▶BIN 101◀▶NEG[101NEG_|0] 1=[1111111011] ON/C 101 NEG◀[111111101_1|0]")]
    [InlineData("Own choice: ALPHA before a logical operation", "▶BIN 11 ALPHA AND 1=[11AND1=|1] ALPHA NOT 0=[1111111111] STO XOR 1=[1111111110]")]
    [InlineData("Own choice: 2ndF before a key without a second label", "▶HEX 2ndF√[_|b] 2ndF 2[_|b2]")]
    [InlineData("Own choice: two operations in a row", "▶BIN 11+AND[11AND_|0] OR[11OR_|0] ×[11×_|0] XNOR[11XNOR_|0] XOR 1=[11XOR1=|10]")]
    [InlineData("Own choice: cursor and DEL", "▶BIN 1 XNOR◀[1_XNOR|0] DEL[1_|0] ON/C NOT 1◀◀◀[_NOT1|0] DEL[_1|0]")]
    [InlineData("Own choice: continue with ANS or the memory", "▶BIN 11 STO A ON/C AND 1=[ANSAND1=|1] RCL A AND[AAND_|0] 10=[10]")]
    [InlineData("Own choice: constant", "▶BIN 11+1=[100] 1 AND 1=[1] 101=[101+K=|110] 11+1 OR 1=[101] 101=[101+K=|110]")]
    [InlineData("Own choice: constant, NEG", "▶BIN 11+1=[100] 1 NEG=[1111111111+K→|0] NEG 1=[NEG1=|1111111111]")]
    [InlineData("Own choice: a key without a meaning ends 2ndF, STO, RCL, and ALPHA", "▶BIN 1 STO{ALPHA DEG b}.{DEG b} 1[_|11] 2ndF{2ndF DEG b}yˣ{DEG b} 1[_|111]")]
    [InlineData("Own choice: constant in another base", "9÷2=[4.5] ▶BIN 111=[111÷K=|11]")]
    public void Entering(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("1.5 STO A ON/C ▶BIN RCL A[A=|1] ×10=[A×10=|11] ▶DEC RCL A[A=|1.5]")]
    [InlineData("1.5 STO A ON/C ▶BIN ALPHA A×10=[A×10=|11] ON/C ALPHA A=[A=|1] ▶DEC RCL A[1.5]")]
    [InlineData("600 STO A ON/C ▶BIN RCL A[Error 2|] ◀[A_|0] −ALPHA A=[A−A=|0] ALPHA A=[Error 2|]")]
    [InlineData("1.5= ON/C ▶BIN RCL ANS[ANS=|1] ON/C ALPHA ANS×10=[ANS×10=|11]")]
    [InlineData("▶BIN 111÷10 STO A[111÷10⇒A|11] ▶DEC RCL A[3.] ON/C ▶BIN 111÷10 M+[111÷10M+|11]{DEG M b} 1 M−[1] RCL M[10]")]
    [InlineData("1ab/c3 STO A 3D°M'S30 STO B ON/C ▶BIN ALPHA A×11=[1] RCL B[11] ▶DEC RCL B[3°30'0\"] RCL A[1r3.]")]
    public void Memories(string steps) => Keys.Check("Own choice: memories", steps);

    [Theory]
    [InlineData("M Playback", "▶BIN 1+1=[10] ON/C▲[1+1=|10] ▶HEX[10▶HEX|2] ON/C▲[|0]{DEG H}")]
    [InlineData("M Playback; own choice: stored equations", "1+1= ON/C ▶BIN ON/C▲[|0]{DEG b} 1 AND 1= 1 OR 10= ▲[1AND1=|1] ▼[1OR10=|11] ON/C 1+▶DEC ON/C▲[|0]")]
    [InlineData("Own choice: sign of the base", "▶HEX MODE{DEG H} ON/C 1÷0={DEG H} ON/C{DEG H}")]
    public void StoredEquations(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("0 0")]
    [InlineData("0 1")]
    [InlineData("0 2")]
    [InlineData("0 4")]
    public void NotationHasNoInfluence(string item) => Keys.Check(
        "Own choice: display",
        $"SETUP 1 1 SETUP {item} ▶HEX 12345[_|12345] =[12345] STO A RCL A[12345] ON/C▲[|0] 12345▶OCT[221505] ▶HEX[12345] ▶DEC SETUP 0 3[74'565.]");

    [Theory]
    [InlineData("BIN")]
    [InlineData("PEN")]
    [InlineData("OCT")]
    [InlineData("HEX")]
    public void KeysWithoutMeaningChangeNothing(string name)
    {
        string[] digits = name switch
        {
            "BIN" => ["2", "3", "4", "5", "6", "7", "8", "9", "2ndF 2"],
            "PEN" => ["5", "6", "7", "8", "9"],
            "OCT" => ["8", "9"],
            _ => [],
        };
        string[] letters = name == "HEX" ? [] : ["A", "B", "C", "D", "E", "F", "2ndF√"];
        string[] situations =
        [
            "[|0]", "11[_|11]", "11+[11+_|0]", "11+1[11+_|1]", "11+1◀◀[11_+1|0]", "11=[11=|11]", "1+0=[1+0=|1]", "11 STO B RCL B[B=|11]",
            "11= ON/C▲[11=|11]", "11▶" + name + "[11]", "1÷0=[Error 2|]", "SETUP 0 0 11=[11]",
        ];
        foreach (var situation in situations)
        {
            foreach (var key in (string[])[.. KeysWithoutMeaning, .. digits, .. letters])
            {
                var start = $"1.5 STO A ON/C ▶{name} {situation}";
                var (expected, actual) = (Keys.Check("Own choice", start), Keys.Check("Own choice", start));
                Keys.Check(actual, "Own choice: keys without a meaning", $"{key}{situation[situation.LastIndexOf('[')..]}");
                Assert.True(expected.Display == actual.Display, $"{key} after {start}");

                // What is not in the display: the entry, the constant, the prefix, the memories, and the unit.
                foreach (var later in new[] { "1", "=", "+1=", "1=", "RCL ANS", "ON/C", "▶DEC", "RCL A", "RCL M", "RCL Y", "sin 1=" })
                {
                    Keys.Press(expected, later);
                    Keys.Press(actual, later);
                    Assert.True(expected.Display == actual.Display, $"{key} after {start}, then {later}");
                }
            }
        }
    }

    /// <summary>Table [16], directly at the limits: a number and its digits belong together in both directions.</summary>
    [Theory]
    [InlineData("BIN", -512, "1000000000")]
    [InlineData("BIN", -1, "1111111111")]
    [InlineData("BIN", 0, "0")]
    [InlineData("BIN", 511, "111111111")]
    [InlineData("PEN", -4_882_812, "2222222223")]
    [InlineData("PEN", -1, "4444444444")]
    [InlineData("PEN", 4_882_812, "2222222222")]
    [InlineData("OCT", -536_870_912, "4000000000")]
    [InlineData("OCT", -1, "7777777777")]
    [InlineData("OCT", 536_870_911, "3777777777")]
    [InlineData("HEX", -9_999_999_999, "FDABF41C01")]
    [InlineData("HEX", -1, "FFFFFFFFFF")]
    [InlineData("HEX", 9_999_999_999, "2540BE3FF")]
    public void DigitsAtTheLimits(string name, long value, string digits)
    {
        var numberBase = Find(name);
        var number = El531thNumber.Create(value, 0);
        Assert.Equal(digits, numberBase.Format(number));
        Assert.Equal(number, numberBase.Read(digits));
        Assert.Equal(number, numberBase.Read("000" + digits));
        Assert.Equal(number, numberBase.Convert(number));
    }

    /// <summary>Table [16]: one beyond each limit. HEX is the only base with a gap between its numbers.</summary>
    [Fact]
    public void NumbersOutsideTheRangeAreRejected()
    {
        foreach (var numberBase in Bases.Select(Find))
        {
            Assert.Throws<OverflowException>(() => numberBase.Convert(El531thNumber.Create(numberBase.Largest + 1, 0)));
            Assert.Throws<OverflowException>(() => numberBase.Convert(El531thNumber.Create(numberBase.Smallest - 1, 0)));
            Assert.Throws<OverflowException>(() => numberBase.Convert(El531thNumber.Create(1, 99)));
            Assert.Throws<OverflowException>(() => numberBase.Read("10000000000"));
        }

        Assert.Throws<OverflowException>(() => NumberBase.Hexadecimal.Read("2540BE400"));
        Assert.Throws<OverflowException>(() => NumberBase.Hexadecimal.Read("FDABF41C00"));
    }

    /// <summary>Own choice: toward 0, and at most 2 units of the 14th digit below a whole number count as this one.</summary>
    [Theory]
    [InlineData(35, -1, 3)]
    [InlineData(-35, -1, -3)]
    [InlineData(29_999_999_999_998, -13, 3)]
    [InlineData(29_999_999_999_997, -13, 2)]
    [InlineData(-29_999_999_999_998, -13, -3)]
    [InlineData(30_000_000_000_002, -13, 3)]
    [InlineData(99_999_999_999_980, -14, 1)]
    [InlineData(99_999_999_999_979, -14, 0)]
    [InlineData(99_999_999_999_980, -13, 10)]
    [InlineData(99_999_999_999_999, -15, 0)]
    [InlineData(1, -99, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(12_345_678_901_234, 0, 12_345_678_901_234)]
    [InlineData(5, 14, 500_000_000_000_000)]
    public void Cut(long significand, int power, long expected) =>
        Assert.Equal(expected, (long)NumberBase.Cut(El531thNumber.Create(significand, power)));

    /// <summary>Own choice: the sign of a number that is typed, also at the limits [16].</summary>
    [Theory]
    [InlineData("BIN", "111", "1111111001")]
    [InlineData("BIN", "1000000000", "1000000000")]
    [InlineData("BIN", "0", "0")]
    [InlineData("PEN", "2222222223", "2222222222")]
    [InlineData("OCT", "4000000000", "4000000000")]
    [InlineData("HEX", "2540BE3FF", "FDABF41C01")]
    [InlineData("HEX", "2540BE400", "2540BE400")]
    public void NegateDigits(string name, string digits, string expected) => Assert.Equal(expected, Find(name).Negate(digits));

    private static NumberBase Find(string name) => name switch
    {
        "BIN" => NumberBase.Binary,
        "PEN" => NumberBase.Pental,
        "OCT" => NumberBase.Octal,
        _ => NumberBase.Hexadecimal,
    };
}
