namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-14. The sources are written as in <see cref="FunctionTests"/>.</summary>
public class MemoryTests
{
    /// <summary>Table [6].</summary>
    [Theory]
    [InlineData("M [6]", "56 STO A[56⇒A|56.] 68 STO B[68⇒B|68.] ALPHA A÷2+ALPHA B×4=[A÷2+B×4=|300.]")]
    [InlineData("M [6]", "8×2 STO M[8×2⇒M|16.]{DEG M} 24÷ALPHA M=[24÷M=|1.5] ALPHA M×5=[M×5=|80.]{DEG M}")]
    [InlineData("M [6]", "8 STO M{DEG M} ON/C STO M[0⇒M|0.]{DEG} 150×3 M+[150×3M+|450.]{DEG M} 250 M+[250M+|250.] RCL M[M=|700.] ×5%[M×5%|35.] M−[ANSM-|35.] RCL M[M=|665.]")]
    [InlineData("M [6]", "110 STO Y[110⇒Y|110.] 26510÷RCL Y=[26510÷Y=|241.] 2750×RCL Y=[2750×Y=|302'500.]")]
    [InlineData("M [6]", "3 STO Y[3.] π ALPHA Y x²=[πY²=|28.27433388]")]
    [InlineData("M [6]", "24÷(4+6)=[2.4] 3×ALPHA ANS+60÷ALPHA ANS=[3×ANS+60÷ANS→|32.2]")]
    [InlineData("G p. 20", "0 STO M[0⇒M|0.]{DEG} 25×27 M+[25×27M+|675.] 7×3 M+[21.] RCL M[M=|696.]")]
    public void Examples(string source, string steps) => Keys.Check(source, steps);

    [Fact]
    public void EachMemoryKeepsItsValue()
    {
        const string source = "M Memory Calculations; keys: G p. 3";
        string[] names = ["A", "B", "C", "D", "E", "F", "X", "Y", "M"];
        var calculator = Keys.Create();
        for (var i = 0; i < names.Length; i++)
        {
            Keys.Check(calculator, source, $"{i + 1} STO {names[i]}[{i + 1}⇒{names[i]}|{i + 1}.]");
        }

        for (var i = 0; i < names.Length; i++)
        {
            Keys.Check(calculator, source, $"RCL {names[i]}[{names[i]}=|{i + 1}.] ALPHA {names[i]}×1=[{names[i]}×1=|{i + 1}.]");
        }
    }

    [Theory]
    [InlineData("M: 14 digits", "2÷3 STO A−0.666666666=[6.6667 -10] RCL A −0.666666666=[A−0.66666666→|6.6667 -10]")]
    [InlineData("M: the result goes into ANS", "2×3 STO A +1=[ANS+1=|7.] 2×3 M+ +1=[7.] 2×3 M− +1=[7.] 200×5% +1=[11.]")]
    [InlineData("Decision: STO, M+, and M− use 0", "5= ON/C STO A[0⇒A|0.] 5= ON/C M+[0M+|0.] 5=ON/C M−[0M-|0.]{DEG}")]
    [InlineData("Decision: % uses ANS", "50= ON/C %[ANS%|0.5]")]
    [InlineData("M Chain: after a result", "2+3= STO A[ANS⇒A|5.] M+[ANSM+|5.] %[ANS%|0.05]")]
    [InlineData("Decision: after RCL", "3 STO A 7= RCL A[A=|3.] x²=[A²=|9.] 7=RCL A ON/C +1=[ANS+1=|8.] RCL A STO B[A⇒B|3.] RCL A 5[_|5.] ON/C 7= RCL A √=[√ANS=|2.645751311]")]
    [InlineData("Decision: after RCL", "3 STO A RCL A ◀[A_|0.] ON/C RCL A =[A=|3.] RCL A RCL ANS[ANS=|3.]")]
    [InlineData("Own choice: RCL inside an equation", "3 STO A 5+RCL A[5+A_|0.] =[8.] 5 RCL A=[5A=|15.]")]
    [InlineData("Own choice: ALPHA begins a new equation", "3 STO A 5= ALPHA A[A_|0.] =[A=|3.]")]
    [InlineData("Own choice: waiting for a memory", "ALPHA{ALPHA DEG} ALPHA{DEG} STO{ALPHA DEG} 5[5.]{DEG} RCL{ALPHA DEG} +[5+_|0.]{DEG} STO SETUP[_FSE TAB|0   1]{DEG}")]
    [InlineData("Own choice: nothing is stored in ANS", "5 STO ANS[5=|5.] STO 2ndF{2ndF DEG}")]
    [InlineData("Own choice: a memory is a symbol", "3 STO A 2+ALPHA A DEL[2+_|0.]")]
    [InlineData("M Errors: Error 2; M stays: own choice", "9 Exp 99 M+[9. 99] 9 Exp 99 M+[Error 2|]{DEG M} ◀[9E99_|0.] RCL M ON/C RCL M[M=|9. 99]")]
    [InlineData("Own choice: an error stores nothing", "3 STO A 1÷0 STO A[Error 2|] ON/C RCL A[3.]")]
    public void Using(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("ALPHA A+1=")]
    [InlineData("5 STO A")]
    [InlineData("5 M+")]
    [InlineData("5 M−")]
    public void StoredEquationsAreCleared(string keys) =>
        Keys.Check("M Playback", $"1+2= {keys} ON/C{{DEG{(keys.Contains("M") ? " M" : "")}}} ▲[|0.]");

    [Theory]
    [InlineData("M Clearing: ON/C", "ON/C", true, true)]
    [InlineData("M Clearing: CA", "CA", true, false)]
    [InlineData("M Clearing: MODE 0", "MODE 0", true, false)]
    [InlineData("Own choice: HOME", "HOME", true, false)]
    [InlineData("Own choice: OFF", "OFF ON/C", true, false)]
    [InlineData("M Clearing: M-CLR 0 0", "M-CLR 0 0", false, false)]
    [InlineData("M Clearing: M-CLR 0 ENT", "M-CLR 0 ENT", false, false)]
    [InlineData("M Clearing: M-CLR 1 0", "M-CLR 1 0", false, false)]
    [InlineData("M Clearing: M-CLR 1 ENT", "M-CLR 1 ENT", false, false)]
    [InlineData("M Clearing: RESET", "RESET", false, false)]
    public void Clearing(string source, string keys, bool keepsM, bool keepsOthers)
    {
        var steps = $"DRG 5 STO M 6 STO A 7 STO Y 8 STO X {keys}[|0.]";
        var unit = keys is "RESET" or "M-CLR 1 0" or "M-CLR 1 ENT" ? "DEG" : "RAD"; // All settings.
        Keys.Check(source, $"{steps}{{{unit}{(keepsM ? " M" : "")}}} RCL M[{(keepsM ? "5." : "0.")}]");
        Keys.Check(source, $"{steps} RCL A[{(keepsOthers ? "6." : "0.")}] RCL Y[{(keepsOthers ? "7." : "0.")}] RCL X[{(keepsOthers ? "8." : "0.")}]");
    }
}
