using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// One case of <c>tests/cases/ti-30x-plus.json</c>, which the web model of story 8 is to read too. Each names its source
/// as ti30x-behaviour.md does (INV-2): <c>G p. 16</c> is a page of the guidebook, <c>D13</c> a reading of the device,
/// <c>G Entry</c> a section that names several pages, <c>NIST SP 811</c> the standard with the factors of the conversions, and <c>Own choice: …</c> a choice of the build; digits that no
/// other source shows are an own calculation. The group names the requirement of story 1, for example
/// <c>REQ-12 Fractions</c>.
/// </summary>
/// <param name="Steps">Keys with checks, see <see cref="Keys"/>.</param>
internal sealed record SharedCase(string Group, string Source, string Steps)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static SharedCase[] ReadAll(string file)
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, file));
        return Read(stream);
    }

    public static SharedCase[] Read(Stream stream) => JsonSerializer.Deserialize<SharedCase[]>(stream, Options)!;
}
