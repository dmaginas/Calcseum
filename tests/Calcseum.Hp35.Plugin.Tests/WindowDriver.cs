using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.Hp35.Plugin.Tests;

/// <summary>Operates the window like a person: clicks, types, and reads the display.</summary>
internal static class WindowDriver
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    // Not the user's own files.
    private static readonly LastModelFile LastModel = new(Path.Combine(AppContext.BaseDirectory, "profile"));
    private static readonly SoundFile Sound = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    public static MainWindow Open() => Open(new Hp35Model());

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Create(params ICalculatorModel[] models) =>
        new(models, models[0], LastModel, Sound, new StorageFileChooser());

    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = Create(models);
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    public static void Click(MainWindow window, Hp35Key key) => Click(window, FindKey(window, key));

    public static void Click(MainWindow window, Control control)
    {
        var center = Center(window, control);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
    }

    public static void ClickSwitch(MainWindow window) =>
        Click(window, Switch(window));

    /// <summary>Opens the menu with a right click, reads the line about the engine as it is drawn, and closes the menu.</summary>
    public static string ReadEngineLine(Window window)
    {
        var place = new Point(window.Width / 2, window.Height / 2);
        window.MouseDown(place, MouseButton.Right);
        window.MouseUp(place, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
        var menu = window.ContextMenu!;
        Assert.True(menu.IsOpen);
        var item = menu.Items.OfType<MenuItem>().Single(item => item.Name == "EngineItem");
        Assert.False(item.IsEffectivelyEnabled);
        var line = item.GetVisualDescendants().OfType<AccessText>().Single(text => text.Name != "PART_InputGestureText");
        var drawn = string.Concat(line.TextLayout.TextLines.SelectMany(l => l.TextRuns).Select(run => run.Text.ToString()));
        menu.Close();
        Dispatcher.UIThread.RunJobs();
        return drawn;
    }

    public static void Type(MainWindow window, Key key, string? symbol, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
    }

    /// <summary>
    /// Tells whether the display became dark during the action. It is dark for only 50 ms, so on a busy machine
    /// it can be lit again when the action returns.
    /// </summary>
    public static bool DarkensDisplay(MainWindow window, Action action)
    {
        var wasDark = false;
        var display = Display(window);
        display.PropertyChanged += Watch;
        action();
        display.PropertyChanged -= Watch;
        return wasDark;

        void Watch(object? sender, AvaloniaPropertyChangedEventArgs e) =>
            wasDark |= e.Property == SevenSegmentDisplay.TextProperty && Text(window).Length == 0;
    }

    public static CalculatorKey FindKey(MainWindow window, Hp35Key key) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().Single(b => b.Name == key.ToString());

    public static SevenSegmentDisplay Display(MainWindow window) =>
        window.GetVisualDescendants().OfType<SevenSegmentDisplay>().Single();

    public static PowerSwitch Switch(MainWindow window) =>
        window.GetVisualDescendants().OfType<PowerSwitch>().Single();

    public static Point Center(MainWindow window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    public static string Text(MainWindow window) =>
        Display(window).Text.Trim();

    /// <summary>Longer than one blinking period of 400 ms.</summary>
    public static async Task AssertStays(MainWindow window, string display)
    {
        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < 700)
        {
            Assert.Equal(display, Text(window));
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }
    }

    public static async Task WaitUntil(MainWindow window, bool dark)
    {
        var watch = Stopwatch.StartNew();
        while (Text(window).Length == 0 != dark)
        {
            Assert.True(watch.Elapsed < Timeout, $"The display did not become {(dark ? "dark" : "lit")}.");
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }
    }
}
