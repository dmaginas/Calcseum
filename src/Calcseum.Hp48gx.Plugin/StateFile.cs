namespace Calcseum.Hp48gx.Plugin;

/// <summary>Keeps the state of the calculator after the app is closed. The calculator also runs without the file.</summary>
public sealed class StateFile(string folder)
{
    public const string Name = "hp-48gx-state.bin";

    private readonly string _path = Path.Combine(folder, Name);

    /// <summary>A file was there that could not be used. It gets another name before the next one is written.</summary>
    private bool _isUnusable;

    /// <summary>The folder where the app keeps the name of the last model.</summary>
    public static string DefaultFolder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Calcseum");

    /// <summary>The state, or null if there is no file or it cannot be read.</summary>
    public byte[]? Read()
    {
        try
        {
            return File.ReadAllBytes(_path);
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            _isUnusable = true;
            return null;
        }
    }

    /// <summary>The content of the file is no state that the emulator accepts.</summary>
    public void MarkAsUnusable() => _isUnusable = true;

    /// <summary>Replaces the state in one step, so that an end of the app in between leaves the earlier file as it is.</summary>
    public void Write(byte[] state)
    {
        try
        {
            Directory.CreateDirectory(folder);
            if (_isUnusable)
            {
                SetAside();
                _isUnusable = false;
            }

            var newPath = Path.Combine(folder, "hp-48gx-state.tmp");
            using (var file = new FileStream(newPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(state);
                file.Flush(flushToDisk: true);
            }

            File.Move(newPath, _path, overwrite: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The earlier file stays. The view tries again after a minute.
        }
    }

    /// <summary>Gives the file the first free name, so that no earlier one is lost. An error stops the writing too.</summary>
    private void SetAside()
    {
        if (!Path.Exists(_path))
        {
            return; // Somebody has removed it in the meantime.
        }

        var number = 1;
        while (Path.Exists(FindUnusablePath(number)))
        {
            number++;
        }

        File.Move(_path, FindUnusablePath(number));
    }

    private string FindUnusablePath(int number) => Path.Combine(folder, $"hp-48gx-state.unusable-{number}.bin");
}
