namespace Calcseum.SharpEl531th;

/// <summary>The function RANDOM: the chosen item and its numbers.</summary>
/// <param name="next">Gives a random integer from 0 to below its argument.</param>
internal sealed class RandomNumbers(Func<int, int> next)
{
    private int _item;

    /// <summary>The items in the order of their digits in the menu.</summary>
    public static IReadOnlyList<string> Items { get; } = ["RAN", "DICE", "COIN", "INT"];

    public string Name => Items[_item];

    public void Choose(int item) => _item = item;

    public El531thNumber Draw() => _item switch
    {
        0 => El531thNumber.Create(next(1000), -3),
        1 => El531thNumber.Create(next(6) + 1, 0),
        2 => El531thNumber.Create(next(2), 0),
        3 => El531thNumber.Create(next(100), 0),
        _ => throw new InvalidOperationException($"RANDOM has no item {_item}."),
    };
}
