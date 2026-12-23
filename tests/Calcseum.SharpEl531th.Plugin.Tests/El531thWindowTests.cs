using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Calcseum.App;
using static Calcseum.SharpEl531th.Plugin.Tests.WindowDriver;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>
/// Clicks the keys in a window without a screen and reads the display. "M [n]" is an example of the manual and "G p." a
/// page of the guide, both in el531th-behaviour.md.
/// </summary>
public class El531thWindowTests
{
    private const DisplaySigns AllSigns = DisplaySigns.MoreLeft | DisplaySigns.MoreRight | DisplaySigns.MoreAbove
        | DisplaySigns.MoreBelow | DisplaySigns.SecondFunction | DisplaySigns.Fix | DisplaySigns.Sci | DisplaySigns.Eng
        | DisplaySigns.Deg;

    private static readonly El531thDisplay Dark = new("", null, CursorForm.Insert, "", "", DisplaySigns.None);

    /// <summary>REQ-01: the build puts the model beside the app, and <c>--model</c> finds it (G p. 3: 48 keys and RESET).</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.True(File.Exists(Path.Combine(PluginFolder.DefaultPath, "sharp-el-531th", "Calcseum.SharpEl531th.dll")));

        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(["--model", "Sharp EL-531TH"], PluginFolder.DefaultPath, LastModel, Sound));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<El531thView>(window.FindControl<Viewbox>("Drawing")!.Child);
        Assert.Equal(("", "0."), Text(window)); // M, Replacement Procedure
        Assert.Equal(DisplaySigns.Deg, Display(window).Content!.Signs);
        Assert.Equal(49, Keys(window).Count);
        Assert.Equal(Enum.GetNames<El531thKey>().Order(), Keys(window).Select(key => key.Name!).Order());
    }

    /// <summary>The rows from top to bottom, each from left to right (G p. 3).</summary>
    [AvaloniaFact]
    public void KeysAreAtTheirPlaces()
    {
        var rows = Keys(Open())
            .GroupBy(key => key.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(" | ", row.OrderBy(key => key.Bounds.X).Select(key => key.Content)));

        Assert.Equal(
            [
                "HOME | ON/C | ◀ | ▶ | ▲ | ▼ | 2ndF | MODE", "ALPHA | SET UP | DEL | RESET",
                "hyp | sin | cos | tan | π | DRG", "yˣ | √ | x² | x³ | log | ln",
                "Exp | a b/c | D°M'S | RCL | STO | M+", "7 | 8 | 9 | ( | )", "4 | 5 | 6 | × | ÷", "1 | 2 | 3 | + | −",
                "0 | . | +/− | =",
            ],
            rows);
    }

    /// <summary>The labels for 2ndF, and those for ALPHA and the statistics (G p. 3).</summary>
    [Fact]
    public void KeysHaveTheirSecondLabels()
    {
        var labels = KeyPlace.All.Where(place => place.Second.Length > 0).Select(place => place.Second);

        Assert.Equal(
            "OFF CA STAT VAR INS arc hyp sin⁻¹ cos⁻¹ tan⁻¹ DRG▶ ˣ√ x⁻¹ ³√ 10ˣ eˣ ←,→ d/c ↔DEG , M− RANDOM →rθ →xy x' y' "
            + "n! nCr nPr ▶HEX ▶BIN % ▶PEN ▶OCT MDF M-CLR ▶DEC",
            string.Join(' ', labels));
        Assert.Equal(
            "NOT AND OR XOR XNOR A B C D E F X Y M ȳ sy σy a b x̄ sx σx c r Σxy Σy Σy² n Σx Σx² ANS",
            string.Join(' ', KeyPlace.All.Where(place => place.Alpha.Length > 0).Select(place => place.Alpha)));
    }

    [AvaloniaFact]
    public void KeysAreInsideTheCaseWithoutOverlap()
    {
        var outline = new El531thModel().Outline;
        var window = Open();
        var places = Keys(window).Select(key => key.Bounds).ToList();

        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(outline.FillContains(places[i].TopLeft) && outline.FillContains(places[i].BottomRight));
            Assert.False(places[i].Intersects(Display(window).Bounds));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>REQ-02, REQ-03, REQ-10.</summary>
    [AvaloniaFact]
    public void ClicksShowBothLines()
    {
        var window = Open();
        Click(window, El531thKey.Digit2, El531thKey.Add, El531thKey.Digit3);
        Assert.Equal(("2+", "3."), Text(window)); // Rule of G p. 5
        Click(window, El531thKey.Equals);
        Assert.Equal(("2+3=", "5."), Text(window));

        // G p. 5
        Click(window, El531thKey.OnClear, El531thKey.Digit0, El531thKey.DecimalPoint, El531thKey.Digit3, El531thKey.Digit2);
        Click(window, El531thKey.Divide, El531thKey.Digit1, El531thKey.DecimalPoint, El531thKey.Digit6);
        Click(window, El531thKey.Exponent, El531thKey.Digit1, El531thKey.Digit9);
        Assert.Equal(("0.32÷", "1.6 19"), Text(window));
        Click(window, El531thKey.Equals);
        Assert.Equal(("0.32÷1.6E19=", "2. -20"), Text(window));

        // M, Errors: division by 0
        Click(window, El531thKey.Digit5, El531thKey.Divide, El531thKey.Digit0, El531thKey.Equals);
        Assert.Equal(("Error 2", ""), Text(window));

        // Own choice: place of the error
        Click(window, El531thKey.Left);
        Assert.Equal(("5÷0", "0."), Text(window));
        Assert.Equal(1, Display(window).Content!.CursorPlace);
    }

    /// <summary>The window shows the same as an engine that gets the same keys.</summary>
    [AvaloniaFact]
    public void EachButtonSendsItsKey()
    {
        foreach (var key in Enum.GetValues<El531thKey>())
        {
            var window = Open();
            var engine = new El531thCalculator();

            // The first line stores an equation, the key works on the entry 8 − 2, and the keys after it show what it did.
            El531thKey[] keys =
            [
                El531thKey.Digit1, El531thKey.Add, El531thKey.Digit1, El531thKey.Equals,
                El531thKey.Digit8, El531thKey.Subtract, El531thKey.Digit2, key, key, El531thKey.Digit3, El531thKey.Equals,
            ];
            foreach (var next in keys)
            {
                Click(window, next);
                engine.Press(next);
                Assert.Equal(engine.Display, Display(window).Content);
            }

            window.Close();
        }
    }

    /// <summary>All characters that the engine writes into the upper line; they look different from each other.</summary>
    [AvaloniaFact]
    public void UpperLineDrawsEachCharacterDifferently()
    {
        const string characters = " 0123456789.E-−+×÷()=ANSKFTBIXCGORMLro?";
        AssertAllDifferent(characters.Select(character => Dark with { Equation = character.ToString() }));
        AssertAllDifferent([Dark, Dark with { Equation = "1" }, Dark with { Equation = " 1" }, Dark with { Equation = "           1" }]);
    }

    [AvaloniaFact]
    public void LowerLineDrawsEachCharacterDifferently()
    {
        string[] numbers = ["", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "-", "0.", "1'000", "1000", "1000.", "-1'234'567'890."];
        AssertAllDifferent(numbers.Select(number => Dark with { Number = number }));
        string[] exponents = ["", "00", "01", "10", "-01", "99", "-99"];
        AssertAllDifferent(exponents.Select(exponent => Dark with { Number = "1.", Exponent = exponent }));
    }

    [AvaloniaFact]
    public void SignsAndCursorsAreDrawnDifferently()
    {
        AssertAllDifferent(
            Enum.GetValues<DisplaySigns>().Select(sign => Dark with { Signs = sign }).Append(Dark with { Signs = AllSigns }));
        AssertAllDifferent(
        [
            Dark, Dark with { CursorPlace = 0 }, Dark with { CursorPlace = 11 },
            Dark with { CursorPlace = 0, CursorForm = CursorForm.Overwrite },
            Dark with { CursorPlace = 11, CursorForm = CursorForm.Overwrite },
        ]);
    }

    /// <summary>A character without a drawing would end the app, so each text of the menus and errors is drawn once.</summary>
    [AvaloniaFact]
    public void MenusAndErrorsCanBeDrawn()
    {
        El531thKey[][] sequences =
        [
            [El531thKey.SetUp], [El531thKey.SetUp, El531thKey.Digit0], [El531thKey.SetUp, El531thKey.Digit0, El531thKey.Down],
            [El531thKey.SetUp, El531thKey.Digit1], [El531thKey.Mode], [El531thKey.SecondFunction, El531thKey.ChangeSign],
            [El531thKey.SecondFunction, El531thKey.ChangeSign, El531thKey.Digit0],
            [El531thKey.SecondFunction, El531thKey.ChangeSign, El531thKey.Digit1],
            [El531thKey.CloseParenthesis, El531thKey.Equals], [El531thKey.SecondFunction, El531thKey.OnClear],
            [El531thKey.Add, El531thKey.Digit5, El531thKey.Equals],
        ];
        var images = new HashSet<string>();
        foreach (var keys in sequences)
        {
            var window = Open();
            Click(window, keys);
            images.Add(CapturePixels(window));
            window.Close();
        }

        Assert.Equal(sequences.Length, images.Count);
    }

    /// <summary>One line in the menu names the engine, and the model has no sound.</summary>
    [AvaloniaFact]
    public void MenuNamesTheSimulatorAndHasNoSound()
    {
        Assert.Equal("Simulator", new El531thView().EngineLine);
        Assert.False(Open().FindControl<MenuItem>("SoundItem")!.IsVisible);
    }

    private static void AssertAllDifferent(IEnumerable<El531thDisplay> contents)
    {
        var window = Open();
        var images = new HashSet<string>();
        foreach (var content in contents)
        {
            Display(window).Content = content;
            Assert.True(images.Add(CapturePixels(window)), $"{content} looks like another one.");
        }

        window.Close();
    }
}
