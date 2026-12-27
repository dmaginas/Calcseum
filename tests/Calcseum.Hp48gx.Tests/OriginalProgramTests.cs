using System.Globalization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// The emulator with the original program, see <see cref="OriginalProgram"/>. The numbers of the requirements are those
/// of the epic of the HP 48GX.
/// </summary>
public class OriginalProgramTests
{
    /// <summary>REQ-06, REQ-29: the results that the guides of HP print.</summary>
    [Theory]
    [MemberData(nameof(ReadCaseNames))]
    public void ShowsTheDisplaysOfTheSharedCases(string id)
    {
        var row = SharedCase.ReadAll().Single(row => row.Id == id);
        var program = OriginalProgram.StartWithEmptyStack();
        foreach (var step in row.Steps)
        {
            program.Press(step.Keys);
            var actual = program.Read();
            Assert.True(IsAsExpected(step, actual, out var expected), $"{id}, {row.Source}: {step.Keys}\nexpected {expected}\nactual\n{actual}");
        }
    }

    public static IEnumerable<TheoryDataRow<string>> ReadCaseNames() =>
        SharedCase.ReadAll().Select(row => new TheoryDataRow<string>(row.Id));

    /// <summary>REQ-29: notices when cases are lost, also without the ROM. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        // All cases of hp48gx-behaviour.md except C24 and C37, which revision K shows in another way than the guides.
        var known = Enumerable.Range(1, 44).Except([24, 37]).Select(number => $"C{number:D2}");

        var cases = SharedCase.ReadAll();

        Assert.Empty(known.Except(cases.Select(row => row.Id)));
        Assert.Equal(cases.Length, cases.DistinctBy(row => row.Id).Count());
        Assert.All(cases, row => Assert.Matches(@"^(UG|QSG) \S", row.Source));
        Assert.All(cases, row => Assert.NotEmpty(row.Steps));
        Assert.All(cases.SelectMany(row => row.Steps), step => Assert.True(step.ExpectsSomething, step.Keys));
        Assert.All(cases.SelectMany(row => row.Steps), step => Assert.All(KeyText.Parse(step.Keys), _ => { }));
    }

    /// <summary>REQ-06: UG 5-18 and A-10 (question, YES and NO), UG B-5 (message), hp48gx-hardware.md, section 8 (order).</summary>
    [Fact]
    public void FirstStartAsksAndClearsTheMemory()
    {
        var program = OriginalProgram.Start();
        var question = program.Read();
        Assert.True(question.Shows("Try To Recover Memory?"), question.ToString());
        Assert.Equal(["YES", "", "", "", "", "NO"], question.Menu);

        program.AnswerNo();
        var message = program.Read();
        Assert.True(message.Shows("Memory Clear"), message.ToString());

        program.Press("ON");
        var stack = program.Read();
        Assert.False(stack.Shows("Memory Clear"), stack.ToString());
        Assert.True(stack.Shows("{ HOME }"), stack.ToString());
        Assert.Equal(["4:", "3:", "2:", "1:"], stack.Lines.Select(line => line.Text));
    }

    /// <summary>REQ-06: hp48gx-hardware.md, section 8, and UG A-11.</summary>
    [Fact]
    public void OwnTestOfTheRomPasses()
    {
        var program = OriginalProgram.StartWithEmptyStack();

        program.TapWithOn(Hp48gxKey.D);
        program.Tap(Hp48gxKey.C);
        program.Emulator.Advance(TimeSpan.FromSeconds(20));

        var text = program.Read();
        Assert.True(text.Shows("IROM OK"), text.ToString());
    }

    /// <summary>REQ-05: UG A-11: the keyboard test of the calculator wants the 49 keys row by row from the upper left.</summary>
    [Fact]
    public void KeyboardTestOfTheProgramFindsAllKeys()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.TapWithOn(Hp48gxKey.D);
        program.Tap(Hp48gxKey.E);
        Assert.True(program.Read().Shows("KBD1"), program.Read().ToString());

        foreach (var key in Enum.GetValues<Hp48gxKey>())
        {
            Assert.False(program.Read().Shows("KBD1 OK"), $"The test ends before {key}.");
            program.Tap(key);
        }

        var text = program.Read();
        Assert.True(text.Shows("KBD1 OK"), text.ToString());
    }

    /// <summary>REQ-05, own choice: hp48gx-hardware.md, key queue.</summary>
    [Fact]
    public void ShortPressCountsOnce()
    {
        var emulator = StartToType(out var program);

        emulator.Press(Hp48gxKey.Digit7);
        emulator.Advance(TimeSpan.FromMilliseconds(1));
        emulator.Release(Hp48gxKey.Digit7);

        Assert.Equal("7◆", ReadCommandLine(program));
    }

    /// <summary>REQ-05: hp48gx-hardware.md, section 4.3: holding causes no further interrupt.</summary>
    [Fact]
    public void HeldDigitCountsOnce()
    {
        var emulator = StartToType(out var program);

        emulator.Press(Hp48gxKey.Digit7);
        emulator.Advance(TimeSpan.FromSeconds(3));
        emulator.Release(Hp48gxKey.Digit7);

        Assert.Equal("7◆", ReadCommandLine(program));
    }

    /// <summary>REQ-05, own choice: hp48gx-hardware.md, key queue. No time passes between the keys.</summary>
    [Theory]
    [InlineData("1234567890", "1234567890◆")]
    [InlineData("55", "55◆")]
    [InlineData("11223344", "11223344◆")]
    [InlineData("1111111111", "1111111111◆")]
    public void QuickKeysAllCountInTheirOrder(string keys, string expected)
    {
        var emulator = StartToType(out var program);

        foreach (var (key, _) in KeyText.Parse(keys))
        {
            emulator.Press(key);
            emulator.Release(key);
        }

        emulator.Advance(TimeSpan.FromSeconds(5));

        Assert.Equal(expected, ReadCommandLine(program));
    }

    /// <summary>
    /// REQ-05, own choice: hp48gx-hardware.md, key queue. Switched off (QSG 1-3), the display shows nothing, and the program
    /// looks only at ON (section 5.3).
    /// </summary>
    [Fact]
    public void SwitchedOffProgramSeesOnlyOn()
    {
        var emulator = StartToType(out var program);
        program.Press("RS(ON)");
        Assert.True(program.Look().IsLight);

        emulator.Press(Hp48gxKey.Digit7);
        emulator.Release(Hp48gxKey.Digit7);
        emulator.Advance(TimeSpan.FromSeconds(1));
        Assert.True(program.Look().IsLight);

        program.Press("ON");
        Assert.Equal(["4:", "3:", "2:", "1:"], program.Read().Lines.Select(line => line.Text));

        program.Press("8");
        Assert.Equal("8◆", ReadCommandLine(program));
    }

    /// <summary>REQ-09: hp48gx-hardware.md, section 9.2: the file in the folder is revision K.</summary>
    [Fact]
    public void RomFileNamesItsRevision() => Assert.Equal('K', OriginalProgram.ReadFile().Rom!.Revision);

    private static Hp48gxEmulator StartToType(out OriginalProgram program)
    {
        program = OriginalProgram.StartWithEmptyStack();
        return program.Emulator;
    }

    private static string ReadCommandLine(OriginalProgram program) => program.Read().Lines[^1].Text;

    private static bool IsAsExpected(CaseStep step, DisplayText actual, out string expected)
    {
        expected = string.Join('\n', new[]
        {
            string.Join('\n', step.Lines ?? []), step.Text, string.Join('\n', step.Shows ?? []),
            step.Menu is null ? null : "menu " + string.Join(" | ", step.Menu),
        }.Where(text => !string.IsNullOrEmpty(text)));

        var lines = step.Lines ?? [];
        var areLinesRight = actual.Lines.Length >= lines.Length
            && lines.Zip(actual.Lines.TakeLast(lines.Length)).All(pair => IsLine(pair.First, pair.Second));
        var isTextRight = step.Text is null || (actual.Lines.Length > 0
            && string.Concat(actual.Lines.Select(line => WithoutSpaces(line.Text)))
                .EndsWith(WithoutSpaces(actual.Lines[^1].Font.Simplify(step.Text)), StringComparison.Ordinal));
        var isMenuRight = (step.Menu ?? []).Zip(actual.Menu).All(pair => actual.IsLabel(pair.First)(pair.Second));
        return areLinesRight && isTextRight && isMenuRight && (step.Shows ?? []).All(actual.Shows);
    }

    private static bool IsLine(string expected, TextLine actual)
    {
        if (expected.EndsWith('…'))
        {
            return actual.Text.StartsWith(actual.Font.Simplify(expected[..^1]), StringComparison.Ordinal);
        }

        if (expected.Split('≈') is not [var level, var number])
        {
            return actual.Text == actual.Font.Simplify(expected);
        }

        var decimals = number.Length - number.IndexOf('.') - 1;
        return actual.Text.StartsWith(level, StringComparison.Ordinal)
            && decimal.TryParse(actual.Text[level.Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            && Math.Round(value, decimals, MidpointRounding.AwayFromZero) == decimal.Parse(number, CultureInfo.InvariantCulture);
    }

    private static string WithoutSpaces(string text) => text.Replace(" ", "", StringComparison.Ordinal);
}
