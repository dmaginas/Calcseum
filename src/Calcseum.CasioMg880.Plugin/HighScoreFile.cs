using System.Globalization;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>Keeps the high score after the app is closed. The game also runs without the file.</summary>
public sealed class HighScoreFile(string folder)
{
    public const string Name = "casio-mg-880-high-score.txt";

    private readonly string _path = Path.Combine(folder, Name);

    /// <summary>The folder where the app keeps the name of the last model.</summary>
    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Calcseum");

    /// <summary>0 if there is no usable file.</summary>
    public int Read()
    {
        try
        {
            var isScore = int.TryParse(
                File.ReadAllText(_path).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var score);
            return isScore && score <= Mg880Game.LargestScore ? score : 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    /// <summary>A higher score in the file stays: a second window can have written it, or it was locked at the start.</summary>
    public void Raise(int score)
    {
        if (score <= Read())
        {
            return;
        }

        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(_path, score.ToString(CultureInfo.InvariantCulture));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The high score stays in memory until the model leaves the window.
        }
    }
}
