using System.Text;

namespace Calcseum.SharpEl531th;

internal enum MenuKind
{
    SetUp,
    Notation,
    Tab,
    Mode,
    Statistics,
    MemoryClear,
    ConfirmMemory,
    ConfirmReset,
    Random,
}

/// <summary>A menu in the display: its items in the upper line and their digits below.</summary>
/// <param name="Selected">The item that ENT chooses.</param>
internal sealed record Menu(MenuKind Kind, int Selected = 0)
{
    /// <summary>The items of each screen. The digits count on over the screens.</summary>
    private string[][] Screens => Kind switch
    {
        MenuKind.SetUp => [["FSE", "TAB"]],
        MenuKind.Notation => [["FIX", "SCI", "ENG"], ["NORM1", "NORM2"]],
        MenuKind.Tab => [["TAB 0-9"]],
        MenuKind.Mode => [["NORMAL", "STAT"]],
        MenuKind.Statistics => [["SD", "LINE", "QUAD"], ["EXP", "LOG", "PWR"], ["INV"]], // As in StatisticsMode.
        MenuKind.MemoryClear => [["MEM", "RESET"]],
        MenuKind.ConfirmMemory => [["CLEAR MEM?"]],
        MenuKind.ConfirmReset => [["RESET?"]],
        MenuKind.Random => [[.. RandomNumbers.Items.Take(2)], [.. RandomNumbers.Items.Skip(2)]],
        _ => throw new InvalidOperationException($"Unknown menu {Kind}."),
    };

    private int ItemCount => Screens.Sum(screen => screen.Length);

    public bool HasEarlierScreen => FindScreen().First > 0;

    public bool HasLaterScreen => FindScreen() is var (items, first) && first + items.Length < ItemCount;

    public string Items => string.Join(' ', FindScreen().Items);

    /// <summary>The column of the selected item in the upper line; null if the menu waits for a digit.</summary>
    public int? SelectedColumn => Kind == MenuKind.Tab ? null : FindColumn(Selected - FindScreen().First);

    /// <summary>Each digit is in the column of its item.</summary>
    public string DigitLine
    {
        get
        {
            if (Kind == MenuKind.Tab)
            {
                return "";
            }

            var (items, first) = FindScreen();
            var line = new StringBuilder(new string(' ', El531thDisplay.NumberPlaces));
            for (var i = 0; i < items.Length; i++)
            {
                line[FindColumn(i)] = (char)('0' + first + i);
            }

            return line.ToString();
        }
    }

    /// <summary>With RANDOM, a digit only selects its item; the numbers begin with ENT.</summary>
    public bool NeedsConfirmation => Kind == MenuKind.Random;

    /// <summary>True if ENT or this digit chooses something.</summary>
    public bool HasItem(int digit) => Kind == MenuKind.Tab || digit < ItemCount;

    public Menu Move(int step) => this with { Selected = Math.Clamp(Selected + step, 0, ItemCount - 1) };

    /// <summary>Goes to the first item of the next screen, if there is one.</summary>
    public Menu ShowLaterScreen() =>
        HasLaterScreen ? this with { Selected = FindScreen().First + FindScreen().Items.Length } : this;

    /// <summary>Goes to the first item of the screen before, if there is one.</summary>
    public Menu ShowEarlierScreen()
    {
        if (!HasEarlierScreen)
        {
            return this;
        }

        var lastOfScreen = this with { Selected = FindScreen().First - 1 };
        return this with { Selected = lastOfScreen.FindScreen().First };
    }

    private (string[] Items, int First) FindScreen()
    {
        var first = 0;
        foreach (var screen in Screens)
        {
            if (Selected < first + screen.Length)
            {
                return (screen, first);
            }

            first += screen.Length;
        }

        throw new InvalidOperationException($"The menu {Kind} has no item {Selected}.");
    }

    private int FindColumn(int item) => FindScreen().Items.Take(item).Sum(text => text.Length + 1);
}
