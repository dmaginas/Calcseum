using System.Text;
using System.Text.Json;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>The cases of <c>tests/cases/ti-30x-plus.json</c>, see <see cref="SharedCase"/>.</summary>
public class SharedCaseTests
{
    private const string Cases = "ti-30x-plus.json";

    /// <summary>The 35 rows of the table Examples are in the file, some of them together in one case.</summary>
    private const int ExampleCases = 30;

    /// <summary>The 11 rows of the table Examples of the guidebook for story 2, each with its toggle in one case.</summary>
    private const int ExampleCasesOfStory2 = 6;

    /// <summary>The 7 rows of the table Examples of the guidebook for story 10, one chain of "then" in two cases.</summary>
    private const int ExampleCasesOfStory10 = 2;

    /// <summary>The 16 rows of the table Examples of the guidebook for story 11, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory11 = 5;

    /// <summary>The 13 rows of the table Examples of the guidebook for story 12, one "then" in the case before it.</summary>
    private const int ExampleCasesOfStory12 = 12;

    /// <summary>The 28 rows of the table Examples of the guidebook for story 9, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory9 = 9;

    /// <summary>The 5 rows of the table Examples of the guidebook for story 13, each "then" in the case before it.</summary>
    private const int ExampleCasesOfStory13 = 3;

    /// <summary>The 18 rows of the table Examples of the guidebook for story 14, some of them together in one case.</summary>
    private const int ExampleCasesOfStory14 = 11;

    /// <summary>The 8 rows of the table Examples of the guidebook for story 15, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory15 = 3;

    /// <summary>The 12 rows of the table Examples of the guidebook for story 3, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory3 = 8;

    /// <summary>The 15 rows of the table Examples of the guidebook for story 16, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory16 = 4;

    /// <summary>The 7 rows of the table Examples of the guidebook for story 17, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory17 = 2;

    /// <summary>The 10 rows of the table Examples of the guidebook for story 18, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory18 = 2;

    /// <summary>The 7 rows of the table Examples of the guidebook for story 20, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory20 = 2;

    /// <summary>The 5 rows of the table Examples of the guidebook for story 19 are one chain of "then".</summary>
    private const int ExampleCasesOfStory19 = 1;

    /// <summary>The 16 rows of the table Examples of the guidebook for story 4, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory4 = 3;

    /// <summary>The 11 rows of the table Examples of the guidebook for story 21 are one chain of "then".</summary>
    private const int ExampleCasesOfStory21 = 1;

    /// <summary>The 8 rows of the table Examples of the guidebook for story 22, the chains of "then" and of clear together.</summary>
    private const int ExampleCasesOfStory22 = 2;

    /// <summary>The 7 rows of the table Examples of the guidebook for story 23 are one chain of "then".</summary>
    private const int ExampleCasesOfStory23 = 1;

    /// <summary>The 9 rows of the table Examples of the guidebook for story 5, the chain of "then" together.</summary>
    private const int ExampleCasesOfStory5 = 8;

    /// <summary>The 11 rows of the table Examples of the guidebook for story 24, the chains of "then" together.</summary>
    private const int ExampleCasesOfStory24 = 5;

    /// <summary>
    /// The cases for the table Values of story 19, one for each input, and further ones that fill a list; the group holds no
    /// own choices.
    /// </summary>
    private const int ValueCasesOfStory19 = 30;

    [Theory]
    [MemberData(nameof(ReadCases))]
    public void ShowsTheScreensOfTheCases(string group, string source, string steps) =>
        Keys.Check($"{group}, {source}", steps);

    public static IEnumerable<TheoryDataRow<string, string, string>> ReadCases() =>
        SharedCase.ReadAll(Cases).Select(row => new TheoryDataRow<string, string, string>(row.Group, row.Source, row.Steps));

    /// <summary>
    /// INV-2: each case names its group and its source; the examples of the guidebook for the stories 1 to 5 and 9 to 24 are
    /// all there.
    /// </summary>
    [Fact]
    public void CasesAreCompleteAndNamed()
    {
        var cases = SharedCase.ReadAll(Cases);

        Assert.All(cases, row => Assert.False(string.IsNullOrWhiteSpace(row.Group), $"{row} has no group"));
        Assert.All(cases, row => Assert.Matches(@"^(G p\. \d|G [A-Z]|D\d|NIST SP 811|Own choice: )", row.Source));
        Assert.True(cases.Count(row => row.Group == "REQ-02, 03, 05, 09, 12 Examples") >= ExampleCases);
        Assert.True(cases.Count(row => row.Group == "REQ-12, 13 Examples") >= ExampleCasesOfStory2);
        Assert.True(cases.Count(row => row.Group == "REQ-14 Examples") >= ExampleCasesOfStory10);
        Assert.True(cases.Count(row => row.Group == "REQ-11 Examples") >= ExampleCasesOfStory11);
        Assert.True(cases.Count(row => row.Group == "REQ-04, 05 Examples") >= ExampleCasesOfStory12);
        Assert.True(cases.Count(row => row.Group == "REQ-08, 09 Examples") >= ExampleCasesOfStory9);
        Assert.True(cases.Count(row => row.Group == "REQ-08, 09 Examples of story 13") >= ExampleCasesOfStory13);
        Assert.True(cases.Count(row => row.Group == "REQ-08, 09 Examples of story 14") >= ExampleCasesOfStory14);
        Assert.True(cases.Count(row => row.Group == "REQ-08, 09 Examples of story 15") >= ExampleCasesOfStory15);
        Assert.True(cases.Count(row => row.Group == "REQ-08, 16 Examples") >= ExampleCasesOfStory3);
        Assert.True(cases.Count(row => row.Group == "REQ-15 Examples") >= ExampleCasesOfStory16);
        Assert.True(cases.Count(row => row.Group == "REQ-15 Examples of story 17") >= ExampleCasesOfStory17);
        Assert.True(cases.Count(row => row.Group == "REQ-16 Examples of story 18") >= ExampleCasesOfStory18);
        Assert.True(cases.Count(row => row.Group == "REQ-16 Examples of story 20") >= ExampleCasesOfStory20);
        Assert.True(cases.Count(row => row.Group == "REQ-17 Examples") >= ExampleCasesOfStory19);
        Assert.True(cases.Count(row => row.Group == "REQ-18 Examples") >= ExampleCasesOfStory4);
        Assert.True(cases.Count(row => row.Group == "REQ-19 Examples") >= ExampleCasesOfStory21);
        Assert.True(cases.Count(row => row.Group == "REQ-22 Examples") >= ExampleCasesOfStory22);
        Assert.True(cases.Count(row => row.Group == "REQ-33 Examples") >= ExampleCasesOfStory23);
        Assert.True(cases.Count(row => row.Group == "REQ-21 Examples") >= ExampleCasesOfStory5);
        Assert.True(cases.Count(row => row.Group == "REQ-20 Examples") >= ExampleCasesOfStory24);
        Assert.Equal(Constants.All.Length, cases.Count(row => row.Group == "REQ-22 Values of the constants"));

        // One for each pair of units, and one for the temperatures.
        Assert.Equal(19, cases.Count(row => row.Group == "REQ-22 Values of the conversions"));
        Assert.True(cases.Count(row => row.Group == "REQ-17 Values") >= ValueCasesOfStory19);
    }

    /// <summary>INV-2: a case without a source, or with another field missing or added, fails while the file is read.</summary>
    [Theory]
    [InlineData("""[{ "group": "Group", "steps": "1 enter [1|1]" }]""")]
    [InlineData("""[{ "group": "Group", "source": null, "steps": "1 enter [1|1]" }]""")]
    [InlineData("""[{ "source": "D1", "steps": "1 enter [1|1]" }]""")]
    [InlineData("""[{ "group": "Group", "source": "D1", "steps": "1 enter [1|1]", "expected": "1" }]""")]
    public void CaseWithAMissingFieldIsNotRead(string json) =>
        Assert.ThrowsAny<JsonException>(() => SharedCase.Read(new MemoryStream(Encoding.UTF8.GetBytes(json))));

    /// <summary>Invented broken cases: a wrong result, an unknown key, and no check.</summary>
    [Theory]
    [InlineData("1 + 2 enter [1+2|4]", "shows 1+2|3")]
    [InlineData("1 ? 2 enter [1+2|3]", "unknown key")]
    [InlineData("1 + 2 enter [1+2|3] ?", "unknown key")]
    [InlineData("1 + 2 enter", "no check")]
    public void BrokenCaseFailsAndIsNamed(string steps, string problem)
    {
        var failure = Assert.ThrowsAny<Xunit.Sdk.XunitException>(() => Keys.Check("Group, source", steps));

        Assert.Contains($"Group, source: {steps}", failure.Message);
        Assert.Contains(problem, failure.Message);
    }
}
