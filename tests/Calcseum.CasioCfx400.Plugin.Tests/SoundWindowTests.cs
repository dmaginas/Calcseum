using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Hp35.Plugin;
using Calcseum.Sound;
using static Calcseum.CasioCfx400.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// The alarm, the hourly signal, the demonstration, and the entry for the sound in a window without a screen, from the
/// story "Users wake to the alarm of a Casio CFX-400". The sources are those of cfx400-behaviour.md. No test opens a
/// sound device.
/// </summary>
public sealed class SoundWindowTests
{
    /// <summary>The alarm is at 6:45 and on, and the signal is on.</summary>
    private const string AlarmState =
        """{"difference": 0, "is24Hour": false, "unit": "Deg", "memory": "0E0", "alarm": 405, "isAlarmOn": true, "isSignalOn": true}""";

    /// <summary>REQ-11, manual A p. 5: the timer of the view starts the alarm at its time, and any key only ends it.</summary>
    [AvaloniaFact]
    public void AlarmSoundsAtItsTimeAndAKeyOnlyEndsIt()
    {
        var model = CreateModel();
        var window = Open(model);
        Wait(window, model, 0.9);
        Assert.Empty(model.Tones);
        Wait(window, model, 0.1);
        AssertAlarm(Assert.Single(model.Tones));

        Wait(window, model, 5);
        Click(window, "A");
        Assert.Equal(2, model.Tones.Count);
        Assert.Same(Tone.Silence, model.Tones[1]);
        Assert.Equal("TU 6-30 6:45 05 AM", Display(window).Text);
        Click(window, "A");
        Assert.Equal("TU 6-30 6:45 05", Display(window).Text);
        Assert.Equal(2, model.Tones.Count);
    }

    /// <summary>REQ-11, decided 2026-12-29: B that stops the alarm and is held starts no setting.</summary>
    [AvaloniaFact]
    public void HeldBThatStopsTheAlarmStartsNoSetting()
    {
        var model = CreateModel();
        var window = OpenWithAlarm(model);
        Hold(window, model, Cfx400Key.B, TimeSpan.FromSeconds(3));
        Assert.Null(State(window).Time!.Setting);
        Assert.Same(Tone.Silence, Assert.Single(model.Tones));
    }

    /// <summary>REQ-11, own choice: the key that stops the alarm does not make <c>C1</c> stay longer.</summary>
    [AvaloniaFact]
    public void KeyThatStopsTheAlarmLeavesTheModeName()
    {
        var model = CreateModel();
        var window = Open(model);
        Wait(window, model, 0.5);
        Click(window, "C");
        Wait(window, model, 0.6);
        Click(window, "5");
        Assert.Equal("C1", Display(window).Text);
        Wait(window, model, 0.4);
        Assert.Equal("0.", Display(window).Text);
    }

    /// <summary>REQ-12, manual A p. 3: the signal at the full hour.</summary>
    [AvaloniaFact]
    public void SignalSoundsAtTheFullHour()
    {
        var model = CreateModel(new DateTime(2026, 6, 30, 9, 59, 59));
        var window = Open(model);
        Wait(window, model, 2);
        Assert.Equal(new TonePart(2048, 2048, 1, TimeSpan.FromSeconds(0.1)), Assert.Single(Assert.Single(model.Tones).Parts));
    }

    /// <summary>REQ-15, manual A p. 5: A held by the mouse sounds the alarm, also beyond its 20 s.</summary>
    [AvaloniaFact]
    public void DemonstrationLastsAsLongAsTheMouseHoldsA()
    {
        var model = new TestedModel(startTime: new DateTime(2026, 6, 30, 10, 0, 0));
        var window = Open(model);
        Click(window, "CCC");
        Hold(window, model, Cfx400Key.A, TimeSpan.FromSeconds(25));

        Assert.Equal(3, model.Tones.Count);
        AssertAlarm(model.Tones[0]);
        AssertAlarm(model.Tones[1]);
        Assert.Same(Tone.Silence, model.Tones[2]);
        Click(window, "C");
        Assert.Equal("TU 6-30 10:00 25 AM", Display(window).Text); // Still 12 hours
    }

    /// <summary>
    /// REQ-15. The same for the computer key, whose repetitions do not count, and when the window loses the focus, because
    /// it does not hear then that the key goes up: own choice.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void DemonstrationLastsAsLongAsTheComputerKeyIsHeld(bool losesFocus)
    {
        var model = new TestedModel();
        var window = Open(model);
        Click(window, "CCC");
        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(Key.A, RawInputModifiers.None, PhysicalKey.A, "a");
            Wait(window, model, 1);
        }

        AssertAlarm(Assert.Single(model.Tones));
        if (losesFocus)
        {
            ((Cfx400View)View(window)).ReleaseHeldKeys();
        }
        else
        {
            window.KeyRelease(Key.A, RawInputModifiers.None, PhysicalKey.A, "a");
        }

        Assert.Equal(2, model.Tones.Count);
        Assert.Same(Tone.Silence, model.Tones[1]);
    }

    /// <summary>REQ-15, own choice: A is up when neither the mouse nor the computer holds it.</summary>
    [AvaloniaFact]
    public void AHeldTwiceGoesUpOnce()
    {
        var model = new TestedModel();
        var window = Open(model);
        Click(window, "CCC");
        var point = Center(window, FindKey(window, Cfx400Key.A));
        window.MouseDown(point, MouseButton.Left);
        window.KeyPress(Key.A, RawInputModifiers.None, PhysicalKey.A, "a");
        model.Tones.Clear();

        window.MouseUp(point, MouseButton.Left);
        Assert.Empty(model.Tones);
        window.KeyRelease(Key.A, RawInputModifiers.None, PhysicalKey.A, "a");
        Assert.Same(Tone.Silence, Assert.Single(model.Tones));
    }

    /// <summary>REQ-19, own choice: the alarm goes on silently, and its rest is heard when the sound comes back.</summary>
    [AvaloniaFact]
    public void RestOfTheAlarmIsHeardWhenTheSoundComesBack()
    {
        var model = CreateModel();
        var window = OpenWithAlarm(new SoundFile(Path.Combine(model.Folder, "setting")), model);
        ChooseSound(window);
        Assert.Same(Tone.Silence, Assert.Single(model.Tones));
        Wait(window, model, 5);
        Assert.Single(model.Tones);

        model.PassTime(TimeSpan.FromSeconds(1)); // The view has not looked at its clock since.
        ChooseSound(window);
        Assert.Equal(2, model.Tones.Count);
        Assert.Equal(14, model.Tones[1].Parts.Sum(part => part.Length!.Value.TotalSeconds), 6);

        // After its 20 s, there is no rest.
        ChooseSound(window);
        Wait(window, model, 14);
        ChooseSound(window);
        Assert.Same(Tone.Silence, model.Tones[^1]);
    }

    /// <summary>
    /// REQ-19: the displays are the same with and without sound, and "sound off" is there from the start. A key during the
    /// alarm that is not heard only ends it: own choice.
    /// </summary>
    [AvaloniaFact]
    public void DisplaysAreTheSameWithoutSound()
    {
        var heard = CreateModel();
        var silent = CreateModel();
        var setting = new SoundFile(Path.Combine(silent.Folder, "setting"));
        setting.Write(isOn: false);

        Assert.Equal(Use(heard, Open(heard)), Use(silent, Open(setting, silent)));
        Assert.Contains(heard.Tones, tone => tone.Parts.Count > 0);
        Assert.All(silent.Tones, tone => Assert.Same(Tone.Silence, tone));

        static List<string> Use(TestedModel model, MainWindow window)
        {
            var displays = new List<string>();
            Wait(window, model, 1);
            foreach (var keys in new[] { "A", "A", "C=", "5", "CCCCC", "A", "L", "B7", "BC" })
            {
                Click(window, keys);
                displays.Add($"{Display(window).Text} {State(window)}");
            }

            Assert.StartsWith("TU 6-30 6:45 00 AM", displays[0]);
            Assert.StartsWith("TU 6-30 6:45 00 Cfx", displays[1]);
            Assert.StartsWith("AL 6:45", displays[5]);
            return displays;
        }
    }

    /// <summary>REQ-19: the menu has the entry <c>Sound</c> for this model.</summary>
    [AvaloniaFact]
    public void MenuHasTheEntryForTheSound()
    {
        var window = Open(new TestedModel(), new Hp35Model());
        Assert.True(SoundItem(window).IsVisible);
        Assert.True(SoundItem(window).IsChecked);
        ChooseModel(window, "HP-35");
        Assert.False(SoundItem(window).IsVisible);
    }

    /// <summary>REQ-13, own choice: another model and closing the app end the alarm at once, and it does not come back.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AlarmEndsWithTheView(bool closes)
    {
        var model = CreateModel();
        var window = OpenWithAlarm(model, new Hp35Model());
        if (closes)
        {
            window.Close();
        }
        else
        {
            ChooseModel(window, "HP-35");
        }

        Assert.NotEmpty(model.Tones);
        model.PassTime(TimeSpan.FromSeconds(1));
        await Task.Delay(200, TestContext.Current.CancellationToken);
        Assert.All(model.Tones, tone => Assert.Same(Tone.Silence, tone));
    }

    /// <summary>REQ-13, decided 2026-12-29: a minimized watch counts as shown; its alarm starts and goes on.</summary>
    [AvaloniaFact]
    public void MinimizedWatchSounds()
    {
        var model = CreateModel();
        var window = Open(model);
        window.WindowState = WindowState.Minimized;
        ((Cfx400View)View(window)).ReleaseHeldKeys();
        Dispatcher.UIThread.RunJobs();
        Wait(window, model, 1);
        AssertAlarm(Assert.Single(model.Tones));

        window.WindowState = WindowState.Normal;
        window.WindowState = WindowState.Minimized;
        ((Cfx400View)View(window)).ReleaseHeldKeys();
        Wait(window, model, 5);
        Assert.Single(model.Tones);
    }

    /// <summary>
    /// REQ-26, own choice: without a sound device, or with one that fails during a tone, everything else works, without a
    /// message.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void EverythingWorksWithoutASoundDevice(bool opens)
    {
        using var tried = new ManualResetEventSlim();
        var output = new SoundOutput(() =>
        {
            if (opens)
            {
                return new FailingDevice(tried);
            }

            tried.Set();
            throw new DllNotFoundException();
        });
        var model = CreateModel(play: output.Play);
        var window = Open(model);
        Wait(window, model, 1);
        Assert.True(tried.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));

        Click(window, "5");
        Assert.Equal("TU 6-30 6:45 00 AM", Display(window).Text);
        Click(window, "CCC");
        Hold(window, model, Cfx400Key.A, TimeSpan.FromSeconds(1));
        Click(window, "L");
        Assert.Equal("AL 6:45 6:45 AM", Display(window).Text);
        Assert.False(State(window).IsAlarmOn || State(window).IsSignalOn);
        Assert.Empty(window.OwnedWindows);
    }

    /// <summary>One second before the alarm, or at another time.</summary>
    private static TestedModel CreateModel(DateTime? startTime = null, Action<Tone>? play = null)
    {
        var model = new TestedModel(startTime: startTime ?? new DateTime(2026, 6, 30, 6, 44, 59)) { Play = play };
        model.WriteState(AlarmState);
        return model;
    }

    /// <summary>The alarm has just begun; its tone is no longer in the list.</summary>
    private static MainWindow OpenWithAlarm(TestedModel model, params Plugins.ICalculatorModel[] others) =>
        OpenWithAlarm(null, model, others);

    private static MainWindow OpenWithAlarm(
        SoundFile? sound, TestedModel model, params Plugins.ICalculatorModel[] others)
    {
        var window = Open(sound, [model, .. others]);
        Wait(window, model, 1);
        AssertAlarm(Assert.Single(model.Tones));
        model.Tones.Clear();
        return window;
    }

    /// <summary>The time runs in steps of 0.1 s, while the view looks at its clock.</summary>
    private static void Wait(MainWindow window, TestedModel model, double seconds)
    {
        for (var i = 0; i < Math.Round(seconds * 10); i++)
        {
            model.PassTime(TimeSpan.FromMilliseconds(100));
            AdvanceTime(window);
        }
    }

    /// <summary>Decided 2026-12-29: 2048 Hz, 4 beeps a second for 20 s.</summary>
    private static void AssertAlarm(Tone tone)
    {
        Assert.Equal(80, tone.Parts.Count(part => part.Volume > 0));
        Assert.All(tone.Parts, part => Assert.Equal(2048, part.StartFrequency));
        Assert.Equal(20, tone.Parts.Sum(part => part.Length!.Value.TotalSeconds), 6);
    }

    private sealed class FailingDevice(ManualResetEventSlim tried) : ISoundDevice
    {
        private int _writes;

        public void Write(ReadOnlySpan<short> samples)
        {
            if (++_writes == 3)
            {
                tried.Set();
                throw new IOException("Unplugged.");
            }
        }

        public void Dispose()
        {
        }
    }
}
