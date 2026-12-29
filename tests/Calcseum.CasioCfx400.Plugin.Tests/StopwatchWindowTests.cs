using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Sound;
using static Calcseum.CasioCfx400.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// The stopwatch, its beeps, and the light in a window without a screen, from the story "Users stop the time on a Casio
/// CFX-400". The sources are those of cfx400-behaviour.md. No test opens a sound device.
/// </summary>
public sealed class StopwatchWindowTests
{
    private const string Zero = "ST 00 0:00 00";

    /// <summary>REQ-14, manual A p. 6 (b), by mouse. A key counts at its press: the view has not looked at its clock before.</summary>
    [AvaloniaFact]
    public void KeysCountAtTheirPress()
    {
        var (model, window) = OpenStopwatch();
        Assert.Equal(Zero, Display(window).Text);
        model.PassTime(TimeSpan.FromMilliseconds(30));
        Click(window, "A");
        model.PassTime(TimeSpan.FromSeconds(12.34));
        Click(window, "L");
        Assert.Equal("ST 34 0:00 12 SPLIT", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(1));
        AdvanceTime(window);
        Assert.Equal("ST 34 0:00 12 SPLIT", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(0.01));
        Click(window, "L");
        Assert.Equal("ST 35 0:00 13", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(0.6));
        Click(window, "A");
        Assert.Equal("ST 95 0:00 13", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(5));
        AdvanceTime(window);
        Assert.Equal("ST 95 0:00 13", Display(window).Text);
        Click(window, "L");
        Assert.Equal(Zero, Display(window).Text);
    }

    /// <summary>REQ-14, own choice: setting the computer's clock while the stopwatch runs does not change it.</summary>
    [AvaloniaTheory]
    [InlineData(-1)]
    [InlineData(1)]
    public void ComputerClockDoesNotChangeTheStopwatch(int hours)
    {
        var (model, window) = OpenStopwatch();
        Click(window, "A");
        model.PassTime(TimeSpan.FromSeconds(30));
        AdvanceTime(window);
        model.SetComputerClock(TimeSpan.FromHours(hours));
        AdvanceTime(window);
        Assert.Equal("ST 00 0:00 30", Display(window).Text);
        model.PassTime(TimeSpan.FromSeconds(30));
        AdvanceTime(window);
        Assert.Equal("ST 00 0:01 00", Display(window).Text);
        Click(window, "C");
        Assert.Equal($"TU 6-30 {10 + hours}:59 50 PM", Display(window).Text);
    }

    /// <summary>REQ-14, decided 2026-12-29: no return to the time, and a stopwatch opened again stands at zero.</summary>
    [AvaloniaFact]
    public void StopwatchStaysAndIsNotKept()
    {
        var (model, window) = OpenStopwatch();
        Click(window, "A");
        model.PassTime(TimeSpan.FromMinutes(10));
        AdvanceTime(window);
        Assert.Equal("ST 00 0:10 00", Display(window).Text);
        window.Close();

        var again = new TestedModel(model.Folder, model.Now);
        window = Open(again);
        Click(window, "CCCC");
        Assert.Equal(Zero, Display(window).Text);
        again.PassTime(TimeSpan.FromSeconds(1));
        AdvanceTime(window);
        Assert.Equal(Zero, Display(window).Text);
    }

    /// <summary>
    /// REQ-14, own choice: the view looks at its clock about 60 times a second while the 1/100 s run on the display, else
    /// 20 times.
    /// </summary>
    [AvaloniaFact]
    public void ViewTicksFasterWhileTheHundredthsRun()
    {
        var (_, window) = OpenStopwatch();
        var view = (Cfx400View)View(window);
        var (slow, fast) = (TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(15));
        Assert.Equal(slow, view.TickInterval);
        foreach (var (key, expected) in new[]
            { ("A", fast), ("L", slow), ("L", fast), ("C", slow), ("CCCC", fast), ("A", slow), ("L", slow) })
        {
            Click(window, key);
            Assert.Equal(expected, view.TickInterval);
        }
    }

    /// <summary>
    /// REQ-15, manual A p. 6, decided 2026-12-29: a beep of 2048 Hz and 0.05 s at the start and the stop, none at the
    /// reset. With the sound off, it is silent, and the displays are the same.
    /// </summary>
    [AvaloniaFact]
    public void StartAndStopBeep()
    {
        var heard = new TestedModel();
        var silent = new TestedModel();
        var setting = new SoundFile(Path.Combine(silent.Folder, "setting"));
        setting.Write(isOn: false);

        Assert.Equal(Use(heard, Open(heard)), Use(silent, Open(setting, silent)));
        Assert.Equal(2, heard.Tones.Count);
        Assert.All(heard.Tones, tone => Assert.Equal(
            new TonePart(2048, 2048, 1, TimeSpan.FromSeconds(0.05)), Assert.Single(tone.Parts)));
        Assert.All(silent.Tones, tone => Assert.Same(Tone.Silence, tone));

        static List<string> Use(TestedModel model, MainWindow window)
        {
            var displays = new List<string>();
            Click(window, "CCCC");
            foreach (var key in new[] { "A", "A", "L" })
            {
                Click(window, key);
                displays.Add(State(window).ToString());
                model.PassTime(TimeSpan.FromSeconds(1.5));
                AdvanceTime(window);
                displays.Add(State(window).ToString());
            }

            return displays;
        }
    }

    /// <summary>REQ-16, manual A p. 2: L held by the mouse lights the display until it goes up.</summary>
    [AvaloniaFact]
    public void LightShinesWhileTheMouseHoldsL()
    {
        var model = new TestedModel();
        var window = OpenAtLookScale(model);
        var dark = Pane(window);
        var point = Center(window, FindKey(window, Cfx400Key.L));
        window.MouseDown(point, MouseButton.Left);
        Assert.True(State(window).IsLit);
        Assert.NotEqual(dark, Pane(window));
        model.PassTime(TimeSpan.FromSeconds(3));
        AdvanceTime(window);
        Assert.True(State(window).IsLit);

        // At once, without a look at the clock.
        window.MouseUp(point, MouseButton.Left);
        Assert.False(State(window).IsLit);
        Assert.Equal(dark, Pane(window));

        static Color Pane(MainWindow window) => Pixels.Of(window).At(65, 100);
    }

    /// <summary>
    /// REQ-16. The same for the computer key, whose repetitions do not count, and when the window loses the focus, because
    /// it does not hear then that the key goes up: own choice.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void LightShinesWhileTheComputerKeyIsHeld(bool losesFocus)
    {
        var model = new TestedModel();
        var window = Open(model);
        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");
            model.PassTime(TimeSpan.FromSeconds(1));
            AdvanceTime(window);
            Assert.True(State(window).IsLit);
        }

        if (losesFocus)
        {
            window.Hide();
            Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        }
        else
        {
            window.KeyRelease(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");
        }

        Assert.False(State(window).IsLit);
    }

    /// <summary>REQ-16, decided 2026-12-29: no light in the other modes, and C ends it while L is held.</summary>
    [AvaloniaFact]
    public void LightShinesOnlyInTheTimeMode()
    {
        var window = Open();
        window.KeyPress(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");
        Assert.True(State(window).IsLit);
        Click(window, "C");
        Assert.False(State(window).IsLit);
        window.KeyRelease(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");

        Click(window, "CCCC");
        for (var mode = 1; mode < 5; mode++)
        {
            Assert.NotNull(State(window).Time);
            Click(window, new string('C', mode));
            Assert.Null(State(window).Time);
            window.KeyPress(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");
            Assert.False(State(window).IsLit);
            window.KeyRelease(Key.L, RawInputModifiers.None, PhysicalKey.L, "l");
            Click(window, "C"); // After an operation, C goes to the time.
        }

        Assert.NotNull(State(window).Time);
    }

    private static (TestedModel Model, MainWindow Window) OpenStopwatch()
    {
        var model = new TestedModel();
        var window = Open(model);
        Click(window, "CCCC");
        return (model, window);
    }
}
