namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// The tests in the code name their source as mg880-behaviour.md does. For the cases in the file, see
/// <see cref="SharedCase"/>.
/// </summary>
public class Mg880CalculatorTests
{
    /// <summary>The cases that the web version is to pass too, see <see cref="SharedCase"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void ShowsTheDisplaysOfTheSharedCases(string group, string source, string steps) =>
        Keys.AssertDisplays($"{group}, {source}", steps);

    public static IEnumerable<TheoryDataRow<string, string, string>> ReadSharedCases() =>
        SharedCase.ReadAll().Select(row => new TheoryDataRow<string, string, string>(row.Group, row.Source, row.Steps));

    /// <summary>Notices when cases are lost. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirGroupAndSource()
    {
        var cases = SharedCase.ReadAll();

        Assert.True(cases.Length >= 120, $"Only {cases.Length} cases");
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Group) || string.IsNullOrWhiteSpace(row.Source));
    }

    /// <summary>Invented broken cases: a wrong display, an unknown key, and no display.</summary>
    [Theory]
    [InlineData("4-6=[-3.]", "shows -2.")]
    [InlineData("4X6=[-2.]", "unknown key")]
    [InlineData("4-6=[-2.]X", "unknown key")]
    [InlineData("4-6=", "no display")]
    public void BrokenCaseFailsAndIsNamed(string steps, string problem)
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Keys.AssertDisplays("Group, source", steps));

        Assert.Contains($"Group, source: {steps}", failure.Message);
        Assert.Contains(problem, failure.Message);
    }

    /// <summary>REQ-04. Own choice: E is in the first position, and the number at the right end.</summary>
    [Fact]
    public void ErrorUsesAll8Positions()
    {
        var player = new Player();
        Press(player, Mg880Key.Digit6, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);

        Assert.Equal("E      0.", player.Display);
    }

    /// <summary>REQ-04. H-1 p. 6, CQ-1 p. 14: only AC. GAME: own choice.</summary>
    [Fact]
    public void OnlyAllClearEndsAnError()
    {
        var player = new Player();
        Press(player, Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.AllClear]))
        {
            player.Press(key);
            Assert.Equal("E      0.", player.Display);
            Assert.True(player.Game.HasMemory);
        }

        player.Press(Mg880Key.AllClear);
        Assert.Equal("       0.", player.Display);
        Assert.False(player.Game.HasMemory);
        Press(player, Mg880Key.Digit4, Mg880Key.Equals);
        Assert.Equal("       4.", player.Display);
    }

    /// <summary>REQ-02, REQ-19. Own choice: GAME ends the calculation. Collector page: it clears the memory.</summary>
    [Fact]
    public void GameEndsTheCalculationAndAllClearLeadsBack()
    {
        var player = new Player("15");
        Press(player, Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Digit2, Mg880Key.Add, Mg880Key.Add);
        Assert.True(player.Game.HasConstant);
        player.StartGame();
        Assert.Equal("0≡     1", player.Display);
        Assert.False(player.Game.HasConstant);
        Assert.False(player.Game.HasMemory);

        player.Press(Mg880Key.DecimalPoint);
        Assert.Equal("1≡     1", player.Display);
        player.Press(Mg880Key.Add);
        Assert.Equal("        ", player.Display);
        player.WaitUntilLit();
        Assert.Equal("1≡      ", player.Display);

        player.Press(Mg880Key.AllClear);
        Assert.Equal("       0.", player.Display);
        Press(player, Mg880Key.MemoryRecall);
        Assert.Equal("       0.", player.Display);
        Press(player, Mg880Key.Digit3, Mg880Key.Equals);
        Assert.Equal("       3.", player.Display); // 2 + is gone.
    }

    private static void Press(Player player, params Mg880Key[] keys)
    {
        foreach (var key in keys)
        {
            player.Press(key);
        }
    }
}
