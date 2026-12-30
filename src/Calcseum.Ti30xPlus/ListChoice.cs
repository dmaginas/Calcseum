namespace Calcseum.Ti30xPlus;

/// <summary>
/// The chosen item of a menu that is longer than the screen, RECALL VAR or a tab of math, and the first item that it
/// shows; the default value is the first one.
/// </summary>
internal readonly record struct ListChoice(int Item, int Top)
{
    /// <summary>▲: the item above; on the first one it stays.</summary>
    public ListChoice Up() => Item == 0 ? this : new(Item - 1, Math.Min(Top, Item - 1));

    /// <summary>▼: the item below; on the last one it stays.</summary>
    public ListChoice Down(int count) =>
        Item == count - 1 ? this : new(Item + 1, Math.Max(Top, Item + 1 - (Screens.MenuItems - 1)));
}
