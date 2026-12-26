namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-14. The sources are written as in <see cref="FunctionTests"/>.</summary>
public class MemoryTests
{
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
