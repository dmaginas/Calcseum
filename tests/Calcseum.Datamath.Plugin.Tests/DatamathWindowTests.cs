using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Hp35.Plugin;
using static Calcseum.Datamath.Plugin.Tests.WindowDriver;

namespace Calcseum.Datamath.Plugin.Tests;

/// <summary>Clicks the keys in a window without a screen and reads the display. "M p." is a page of the manual.</summary>
public class DatamathWindowTests
{
    /// <summary>The red window of the display (datamath-look.md, Drawing area).</summary>
    private static readonly Rect DisplayPane = new(120, 293, 590, 82);

    /// <summary>
    /// REQ-26 of the story "Users load and save programs of the HP 48GX as files": this view offers no entries of its
    /// own, so its menu stays as before.
    /// </summary>
    [AvaloniaFact]
    public void ViewOffersNoMenuEntries() =>
        Assert.IsNotAssignableFrom<Calcseum.Plugins.IMenuEntrySource>(new DatamathModel().CreateView());

    [AvaloniaFact]
    public void WindowShowsEachKeyOnceAndAZero()
    {
        var window = Open();

        Assert.Equal(Enum.GetNames<DatamathKey>().Order(), Keys(window).Select(key => key.Name!).Order());
        Assert.Equal("0.", Text(window)); // M p. 7, T
    }

    /// <summary>The rows from top to bottom, each from left to right (photos, M p. 2, 3).</summary>
    [AvaloniaFact]
    public void KeysAreAtTheirPlaces()
    {
        var rows = Keys(Open())
            .GroupBy(key => key.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(' ', row.OrderBy(key => key.Bounds.X).Select(key => key.Content)));

        Assert.Equal(["C CE % ÷", "7 8 9 ×", "4 5 6 −", "1 2 3 +", "0 . ="], rows);
    }

    [AvaloniaFact]
    public void KeysAreInsideTheCaseWithoutOverlap()
    {
        var outline = new DatamathModel().Outline.Bounds;
        var places = Keys(Open()).Select(key => key.Bounds).ToList();

        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(outline.Contains(places[i]));
            Assert.False(places[i].Intersects(DisplayPane));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>M p. 7.</summary>
    [AvaloniaFact]
    public void ClicksShowTheDisplaysOfTheManual()
    {
        var window = Open();
        (DatamathKey[] Keys, string Display)[] steps =
        [
            ([DatamathKey.Digit4, DatamathKey.DecimalPoint, DatamathKey.Digit2, DatamathKey.Digit3], "4.23"),
            ([DatamathKey.Add, DatamathKey.Digit4, DatamathKey.Equals], "8.23"),
            ([DatamathKey.Clear], "0."),
            ([DatamathKey.Digit6, DatamathKey.Subtract], "6."),
            ([DatamathKey.Digit1, DatamathKey.DecimalPoint, DatamathKey.Digit8, DatamathKey.Digit5, DatamathKey.Digit4], "1.854"),
            ([DatamathKey.Equals], "4.146"),
            ([DatamathKey.Clear], "0."),
            ([DatamathKey.Digit1, DatamathKey.Digit2, DatamathKey.DecimalPoint, DatamathKey.Digit3, DatamathKey.Digit2, DatamathKey.Digit4, DatamathKey.Subtract], "12.324"),
            ([DatamathKey.Digit7, DatamathKey.Add], "5.324"),
            ([DatamathKey.Digit1, DatamathKey.DecimalPoint, DatamathKey.Digit6, DatamathKey.Equals], "6.924"),
        ];

        foreach (var (keys, display) in steps)
        {
            foreach (var key in keys)
            {
                Click(window, key);
            }

            Assert.Equal(display, Text(window));
        }
    }

    /// <summary>The window shows the same as an engine that gets the same keys.</summary>
    [AvaloniaFact]
    public void EachButtonSendsItsKey()
    {
        foreach (var key in Enum.GetValues<DatamathKey>())
        {
            var window = Open();
            var engine = new DatamathCalculator();

            // The key works on 8 − 2; the keys after it show what it did to both numbers.
            DatamathKey[] keys =
                [DatamathKey.Digit8, DatamathKey.Subtract, DatamathKey.Digit2, key, DatamathKey.Digit3, DatamathKey.Equals];
            foreach (var next in keys)
            {
                Click(window, next);
                engine.Press(next);
                Assert.Equal(engine.Display, Display(window).Text);
            }

            window.Close();
        }
    }

    /// <summary>REQ-05 of the story "Users see which engine runs".</summary>
    [AvaloniaFact]
    public void MenuNamesTheSimulator() => Assert.Equal("Simulator", ReadEngineLine(Open()));

    /// <summary>REQ-04: the model appears switched on and has forgotten its numbers.</summary>
    [AvaloniaFact]
    public void ModelStartsAfreshAfterASwitchFromTheHp35AndBack()
    {
        var window = Open(new Hp35Model(), new DatamathModel());
        ChooseModel(window, "TI-Datamath");
        Assert.Equal("0.", Text(window));
        Click(window, DatamathKey.Digit5);
        Click(window, DatamathKey.Add);
        Assert.Equal("5.", Text(window));

        ChooseModel(window, "HP-35");
        Assert.IsType<Hp35View>(View(window));

        ChooseModel(window, "TI-Datamath");
        Assert.Equal("0.", Text(window));
        Click(window, DatamathKey.Digit3);
        Click(window, DatamathKey.Equals);
        Assert.Equal("3.", Text(window));
    }

    /// <summary>The build puts all models beside the app, and <c>--model</c> finds this one (REQ-01, REQ-05).</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.Equal(["Casio CFX-400", "Casio MG-880", "HP 48GX", "HP-35", "Sharp EL-531TH", "TI-30X Plus MathPrint", "TI-Datamath"], PluginFolder.LoadModels(PluginFolder.DefaultPath).Select(model => model.Name));

        var profile = Path.Combine(AppContext.BaseDirectory, "profile");
        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(
                ["--model", "TI-Datamath"], PluginFolder.DefaultPath, new LastModelFile(profile), new SoundFile(profile)));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<DatamathView>(View(window));
        Assert.Equal("0.", Text(window));
    }

    /// <summary>Each character that the engine can show is drawn, and each looks different.</summary>
    [AvaloniaFact]
    public void DisplayDrawsEachCharacterDifferently()
    {
        var window = Open();
        var images = new HashSet<string>();
        string[] texts = ["", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "-", "C", "E", "0."];
        foreach (var text in texts)
        {
            Display(window).Text = text;
            Dispatcher.UIThread.RunJobs();
            using var frame = window.CaptureRenderedFrame()!;
            images.Add(Convert.ToHexString(ReadPixels(frame)));
        }

        Assert.Equal(texts.Length, images.Count);
    }

    private static Control View(MainWindow window) => window.FindControl<Viewbox>("Drawing")!.Child!;

    private static byte[] ReadPixels(WriteableBitmap frame)
    {
        using var buffer = frame.Lock();
        var pixels = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, pixels, 0, pixels.Length);
        return pixels;
    }

    /// <summary>REQ-17 of the story "Users hear the sounds and the melody of an MG-880": this model has no sound.</summary>
    [AvaloniaFact]
    public void MenuHasNoEntryForSound() => Assert.False(Open().FindControl<MenuItem>("SoundItem")!.IsVisible);
}
