using System.Text.Json;

namespace Calcseum.Hp35.Tests;

/// <summary>
/// One case of <c>tests/cases/hp-35.json</c>, which the tests of the web version read too.
/// Each names its source: "M p." is a page of the HP-35 Operating Manual, "E" is the emulator with ROM v4.
/// In two groups, the source describes the key, and the value is exact mathematics: ExactResultsAndTiesAreRoundedOnce,
/// where the square of 100005 is a tie, and KnownDeviationsShowTheExactResult, where the last digits differ from the
/// source on purpose (hp35-behaviour.md, Known deviations, calculated with mpmath). E shows one digit less for the
/// overflow of the tangent; the last digit is from M p. 22.
/// </summary>
/// <param name="Keys">The keys as <see cref="Tests.Keys"/> reads them.</param>
/// <param name="Displays">
/// The displays after the last keys, as <see cref="Tests.Keys.ReadDisplay"/> writes them. To check the stack, a case
/// ends with R↓ three times: its last four displays are then X, Y, Z, and T.
/// </param>
/// <param name="Display">Instead of <paramref name="Displays"/>: all 15 positions after the last key.</param>
internal sealed record DisplayCase(string Group, string Source, string Keys, string? Displays = null, string? Display = null)
{
    public static DisplayCase[] ReadAll() => CaseFile.Read<DisplayCase>("hp-35.json");
}

/// <summary>
/// One case of <c>tests/cases/hp-35-functions.json</c>, which the tests of the web version read too.
/// The values are a calculation rule and not behaviour of the original: exact, then rounded to 10 digits, ties away
/// from zero. They were calculated with mpmath 1.3.0 and 330 digits. M p. 22 lists the improper operations.
/// </summary>
/// <param name="Y">Only x^y has it.</param>
/// <param name="Result">Ten digits and the exponent, <c>0</c>, or <c>improper</c>.</param>
internal sealed record FunctionCase(
    string Group, string Source, string Function, string X, string Result, string? Y = null, string? Note = null)
{
    public static FunctionCase[] ReadAll() => CaseFile.Read<FunctionCase>("hp-35-functions.json");
}

internal static class CaseFile
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
    };

    public static T[] Read<T>(string name)
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, name));
        return JsonSerializer.Deserialize<T[]>(file, Options)!;
    }
}
