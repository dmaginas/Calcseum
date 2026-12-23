namespace Calcseum.App;

/// <summary>
/// Keeps the name of the model shown last. It is only a convenience, so the app works without the file.
/// </summary>
public sealed class LastModelFile(string folder)
{
    private readonly string _path = Path.Combine(folder, "last-model.txt");

    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Calcseum");

    public string? Read()
    {
        try
        {
            return File.ReadAllText(_path).Trim();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public void Write(string name)
    {
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(_path, name);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The next start shows another model; nothing else is lost.
        }
    }
}
