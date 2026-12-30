using System.Collections.Immutable;
using System.Globalization;

namespace Calcseum.Ti30xPlus;

/// <summary>What the MODE menu sets. The default is DEGREE, NORMAL, FLOAT, and MATHPRINT (p. 4, 11).</summary>
/// <param name="IsClassic">CLASSIC is set: entries and results stand in one line each (p. 5).</param>
internal readonly record struct ModeSettings(AngleUnit Angle, NumberFormat Format, bool IsClassic);

/// <param name="IsSet">The item is inverted with these settings.</param>
/// <param name="Set">What enter makes of the settings; null for an item whose story is not built yet.</param>
internal sealed record ModeItem(string Label, Func<ModeSettings, bool> IsSet, Func<ModeSettings, ModeSettings>? Set);

/// <summary>
/// The rows of the MODE menu (p. 4): four on the first page, two on the second. The complex formats and the number bases
/// come with story 5; until then the first item of their rows stays set.
/// </summary>
internal static class ModeMenu
{
    /// <summary>The rows of the first page.</summary>
    public const int FirstPageRows = 4;

    public static readonly ImmutableArray<ImmutableArray<ModeItem>> Rows =
    [
        [Angle("DEGREE", AngleUnit.Degree), Angle("RADIAN", AngleUnit.Radian), Angle("GRADIAN", AngleUnit.Gradian)],
        [Notation("NORMAL", Ti30xPlus.Notation.Normal), Notation("SCI", Ti30xPlus.Notation.Scientific), Notation("ENG", Ti30xPlus.Notation.Engineering)],
        [Decimals("FLOAT", null), .. Enumerable.Range(0, 10).Select(count => Decimals(count.ToString(CultureInfo.InvariantCulture), count))],
        NotBuilt("REAL", "a+bi", "r∠θ"),
        NotBuilt("DEC", "HEX", "BIN", "OCT"),
        [EntryForm("MATHPRINT", isClassic: false), EntryForm("CLASSIC", isClassic: true)],
    ];

    private static ModeItem Angle(string label, AngleUnit angle) =>
        new(label, settings => settings.Angle == angle, settings => settings with { Angle = angle });

    private static ModeItem Notation(string label, Notation notation) =>
        new(label, settings => settings.Format.Notation == notation, settings => settings with { Format = settings.Format with { Notation = notation } });

    private static ModeItem Decimals(string label, int? decimals) =>
        new(label, settings => settings.Format.Decimals == decimals, settings => settings with { Format = settings.Format with { Decimals = decimals } });

    private static ModeItem EntryForm(string label, bool isClassic) =>
        new(label, settings => settings.IsClassic == isClassic, settings => settings with { IsClassic = isClassic });

    private static ImmutableArray<ModeItem> NotBuilt(params string[] labels) =>
        [.. labels.Select((label, place) => new ModeItem(label, _ => place == 0, Set: null))];
}
