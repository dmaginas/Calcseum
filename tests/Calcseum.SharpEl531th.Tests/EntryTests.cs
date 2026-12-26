namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Entering, correcting, and recalling equations. "M" is what el531th-behaviour.md takes from the manual, "own choice"
/// a case of its section Own choices for story 1.
/// </summary>
public class EntryTests
{
    /// <summary>REQ-05.</summary>
    [Fact]
    public void OverwriteModeStaysUntilReset()
    {
        const string source = "M: 2ndF INS; ON/C: story, REQ-05";
        var calculator = Keys.Check(source, "[0.]");
        Assert.Equal(CursorForm.Insert, calculator.Display.CursorForm);

        Keys.Check(calculator, source, "INS 12+34 ON/C 56+7=▶ 8[8_6+7|0.]");
        Assert.Equal(CursorForm.Overwrite, calculator.Display.CursorForm);
        Keys.Check(calculator, source, "CA 56+7=▶ 8[8_6+7|0.]");

        Keys.Check(calculator, source, "RESET 56+7=▶ 8[8_56+7|0.]");
        Assert.Equal(CursorForm.Insert, calculator.Display.CursorForm);
        Keys.Check(calculator, source, "INS 9[89_6+7|0.] INS 1[891_6+7|0.]");
    }

    /// <summary>
    /// REQ-06. Each equation has 48 or 47 characters with its =: three of 47 fit into 142, three of 48 do not.
    /// </summary>
    [Theory]
    [InlineData(47, "[1+0000000000→|1.]")]
    [InlineData(48, "[2+0000000000→|2.]")]
    public void OldestEquationsGoFirst(int length, string oldest)
    {
        var calculator = Keys.Create();
        foreach (var first in new[] { 1, 2, 3 })
        {
            EnterLong(calculator, $"{first}+", length - 1);
            calculator.Press(El531thKey.Equals);
        }

        Keys.Check(calculator, "M: 142 characters for all stored equations; the = counts: own choice", $"2ndF▲{oldest}");
    }

    /// <summary>REQ-09.</summary>
    [Fact]
    public void EquationWith142CharactersIsAccepted()
    {
        var calculator = Keys.Create();
        EnterLong(calculator, "1+", 141);

        Keys.Check(calculator, "M Error 4; the = counts: own choice", "=[1+0000000000→|1.] ON/C ▲[1+0000000000→|1.]");
    }

    /// <summary>REQ-09, REQ-10.</summary>
    [Fact]
    public void EqualsAsCharacter143IsError4()
    {
        var calculator = Keys.Create();
        EnterLong(calculator, "1+", 142);

        Keys.Check(
            calculator, "M Error 4; the = counts: own choice",
            "[←00000000000_|0.] =[Error 4|] ◀[←00000000000_|0.] DEL =[1+0000000000→|1.]");
    }

    /// <summary>REQ-09. The character is not entered, wherever it was typed.</summary>
    [Theory]
    [InlineData("0")]
    [InlineData("+")]
    [InlineData("▶ 7")]
    [InlineData("◀ (")]
    [InlineData("ab/c")]
    [InlineData("D°M'S")]
    public void Character143IsError4(string keys)
    {
        var calculator = Keys.Create();
        EnterLong(calculator, "1+", 142);
        if (keys.Length > 1)
        {
            calculator.Press(El531thKey.Left);
        }

        Keys.Check(calculator, "Own choice: Error 4 at the entry", $"{keys}[Error 4|] ▶[←00000000000_|0.] DEL =[1.]");
    }

    /// <summary>The number in the lower line counts too: Exp enters three characters.</summary>
    [Fact]
    public void NumberUnderEntryCounts()
    {
        var calculator = Keys.Create();
        EnterLong(calculator, "1+", 138);
        Keys.Check(calculator, "Own choice: Error 4 at the entry", "+1[←0000000000+_|1.] Exp[Error 4|] ◀[←000000000+1_|0.]");
    }

    /// <summary>ANS has three characters.</summary>
    [Fact]
    public void AnswerCountsAsThreeCharacters()
    {
        var calculator = Keys.Create();
        calculator.Press(El531thKey.Add);
        for (var i = 0; i < 68; i++)
        {
            calculator.Press(El531thKey.Digit1);
            calculator.Press(El531thKey.Add);
        }

        Keys.Check(calculator, "Own choice: ANS counts as three", "1[1.] =[ANS+1+1+1+1+→|69.] ◀ +[←+1+1+1+1+1+_|0.] 1[Error 4|]");
    }

    /// <summary>REQ-04: + and K are two characters more.</summary>
    [Fact]
    public void ConstantCountsForError4()
    {
        var calculator = Keys.Check("M [3]", "1+2=[3.] 5▶[5.] ◀");
        for (var i = 0; i < 139; i++)
        {
            calculator.Press(El531thKey.Digit0);
        }

        Keys.Check(calculator, "Own choice: Error 4", "=[Error 4|] ◀[←00000000005_|0.]");
    }

    /// <summary>REQ-23.</summary>
    [Theory]
    [InlineData("M Clearing: ON/C", "ON/C", true, true, true)]
    [InlineData("M Clearing: CA", "CA", false, false, true)]
    [InlineData("M Clearing: MODE 0", "MODE 0", false, false, true)]
    [InlineData("M Clearing: MODE 0", "MODE ENT", false, false, true)]
    [InlineData("Own choice: HOME", "HOME", false, false, true)]
    [InlineData("Own choice: OFF", "OFF ON/C", false, false, true)]
    [InlineData("M Clearing: M-CLR 0 0", "M-CLR 0 0", false, false, true)]
    [InlineData("M Clearing: M-CLR 0 ENT", "M-CLR 0 ENT", false, false, true)]
    [InlineData("M Clearing: M-CLR 1 0", "M-CLR 1 0", false, false, false)]
    [InlineData("M Clearing: M-CLR 1 ENT", "M-CLR 1 ENT", false, false, false)]
    [InlineData("M Menus: ◀ ▶ ENT", "M-CLR ▶ ENT ENT", false, false, false)]
    [InlineData("M Clearing: RESET", "RESET", false, false, false)]
    public void Clearing(string source, string keys, bool keepsAnswer, bool keepsEquations, bool keepsSettings)
    {
        foreach (var before in new[] { "", "5×6", "5÷0=" })
        {
            var start = $"SETUP 0 0 SETUP 1 2 3+4=[7.00] {before} {keys}[|0.]";
            var settings = keepsSettings ? "FIX DEG" : "DEG";
            var stored = keepsSettings ? "7.00" : "7.";
            Keys.Check(source, start + (keepsEquations ? $"{{{settings} ▲}}▲[3+4=|{stored}]" : $"{{{settings}}}▲[|0.]"));

            var answer = (keepsAnswer, keepsSettings) switch { (true, _) => "8.00", (_, true) => "1.00", _ => "1." };
            Keys.Check(source, $"{start} +1=[{answer}]");
            Keys.Check(source, $"{start} 5=[5=|{(keepsSettings ? "5.00" : "5.")}]");
            Keys.Check(
                $"{source}; TAB 9 after RESET: own choice",
                $"{start} SETUP 0 0 3+4=[{(keepsSettings ? "7.00" : "7.000000000")}]");
        }
    }

    /// <summary>
    /// Own choice: the labels of the statistics, STAT VAR, and ALPHA before a logical operation have no effect in the normal
    /// mode.
    /// </summary>
    [Fact]
    public void StatisticsLabelsDoNothingInTheNormalMode()
    {
        El531thKey[] afterSecondFunction =
        [
            El531thKey.Alpha, El531thKey.OpenParenthesis, El531thKey.CloseParenthesis,
        ];
        El531thKey[] afterAlpha =
        [
            .. Enum.GetValues<El531thKey>().Where(key => key <= El531thKey.Digit9), El531thKey.DecimalPoint,
            El531thKey.ChangeSign, El531thKey.Multiply, El531thKey.Divide, El531thKey.OpenParenthesis,
            El531thKey.CloseParenthesis, El531thKey.Hyperbolic, El531thKey.Sine, El531thKey.Cosine, El531thKey.Tangent,
            El531thKey.Pi,
        ];
        El531thKey[][] sequences =
        [
            .. afterSecondFunction.Select(key => new[] { El531thKey.SecondFunction, key }),
            .. afterAlpha.Select(key => new[] { El531thKey.Alpha, key }),
        ];
        foreach (var keys in sequences)
        {
            foreach (var before in new[] { "[|0.]", "3+4[3+_|4.]", "3+4=[3+4=|7.]", "1÷0=[Error 2|]", "SETUP[_FSE TAB|0   1]" })
            {
                if (keys[0] == El531thKey.Alpha && before.StartsWith("SETUP", StringComparison.Ordinal))
                {
                    continue; // In a menu there is no ALPHA, so a digit after it chooses an item.
                }

                var calculator = Keys.Check("Own choice", before);
                var expected = calculator.Display;
                foreach (var key in keys)
                {
                    calculator.Press(key);
                }

                Assert.True(expected == calculator.Display, $"{string.Join(' ', keys)} after {before}");
            }
        }
    }

    /// <summary>Own choice: after an error and in a menu, the keys for functions and memories have no effect.</summary>
    [Theory]
    [InlineData("1÷0=[Error 2|]")]
    [InlineData("SETUP[_FSE TAB|0   1]")]
    [InlineData("RANDOM ENT[RAN|0.]")]
    public void FunctionsNeedAnEquation(string before)
    {
        string[] keys =
        [
            "hyp", "archyp", "sin", "sin⁻¹", "π", "DRG", "DRG▶", "yˣ", "ˣ√", "√", "x²", "x⁻¹", "n!", "nCr", "nPr", "%", "MDF",
            "RANDOM", ",", "→rθ", "→xy", "←,→", "M+", "M−", "ALPHA", "STO", "RCL", "ab/c", "d/c", "D°M'S", "↔DEG",
        ];
        foreach (var key in keys)
        {
            var calculator = Keys.Check("Own choice", before);
            var expected = calculator.Display;
            Keys.Check(calculator, $"Own choice: {key}", $"{key}{before[before.IndexOf('[')..]}");
            Assert.Equal(expected, calculator.Display);
        }
    }

    [Fact]
    public void UnknownKeyIsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Keys.Create().Press((El531thKey)99));

    /// <summary>Enters an equation of this length whose value is its first number: zeros fill it.</summary>
    private static void EnterLong(El531thCalculator calculator, string start, int length)
    {
        Keys.Check(calculator, "Preparation", $"ON/C {start}0[0.] ◀▶"); // Now each digit goes into the equation.
        for (var i = start.Length + 1; i < length; i++)
        {
            calculator.Press(El531thKey.Digit0);
        }
    }
}
