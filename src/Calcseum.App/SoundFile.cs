namespace Calcseum.App;

/// <summary>
/// Keeps the choice "sound off" for all models. The sound is on unless the file says otherwise, and the app works without
/// the file.
/// </summary>
public sealed class SoundFile(string folder)
{
    private const string On = "on";
    private const string Off = "off";

    private readonly string _path = Path.Combine(folder, "sound.txt");

    public bool Read()
    {
        try
        {
            return !File.ReadAllText(_path).Trim().Equals(Off, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return true;
        }
    }

    public void Write(bool isOn)
    {
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(_path, isOn ? On : Off);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The choice counts until the app is closed.
        }
    }
}
