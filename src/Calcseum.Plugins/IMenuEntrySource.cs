namespace Calcseum.Plugins;

/// <summary>
/// A <see cref="CalculatorView"/> that offers entries of the menu implements this too. The app shows them below the line
/// about the engine, lets the user choose a file for each, and shows the reason of a refusal in a message.
/// </summary>
public interface IMenuEntrySource
{
    /// <summary>The entries in their order. The app reads them once, when it shows the view.</summary>
    IReadOnlyList<FileMenuEntry> MenuEntries { get; }
}

/// <summary>Whether the user chooses a file to open, or the place of a file to save.</summary>
public enum FileMenuKind
{
    /// <summary>The user chooses a file that exists.</summary>
    Open,

    /// <summary>The user chooses a place and a name for a new file, or a file to replace.</summary>
    Save,
}

/// <summary>An entry of the menu that works with a file.</summary>
/// <param name="Header">The text in the menu, for example <c>Load object…</c>.</param>
/// <param name="Kind">Which file selection the app shows.</param>
/// <param name="Run">
/// Gets the local path that the user chose; the app calls it only if the user did not cancel. The task gives null on
/// success, or the reason that the app shows.
/// </param>
public sealed record FileMenuEntry(string Header, FileMenuKind Kind, Func<string, Task<string?>> Run);
