namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// Keeps the memory, the angle unit, the 12/24 choice, and the time difference after the app is closed. The watch also
/// runs without the file: a missing or damaged file gives a new watch, and a failed write goes unnoticed (REQ-17,
/// REQ-18).
/// </summary>
public sealed class StateFile(string folder)
{
    public const string Name = "casio-cfx-400-state.json";

    private readonly string _path = Path.Combine(folder, Name);

    /// <summary>The folder where the app keeps the name of the last model.</summary>
    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Calcseum");

    /// <summary>The kept state, or null if there is no file or it cannot be read.</summary>
    public Cfx400KeptState? Read()
    {
        try
        {
            return Cfx400KeptState.FromText(File.ReadAllText(_path));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Replaces the state in one step, so that an end of the app in between leaves the earlier file as it is.</summary>
    public void Write(Cfx400KeptState state)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var newPath = Path.Combine(folder, "casio-cfx-400-state.tmp");
            using (var file = new FileStream(newPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(System.Text.Encoding.UTF8.GetBytes(state.ToText()));
                file.Flush(flushToDisk: true);
            }

            File.Move(newPath, _path, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The earlier file stays; the next key that changes the state tries again.
        }
    }
}
