namespace Calcseum.App.Tests;

/// <summary>A folder plugins or a profile for one test.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    public string Path => _folder.FullName;

    /// <summary>A folder with the plugin of the HP-35 as the build of the app creates it.</summary>
    public static TemporaryFolder WithHp35()
    {
        var folder = new TemporaryFolder();
        foreach (var file in Directory.GetFiles(PluginFolder.DefaultPath, "Calcseum.Hp35*.dll"))
        {
            folder.Copy(file, System.IO.Path.GetFileName(file));
        }

        return folder;
    }

    /// <summary>A folder with the plugin of the HP-35 and the one of the test model.</summary>
    public static TemporaryFolder WithBothModels()
    {
        var folder = WithHp35();
        folder.AddTestPlugin();
        return folder;
    }

    public void AddTestPlugin(string name = "Calcseum.Test.Plugin.dll") =>
        Copy(System.IO.Path.Combine(AppContext.BaseDirectory, "Calcseum.Test.Plugin.dll"), name);

    public void Write(string name, string text) => File.WriteAllText(System.IO.Path.Combine(Path, name), text);

    private void Copy(string file, string name) => File.Copy(file, System.IO.Path.Combine(Path, name));

    public void Dispose()
    {
        try
        {
            _folder.Delete(recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Windows keeps a loaded library until the tests end.
        }
    }
}
