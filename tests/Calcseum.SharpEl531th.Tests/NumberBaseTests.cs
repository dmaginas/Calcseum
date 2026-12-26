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
