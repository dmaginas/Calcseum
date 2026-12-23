using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.Datamath.Plugin.Tests;

/// <summary>Operates the window like a person: clicks, chooses a model, and reads the display.</summary>
internal static class WindowDriver
{
    /// <summary>Not the user's own file.</summary>
    private static readonly LastModelFile LastModel = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    public static MainWindow Open() => Open(new DatamathModel());

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel);
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    public static void Click(Window window, DatamathKey key)
    {
        var button = Keys(window).Single(button => button.Name == key.ToString());
        var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
    }

    public static void ChooseModel(Window window, string name)
    {
        window.ContextMenu!.Items.OfType<MenuItem>().Single(item => name.Equals(item.Header))
            .RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    public static List<CalculatorKey> Keys(Window window) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    public static SevenSegmentDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<SevenSegmentDisplay>().Single();

    public static string Text(Window window) => Display(window).Text.Trim();
}
