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

    /// <summary>The calculated table in the section Statistics.</summary>
    [Theory]
    [InlineData(3, "1.527593357", "0.497593536", "0.999249763", "11.1793427", "3.775956534", "2.8", "29.81619914")]
    [InlineData(4, "-0.123490477", "8.693134877", "0.856569719", "11.92775338", "3.204443775", "0.899961934", "47.12304319")]
    [InlineData(5, "2.102216408", "1.193342928", "0.967713429", "10.99363855", "3.694742613", "0.899961934", "9.888381521")]
    [InlineData(6, "14.2888322", "-13.92006803", "-0.716881171", "10.80881519", "3.245654616", "0.473333333", "12.76666667")]
    public void CalculatedRegressions(int mode, string a, string b, string r, string y, string x, string mean, string sum) =>
        Keys.Check("Mathematics", $"MODE 1 {mode}[Stat {mode}|0.] {TestData}[DATA SET=|4.] RCL a[{a}] RCL b[{b}] RCL r[{r}]"
            + $" 4 y'[4y'|{y}] 10 x'[10x'|{x}] ←,→[10x'|{x}] RCL x̄[{mean}] RCL Σxy[{sum}]");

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
