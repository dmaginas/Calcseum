using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>Operates the window like a person: clicks the keys and the buttons, and reads the display.</summary>
internal static class WindowDriver
{
    // Not the user's own files.
    public static LastModelFile LastModel { get; } = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    public static SoundFile SoundSetting { get; } = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    /// <summary>
    /// The window shows a new CFX-400 in the time mode, whose clock stands still, so that <c>C1</c> and <c>C2</c> stay.
    /// </summary>
    public static MainWindow Open() => Open(new TestedModel());

    /// <summary>The window shows a new CFX-400 in the scientific mode, cleared: after C and the end of <c>C1</c>.</summary>
    public static MainWindow OpenCalculator() => OpenCalculator(new TestedModel());

    public static MainWindow OpenCalculator(TestedModel model)
    {
        var window = Open(model);
        Click(window, Cfx400Key.C);
        model.PassTime(TimeSpan.FromSeconds(1));
        AdvanceTime(window);
        return window;
    }

    public static MainWindow Open(ICalculatorModel model)
    {
        var window = new MainWindow([model], model, LastModel, SoundSetting, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>Clicks the keys, written as in the tests of the engine: <c>2L9+3L9=</c>.</summary>
    public static void Click(Window window, string keys)
    {
        foreach (var key in keys.Where(key => !char.IsWhiteSpace(key)))
        {
            Click(window, Find(key));
        }
    }

    public static void Click(Window window, Cfx400Key key)
    {
        var point = Center(window, FindKey(window, key));
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Holds the key down for the time given, while the view looks at its clock, and lets it go.</summary>
    public static void Hold(Window window, TestedModel model, Cfx400Key key, TimeSpan time)
    {
        var point = Center(window, FindKey(window, key));
        window.MouseDown(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        var step = TimeSpan.FromMilliseconds(100);
        for (var held = TimeSpan.Zero; held < time; held += step)
        {
            model.PassTime(held + step > time ? time - held : step);
            AdvanceTime(window);
        }

        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        AdvanceTime(window);
    }

    public static Cfx400Key Find(char key) => key switch
    {
        '.' => Cfx400Key.Point,
        '+' => Cfx400Key.Add,
        '−' => Cfx400Key.Subtract,
        '×' => Cfx400Key.Multiply,
        '÷' => Cfx400Key.Divide,
        '=' => Cfx400Key.Equals,
        'B' => Cfx400Key.B,
        'C' => Cfx400Key.C,
        'L' => Cfx400Key.L,
        'A' => Cfx400Key.A,
        _ => Cfx400Key.Digit0 + (key - '0'),
    };

    public static List<CalculatorKey> Keys(Window window) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    public static CalculatorKey FindKey(Window window, Cfx400Key key) =>
        Keys(window).Single(button => button.Name == key.ToString());

    public static LiquidCrystalDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<LiquidCrystalDisplay>().Single();

    public static Cfx400Display State(Window window) => Display(window).State!;

    public static Control View(Window window) => window.FindControl<Viewbox>("Drawing")!.Child!;

    /// <summary>Lets the view look at its clock, as its timer does.</summary>
    public static void AdvanceTime(Window window) => ((Cfx400View)View(window)).AdvanceTime();

    /// <summary>The pixels of the display only.</summary>
    public static string ReadDisplayPixels(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        var display = Display(window);
        var topLeft = display.TranslatePoint(default, window)!.Value;
        var bottomRight = display.TranslatePoint(new Point(display.Bounds.Width, display.Bounds.Height), window)!.Value;
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var pixels = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, pixels, 0, pixels.Length);
        var scale = buffer.Size.Width / window.Bounds.Width;
        var (left, right) = ((int)(topLeft.X * scale), (int)(bottomRight.X * scale));
        var rows = Enumerable.Range((int)(topLeft.Y * scale), (int)((bottomRight.Y - topLeft.Y) * scale))
            .Select(row => Convert.ToHexString(pixels, row * buffer.RowBytes + left * 4, (right - left) * 4));
        return string.Concat(rows);
    }

    public static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
}
