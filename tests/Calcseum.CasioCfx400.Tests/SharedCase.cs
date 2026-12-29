using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// One case of <c>tests/cases/cfx-400.json</c>, which the tests of the web model are to read too. Each names its source as
/// cfx400-behaviour.md does: "manual A p. N", "manual B p. N", or "own choice" (INV-2). Where a page is named, it gives
/// the rule or the range; the values are recomputed with 12 digits, rounded, and cut to 8 in the display. The groups,
/// with the requirements of the story "Users calculate on a Casio CFX-400":
/// <list type="bullet">
/// <item>ExamplesOfTheManual, Percent, Constant, Operations, Brackets, Memory, AngleUnits, Clearing, Functions,
/// Sexagesimal: REQ-02. The results of the examples 9 and 10 are not printed, so Percent is own choice.</item>
/// <item>Indicator: REQ-03.</item>
/// <item>Entry, Display: REQ-04.</item>
/// <item>Error, and the brackets beyond the limits: REQ-05.</item>
/// <item>From the story "Users calculate in other number bases on a Casio CFX-400": BaseNExamples, BaseNSwitch,
/// BaseNEntry, BaseNOperations, BaseNConstant, BaseNNeg, BaseNRange, BaseNError, BaseNIndicator: REQ-06. Clearing
/// <c>C[C2]=[0.:DEC]</c> and Indicator <c>AC[C2]=[0.:DEC]</c> changed with it: C on a cleared display switches the mode.</item>
/// <item>From the story "Users tell the time on a Casio CFX-400": Modes, REQ-07, with the cases of BaseNSwitch and
/// BaseNError that now reach the time; Return, REQ-08; Time, REQ-09; Setting, REQ-10. These steps begin with a computer
/// time.</item>
/// <item>From the story "Users wake to the alarm of a Casio CFX-400": AlarmDisplay, AlarmSetting, AlarmStates, Alarm,
/// AlarmStop: REQ-11; Signal: REQ-12; Jump: REQ-13; Demonstration: REQ-15; and more cases of Modes and Return. The cases
/// of Modes from base-n to the time changed with it: the alarm mode is between.</item>
/// <item>From the story "Users stop the time on a Casio CFX-400": Stopwatch, REQ-14; StopwatchBeep, REQ-15; Light, REQ-16;
/// and more cases of Modes, AlarmStop, and Signal. The cases that go from the alarm mode to the time changed with it: the
/// stopwatch mode is between. Three cases of Modes, Time, and Setting that press L in the time mode got a <c>U</c> after
/// it, because L lights the display while it is held.</item>
/// <item>Decided on 2026-12-29: Reversion, C after an operation goes to the time, REQ-07, manual A p. 2. The cases that leave
/// a mode after an operation changed with it.</item>
/// </list>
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
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "cfx-400.json"));
        return JsonSerializer.Deserialize<SharedCase[]>(file, Options)!;
    }
}
