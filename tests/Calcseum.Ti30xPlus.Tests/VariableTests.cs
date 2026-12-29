namespace Calcseum.Ti30xPlus.Tests;

/// <summary>The variables of story 10 (section Variables of ti30x-behaviour.md) where the shared file is too short.</summary>
public class VariableTests
{
    /// <summary>REQ-14, the check of the story: 15 sto→ x enter, then 2nd [recall] enter x² enter gives 15² with 225 (p. 12).</summary>
    [Fact]
    public void StoredValueIsRecalled() =>
        Keys.Check(
            "G p. 12",
            "15 sto→ x enter [15→x|15] 2nd recall <RECALL VAR; 1:x=15; 2:y=0; 3↓z=0> enter [15] x² enter [15²|225]");

    /// <summary>Own choice of story 1, for a recall: a paste that makes the entry too long shows Expression is too long.</summary>
    [Fact]
    public void RecallIntoAFullEntryIsTooLong()
    {
        var calculator = Keys.Check("Own choice: a paste is refused as for the history", "2 ÷ 3 sto→ x enter [2/3→x|0.666666667]");
        Keys.Press(calculator, string.Concat(Enumerable.Repeat("1", Entry.LargestSize - 5)));
        Keys.Check(calculator, "Own choice: a paste is refused as for the history", "2nd recall 1 <Error; Expression; is too long; >");
    }

    /// <summary>REQ-14: the eight variables are kept for each calculator on its own (INV-3).</summary>
    [Fact]
    public void CalculatorsKeepTheirOwnVariables()
    {
        var first = Keys.Check("G p. 12", "7 sto→ x enter [7→x|7]");
        var second = Keys.Check("G p. 6: each variable is 0 at the start", "x enter [x|0]");

        Keys.Check(first, "G p. 13", "x enter [x|7]");
        Keys.Check(second, "G p. 6", "2nd recall <RECALL VAR; 1:x=0; 2:y=0; 3↓z=0>");
    }

    /// <summary>D28 and own choices: a result in one line of RECALL VAR, as the dot font draws it.</summary>
    [Theory]
    [InlineData("n/d 1 ▼ 3", "1/3")]
    [InlineData("2nd √ 8", "2√2")]
    [InlineData("n/d 1 + 2nd √ 2 ▶ ▼ 2", "(1+√2)/2")]
    [InlineData("n/d π ▼ 2 ▶ + n/d π ▼ 3", "5π/6")]
    [InlineData("(−) n/d 2 ▼ 3", "⁻2/3")]
    [InlineData("1 − 2nd √ 8", "1-2√2")]
    [InlineData("2 ÷ 3 EE (−) 20", "6.666666667ᴇ19")]
    public void ShownValueStandsInOneLine(string keys, string shown)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, $"{keys} ▶ ▶ ▶ sto→ x enter 2nd recall");

        Assert.Equal($"1:x={shown}".Replace('⁻', '-').Replace('ᴇ', 'E'), calculator.Screen.Lines[1]);
        Assert.All(shown, character => Assert.True(DotFont.CanDraw(character), $"{character}"));
    }
}
