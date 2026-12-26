using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// One case of <c>tests/cases/mg-880.json</c>, which the tests of the web version are to read too.
/// Each names its source as mg880-behaviour.md does: "SL-880", "H-1", or "CQ-1" with the page, or "own choice" for a
/// case that no source decides. The numbers of a rule without an example are invented. The groups:
/// <list type="bullet">
/// <item>ExamplesOfTheManuals: REQ-02. The rows of the table in the section Calculator.</item>
/// <item>Constant, Operations, Clearing, Memory: REQ-02.</item>
/// <item>Percent: REQ-02. <c>1÷3%</c> and <c>2-3%</c> are cut once: 1 ÷ 3 × 100 with an intermediate cut would show
/// 33.33333.</item>
/// <item>Entry, ResultsAreCut: REQ-03.</item>
/// <item>Error: REQ-04. The number beside E at a division by zero, its place, and the signs K and M beside E are own
/// choice.</item>
/// </list>
/// The numbers of the requirements are those of epic-casio-mg880.
/// </summary>
/// <param name="Group">What the case is about, see above.</param>
/// <param name="Steps">Keys with the expected displays in brackets, see <see cref="Keys"/>.</param>
internal sealed record SharedCase(string Group, string Source, string Steps)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static SharedCase[] ReadAll()
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "mg-880.json"));
        return JsonSerializer.Deserialize<SharedCase[]>(file, Options)!;
    }
}
