using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>REQ-11 of epic-web-version: the cases that the web version is to pass too, see <see cref="SharedCase"/>.</summary>
public partial class SharedCaseTests
{
    private const string Cases = "el-531th.json";
    private const string Bases = "el-531th-bases.json";
    private const string Statistics = "el-531th-statistics.json";

    [Theory]
    [MemberData(nameof(ReadCases), Cases)]
    public void ShowsTheDisplaysOfTheCases(string group, string source, string steps) => Keys.Check($"{group}, {source}", steps);

    [Theory]
    [MemberData(nameof(ReadCases), Bases)]
    public void ShowsTheDisplaysOfTheBases(string group, string source, string steps) => Keys.Check($"{group}, {source}", steps);

    [Theory]
    [MemberData(nameof(ReadCases), Statistics)]
    public void ShowsTheDisplaysOfTheStatistics(string group, string source, string steps) =>
        Keys.Check($"{group}, {source}", steps);

    public static IEnumerable<TheoryDataRow<string, string, string>> ReadCases(string file) =>
        SharedCase.ReadAll(file).Select(row => new TheoryDataRow<string, string, string>(row.Group, row.Source, row.Steps));

    /// <summary>Notices when cases are lost or in the wrong file. New ones may be added.</summary>
    /// <param name="moved">The cases that came from the test code on 2026-12-26.</param>
    [Theory]
    [InlineData(Cases, 424)]
    [InlineData(Bases, 97)]
    [InlineData(Statistics, 64)]
    public void CasesAreCompleteNamedAndInTheirFile(string file, int moved)
    {
        var cases = SharedCase.ReadAll(file);

        Assert.True(cases.Length >= moved, $"Only {cases.Length} cases in {file}");
        Assert.All(cases, row => Assert.True(IsNamed(row), $"{row} has no group or no source"));
        Assert.All(cases, row => Assert.True(FileOf(row.Steps) == file, $"{row} belongs into {FileOf(row.Steps)}"));
    }

    /// <summary>The rule of the files: statistics first, then the bases.</summary>
    [Theory]
    [InlineData("MODE 1 0[Stat 0|0.] 5 DATA[1.]", Statistics)]
    [InlineData("▶HEX 1 MODE 1 0[Stat 0|0.]", Statistics)]
    [InlineData("1+2 MODE1[_SD LINE QUAD|0  1    2]", Statistics)]
    [InlineData("MODE[_NORMAL STAT|0      1] 1 0[Stat 0|0.]", Statistics)]
    [InlineData("▶BIN 1[1]", Bases)]
    [InlineData("1 ▶DEC[1.]", Bases)]
    [InlineData("MODE[_NORMAL STAT|0      1]", Cases)]
    [InlineData("90 DRG▶[90▶RAD|1.570796327]", Cases)]
    public void CaseGoesIntoItsFile(string steps, string file) => Assert.Equal(file, FileOf(steps));

    /// <summary>
    /// INV-2: a case without a source, or with another field missing or added, fails while the file is read. A blank
    /// source fails the test of completeness.
    /// </summary>
    [Theory]
    [InlineData("""[{ "group": "Group", "steps": "1+2=[3.]" }]""")]
    [InlineData("""[{ "group": "Group", "source": null, "steps": "1+2=[3.]" }]""")]
    [InlineData("""[{ "source": "Source", "steps": "1+2=[3.]" }]""")]
    [InlineData("""[{ "group": "Group", "source": "Source", "steps": "1+2=[3.]", "expected": "3." }]""")]
    public void CaseWithAMissingFieldIsNotRead(string json) =>
        Assert.ThrowsAny<JsonException>(() => SharedCase.Read(new MemoryStream(Encoding.UTF8.GetBytes(json))));

    [Theory]
    [InlineData("Group", "")]
    [InlineData("Group", " ")]
    [InlineData(" ", "Source")]
    public void CaseWithABlankSourceIsNotNamed(string group, string source) =>
        Assert.False(IsNamed(new SharedCase(group, source, "1+2=[3.]")));

    /// <summary>Invented broken cases: a wrong display, an unknown key, and no display.</summary>
    [Theory]
    [InlineData("1+2=[4.]", "shows 3.")]
    [InlineData("1?2=[3.]", "unknown key")]
    [InlineData("1+2=[3.]?", "unknown key")]
    [InlineData("1+2=", "no display")]
    public void BrokenCaseFailsAndIsNamed(string steps, string problem)
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Keys.Check("Group, source", steps));

        Assert.Contains($"Group, source: {steps}", failure.Message);
        Assert.Contains(problem, failure.Message);
    }

    private static bool IsNamed(SharedCase row) => !string.IsNullOrWhiteSpace(row.Group) && !string.IsNullOrWhiteSpace(row.Source);

    private static string FileOf(string steps) =>
        ChoosesStatistics().IsMatch(steps) ? Statistics : PressesABase().IsMatch(steps) ? Bases : Cases;

    /// <summary>MODE, then 1; spaces, displays, and signs may stand between them.</summary>
    [GeneratedRegex(@"MODE(\s|\[[^\]]*\]|\{[^}]*\})*1")]
    private static partial Regex ChoosesStatistics();

    [GeneratedRegex("▶(BIN|PEN|OCT|HEX|DEC)")]
    private static partial Regex PressesABase();
}
