namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Entering, correcting, and recalling equations. "M" is what el531th-behaviour.md takes from the manual, "own choice"
/// a case of its section Own choices for story 1.
/// </summary>
public class EntryTests
{
    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("M Display (arrows); visible part: own choice", "123+456−78×[123+456−78×_|0.] 9[123+456−78×_|9.] ÷[←3+456−78×9÷_|0.]")]
    [InlineData("M Display (arrows); visible part: own choice", "123+456−78×9=[123+456−78×9→|-123.]")]
    [InlineData("M Display (arrows); visible part: own choice", "123+456−78×90= ◀[←3+456−78×90_|0.] ◀◀[123+456−78×_9→|0.] ◀◀[123+456−7_8×9→|0.]")]
    [InlineData("M Display (arrows); visible part: own choice", "123+456−78×90= ▶[_123+456−78×9→|0.]")]
    public void LongEquationShowsAPart(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-05.</summary>
    [Theory]
    [InlineData("M; cursor after a result: own choice", "3×5+2=[17.] ◀[3×5+2_|0.] ◀◀◀[3×_5+2|0.] DEL[3×_+2|0.] 6[3×6_+2|0.] =[3×6+2=|20.]")]
    [InlineData("M; cursor after a result: own choice", "3×5+2= ◀◀◀◀ INS 6[3×6_+2|0.] =[3×6+2=|20.]")]
    [InlineData("M; cursor after a result: own choice", "3×5+2= ▶[_3×5+2|0.] ▶▶ DEL 6=[20.]")]
    [InlineData("M: DEL at the right end", "12+3=◀[12+3_|0.] DEL[12+_|0.] DEL[12_|0.] DEL[1_|0.] DEL[|0.] DEL[|0.]")]
    [InlineData("M: DEL at the right end", "12+34 DEL[12+_|3.] DEL[12+_|0.] DEL[12_|0.]")]
    [InlineData("Own choice: DEL after a result", "3×5+2= DEL[3×5+_|0.] 4=[19.]")]
    [InlineData("Own choice: DEL in a number", "+/−1.5 Exp +/−12[-1.5 -12] DEL[-1.5 -01] DEL[-1.5 -00] DEL[-1.5 00] DEL[-1.5] DEL[-1.] DEL[-1.] DEL[-0.] DEL[|0.]")]
    [InlineData("Own choice: a digit after a number in the equation", "12+ DEL 3[123_|0.] =[123.]")]
    [InlineData("Own choice: ◀ closes the entry, ▶ at the end keeps it", "12+34▶[12+_|34.] ◀[12+3_4|0.] ▶[12+34_|0.] ▶[12+34_|0.]")]
    [InlineData("Own choice: ◀ and ▶ without an equation", "◀[|0.] ▶[|0.]")]
    [InlineData("Own choice: ◀ stops at the beginning", "1+2=▶◀[_1+2|0.]")]
    [InlineData("Own choice: ANS is one symbol", "+5=[ANS+5=|5.] ◀◀◀◀[_ANS+5|0.] ▶[ANS_+5|0.] ◀ DEL[_+5|0.]")]
    [InlineData("M: overwriting changes the data under the cursor", "INS 3+5=◀◀[3+_5|0.] ×[3+×_|0.] ▶[3+×_|0.]")]
    [InlineData("M: overwriting changes the data under the cursor", "INS 3+5=▶▶[3_+5|0.] ×[3×_5|0.] =[3×5=|15.]")]
    [InlineData("Own choice: an operation directly before another one", "3×5=▶▶[3_×5|0.] +[3+_×5|0.] −[3−_×5|0.] =[Error 1|] ◀[3−_×5|0.]")]
    public void Editing(string source, string steps) => Keys.Check(source, steps);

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

    [Theory]
    [InlineData("Own choice: 10 digits", "12345678901[1'234'567'890.]")]
    [InlineData("Own choice: 10 digits", "0.1234567890[0.123456789]")]
    [InlineData("Own choice: second decimal point", "1.2.3[1.23]")]
    [InlineData("Own choice: leading zeros", "007[7.] ON/C 00.50[0.50] ON/C .5[0.5]")]
    [InlineData("Own choice: exponent", "2 Exp[2. 00] 1[2. 01] 2[2. 12] 3[2. 23] . Exp[2. 23] +/−[2. -23] +/−[2. 23]")]
    [InlineData("Own choice: Exp without a number", "Exp 3[1. 03] =[1E03=|1'000.] ON/C +/− Exp 2[-1. 02]")]
    [InlineData("Own choice: +/−", "+/−[-0.] +/−[|0.] 5+/−[-5.] +/−[5.]")]
    [InlineData("Own choice: +/− before a parenthesis", "+/−(1+2)×2=[-(1+2)×2=|-6.]")]
    [InlineData("Own choice: two operations in a row", "5+−×2=[5×2=|10.]")]
    [InlineData("Own choice: two operations in a row", "42×+/−5=[42×-5=|-210.]")]
    public void Entering(string source, string steps) => Keys.Check(source, steps);

    [Theory]
    [InlineData("Own choice: = without an entry", "=[|0.] 3+4=[7.] =[3+4=|7.] =[3+4=|7.] ▲[3+4=|7.]")]
    [InlineData("Own choice: a digit after a result", "3+4= 5[_|5.] ×2=[5×2=|10.]")]
    [InlineData("Own choice: ( and +/− after a result", "3+4= (1+1)×2=[(1+1)×2=|4.] +/−6[_|-6.]")]
    [InlineData("Own choice: an operation after a result", "3+4= ×[ANS×_|0.] −[ANS−_|0.] 5=[ANS−5=|2.]")]
    [InlineData("Own choice: an operation with a cleared display", "+5=[ANS+5=|5.] ON/C ×3=[ANS×3=|15.]")]
    public void AfterAResult(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-04.</summary>
    [Theory]
    [InlineData("Own choice: the operation calculated last", "45+285÷3=[140.] 4=[4+K=|99.]")]
    [InlineData("Own choice: the operation calculated last", "3(5+2)=[21.] 4=[K×4=|12.]")]
    [InlineData("M [3]: the constant stays", "34+57= 45=[102.] 1=[1+K=|58.] +/−7=[-7+K=|50.]")]
    [InlineData("M [3]: the constant stays", "68×25= 40=[2'720.] 2=[K×2=|136.]")]
    [InlineData("Own choice: ON/C ends the constant", "34+57= ON/C 45=[45=|45.]")]
    [InlineData("Own choice: an error ends the constant", "34+57= 1÷0= ◀ DEL DEL DEL DEL 45=[45=|45.]")]
    [InlineData("Own choice: K carries its value", "34+57= 45= 2×3= ▲[45+K=|102.] ◀ +1=[45+K+1=|103.]")]
    [InlineData("Own choice: constant after a chain", "6+4= +5= 3=[3+K=|8.]")]
    public void Constant(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-06.</summary>
    [Theory]
    [InlineData("Own choice: ▲ after ON/C; ▲ and ▼ at the ends", "1+2= 3+4= ON/C{DEG ▲} ▲[3+4=|7.] ▲[1+2=|3.] ▲[1+2=|3.] ▼▼[3+4=|7.] ▼[3+4=|7.]")]
    [InlineData("Own choice: ▲ or ▼ during an entry", "1+2= 3+4= 5+6▲[3+4=|7.] ON/C 5+6▼[3+4=|7.]")]
    [InlineData("Own choice: ▲ without a stored equation", "5+6▲[5+_|6.] 2ndF▲[5+_|6.]")]
    [InlineData("Own choice: typing after a recall", "3×5= ON/C ▲ +2[3×5+_|2.] =[3×5+2=|17.] ▲ 6[3×56_|0.]")]
    [InlineData("Own choice: ◀ and ▶ after a recall", "3×5= ON/C ▲◀[3×5_|0.] ▲▶[_3×5|0.]")]
    [InlineData("M: ANS clears the stored equations; own choice: it is not stored", "1+2= +4=[7.]{DEG} ▲[ANS+4=|7.] 2ndF▲[ANS+4=|7.]")]
    public void Playback(string source, string steps) => Keys.Check(source, steps);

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

    [Theory]
    [InlineData("Own choice: OFF", "1+2 OFF[|]{} 5+HOME RESET 2ndF[|]{} ON/C[|0.]{DEG}")]
    [InlineData("Own choice: MODE 1", "1+2 MODE 1[1+_|2.] =[3.]{DEG} MODE ▶ ENT[1+2=|3.] ON/C ▲[1+2=|3.]")]
    [InlineData("M: ON/C leaves the menu", "1+2= SETUP ON/C[1+2=|3.] SETUP 0 ON/C[1+2=|3.]{DEG} SETUP 1 ON/C[1+2=|3.] MODE ON/C[1+2=|3.] M-CLR ON/C M-CLR 1 ON/C[1+2=|3.] +4=[7.]")]
    [InlineData("Own choice: SET UP during an entry", "1+2 SETUP 0 1[1+_|2.]{SCI DEG} SETUP 1 1 3=[2.4 01]")]
    [InlineData("Own choice: 2ndF twice", "2ndF{2ndF DEG} 2ndF{DEG} 1+2=[3.]")]
    [InlineData("Own choice: 2ndF before a key without a second label", "2ndF 2[2.]{DEG}")]
    public void MenusAndSecondFunction(string source, string steps) => Keys.Check(source, steps);

    /// <summary>The cursor in a menu stands on the item for ENT.</summary>
    [Theory]
    [InlineData("M Menus", "SETUP[_FSE TAB|0   1]{DEG} ▶[FSE _TAB|0   1] ▶[FSE _TAB|0   1] ◀[_FSE TAB|0   1] 5▲▼[_FSE TAB|0   1]")]
    [InlineData("M Menus", "SETUP 0[_FIX SCI ENG|0   1   2]{DEG ▼} ▼[_NORM1 NORM2|3     4]{DEG ▲} ▶[NORM1 _NORM2|3     4] ▲[_FIX SCI ENG|0   1   2] 7[_FIX SCI ENG|0   1   2] ▼ 0{FIX DEG}")]
    [InlineData("M Menus; own words", "SETUP 1[TAB 0-9|] ENT ◀ + ▼[TAB 0-9|] 4[|0.]")]
    [InlineData("M Menus; own words", "M-CLR[_MEM RESET|0   1] 0[_CLEAR MEM?|0] 1[_CLEAR MEM?|0] ON/C M-CLR 1[_RESET?|0]")]
    [InlineData("M Clearing; own words", "MODE[_NORMAL STAT|0      1]")]
    [InlineData("Own choice: 2ndF in a menu", "1+2 SETUP INS 2ndF▲[_FSE TAB|0   1] M-CLR[_MEM RESET|0   1] SETUP[_FSE TAB|0   1] CA[|0.]")]
    public void MenusShowTheirItems(string source, string steps) => Keys.Check(source, steps);

    /// <summary>
    /// Own choice: the keys of the later stories have no effect: fractions, time, number bases, and statistics, also as
    /// labels for 2ndF and ALPHA.
    /// </summary>
    [Fact]
    public void KeysOfLaterStoriesDoNothing()
    {
        El531thKey[] alone = [El531thKey.Fraction, El531thKey.Sexagesimal];
        El531thKey[] afterSecondFunction =
        [
            .. alone, El531thKey.Alpha, El531thKey.Add, El531thKey.Subtract, El531thKey.Multiply, El531thKey.Divide,
            El531thKey.OpenParenthesis, El531thKey.CloseParenthesis, El531thKey.Equals,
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
            .. alone.Select(key => new[] { key }),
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
            "RANDOM", ",", "→rθ", "→xy", "←,→", "M+", "M−", "ALPHA", "STO", "RCL",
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
