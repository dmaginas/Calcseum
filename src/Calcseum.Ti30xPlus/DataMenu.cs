using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A tab of a menu with tabs, as the screen shows it.</summary>
internal sealed record MenuTab(string Title, ImmutableArray<string> Labels);

/// <summary>
/// The menu of the key data in the data editor with its three tabs (section Data editor). List formulas and OPS come with
/// story 18; until then, only CLR and the items that clear a formula leave the menu.
/// </summary>
internal static class DataMenu
{
    public const int ClearTab = 0;
    public const int FormulaTab = 1;

    public static readonly ImmutableArray<MenuTab> Tabs =
    [
        new("CLR", ["Clear L1", "Clear L2", "Clear L3", "Clear ALL"]),
        new("FORMULA", ["Add/Edit Frmla", "Clear L1 Frmla", "Clear L2 Frmla", "Clear L3 Frmla", "Clear ALL"]),
        new("OPS", ["Sort Sm-Lg...", "Sort Lg-Sm...", "Sequence...", "Sum List..."]),
    ];
}
