namespace Calcseum.Datamath.Tests;

public class DatamathCalculatorTests
{
    /// <summary>The cases that the web version passes too, see <see cref="SharedCase"/>.</summary>
    [Theory]
    [MemberData(nameof(ReadSharedCases))]
    public void ShowsTheDisplaysOfTheSharedCases(string group, string source, string steps, string? display) =>
        Keys.AssertDisplays($"{group}, {source}", steps, display);

    public static IEnumerable<TheoryDataRow<string, string, string, string?>> ReadSharedCases() =>
        SharedCase.ReadAll().Select(row =>
            new TheoryDataRow<string, string, string, string?>(row.Group, row.Source, row.Steps, row.Display));

    /// <summary>Notices when cases are lost. New ones may be added.</summary>
    [Fact]
    public void SharedCasesAreCompleteAndNameTheirSource()
    {
        var cases = SharedCase.ReadAll();

        Assert.True(cases.Length >= 99);
        Assert.True(cases.Count(row => row.Display is not null) >= 3);
        Assert.DoesNotContain(cases, row => string.IsNullOrWhiteSpace(row.Source));
    }

    /// <summary>INV-3: two calculators do not share anything.</summary>
    [Fact]
    public void CalculatorsAreIndependent()
    {
        var first = new DatamathCalculator();
        first.Press(DatamathKey.Digit5);

        Assert.Equal("0.", new DatamathCalculator().Display.Trim());
        Assert.Equal("5.", first.Display.Trim());
    }
}
