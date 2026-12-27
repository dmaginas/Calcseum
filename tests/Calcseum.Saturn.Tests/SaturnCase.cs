using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.Saturn.Tests;

/// <summary>
/// The file <c>tests/cases/saturn.json</c>, which the tests of the web version are to read too. Its values come from
/// hp48gx-processor.md and not from an engine.
/// <list type="bullet">
/// <item><c>start</c> is the state before each case. A case names in <c>before</c> only what differs.</item>
/// <item>A case that does not name <c>carry</c> in <c>before</c> holds for both values of the carry, and one that does
/// not name <c>mode</c> holds for HEX and DEC. So it runs up to four times, each time with a new processor.</item>
/// <item>All that <c>after</c> does not name is unchanged, also the memory.</item>
/// <item>Registers and addresses are hexadecimal, the highest nibble first. The stack begins with the newest
/// address.</item>
/// <item><c>code</c> and the memory are nibbles in the order of rising addresses, after FFFFF comes 00000. The code
/// stands at PC. Memory that no one names reads as 0.</item>
/// </list>
/// </summary>
internal sealed record SaturnCaseFile(Dictionary<string, JsonElement> Start, SaturnCase[] Cases)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private static readonly Lazy<SaturnCaseFile> Content = new(() =>
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "saturn.json"));
        return JsonSerializer.Deserialize<SaturnCaseFile>(file, Options)!;
    });

    public static SaturnCaseFile Instance => Content.Value;
}

/// <summary>One case. It has either <paramref name="After"/> or <paramref name="Steps"/>.</summary>
/// <param name="Source">The section of hp48gx-processor.md.</param>
/// <param name="Code">
/// Without <paramref name="Steps"/>, exactly one instruction. The processor has to read all of its nibbles in rising
/// order, and no other one.
/// </param>
/// <param name="Bus">What the devices answer; see <see cref="BusSettings"/>.</param>
/// <param name="After">The state after one step; see <see cref="Expectation"/>.</param>
internal sealed record SaturnCase(
    string Group,
    string Source,
    string Name,
    string Code,
    Dictionary<string, JsonElement>? Before = null,
    BusSettings? Bus = null,
    Dictionary<string, JsonElement>? After = null,
    SaturnCaseStep[]? Steps = null);

/// <summary>One part of a case, with the changes since the part before it.</summary>
/// <param name="Bus">New answers of the devices from now on. What it does not name stays.</param>
/// <param name="Count">The number of steps of the processor.</param>
internal sealed record SaturnCaseStep(Dictionary<string, JsonElement> After, BusSettings? Bus = null, int Count = 1);

/// <summary>The devices of a case.</summary>
/// <param name="Memory">Nibbles from an address on.</param>
/// <param name="RegisterMemory">The first and the last address of the hardware registers.</param>
/// <param name="Inputs">IN for a value of OUT. For another value it is 0.</param>
/// <param name="Lines">The active lines: NINTX, NINT2X, NCD.</param>
/// <param name="Identity">The answer to C=ID, otherwise 0.</param>
/// <param name="ServiceRequest">The answer to SREQ?, otherwise 0.</param>
internal sealed record BusSettings(
    Dictionary<string, string>? Memory = null,
    string[]? RegisterMemory = null,
    Dictionary<string, string>? Inputs = null,
    string[]? Lines = null,
    string? Identity = null,
    string? ServiceRequest = null);
