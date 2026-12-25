using System.Text.Json;

namespace Calcseum.Datamath.Tests;

/// <summary>
/// One case of <c>tests/cases/datamath.json</c>, which the tests of the web version read too.
/// Each names its source as datamath-behaviour.md does: "M p." is a page of the TI-2500-II manual, "T" the
/// description of the chip TMS0803 by the Datamath Calculator Museum, "E" the emulator with the program from patent
/// US3934233, and "own choice" a case that no source decides.
/// </summary>
/// <param name="Steps">Keys with the expected displays in brackets, see <see cref="Keys"/>.</param>
/// <param name="Display">Instead of brackets: the whole text of the display, all nine positions, after the last key.</param>
internal sealed record SharedCase(string Group, string Source, string Steps, string? Display = null)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public static SharedCase[] ReadAll()
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "datamath.json"));
        return JsonSerializer.Deserialize<SharedCase[]>(file, Options)!;
    }
}
