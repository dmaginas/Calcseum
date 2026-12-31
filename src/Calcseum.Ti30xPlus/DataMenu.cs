using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A tab of a menu with tabs, as the screen shows it.</summary>
internal sealed record MenuTab(string Title, ImmutableArray<string> Labels);

/// <summary>
/// The menu of the key data in the data editor with its three tabs (section Data editor), and NAMES, the menu of the same
/// key while a formula is typed (section List formulas). The items of OPS open a <see cref="ListOperation"/>.
/// </summary>
internal static class DataMenu
{
    public const int ClearTab = 0;
    public const int FormulaTab = 1;

    /// <summary>OPS, whose items stand in the order of <see cref="ListOperationKind"/>.</summary>
    public const int OperationsTab = 2;

    public static readonly ImmutableArray<MenuTab> Tabs =
    [
        new("CLR", ["Clear L1", "Clear L2", "Clear L3", "Clear ALL"]),
        new("FORMULA", ["Add/Edit Frmla", "Clear L1 Frmla", "Clear L2 Frmla", "Clear L3 Frmla", "Clear ALL"]),
        new("OPS", ["Sort Sm-Lg...", "Sort Lg-Sm...", "Sequence...", "Sum List..."]),
    ];

    /// <summary>NAMES (p. 47): one tab, whose items are the names of the lists.</summary>
    public static readonly ImmutableArray<MenuTab> Names =
        [new("NAMES", [.. Enumerable.Range(0, DataEditor.ListCount).Select(Symbol.OfList)])];
}
