namespace Calcseum.Plugins;

/// <summary>
/// A <see cref="CalculatorView"/> that offers entries of the menu implements this too. The app shows them below the line
/// about the engine, lets the user choose a file for a <see cref="FileMenuEntry"/>, runs a
/// <see cref="CommandMenuEntry"/> directly, and shows the reason of a refusal in a message.
/// </summary>
public interface IMenuEntrySource
{
    /// <summary>The entries in their order. The app reads them once, when it shows the view.</summary>
    IReadOnlyList<MenuEntry> MenuEntries { get; }
}

/// <summary>Whether the user chooses a file to open, or the place of a file to save.</summary>
public enum FileMenuKind
{
    /// <summary>The user chooses a file that exists.</summary>
    Open,

    /// <summary>The user chooses a place and a name for a new file, or a file to replace.</summary>
    Save,
}

/// <summary>An entry of the menu: <see cref="FileMenuEntry"/>, <see cref="CommandMenuEntry"/>, or <see cref="SubmenuEntry"/>.</summary>
/// <param name="Header">The text in the menu, for example <c>Load object…</c>.</param>
public abstract record MenuEntry(string Header);

/// <summary>An entry of the menu that works with a file.</summary>
/// <param name="Header">The text in the menu, for example <c>Load object…</c>.</param>
/// <param name="Kind">Which file selection the app shows.</param>
/// <param name="Run">
/// Gets the local path that the user chose; the app calls it only if the user did not cancel. The task gives null on
/// success, or the reason that the app shows.
/// </param>
public sealed record FileMenuEntry(string Header, FileMenuKind Kind, Func<string, Task<string?>> Run) : MenuEntry(Header);

/// <summary>An entry of the menu that works without a file.</summary>
/// <param name="Header">The text in the menu.</param>
/// <param name="Run">
/// The app calls it when the user chooses the entry. The task gives null on success, or the reason that the app shows.
/// </param>
public sealed record CommandMenuEntry(string Header, Func<Task<string?>> Run) : MenuEntry(Header);

/// <summary>An entry of the menu that opens further entries.</summary>
/// <param name="Header">The text in the menu.</param>
/// <param name="Entries">The entries of the submenu in their order; they can be submenus too.</param>
public sealed record SubmenuEntry(string Header, IReadOnlyList<MenuEntry> Entries) : MenuEntry(Header);
