using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.CasioMg880.Plugin.Sound;
using Calcseum.Hp35.Plugin;
using static Calcseum.CasioMg880.Mg880SwitchPosition;
using static Calcseum.CasioMg880.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>
/// The switch, the keys that go up, and the sound in a window without a screen: REQ-14 to REQ-19. The sources are those of
/// mg880-behaviour.md.
/// </summary>
public sealed class SoundWindowTests : IDisposable
{
    private readonly TestedModel _model = new();

    public void Dispose() => _model.Dispose();

    /// <summary>REQ-14. Video A, 46.2, 52.4, and 54.3 s.</summary>
    [AvaloniaFact]
    public void GamePlaysItsTones()
    {
        var window = Open(_model);
        Click(window, Mg880Key.Game);
        _model.Wait(window, 4);
        Click(window, Mg880Key.Add);
        _model.Wait(window, 0.1);
        Click(window, Mg880Key.Add);

        Assert.Equal([1088, 1088, 495], _model.Tones.Select(tone => tone.Parts[0].StartFrequency));
        Assert.Equal([0.03, 0.05, 0.03], _model.Tones.Select(tone => tone.Parts[0].Length!.Value.TotalSeconds));
    }

    /// <summary>REQ-19. Photo: the positions from left to right. A click on a position moves the switch there: own choice.</summary>
    [AvaloniaFact]
    public void SwitchMovesToThePositionThatIsClicked()
    {
        var window = Open(_model);
        Assert.Equal(Calculator, Switch(window).Position);
        Click(window, Mg880Key.Digit5);
        Click(window, Mg880Key.MemoryAdd);

        ClickSwitch(window, Off);
        Assert.Equal(Off, Switch(window).Position);
        Click(window, Mg880Key.Digit7);
        Assert.Equal("", Text(window));
        Assert.False(Display(window).HasMemory);

        ClickSwitch(window, Calculator);
        Assert.Equal("0.", Text(window));
        Click(window, Mg880Key.Digit2);
        Click(window, Mg880Key.Add);
        ClickSwitch(window, Melody);
        Assert.Equal(Melody, Switch(window).Position);
        Click(window, Mg880Key.Digit3);
        ClickSwitch(window, Calculator);
        Click(window, Mg880Key.Equals);
        Assert.Equal("5.", Text(window));
    }

    /// <summary>
    /// REQ-15. Own choice: the melody mode opens the device before the first note, without a sound. A click on the same
    /// position does not end a tone.
    /// </summary>
    [AvaloniaFact]
    public void MelodyModeOpensTheDeviceSilently()
    {
        var window = Open(_model);
        ClickSwitch(window, Melody);
        Assert.NotEmpty(_model.Tones[^1].Parts);
        Assert.All(_model.Tones.SelectMany(tone => tone.Parts), part => Assert.Equal(0, part.Volume));

        _model.Tones.Clear();
        Click(window, Mg880Key.Game);
        ClickSwitch(window, Melody);
        Assert.Single(_model.Tones);
    }

    /// <summary>REQ-19. Own choice: the three positions look different. No view moves the switch here.</summary>
    [AvaloniaFact]
    public void SwitchShowsItsPosition()
    {
        var modeSwitch = new ModeSwitch();
        var window = new Window { Content = new Canvas { Children = { modeSwitch } }, Width = 400, Height = 600 };
        window.Show();
        var images = new HashSet<string>();
        foreach (var position in Enum.GetValues<Mg880SwitchPosition>())
        {
            modeSwitch.Position = position;
            images.Add(ReadPixels(window));
        }

        Assert.Equal(3, images.Count);
    }

    /// <summary>REQ-15. Video A, 35.8 to 41 s: a note lasts as long as its key is held.</summary>
    [AvaloniaFact]
    public void NoteLastsAsLongAsTheMouseHoldsTheKey()
    {
        var window = OpenInMelodyMode();
        Hold(window, Mg880Key.Digit6);
        Assert.Equal(840, Assert.Single(_model.Tones).Parts[0].StartFrequency);

        LetGo(window, Mg880Key.Digit6);
        Assert.Equal(2, _model.Tones.Count);
        Assert.Same(Tone.Silence, _model.Tones[1]);
        Assert.Equal("6.", Text(window));
    }

    /// <summary>REQ-15. The same for the computer key; its repetitions do not count: own choice.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void NoteLastsAsLongAsTheComputerKeyIsHeld(bool losesFocus)
    {
        var window = OpenInMelodyMode();
        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        }

        Assert.Equal(420, Assert.Single(_model.Tones).Parts[0].StartFrequency);

        if (losesFocus)
        {
            ((Mg880View)View(window)).ReleaseHeldKeys();
        }
        else
        {
            window.KeyRelease(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        }

        Assert.Equal(2, _model.Tones.Count);
        Assert.Same(Tone.Silence, _model.Tones[1]);
    }

    /// <summary>REQ-15. Own choice: the key is up when neither the mouse nor the computer holds it.</summary>
    [AvaloniaFact]
    public void KeyHeldTwiceGoesUpOnce()
    {
        var window = OpenInMelodyMode();
        Hold(window, Mg880Key.DecimalPoint);
        window.KeyPress(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        _model.Tones.Clear();

        LetGo(window, Mg880Key.DecimalPoint);
        Assert.Empty(_model.Tones);
        window.KeyRelease(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        Assert.Same(Tone.Silence, Assert.Single(_model.Tones));
    }

    /// <summary>REQ-16. Video A, 14 to 30 s: three bars. The time of the view brings the next notes.</summary>
    [AvaloniaFact]
    public void SongPlaysInTheWindow()
    {
        var window = OpenInMelodyMode();
        Click(window, Mg880Key.Game);
        Assert.Equal("≡", Text(window));
        _model.Wait(window, 0.9);

        Assert.Equal([500, 632, 672, 752], _model.Tones.Select(tone => tone.Parts[0].StartFrequency));
        Click(window, Mg880Key.Game);
        Assert.Equal("0.", Text(window));
        Assert.Same(Tone.Silence, _model.Tones[^1]);
    }

    /// <summary>REQ-16. Own choice: after a standstill, the song makes up at most 0.1 s.</summary>
    [AvaloniaFact]
    public void SongMakesUpAtMostATenthOfASecond()
    {
        var window = OpenInMelodyMode();
        Click(window, Mg880Key.Game);
        _model.PassTime(TimeSpan.FromMinutes(1));
        Click(window, Mg880Key.Percent);
        Assert.Single(_model.Tones);
        _model.Wait(window, 0.2);
        Assert.Equal(2, _model.Tones.Count);
    }

    /// <summary>REQ-17. Own choice: the song goes on silently and is heard again from its current beat.</summary>
    [AvaloniaFact]
    public void SongIsHeardAgainFromItsCurrentBeat()
    {
        var window = OpenInMelodyMode();
        Click(window, Mg880Key.Game);
        _model.Tones.Clear();

        ChooseSound(window);
        Assert.Same(Tone.Silence, Assert.Single(_model.Tones));
        _model.Wait(window, 0.6); // The third note began after 0.546 s.
        Assert.Single(_model.Tones);
        Assert.Equal("≡", Text(window));

        ChooseSound(window);
        Assert.Equal(2, _model.Tones.Count);
        Assert.Equal(672, _model.Tones[1].Parts[0].StartFrequency);
        Assert.Equal(0.9, _model.Tones[1].Parts[0].Volume); // 0.054 s of it are over, in steps of 0.034 s.
        _model.Wait(window, 0.3);
        Assert.Equal(752, _model.Tones[2].Parts[0].StartFrequency);
    }

    /// <summary>REQ-17. Own choice: "sound off" ends a tone of the game at once, and "sound on" does not bring it back.</summary>
    [AvaloniaFact]
    public void ToneOfTheGameStaysAwayAfterSoundOff()
    {
        var window = Open(_model);
        Click(window, Mg880Key.Game);
        _model.Wait(window, 4);
        _model.Tones.Clear();
        for (var i = 0; i < 100 && _model.Tones.Count == 0; i++)
        {
            _model.Wait(window, 0.1);
        }

        Assert.Equal(736, Assert.Single(_model.Tones).Parts[0].StartFrequency); // A lost life, 1.95 s.
        AssertSoundOffEndsTheTone(window);
    }

    /// <summary>REQ-17. Own choice: the same for a note whose key is still held.</summary>
    [AvaloniaFact]
    public void HeldNoteStaysAwayAfterSoundOff()
    {
        var window = OpenInMelodyMode();
        Hold(window, Mg880Key.Digit6);
        Assert.Equal(840, Assert.Single(_model.Tones).Parts[0].StartFrequency);
        AssertSoundOffEndsTheTone(window);
    }

    /// <summary>REQ-17. The display is the same with and without sound, and "sound off" is there from the start.</summary>
    [AvaloniaFact]
    public void GameAndMelodyModeAreTheSameWithoutSound()
    {
        using var silent = new TestedModel();
        var setting = new SoundFile(Path.Combine(silent.Folder, "setting"));
        setting.Write(isOn: false);

        Assert.Equal(Play(_model, Open(_model)), Play(silent, Open(setting, silent)));
        Assert.NotEmpty(_model.Tones);
        Assert.All(silent.Tones, tone => Assert.Same(Tone.Silence, tone));

        static List<string> Play(TestedModel model, MainWindow window)
        {
            var displays = new List<string>();
            foreach (var key in new[] { Mg880Key.Game, Mg880Key.Add, Mg880Key.Add, Mg880Key.AllClear })
            {
                Click(window, key);
                displays.Add(Text(window));
                model.Wait(window, 4.5);
                displays.Add(Text(window));
            }

            ClickSwitch(window, Melody);
            foreach (var key in new[] { Mg880Key.Digit1, Mg880Key.Add, Mg880Key.Game, Mg880Key.Digit2 })
            {
                Click(window, key);
                displays.Add(Text(window));
            }

            return displays;
        }
    }

    /// <summary>REQ-17.</summary>
    [AvaloniaFact]
    public void OnlyThisModelHasTheEntryForTheSound()
    {
        var window = Open(_model, new Hp35Model());
        Assert.True(SoundItem(window).IsVisible);
        Assert.True(SoundItem(window).IsChecked);
        ChooseModel(window, "HP-35");
        Assert.False(SoundItem(window).IsVisible);
    }

    /// <summary>REQ-14, REQ-16. Own choice: another model and closing the app end the song at once.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SongEndsWithTheView(bool closes)
    {
        var window = Open(_model, new Hp35Model());
        ClickSwitch(window, Melody);
        Click(window, Mg880Key.Game);
        _model.Tones.Clear();
        if (closes)
        {
            window.Close();
        }
        else
        {
            ChooseModel(window, "HP-35");
        }

        _model.PassTime(TimeSpan.FromSeconds(10));
        await Task.Delay(200, TestContext.Current.CancellationToken);
        Assert.NotEmpty(_model.Tones);
        Assert.All(_model.Tones, tone => Assert.Same(Tone.Silence, tone));
    }

    /// <summary>REQ-14, REQ-16. Own choice: a window without focus or minimized does not end the song.</summary>
    [AvaloniaFact]
    public void MinimizingDoesNotEndTheSong()
    {
        var window = OpenInMelodyMode();
        Click(window, Mg880Key.Game);
        window.WindowState = WindowState.Minimized;
        ((Mg880View)View(window)).ReleaseHeldKeys();
        Dispatcher.UIThread.RunJobs();

        Assert.Single(_model.Tones);
        Assert.Equal("≡", Text(window));
    }

    /// <summary>REQ-18. Own choice: without a sound device, everything else works.</summary>
    [AvaloniaFact]
    public void EverythingWorksWithoutASoundDevice()
    {
        var output = new SoundOutput(() => throw new DllNotFoundException());
        using var model = new TestedModel { Play = output.Play };
        var window = Open(model);
        Click(window, Mg880Key.Game);
        model.Wait(window, 4);
        Click(window, Mg880Key.Add);
        model.Wait(window, 0.1);
        Assert.Equal("0≡", Text(window));

        ClickSwitch(window, Melody);
        Click(window, Mg880Key.Digit4);
        Assert.Equal("4.", Text(window));
        Click(window, Mg880Key.Game);
        Assert.Equal("≡", Text(window));
        Assert.Empty(window.OwnedWindows);
    }

    private void AssertSoundOffEndsTheTone(MainWindow window)
    {
        _model.Tones.Clear();
        ChooseSound(window);
        Assert.Same(Tone.Silence, Assert.Single(_model.Tones));

        ChooseSound(window);
        Assert.All(_model.Tones, tone => Assert.Same(Tone.Silence, tone));
    }

    private MainWindow OpenInMelodyMode()
    {
        var window = Open(_model);
        ClickSwitch(window, Melody);
        _model.Tones.Clear();
        return window;
    }
}
