using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Hp35.Plugin;
using Calcseum.Plugins;
using Calcseum.Test.Plugin;

namespace Calcseum.App.Tests;

/// <summary>What the app finds in the folder plugins and what it shows first: REQ-01 to REQ-03, REQ-05 to REQ-07, and REQ-23.</summary>
public class StartTests
{
    private const string Hp35 = "HP-35";
    private const string Test = "Test model";

    /// <summary>
    /// REQ-23: the build gives each plugin a folder with its own libraries and no others. Libraries directly in plugins
    /// can stay from an older build, so only the package script checks that there are none.
    /// </summary>
    [Fact]
    public void BuildPutsEachPluginIntoItsOwnFolder()
    {
        var files = Directory.GetDirectories(PluginFolder.DefaultPath)
            .SelectMany(folder => Directory.GetFileSystemEntries(folder, "*", SearchOption.AllDirectories))
            .Select(file => Path.GetRelativePath(PluginFolder.DefaultPath, file).Replace('\\', '/'))
            .Order(StringComparer.Ordinal);

        Assert.Equal(
            [
                "casio-cfx-400/Calcseum.CasioCfx400.Plugin.dll", "casio-cfx-400/Calcseum.CasioCfx400.dll",
                "casio-cfx-400/Calcseum.Sound.dll",
                "casio-mg-880/Calcseum.CasioMg880.Plugin.dll", "casio-mg-880/Calcseum.CasioMg880.dll",
                "casio-mg-880/Calcseum.Sound.dll",
                "hp-35/Calcseum.Hp35.Plugin.dll", "hp-35/Calcseum.Hp35.dll",
                "hp-48gx/Calcseum.Hp48gx.Plugin.dll", "hp-48gx/Calcseum.Hp48gx.dll", "hp-48gx/Calcseum.Saturn.dll",
                "hp-48gx/Calcseum.Sound.dll",
                "sharp-el-531th/Calcseum.SharpEl531th.Plugin.dll", "sharp-el-531th/Calcseum.SharpEl531th.dll",
                "ti-30x-plus/Calcseum.Ti30xPlus.Plugin.dll", "ti-30x-plus/Calcseum.Ti30xPlus.dll",
                "ti-datamath/Calcseum.Datamath.Plugin.dll", "ti-datamath/Calcseum.Datamath.dll",
            ],
            files);
    }

    /// <summary>REQ-01. The test plugin also contains a model that throws, REQ-02.</summary>
    [AvaloniaFact]
    public void AllModelsOfTheFolderAreFoundByName()
    {
        using var plugins = TemporaryFolder.WithBothModels();

        Assert.Equal([Hp35, Test], FindNames(plugins));
    }

    /// <summary>REQ-23.</summary>
    [AvaloniaFact]
    public void ModelIsGoneWithItsFolder()
    {
        using var plugins = TemporaryFolder.WithBothModels();
        Directory.Delete(Path.Combine(plugins.Path, "hp-35"), recursive: true);

        Assert.Equal([Test], FindNames(plugins));
    }

    /// <summary>REQ-23.</summary>
    [AvaloniaFact]
    public void NameOfTheFolderDoesNotCount()
    {
        using var plugins = TemporaryFolder.WithHp35("my calculator");

        Assert.Equal([Hp35], FindNames(plugins));
    }

    /// <summary>REQ-23. "" stands for the folder plugins itself.</summary>
    [AvaloniaTheory]
    [InlineData("")]
    [InlineData("test-model/deeper")]
    public void PluginOnTheWrongLevelIsIgnored(string subfolder)
    {
        using var plugins = TemporaryFolder.WithHp35();
        plugins.AddTestPlugin(subfolder);

        Assert.Equal([Hp35], FindNames(plugins));
    }

    /// <summary>REQ-02. The names of the folders come before the one of the HP-35.</summary>
    [AvaloniaFact]
    public void DefectiveFoldersAreSkipped()
    {
        using var plugins = TemporaryFolder.WithHp35();
        plugins.Write("a-damaged", "Calcseum.Damaged.Plugin.dll", "This is not a library.");
        plugins.AddFolder("b-empty");
        plugins.Write("c-without-plugin", "Notes.txt", "This is not a plugin.");
        plugins.AddUnreadableFolder("d-unreadable");

        Assert.Equal([Hp35], FindNames(plugins));
    }

    /// <summary>REQ-01.</summary>
    [AvaloniaFact]
    public void ModelInTwoFoldersAppearsOnce()
    {
        using var plugins = TemporaryFolder.WithBothModels();
        plugins.AddTestPlugin("another");

        Assert.Equal([Hp35, Test], FindNames(plugins));
    }

    /// <summary>REQ-01: the name of the folder counts, not the one of the file.</summary>
    [AvaloniaFact]
    public void OfTwoModelsWithTheSameNameTheOneInTheFirstFolderCounts()
    {
        using var plugins = new TemporaryFolder();
        plugins.AddDerivedTestPlugin("second", "A.Plugin");
        plugins.AddDerivedTestPlugin("first", "Z.Plugin");

        var model = Assert.Single(PluginFolder.LoadModels(plugins.Path));

        Assert.Equal(Test, model.Name);
        Assert.Equal("Z.Plugin", model.GetType().Assembly.GetName().Name);
    }

    /// <summary>REQ-03.</summary>
    [AvaloniaTheory]
    [InlineData]
    [InlineData("--model", "HP-35")]
    public void WithoutAModelAMessageNamesTheFolder(params string[] args)
    {
        using var folder = new TemporaryFolder();
        var missing = Path.Combine(folder.Path, "plugins");

        AssertMessage(StartWindow.Create(args, missing, new LastModelFile(folder.Path), new SoundFile(folder.Path)), missing);

        Directory.CreateDirectory(missing);
        AssertMessage(StartWindow.Create(args, missing, new LastModelFile(folder.Path), new SoundFile(folder.Path)), missing);

        folder.AddTestPlugin("plugins"); // Directly in it.
        AssertMessage(StartWindow.Create(args, missing, new LastModelFile(folder.Path), new SoundFile(folder.Path)), missing);
    }

    /// <summary>REQ-05: the command line counts more than the last model, and the case of its letters does not count.</summary>
    [AvaloniaTheory]
    [InlineData("HP-35")]
    [InlineData("hp-35")]
    public void CommandLineChoosesTheModel(string name)
    {
        using var plugins = TemporaryFolder.WithBothModels();
        using var profile = new TemporaryFolder();
        new LastModelFile(profile.Path).Write(Test);

        Assert.IsType<Hp35View>(FindView(Start(plugins, profile, "--model", name)));
    }

    /// <summary>REQ-06.</summary>
    [AvaloniaTheory]
    [InlineData("--model", "X")]
    [InlineData("--model")]
    public void UnknownOrMissingNameShowsTheAvailableNames(params string[] args)
    {
        using var plugins = TemporaryFolder.WithBothModels();
        using var profile = new TemporaryFolder();

        AssertMessage(Start(plugins, profile, args), $"{Hp35}, {Test}");
    }

    /// <summary>REQ-03 and REQ-06: it is the only window, so the app ends with it.</summary>
    [AvaloniaFact]
    public void CloseButtonClosesTheMessage()
    {
        var window = new MessageWindow("A message");
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var button = window.FindControl<Button>("CloseButton")!;
        var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;

        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);

        Assert.True(isClosed);
    }

    /// <summary>REQ-07. "" stands for no file.</summary>
    [AvaloniaTheory]
    [InlineData("", typeof(Hp35View))]
    [InlineData(Test, typeof(TestView))]
    [InlineData("A missing model", typeof(Hp35View))]
    public void WithoutArgumentTheLastModelAppears(string last, Type view)
    {
        using var plugins = TemporaryFolder.WithBothModels();
        using var profile = new TemporaryFolder();
        if (last.Length > 0)
        {
            new LastModelFile(profile.Path).Write(last);
        }

        Assert.IsType(view, FindView(Start(plugins, profile)));
    }

    /// <summary>REQ-07: the first by name, if there is no HP-35.</summary>
    [AvaloniaFact]
    public void WithoutTheHp35TheFirstModelAppears()
    {
        using var plugins = new TemporaryFolder();
        using var profile = new TemporaryFolder();
        plugins.AddTestPlugin();

        Assert.IsType<TestView>(FindView(Start(plugins, profile)));
    }

    /// <summary>REQ-07: the choice in the menu counts at the next start.</summary>
    [AvaloniaFact]
    public void ModelChosenInTheMenuAppearsAtTheNextStart()
    {
        using var plugins = TemporaryFolder.WithBothModels();
        using var profile = new TemporaryFolder();
        var window = Start(plugins, profile);

        SwitchTests.ChooseModel(window, Test);

        Assert.IsType<TestView>(FindView(Start(plugins, profile)));
    }

    /// <summary>A folder in the place of the file can be neither read nor written.</summary>
    [AvaloniaFact]
    public void AppStartsWithoutAUsableFileForTheLastModel()
    {
        using var plugins = TemporaryFolder.WithBothModels();
        using var profile = new TemporaryFolder();
        Directory.CreateDirectory(Path.Combine(profile.Path, "last-model.txt"));

        Assert.IsType<Hp35View>(FindView(Start(plugins, profile)));
    }

    /// <summary>INV-4.</summary>
    [Fact]
    public void AppReferencesNoModel()
    {
        var references = typeof(StartWindow).Assembly.GetReferencedAssemblies()
            .Select(assembly => assembly.Name!)
            .Where(name => name.StartsWith("Calcseum", StringComparison.Ordinal));

        Assert.Equal(["Calcseum.Plugins"], references);
    }

    private static IEnumerable<string> FindNames(TemporaryFolder plugins) =>
        PluginFolder.LoadModels(plugins.Path).Select(model => model.Name);

    internal static Window Start(TemporaryFolder plugins, TemporaryFolder profile, params string[] args) =>
        StartWindow.Create(args, plugins.Path, new LastModelFile(profile.Path), new SoundFile(profile.Path));

    private static CalculatorView FindView(Window window) => SwitchTests.FindView(Assert.IsType<MainWindow>(window));

    private static void AssertMessage(Window window, string expected) =>
        Assert.Contains(expected, Assert.IsType<MessageWindow>(window).FindControl<TextBlock>("Message")!.Text);
}
