using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Test.Plugin;

/// <summary>A calculator with the outline of a diamond that only collects its input. It says that it has sound.</summary>
public class TestModel : ICalculatorModel
{
    public string Name => "Test model";

    public Size DrawingSize { get; } = new(1000, 800);

    public Geometry Outline { get; } = Geometry.Parse("M 500,50 L 900,400 L 500,750 L 100,400 Z");

    public double StartHeight => 400;

    public CalculatorView CreateView() => new TestView(Outline);
}

/// <summary>
/// The test view also offers entries of the menu: one opens a file, one saves one, one always refuses with
/// <see cref="Refusal"/>, a command counts its runs, and a submenu holds a file entry and a command that refuses with
/// <see cref="CommandRefusal"/>. The file entries record the paths that they get.
/// </summary>
public sealed class TestView : CalculatorView, ISoundSource, IMenuEntrySource
{
    public const string Refusal = "The test view refuses this file.";

    public const string CommandRefusal = "The test view refuses this command.";

    public TestView(Geometry outline)
    {
        Children.Add(new Avalonia.Controls.Shapes.Path { Data = outline, Fill = Brushes.Green, IsHitTestVisible = false });
        MenuEntries =
        [
            new FileMenuEntry("Open test file…", FileMenuKind.Open, path => Record(OpenedPaths, path)),
            new FileMenuEntry("Save test file…", FileMenuKind.Save, path => Record(SavedPaths, path)),
            new FileMenuEntry("Refuse test file…", FileMenuKind.Open, _ => PendingRefusal?.Task ?? Task.FromResult<string?>(Refusal)),
            new CommandMenuEntry("Run test command", () => Count()),
            new SubmenuEntry(
                "Test submenu",
                [
                    new FileMenuEntry("Open inner file…", FileMenuKind.Open, path => Record(InnerPaths, path)),
                    new CommandMenuEntry("Refuse inner command", () => Task.FromResult<string?>(CommandRefusal)),
                ]),
        ];
    }

    public IReadOnlyList<MenuEntry> MenuEntries { get; }

    /// <summary>How often the test command ran.</summary>
    public int CommandRuns { get; private set; }

    /// <summary>The paths that the file entry of the submenu got.</summary>
    public List<string> InnerPaths { get; } = [];

    public List<string> OpenedPaths { get; } = [];

    /// <summary>If set, the refusing entry ends only when the test completes it.</summary>
    public TaskCompletionSource<string?>? PendingRefusal { get; set; }

    public List<string> SavedPaths { get; } = [];

    /// <summary>The app must show it as it is, also the underscore.</summary>
    public override string EngineLine => "Engine of the test_model";

    public bool IsSoundOn { get; set; } = true;

    public string Typed { get; private set; } = "";

    public int HeldKeys { get; private set; }

    public override void PressComputerKey(KeyEventArgs e)
    {
        Typed += e.KeySymbol;
        HeldKeys++;
    }

    public override void ReleaseComputerKey(KeyEventArgs e) => HeldKeys--;

    public override void ReleaseHeldKeys() => HeldKeys = 0;

    private Task<string?> Count()
    {
        CommandRuns++;
        return Task.FromResult<string?>(null);
    }

    private static Task<string?> Record(List<string> paths, string path)
    {
        paths.Add(path);
        return Task.FromResult<string?>(null);
    }
}

/// <summary>A defective model in the same file: the app must skip only this one.</summary>
public sealed class FailingModel : ICalculatorModel
{
    public FailingModel() => throw new InvalidOperationException("This model always fails.");

    public string Name => "Failing model";

    public Size DrawingSize => default;

    public Geometry Outline => throw new NotSupportedException();

    public double StartHeight => 0;

    public CalculatorView CreateView() => throw new NotSupportedException();
}
