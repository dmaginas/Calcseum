namespace Calcseum.Ti30xPlus;

/// <summary>
/// The chosen item of a menu that is longer than the screen, for example RECALL VAR or a tab of math, and the first item
/// that it shows; the default value is the first one.
/// </summary>
internal readonly record struct ListChoice(int Item, int Top)
{
    /// <summary>▲: the item above; on the first one it stays.</summary>
    public ListChoice Up() => Item == 0 ? this : new(Item - 1, Math.Min(Top, Item - 1));

    /// <summary>▼: the item below; on the last one it stays.</summary>
    public ListChoice Down(int count) =>
        Item == count - 1 ? this : new(Item + 1, Math.Max(Top, Item + 1 - (Screens.MenuItems - 1)));

    /// <summary>Another item, taken by its number; the shown items move only if it is not one of them.</summary>
    public ListChoice MoveTo(int item) => new(item, Math.Clamp(Top, Math.Max(0, item - (Screens.MenuItems - 1)), item));

    /// <summary>▲ in the menu of the statistics and in StatVars: the first item goes to the last one (p. 36, 40).</summary>
    public ListChoice UpRound(int count) => Item == 0 ? new(count - 1, Math.Max(0, count - Screens.MenuItems)) : Up();

    /// <summary>▼ there: the last item goes to the first one (own choice).</summary>
    public ListChoice DownRound(int count) => Item == count - 1 ? default : Down(count);
}
