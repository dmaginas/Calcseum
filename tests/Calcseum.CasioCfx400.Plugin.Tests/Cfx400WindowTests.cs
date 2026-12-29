using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Plugins;
using static Calcseum.CasioCfx400.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// Calculates by mouse in a window without a screen. The sources are those of cfx400-behaviour.md; the requirements
/// are those of the story "Users calculate on a Casio CFX-400", REQ-06 that of the story "Users calculate in other
/// number bases on a Casio CFX-400", and REQ-07 to REQ-18 those of the story "Users tell the time on a Casio CFX-400".
/// The calculator tests open the scientific mode first.
/// </summary>
public sealed class Cfx400WindowTests
{
    /// <summary>REQ-01: the build puts the model beside the app, and <c>--model</c> finds it. REQ-17: it opens in the time mode.</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.Contains("Casio CFX-400", PluginFolder.LoadModels(PluginFolder.DefaultPath).Select(model => model.Name));
        Assert.True(File.Exists(Path.Combine(PluginFolder.DefaultPath, "casio-cfx-400", "Calcseum.CasioCfx400.dll")));

        // The real model could sound the user's alarm, so the sound is off, and the window closes at the end.
        var silent = new SoundFile(Path.Combine(AppContext.BaseDirectory, "profile", "silent"));
        silent.Write(isOn: false);
        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(["--model", "Casio CFX-400"], PluginFolder.DefaultPath, LastModel, silent));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<Cfx400View>(View(window));
        Assert.NotNull(State(window).Time);
        Assert.Null(State(window).Time!.Setting);
        window.Close();
    }

    /// <summary>The view has sound, and no entries of its own in the menu.</summary>
    [AvaloniaFact]
    public void ViewOffersTheSoundAndNoOtherMenuEntries()
    {
        var view = new TestedModel().CreateView();

        Assert.IsNotAssignableFrom<IMenuEntrySource>(view);
        Assert.True(Assert.IsAssignableFrom<ISoundSource>(view).IsSoundOn);
        Assert.Equal("Simulator", view.EngineLine);
    }

    /// <summary>The 16 keys in 4 rows, each with its four labels (manual A p. 4, p. 8), and the buttons at the sides (p. 2).</summary>
    [AvaloniaFact]
    public void KeysAndButtonsAreAtTheirPlaces()
    {
        var window = Open();
        var keys = Keys(window);
        var rows = keys.Where(key => !key.Place.IsButton)
            .GroupBy(key => key.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(' ', row.OrderBy(key => key.Bounds.X).Select(key => key.Content)));
        Assert.Equal(["7 8 9 ÷", "4 5 6 ×", "1 2 3 −", "0 . = +"], rows);

        string Labels(Cfx400Key key)
        {
            var place = keys.Single(k => k.Name == key.ToString()).Place;
            return $"{place.F1} {place.F2} {place.BaseN}";
        }

        Assert.Equal("+/− +/− DEC", Labels(Cfx400Key.Digit7));
        Assert.Equal("1/x x! BIN", Labels(Cfx400Key.Digit8));
        Assert.Equal("√ x² OCT", Labels(Cfx400Key.Digit9));
        Assert.Equal("MR DEG HEX", Labels(Cfx400Key.Divide));
        Assert.Equal("log 10ˣ E", Labels(Cfx400Key.Digit4));
        Assert.Equal("ln eˣ F", Labels(Cfx400Key.Digit5));
        Assert.Equal("xʸ x^(1/y) XOR", Labels(Cfx400Key.Digit6));
        Assert.Equal("Min RAD AND", Labels(Cfx400Key.Multiply));
        Assert.Equal("sin sin⁻¹ B", Labels(Cfx400Key.Digit1));
        Assert.Equal("cos cos⁻¹ C", Labels(Cfx400Key.Digit2));
        Assert.Equal("tan tan⁻¹ D", Labels(Cfx400Key.Digit3));
        Assert.Equal("M− GRA NEG", Labels(Cfx400Key.Subtract));
        Assert.Equal("°′″ ← A", Labels(Cfx400Key.Digit0));
        Assert.Equal("EXP π EXP", Labels(Cfx400Key.Point));
        Assert.Equal("[ ] ", Labels(Cfx400Key.Equals)); // Printed so on the key (cfx400-look.md, Keys).
        Assert.Equal("M+ % OR", Labels(Cfx400Key.Add));

        var outline = new Cfx400Model().Outline;
        var display = Display(window).Bounds;
        Assert.Equal(Enum.GetNames<Cfx400Key>().Order(), keys.Select(key => key.Name!).Order());
        for (var i = 0; i < keys.Count; i++)
        {
            var area = keys[i].Bounds;
            Assert.True(outline.FillContains(area.Center), $"{keys[i].Name} is outside the case");
            Assert.False(area.Intersects(display));
            Assert.All(keys.Skip(i + 1), other => Assert.False(area.Intersects(other.Bounds)));
        }

        double FindX(Cfx400Key key) => keys.Single(k => k.Name == key.ToString()).Bounds.X;
        double FindY(Cfx400Key key) => keys.Single(k => k.Name == key.ToString()).Bounds.Y;
        Assert.True(FindX(Cfx400Key.B) < FindX(Cfx400Key.Digit7) && FindX(Cfx400Key.L) > FindX(Cfx400Key.Divide));
        Assert.True(FindY(Cfx400Key.B) < FindY(Cfx400Key.C) && FindY(Cfx400Key.L) < FindY(Cfx400Key.A));
        Assert.All([Cfx400Key.B, Cfx400Key.C], key => Assert.True(FindX(key) < CaseDrawing.Origin));
        Assert.All([Cfx400Key.L, Cfx400Key.A], key => Assert.Equal(318 + CaseDrawing.Origin, FindX(key)));
    }

    /// <summary>REQ-02: the examples 1 to 8 of the manual by mouse (manual A p. 9, p. 10; example 8 after manual B).</summary>
    [AvaloniaTheory]
    [InlineData("2×2.7B2.5=", "5.")]
    [InlineData("10−7×L=3+6A==", "-53.")]
    [InlineData("12××2.3=", "27.6")]
    [InlineData("12××2.3=9L7=", "-108.")]
    [InlineData("53+6L×", "59.")]
    [InlineData("53+6L×23−8=", "15.")]
    [InlineData("53+6L×23−8=L+L÷", "74.")]
    [InlineData(".8A1−.9A2=A0", "27°17′17")]
    [InlineData("456L×L4÷L÷L5=", "0.4342944")]
    [InlineData("2L9+3L9×5L9=", "5.2871969")]
    public void ExamplesOfTheManualByMouse(string keys, string digits)
    {
        var window = OpenCalculator();
        Click(window, keys);

        Assert.Equal(digits, Display(window).Text);
    }

    /// <summary>
    /// REQ-02 to REQ-05: one case of each kind by mouse, with all that the display shows. Percent, brackets, and the
    /// display of the exponent: own choice; the rest manual A p. 7 to p. 10.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("2500×15A+", "375.", "")] // Percent
    [InlineData("2500×15A++", "2875.", "")]
    [InlineData("12++3=", "15.", "K")] // Constant
    [InlineData("5L×CL÷", "5.", "M")] // Memory
    [InlineData("A×3L1", "0.14112", "RAD")] // Angle unit
    [InlineData("5L×A×C", "0.", "M RAD")] // Clearing
    [InlineData("L", "0.", "F1")] // Indicator
    [InlineData("A", "0.", "F2")]
    [InlineData("99999999+1=", "1.|08", "")] // Display
    [InlineData("1÷1000=", "1.|-03", "")]
    [InlineData("L=L=L=L=L=", "E 0.", "")] // Error
    [InlineData("1÷0=1+LA", "E 0.", "")]
    [InlineData("1÷0=C", "0.", "")]
    public void EachKindOfCaseByMouse(string keys, string text, string signs)
    {
        var window = OpenCalculator();
        Click(window, keys);

        var state = State(window);
        Assert.Equal(text, Display(window).Text + (state.Exponent.Length > 0 ? "|" + state.Exponent : ""));
        var lit = new[]
        {
            state.HasMemory ? "M" : "", state.HasConstant ? "K" : "",
            state.Unit == Cfx400AngleUnit.Deg ? "" : state.Unit.ToString().ToUpperInvariant(),
            state.Position == Cfx400KeyPosition.Home ? "" : state.Position.ToString(),
        };
        Assert.Equal(signs, string.Join(' ', lit.Where(sign => sign.Length > 0)));
    }

    /// <summary>
    /// Each key at home and in F1, F2, or INV, and each button, reaches the engine in both modes: the display is that
    /// of the engine. Before each key, 1 and C clear the display without leaving the mode.
    /// </summary>
    [AvaloniaFact]
    public void EachKeyAndButtonReachesTheEngine()
    {
        var window = Open();
        var engine = new Cfx400Watch(TestedModel.StartTime, null);
        var keys = Enum.GetValues<Cfx400Key>();

        void Step(Cfx400Key step)
        {
            Click(window, step);
            engine.Press(step);
            Assert.Equal(engine.Display, State(window));
        }

        Step(Cfx400Key.C);
        Assert.Equal("C1", Display(window).Text);
        foreach (var isBaseN in new[] { false, true })
        {
            if (isBaseN)
            {
                Step(Cfx400Key.C); // Clears
                Step(Cfx400Key.C); // Goes to the time after an operation
                Step(Cfx400Key.C);
                Step(Cfx400Key.C);
                Assert.Equal(Cfx400Base.Dec, State(window).Base);
            }

            foreach (var key in keys)
            {
                foreach (var prefix in new Cfx400Key?[] { null, Cfx400Key.L, Cfx400Key.A })
                {
                    Cfx400Key[] steps = prefix is { } button
                        ? [Cfx400Key.Digit1, Cfx400Key.C, Cfx400Key.Digit1, button, key]
                        : [Cfx400Key.Digit1, Cfx400Key.C, Cfx400Key.Digit1, key];
                    foreach (var step in steps)
                    {
                        Step(step);
                    }

                    Assert.Equal(isBaseN, State(window).Base is not null);
                }
            }
        }

        // A sample of what the keys did: each digit, the point, the operations, and B.
        Assert.Equal(20, keys.Length);
        window = OpenCalculator();
        Click(window, "1234567890");
        Assert.Equal("12345678.", Display(window).Text);
        Click(window, "C1.5×2−1+4÷2=");
        Assert.Equal("4.", Display(window).Text);
        Click(window, "C12B");
        Assert.Equal("0.", Display(window).Text);
        Click(window, "CCCC2A+5A×3="); // Through the time to base-n
        Assert.Equal("3.", Display(window).Text);
        Assert.Equal(Cfx400Base.Dec, State(window).Base);
    }

    /// <summary>
    /// REQ-06, decided 2026-12-28: C on a cleared display goes to base-n, and REQ-07 on to the alarm mode, to the stopwatch,
    /// to the time, and to the scientific mode; <c>C2</c> and <c>C1</c> stay for 1 s or until the next key. The memory and the angle unit stay.
    /// </summary>
    [AvaloniaFact]
    public void CSwitchesTheModeAndTheNameEndsAfterOneSecond()
    {
        var model = new TestedModel();
        var window = OpenCalculator(model);
        Click(window, "5L×A×C");
        Assert.Equal("0.", Display(window).Text);

        Click(window, "C");
        Assert.Equal("TU 6-30 10:58 51 PM", Display(window).Text); // After an operation (manual A p. 2)
        Click(window, "CC");
        Assert.Equal("C2", Display(window).Text);
        model.PassTime(TimeSpan.FromMilliseconds(999));
        AdvanceTime(window);
        Assert.Equal("C2", Display(window).Text);
        model.PassTime(TimeSpan.FromMilliseconds(1));
        AdvanceTime(window);
        Assert.Equal("0.", Display(window).Text);
        Assert.Equal(Cfx400Base.Dec, State(window).Base);
        Assert.False(State(window).HasMemory);

        Click(window, "C");
        Assert.Equal("AL 10:58 12:00 AM", Display(window).Text);
        Click(window, "C");
        Assert.Equal("ST 00 0:00 00", Display(window).Text);
        Click(window, "C");
        Assert.Equal("TU 6-30 10:58 52 PM", Display(window).Text);
        Click(window, "C");
        Assert.Equal("C1", Display(window).Text);
        Click(window, "L÷");
        Assert.Equal("5.", Display(window).Text);
        Assert.Null(State(window).Base);
        Assert.True(State(window).HasMemory);
        Assert.Equal(Cfx400AngleUnit.Rad, State(window).Unit);

        Click(window, "CCCC");
        Assert.Equal("C2", Display(window).Text);
        Click(window, "7");
        Assert.Equal("7.", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(2));
        AdvanceTime(window);
        Assert.Equal("7.", Display(window).Text);
    }

    /// <summary>REQ-06: the examples 1 to 6 of the base-n mode by mouse (manual A p. 12, p. 13).</summary>
    [AvaloniaTheory]
    [InlineData("CA÷7A5A5A5A7", "32767.", Cfx400Base.Dec)]
    [InlineData("CA9123A÷×A0A1=", "3771.", Cfx400Base.Hex)]
    [InlineData("CA÷19A×1A0=", "18.", Cfx400Base.Hex)]
    [InlineData("CA÷50A8A+1101=A÷", "5d.", Cfx400Base.Hex)]
    [InlineData("CA÷5A63=", "6.", Cfx400Base.Hex)]
    [InlineData("CA÷1A2A−", "FFFFFFE4.", Cfx400Base.Hex)]
    public void BaseNExamplesOfTheManualByMouse(string keys, string digits, Cfx400Base numberBase)
    {
        var window = OpenCalculator();
        Click(window, keys);

        Assert.Equal(digits, Display(window).Text);
        Assert.Equal(numberBase, State(window).Base);
    }

    /// <summary>
    /// The signs, the unit, the indicator, the exponent, E, and the marks of °′″ ← are drawn (manual A p. 7); in base-n,
    /// the names of the modes, each base, INV, K, E, and the hex digits (p. 11).
    /// </summary>
    [AvaloniaFact]
    public void DisplayDrawsEachSign()
    {
        string[] cases =
        [
            "", "L", "A", "5L×C", "12++", "A×", "A−", "99999999+1=", "1÷1000=", "1÷0=", "12.5125", "12.5125A0",
            "5L7", "5", "8", "C", "CC", "CCLL", "CCC", "CCCAL", "CCCC", "CCCCC", "C=", "C=A", "C=A÷", "C=A8", "C=A9", "C=12++", "C=1÷0=", "C=A÷A0A1A2A3A4A5",
        ];
        var images = new HashSet<string>();
        foreach (var keys in cases)
        {
            var window = OpenCalculator();
            Click(window, keys);
            Assert.True(images.Add(ReadDisplayPixels(window)), $"{keys} looks like an earlier case");
            window.Close();
        }

        // In base-n, the memory and the angle unit are kept but not drawn.
        string Pixels(string keys)
        {
            var window = OpenCalculator();
            Click(window, keys);
            var pixels = ReadDisplayPixels(window);
            window.Close();
            return pixels;
        }

        Assert.Equal(Pixels("C="), Pixels("5L×A×CCCC="));
    }

    /// <summary>
    /// REQ-11, REQ-12 (manual A p. 3, p. 5): the four states of the marks look different in every mode; in the setting of
    /// the alarm, the hour and the minute are dark in their turn.
    /// </summary>
    [AvaloniaFact]
    public void DisplayDrawsTheAlarmAndItsMarks()
    {
        var images = new HashSet<string>();
        void Add(MainWindow window, string name) =>
            Assert.True(images.Add(ReadDisplayPixels(window)), $"{name} looks like an earlier case");

        foreach (var toMode in new[] { "", "C", "CC", "CC=", "CCC", "CCCC", "C=" })
        {
            for (var state = 0; state < 4; state++)
            {
                var opened = Open(new TestedModel());
                Click(opened, "CCC" + new string('L', state) + (state == 0 ? "CC" : "C") + toMode);
                Add(opened, $"{state} L, then {toMode}");
                opened.Close();
            }
        }

        var model = new TestedModel();
        var window = Open(model);
        Click(window, "CCCB");
        Assert.False(Display(window).HidesSetting);
        model.PassTime(TimeSpan.FromMilliseconds(500));
        AdvanceTime(window);
        Assert.True(Display(window).HidesSetting);
        Add(window, "Hour dark");
        Click(window, "A");
        Assert.False(Display(window).HidesSetting);
        model.PassTime(TimeSpan.FromMilliseconds(500));
        AdvanceTime(window);
        Add(window, "Minute dark");
    }

    /// <summary>
    /// REQ-17, own choice: the alarm time and the state come back. A file from before the alarm mode keeps its values and
    /// gets the alarm of a new watch.
    /// </summary>
    [AvaloniaFact]
    public void AlarmComesBackAfterARestart()
    {
        var model = new TestedModel();
        model.WriteState("""{"difference": 600000000, "is24Hour": true, "unit": "Rad", "memory": "5E0"}""");
        var window = Open(model);
        Assert.Equal("TU 6-30 22:59 50", Display(window).Text);
        Click(window, "CL÷");
        Assert.Equal("5.", Display(window).Text);
        Assert.Equal(Cfx400AngleUnit.Rad, State(window).Unit);
        Click(window, "CCCCC");
        Assert.Equal("AL 22:59 0:00", Display(window).Text);
        Assert.False(State(window).IsAlarmOn || State(window).IsSignalOn);

        Click(window, "B7A30BL");
        window.Close();
        window = Open(new TestedModel(model.Folder));
        Assert.True(State(window).IsAlarmOn);
        Assert.False(State(window).IsSignalOn);
        Click(window, "CCC");
        Assert.Equal("AL 22:59 7:30", Display(window).Text);
    }

    /// <summary>REQ-09, REQ-17: the watch opens in the time mode with the computer's local time, which runs on.</summary>
    [AvaloniaFact]
    public void OpensWithTheComputerTime()
    {
        var model = new TestedModel();
        var window = Open(model);
        Assert.Equal("TU 6-30 10:58 50 PM", Display(window).Text);

        model.PassTime(TimeSpan.FromSeconds(10));
        AdvanceTime(window);
        Assert.Equal("TU 6-30 10:59 00 PM", Display(window).Text);
        Click(window, "A");
        Assert.Equal("TU 6-30 22:59 00", Display(window).Text);
    }

    /// <summary>REQ-10, decided 2026-12-28: B held 1.9 s does nothing; held 2 s, the seconds flash at 1 Hz.</summary>
    [AvaloniaFact]
    public void HoldingBForTwoSecondsStartsTheSetting()
    {
        var model = new TestedModel();
        var window = Open(model);
        Hold(window, model, Cfx400Key.B, TimeSpan.FromMilliseconds(1900));
        Assert.Null(State(window).Time!.Setting);

        Hold(window, model, Cfx400Key.B, TimeSpan.FromSeconds(2));
        Assert.Equal(Cfx400TimePart.Second, State(window).Time!.Setting);
        Assert.False(Display(window).HidesSetting);
        model.PassTime(TimeSpan.FromMilliseconds(500));
        AdvanceTime(window);
        Assert.True(Display(window).HidesSetting);
        model.PassTime(TimeSpan.FromMilliseconds(500));
        AdvanceTime(window);
        Assert.False(Display(window).HidesSetting);

        // A key shows the position at once; B ends the setting, and holding it starts nothing.
        model.PassTime(TimeSpan.FromMilliseconds(600));
        AdvanceTime(window);
        Click(window, "A");
        Assert.Equal(Cfx400TimePart.Hour, State(window).Time!.Setting);
        Assert.False(Display(window).HidesSetting);
        Hold(window, model, Cfx400Key.B, TimeSpan.FromSeconds(3));
        Assert.Null(State(window).Time!.Setting);
    }

    /// <summary>REQ-08, decided 2026-12-28: the timer brings an unused calculator back to the time at the 6th minute.</summary>
    [AvaloniaFact]
    public void UnusedCalculatorReturnsToTheTime()
    {
        var model = new TestedModel(startTime: new DateTime(2026, 6, 30, 10, 0, 30));
        var window = Open(model);
        Click(window, "C5L×2+");
        model.PassTime(new TimeSpan(0, 5, 29));
        AdvanceTime(window);
        Assert.Equal("2.", Display(window).Text);

        model.PassTime(TimeSpan.FromSeconds(1));
        AdvanceTime(window);
        Assert.Equal("TU 6-30 10:06 00 AM", Display(window).Text);
        Click(window, "CL÷");
        Assert.Equal("5.", Display(window).Text);
    }

    /// <summary>REQ-17, own choice: the difference, 24 h, the memory, and RAD come back in a new view with the same folder.</summary>
    [AvaloniaFact]
    public void StateComesBackAfterARestart()
    {
        var model = new TestedModel(startTime: new DateTime(2026, 6, 30, 22, 50, 50));
        var window = Open(model);
        Click(window, "A");
        Hold(window, model, Cfx400Key.B, TimeSpan.FromSeconds(2));
        Click(window, "AA55B");
        Assert.Equal("TU 6-30 22:55 52", Display(window).Text);
        Click(window, "C5L×A×");
        Assert.Contains("\"memory\": \"5E0\"", File.ReadAllText(model.StatePath));
        window.Close();

        var again = new TestedModel(model.Folder, model.Now.AddHours(1));
        window = Open(again);
        Assert.Equal("TU 6-30 23:55 52", Display(window).Text);
        Click(window, "CL÷");
        Assert.Equal("5.", Display(window).Text);
        Assert.True(State(window).HasMemory);
        Assert.Equal(Cfx400AngleUnit.Rad, State(window).Unit);
    }

    /// <summary>REQ-18, decided 2026-12-28: a missing or damaged file gives a new watch, without a message.</summary>
    [AvaloniaTheory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not JSON")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "1234567890123E0"}""")]
    public void DamagedFileGivesANewWatch(string? text)
    {
        var model = new TestedModel();
        if (text is not null)
        {
            model.WriteState(text);
        }

        var window = Open(model);
        Assert.Equal("TU 6-30 10:58 50 PM", Display(window).Text);
        Click(window, "CL÷");
        Assert.Equal("0.", Display(window).Text);
        Assert.False(State(window).HasMemory);
        Assert.Equal(Cfx400AngleUnit.Deg, State(window).Unit);

        // The next change replaces the damaged file.
        Click(window, "5L×");
        Assert.Contains("\"memory\": \"5E0\"", File.ReadAllText(model.StatePath));
    }

    /// <summary>REQ-17: when the file cannot be written, the watch goes on without a message.</summary>
    [AvaloniaFact]
    public void FailedWriteGoesUnnoticed()
    {
        var model = new TestedModel();
        Directory.CreateDirectory(Path.GetDirectoryName(model.Folder)!);
        File.WriteAllText(model.Folder, "a file where the folder belongs");
        var window = OpenCalculator(model);

        Click(window, "5L×A×");
        Assert.Equal("5.", Display(window).Text);
        Assert.True(State(window).HasMemory);
        Assert.False(Directory.Exists(model.Folder));
    }

    /// <summary>
    /// The time is drawn (manual A p. 2): 12 and 24 hours, each flashing position dark in its turn, and the year in place
    /// of the hours and minutes.
    /// </summary>
    [AvaloniaFact]
    public void DisplayDrawsTheTime()
    {
        var images = new HashSet<string>();
        void Add(MainWindow window, string name) =>
            Assert.True(images.Add(ReadDisplayPixels(window)), $"{name} looks like an earlier case");

        var model = new TestedModel();
        var window = Open(model);
        Add(window, "12 h");
        Click(window, "A");
        Add(window, "24 h");
        Hold(window, model, Cfx400Key.B, TimeSpan.FromSeconds(2));
        foreach (var part in Enum.GetValues<Cfx400TimePart>())
        {
            Assert.Equal(part, State(window).Time!.Setting);
            Add(window, $"{part} shown");
            model.PassTime(TimeSpan.FromMilliseconds(500));
            AdvanceTime(window);
            Assert.True(Display(window).HidesSetting);
            Add(window, $"{part} dark");
            model.PassTime(TimeSpan.FromMilliseconds(500)); // The next image shows the next second.
            Click(window, "A");
        }

        window.Close();
    }
}
