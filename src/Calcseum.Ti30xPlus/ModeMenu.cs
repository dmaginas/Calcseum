using System.Collections.Immutable;
using System.Globalization;

namespace Calcseum.Ti30xPlus;

/// <summary>The format of complex results of the row Complex of the MODE menu (p. 4, 59).</summary>
internal enum ComplexFormat
{
    /// <summary>REAL: √ of a negative number gives Domain, and a complex result is shown as a+bi (Own choices of story 5).</summary>
    Real,

    /// <summary>a+bi.</summary>
    Rectangular,

    /// <summary>r∠θ, the angle in the set unit.</summary>
    Polar,
}

/// <summary>What the MODE menu sets. The default is DEGREE, NORMAL, FLOAT, REAL, and MATHPRINT (p. 4, 11).</summary>
/// <param name="IsClassic">CLASSIC is set: entries and results stand in one line each (p. 5).</param>
/// <param name="Complex">The format of complex results.</param>
internal readonly record struct ModeSettings(AngleUnit Angle, NumberFormat Format, bool IsClassic, ComplexFormat Complex = ComplexFormat.Real);

/// <param name="IsSet">The item is inverted with these settings.</param>
/// <param name="Set">What enter makes of the settings; null for an item whose story is not built yet.</param>
internal sealed record ModeItem(string Label, Func<ModeSettings, bool> IsSet, Func<ModeSettings, ModeSettings>? Set);

/// <summary>
/// The rows of the MODE menu (p. 4): four on the first page, two on the second. The number bases come with story 24; until
/// then the first item of their row stays set.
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
        [Complex("REAL", ComplexFormat.Real), Complex("a+bi", ComplexFormat.Rectangular), Complex("r∠θ", ComplexFormat.Polar)],
        NotBuilt("DEC", "HEX", "BIN", "OCT"),
        [EntryForm("MATHPRINT", isClassic: false), EntryForm("CLASSIC", isClassic: true)],
    ];

    private static ModeItem Angle(string label, AngleUnit angle) =>
        new(label, settings => settings.Angle == angle, settings => settings with { Angle = angle });

    private static ModeItem Notation(string label, Notation notation) =>
        new(label, settings => settings.Format.Notation == notation, settings => settings with { Format = settings.Format with { Notation = notation } });

    private static ModeItem Decimals(string label, int? decimals) =>
        new(label, settings => settings.Format.Decimals == decimals, settings => settings with { Format = settings.Format with { Decimals = decimals } });

    private static ModeItem Complex(string label, ComplexFormat format) =>
        new(label, settings => settings.Complex == format, settings => settings with { Complex = format });

    private static ModeItem EntryForm(string label, bool isClassic) =>
        new(label, settings => settings.IsClassic == isClassic, settings => settings with { IsClassic = isClassic });

    private static ImmutableArray<ModeItem> NotBuilt(params string[] labels) =>
        [.. labels.Select((label, place) => new ModeItem(label, _ => place == 0, Set: null))];
}
