using System.Text.Json;
using System.Text.Json.Serialization;

namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// One case of <c>tests/cases/el-531th.json</c>, <c>el-531th-bases.json</c>, or <c>el-531th-statistics.json</c>, which
/// the tests of the web version are to read too. A case that chooses STAT with <c>MODE 1</c> is in the file of the
/// statistics, else one that presses ▶BIN, ▶PEN, ▶OCT, ▶HEX, or ▶DEC in the file of the bases, else in
/// <c>el-531th.json</c>.
/// <para>
/// Each names its source as el531th-behaviour.md does: "M" is the manual, "M [n]" its example n, or a section of it such
/// as "M Errors"; "G p." is a page of the guide; "own choice" a case of a section Own choices there, and "Decision" one
/// that the user decided; "Mathematics" is calculated with mpmath. The upper line follows from the display rules and
/// the forms there.
/// </para>
/// The group is the old test: its class without <c>Tests</c> and its method. The numbers of the requirements are those of
/// epic-sharp-el531th.
/// <list type="bullet">
/// <item>Calculation.Priorities: REQ-03. Calculation.Precision: REQ-08. Calculation.Notations: REQ-07.
/// Calculation.Range.</item>
/// <item>Calculation.ErrorHasItsPlace: REQ-09 and REQ-10. The place is an own choice: the operation, or the first character
/// that does not fit.</item>
/// <item>Calculation.LongExponentOfAnEditedNumber: an edited exponent can be longer than two digits; it counts as it
/// stands.</item>
/// <item>Entry.LongEquationShowsAPart: REQ-02. Entry.Editing: REQ-05. Entry.Entering, Entry.AfterAResult. Entry.Constant:
/// REQ-04. Entry.Playback: REQ-06. Entry.MenusAndSecondFunction. Entry.MenusShowTheirItems: the cursor in a menu stands on
/// the item for ENT. The own choices of the entry are those for story 1.</item>
/// <item>Fraction: REQ-18, own choices for story 3. Fraction.Examples: table [8]; the decimal point at the end of a
/// fraction is an own choice from the guide. Fraction.Calculating, Fraction.Entering, Fraction.Converting.</item>
/// <item>Function: own choices for story 2. Function.Functions: REQ-11, table [4]. Function.ExamplesOfTheGuide: REQ-11,
/// further examples. Function.Priorities: REQ-11; the results follow from the named rule and are exact.
/// Function.MinusSign, Function.Percent, Function.ExactAngles, Function.RootsOfNegativeNumbers, Function.Editing: REQ-11.
/// Function.PercentIsRoundedOnce: REQ-11; a percentage is rounded only once, so all 14 digits are right.
/// Function.MissingArgument: REQ-11, REQ-15.</item>
/// <item>Function.ErrorPointsToTheFunction: REQ-12, an example for each group; the limits are in
/// <see cref="FunctionLimitTests"/>.</item>
/// <item>Function.AngularUnits: REQ-13, table [5]. Function.Coordinates: REQ-13, table [11]. Function.Chain: REQ-15, table
/// [7]. Function.Constant: REQ-04; only + − × ÷ are repeated, and only by =. Function.Modify: REQ-16, table [12].
/// Function.Random: REQ-17; the random numbers are always the smallest ones, see <see cref="Keys.Create"/>.</item>
/// <item>Manual: the tables of el531th-behaviour.md. Manual.DisplayAfterTheStart: REQ-01.
/// Manual.NumberUnderEntryIsOnlyInTheLowerLine: REQ-02. Manual.ExponentHasTwoDigitsInTheEquation: REQ-02; the example of
/// G p. 8 without its last factor π. Manual.Arithmetic: REQ-03. Manual.ConstantCalculation: REQ-04. Manual.Playback:
/// REQ-06. Manual.SetUp: REQ-07. Manual.Errors: REQ-09. Manual.Chain: REQ-15, only with operations.</item>
/// <item>Memory: REQ-14. Memory.Examples: table [6]. Memory.Using.</item>
/// <item>NumberBase: REQ-20, own choices for story 6. NumberBase.ExamplesOfTheManual: table [9] in one run, on one
/// calculator; a row begins with ON/C unless it says "then". NumberBase.Limits: table [16], both limits of each base, and
/// one beyond; the places of the errors are an own choice. NumberBase.LimitsOfNotAndNeg: table [16], rows NOT and NEG;
/// where all numbers with 10 digits are inside, the operand is calculated. NumberBase.ExamplesOfTheGuide,
/// NumberBase.Calculating, NumberBase.Converting, NumberBase.Entering, NumberBase.Memories,
/// NumberBase.StoredEquations.</item>
/// <item>Statistics: the statistics mode by its keys, own choices for story 4. The data
/// <c>MODE 1 2 1(x,y)2 DATA 2(x,y)3 DATA 3(x,y)2 DATA</c> are the parabola y = −1 + 4x − x². Statistics.ExamplesOfTheManual,
/// Statistics.ExampleOfDataCorrection, Statistics.ExamplesOfTheGuide, Statistics.ModeAndClearing, Statistics.EnteringData,
/// Statistics.BrowsingAndCorrecting, Statistics.Values. Statistics.NormalModeHasNoStatistics: in the normal mode, RCL is
/// cancelled, and x' and y' have no effect.</item>
/// <item>Time: REQ-19, own choices for story 3. Time.Examples: table [10]. Time.Range: table [16],
/// 0°0'0.00001" ≤ |x| &lt; 10000°; that 0 is allowed is an own choice. Time.Calculating, Time.Entering,
/// Time.Converting.</item>
/// </list>
/// </summary>
/// <param name="Group">The old test of the case, see above.</param>
/// <param name="Steps">Keys with the expected displays in brackets and the signs in braces, see <see cref="Keys"/>.</param>
internal sealed record SharedCase(string Group, string Source, string Steps)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    /// <param name="file">The name of the file in <c>tests/cases</c>, for example <c>el-531th.json</c>.</param>
    public static SharedCase[] ReadAll(string file)
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, file));
        return Read(stream);
    }

    public static SharedCase[] Read(Stream stream) => JsonSerializer.Deserialize<SharedCase[]>(stream, Options)!;
}
