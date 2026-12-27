using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Calcseum.Plugins;
using Calcseum.Test.Plugin;

namespace Calcseum.App.Tests;

/// <summary>
/// The entries of the menu that a view offers with files: REQ-26 of the story "Users load and save programs of the HP
/// 48GX as files". The test view offers three of them, and the HP-35 none. A fake replaces the file selections.
/// </summary>
public sealed class MenuEntryTests : IDisposable
{
    private const string Hp35 = "HP-35";
    private const string Test = "Test model";
    private const string Open = "Open test file…";
    private const string Save = "Save test file…";
    private const string Refuse = "Refuse test file…";

    private readonly TemporaryFolder _plugins = TemporaryFolder.WithBothModels();
    private readonly TemporaryFolder _profile = new();
    private readonly FakeFileChooser _chooser = new();

    public void Dispose()
    {
        _plugins.Dispose();
        _profile.Dispose();
    }

    /// <summary>REQ-26: after the separator below the line about the engine, before Sound, in their order, without a new separator.</summary>
    [AvaloniaFact]
    public void EntriesComeBetweenTheEngineLineAndSound()
    {
        var window = Start(Test);

        Assert.Equal(
            [
                Hp35, Test, "EngineItem", "-", Open, Save, Refuse, "SoundItem", "ResetSizeItem", "MinimizeItem", "-",
                "CloseItem",
            ],
            Describe(window));
    }

    /// <summary>REQ-26: a view without entries has the menu of before.</summary>
    [AvaloniaFact]
    public void ViewWithoutEntriesHasTheMenuOfBefore()
    {
        var window = Start(Hp35);

        Assert.Equal(
            [Hp35, Test, "EngineItem", "-", "SoundItem", "ResetSizeItem", "MinimizeItem", "-", "CloseItem"],
            Describe(window));
    }

    /// <summary>REQ-26: the entries belong to the view; own choice: a switch back shows them once.</summary>
    [AvaloniaFact]
    public void SwitchRemovesTheEntriesAndBringsThemBackOnce()
    {
        var window = Start(Test);

        SwitchTests.ChooseModel(window, Hp35);
        Assert.Equal(
            [Hp35, Test, "EngineItem", "-", "SoundItem", "ResetSizeItem", "MinimizeItem", "-", "CloseItem"],
            Describe(window));

        SwitchTests.ChooseModel(window, Test);
        Assert.Equal(
            [
                Hp35, Test, "EngineItem", "-", Open, Save, Refuse, "SoundItem", "ResetSizeItem", "MinimizeItem", "-",
                "CloseItem",
            ],
            Describe(window));
    }

    /// <summary>REQ-26: the chosen path reaches the view. Own choice: held keys are released first, as for the menu.</summary>
    [AvaloniaFact]
    public void OpenPassesTheChosenPath()
    {
        var window = Show(Test);
        window.KeyPress(Key.A, RawInputModifiers.None, PhysicalKey.A, "a");
        _chooser.Path = @"C:\programs\game.hp";

        Choose(window, Open);

        var view = View(window);
        Assert.Equal([@"C:\programs\game.hp"], view.OpenedPaths);
        Assert.Empty(view.SavedPaths);
        Assert.Equal(0, view.HeldKeys);
        Assert.Equal([(FileMenuKind.Open, window, "Open test file")], _chooser.Calls);
    }

    /// <summary>REQ-26: the place of the file reaches the view.</summary>
    [AvaloniaFact]
    public void SavePassesTheChosenPlace()
    {
        var window = Show(Test);
        _chooser.Path = @"C:\programs\mine.hp";

        Choose(window, Save);

        var view = View(window);
        Assert.Equal([@"C:\programs\mine.hp"], view.SavedPaths);
        Assert.Empty(view.OpenedPaths);
        Assert.Equal([(FileMenuKind.Save, window, "Save test file")], _chooser.Calls);
    }

    /// <summary>REQ-26: a cancelled selection passes nothing and shows nothing.</summary>
    [AvaloniaFact]
    public void CancelPassesNothing()
    {
        var window = Show(Test);
        _chooser.Path = null;

        Choose(window, Open);
        Choose(window, Save);
        Choose(window, Refuse);

        var view = View(window);
        Assert.Empty(view.OpenedPaths);
        Assert.Empty(view.SavedPaths);
        Assert.Equal(3, _chooser.Calls.Count);
        Assert.Empty(window.OwnedWindows);
    }

    /// <summary>REQ-26: the reason of a refusal is shown in a message window of the main window that the user closes.</summary>
    [AvaloniaFact]
    public void RefusalShowsItsReasonUntilTheUserClosesIt()
    {
        var window = Show(Test);
        _chooser.Path = @"C:\programs\broken.hp";

        Choose(window, Refuse);

        var message = Assert.IsType<MessageWindow>(Assert.Single(window.OwnedWindows));
        Assert.Same(window, message.Owner);
        Assert.True(message.IsVisible);
        Assert.Equal(TestView.Refusal, message.FindControl<TextBlock>("Message")!.Text);

        message.FindControl<Button>("CloseButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        Assert.False(message.IsVisible);
        Assert.Empty(window.OwnedWindows);
        Assert.True(window.IsVisible);
    }

    /// <summary>REQ-26: an entry that ends with a reason after the window has closed shows no message (own choice).</summary>
    [AvaloniaFact]
    public void ReasonAfterTheWindowClosedShowsNoMessage()
    {
        var window = Show(Test);
        var selection = new TaskCompletionSource<string?>();
        _chooser.Pending = selection;

        Choose(window, Refuse);
        window.Close();
        Dispatcher.UIThread.RunJobs();
        selection.SetResult(@"C:\programs\late.hp");
        Dispatcher.UIThread.RunJobs();

        Assert.Empty(window.OwnedWindows);
        Assert.False(window.IsVisible);
    }

    /// <summary>
    /// REQ-26: an entry that ends with a reason inside the close, as the HP 48GX does when its view leaves the window,
    /// shows no message on the closing window, and nothing throws (own choice).
    /// </summary>
    [AvaloniaFact]
    public void ReasonDuringTheCloseShowsNoMessage()
    {
        var window = Show(Test);
        _chooser.Path = @"C:\programs\waiting.hp";
        var run = new TaskCompletionSource<string?>();
        View(window).PendingRefusal = run;

        Choose(window, Refuse);
        window.Closing += (_, _) => run.SetResult("The transfer was cancelled.");
        window.Close();
        Dispatcher.UIThread.RunJobs();

        Assert.True(run.Task.IsCompleted);
        Assert.Empty(window.OwnedWindows);
        Assert.False(window.IsVisible);
    }

    private MainWindow Start(string model) => Assert.IsType<MainWindow>(StartWindow.Create(
        ["--model", model], _plugins.Path, new LastModelFile(_profile.Path), new SoundFile(_profile.Path), _chooser));

    private MainWindow Show(string model)
    {
        var window = Start(model);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }

    private static TestView View(Window window) => Assert.IsType<TestView>(SwitchTests.FindView(window));

    private static void Choose(Window window, string header)
    {
        window.ContextMenu!.Items.OfType<MenuItem>().Single(item => header.Equals(item.Header))
            .RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>A named item by its name, another one by its header, and a separator as a dash.</summary>
    private static List<string> Describe(Window window) =>
        window.ContextMenu!.Items.Select(item => item switch
        {
            Separator => "-",
            MenuItem { Name: { Length: > 0 } name } => name,
            MenuItem menuItem => (string)menuItem.Header!,
            _ => throw new InvalidOperationException($"Unexpected item {item}"),
        }).ToList();

    /// <summary>Gives the same path for each selection, or null for a cancel, and records the calls.</summary>
    private sealed class FakeFileChooser : IFileChooser
    {
        public string? Path { get; set; }

        /// <summary>If set, the selection ends only when the test completes it.</summary>
        public TaskCompletionSource<string?>? Pending { get; set; }

        public List<(FileMenuKind Kind, Window Owner, string Title)> Calls { get; } = [];

        public Task<string?> ChooseFileToOpen(Window owner, string title) => Record(FileMenuKind.Open, owner, title);

        public Task<string?> ChooseFileToSave(Window owner, string title) => Record(FileMenuKind.Save, owner, title);

        private Task<string?> Record(FileMenuKind kind, Window owner, string title)
        {
            Calls.Add((kind, owner, title));
            return Pending?.Task ?? Task.FromResult(Path);
        }
    }
}
