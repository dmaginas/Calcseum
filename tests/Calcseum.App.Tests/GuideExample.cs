using System.Diagnostics;
using System.Text.RegularExpressions;
using Calcseum.Plugins;

namespace Calcseum.App.Tests;

/// <summary>
/// Follows docs/plugin-guide.md in a temporary folder outside of the repository: writes the files that stand in the guide
/// and builds them. The guide is the only source of the example.
/// </summary>
public sealed partial class GuideExample : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-guide-");

    public GuideExample()
    {
        Files = FilePattern().Matches(Guide).ToDictionary(match => match.Groups[1].Value, match => match.Groups[2].Value);
        foreach (var (name, text) in Files)
        {
            var path = Path.Combine(_folder.FullName, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
        }

        var library = typeof(ICalculatorModel).Assembly.Location;
        var target = Directory.CreateDirectory(Path.Combine(_folder.FullName, "Calcseum", "plugin-interface")).FullName;
        File.Copy(library, Path.Combine(target, Path.GetFileName(library)));

        Run("dotnet", "build", "Example", "-c", "Release");
        Run("dotnet", "build", "Check", "-c", "Release");
    }

    public static string Repository { get; } = FindRepository();

    public static string Guide { get; } =
        File.ReadAllText(Path.Combine(Repository, "docs", "plugin-guide.md")).ReplaceLineEndings("\n");

    /// <summary>The texts of the files by their names in the guide.</summary>
    public IReadOnlyDictionary<string, string> Files { get; }

    public string Output => Path.Combine(_folder.FullName, "Example", "bin", "Release", "net10.0");

    public string Library => Path.Combine(Output, "Example.Plugin.dll");

    /// <summary>What the program Check of the guide says about a folder plugins.</summary>
    public string Check(string plugins) =>
        Run(Path.Combine(_folder.FullName, "Check", "bin", "Release", "net10.0", "Check.exe"), plugins);

    private string Run(string program, params string[] arguments)
    {
        var start = new ProcessStartInfo(program, arguments)
        {
            WorkingDirectory = _folder.FullName,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        // A build server would stay after the build and keep the output open.
        start.Environment["MSBUILDDISABLENODEREUSE"] = "1";
        start.Environment["UseSharedCompilation"] = "false";
        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, $"{program} {string.Join(' ', arguments)}\n{output}\n{error.Result}");
        return output;
    }

    public void Dispose()
    {
        try
        {
            _folder.Delete(recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Another program can still hold a file for a moment.
        }
    }

    private static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder!.FullName, "Calcseum.slnx")))
        {
            folder = folder.Parent;
        }

        return folder.FullName;
    }

    [GeneratedRegex(@"^\*\*File `([^`]+)`\*\*\n\n```\w+\n(.*?)^```$", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex FilePattern();
}
