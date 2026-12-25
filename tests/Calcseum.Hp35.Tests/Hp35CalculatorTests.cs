namespace Calcseum.Hp35.Tests;

public class Hp35CalculatorTests
{
    /// <summary>The cases that the web version passes too, see <see cref="DisplayCase"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void ShowsTheDisplaysOfTheSharedCases(string group, string source, string keys, string? displays, string? display)
    {
        var calculator = new Hp35Calculator();
        List<string> all = [Keys.ReadDisplay(calculator), .. calculator.Press(keys)];

        Assert.True(displays is null != display is null, "A case has either displays or display.");
        var expected = display ?? displays!;
        var actual = display is null
            ? string.Join(' ', all.TakeLast(expected.Split(' ').Length))
            : calculator.Display;
        Assert.True(expected == actual, $"{group}, {source}: {keys}\nexpected {expected}\nactual   {actual}");
    }

    public static IEnumerable<TheoryDataRow<string, string, string, string?, string?>> ReadSharedCases() =>
        DisplayCase.ReadAll().Select(row =>
            new TheoryDataRow<string, string, string, string?, string?>(
                row.Group, row.Source, row.Keys, row.Displays, row.Display));

    /// <summary>Notices when cases are lost. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        var cases = DisplayCase.ReadAll();
        var afterAnError = cases
            .Where(row => row.Group == "EveryKeyEndsTheBlinking")
            .Select(row => Keys.Parse(row.Keys).Last());

        Assert.True(cases.Length >= 300);
        Assert.True(cases.Count(row => row.Display is not null) >= 5);
        Assert.Equal(Enum.GetValues<Hp35Key>(), afterAnError.Order());
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Source));
    }

    /// <summary>INV-3: there is no global state.</summary>
    [Fact]
    public void TwoCalculatorsAreIndependent()
    {
        var first = new Hp35Calculator();
        var second = new Hp35Calculator();

        first.Press("12 ↑ 3");
        second.Press("1 ↑ 0 ÷");
        first.Press("+");

        Assert.Equal("15.", Keys.ReadDisplay(first));
        Assert.Equal("*0.", Keys.ReadDisplay(second));
    }

    /// <summary>INV-3: the engine runs without a user interface.</summary>
    [Fact]
    public void EngineReferencesOnlyTheRuntime() =>
        Assert.All(
            typeof(Hp35Calculator).Assembly.GetReferencedAssemblies(),
            assembly => Assert.StartsWith("System.", assembly.Name));
}
