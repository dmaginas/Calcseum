namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// Keeps the text of <see cref="Ti30xCalculator.KeptText"/> after the app is closed, without knowing its format. The calculator also
/// runs without the file: a missing or damaged one gives a reset calculator, and a failed write goes unnoticed (Own choices of
/// story 6).
/// </summary>
public sealed class StateFile(string folder)
{
    public const string Name = "ti-30x-plus-state.json";

    private readonly string _path = Path.Combine(folder, Name);

    /// <summary>The folder where the app keeps the name of the last model.</summary>
    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Calcseum");

    /// <summary>The kept text, or null if there is no file or it cannot be read.</summary>
    public string? Read()
    {
        try
        {
            return File.ReadAllText(_path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Replaces the text in one step, so that an end of the app in between leaves the earlier file as it is.</summary>
    /// <returns>False if the file could not be written; the earlier one stays.</returns>
    public bool Write(string text)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var newPath = Path.Combine(folder, "ti-30x-plus-state.tmp");
            using (var file = new FileStream(newPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(System.Text.Encoding.UTF8.GetBytes(text));
                file.Flush(flushToDisk: true);
            }

            File.Move(newPath, _path, overwrite: true);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
