using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using static Calcseum.Ti30xPlus.Plugin.Tests.WindowDriver;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>
/// REQ-23 to REQ-25 in the window: the empty display, the three minutes, and the state file (section Own choices of story 6 of
/// ti30x-behaviour.md). What the state holds is tested at the engine.
/// </summary>
public class KeptStateWindowTests
{
    private static readonly TimeSpan AlmostThreeMinutes = new(0, 2, 59);

    /// <summary>Own choice While it is off: the display is empty, and only on works.</summary>
    [AvaloniaFact]
    public void OffEmptiesTheDisplay()
    {
        // on is the last key before each picture, because the key under the mouse is drawn differently.
        var window = Open();
        Click(window, Ti30xKey.On);
        var empty = CapturePixels(window);
        Click(window, Ti30xKey.Digit7, Ti30xKey.Second, Ti30xKey.On);
        Assert.True(Screen(window).IsOff);
        Assert.Empty(DotDisplay.PlaceSigns(Screen(window)));
        Assert.DoesNotContain(true, Screen(window).Dots.Cast<bool>());
        Assert.NotEqual(empty, CapturePixels(window));

        Click(window, Ti30xKey.Digit7, Ti30xKey.Second);
        Assert.True(Screen(window).IsOff);
        Click(window, Ti30xKey.On);
        Assert.Equal(empty, CapturePixels(window));
    }

    /// <summary>REQ-23, p. 1; own choice Three minutes: each key starts the time again, and exactly three minutes end it.</summary>
    [AvaloniaFact]
    public void ThreeMinutesWithoutAKeySwitchItOff()
    {
        var model = new TestedModel();
        var window = Open(model);
        PassTime(AlmostThreeMinutes);
        Click(window, Ti30xKey.Digit1);
        PassTime(AlmostThreeMinutes);
        Assert.False(Screen(window).IsOff);
        PassTime(TimeSpan.FromSeconds(1));
        Assert.True(Screen(window).IsOff);

        // on brings back the entry and starts the time again.
        Click(window, Ti30xKey.Digit2, Ti30xKey.On);
        Assert.Equal(["1"], Screen(window).Lines);
        PassTime(AlmostThreeMinutes);
        Assert.False(Screen(window).IsOff);

        // The time has passed, but the timer has not ticked yet: the key comes too late.
        model.PassTime(TimeSpan.FromSeconds(1));
        Click(window, Ti30xKey.Digit2);
        Assert.True(Screen(window).IsOff);
        Click(window, Ti30xKey.On, Ti30xKey.Digit2);
        Assert.Equal(["12"], Screen(window).Lines);

        void PassTime(TimeSpan time)
        {
            model.PassTime(time);
            View(window).AdvanceTime();
        }
    }

    /// <summary>The verification of the story by hand: 1/3 in x and 5 in L1(1) come back after a restart.</summary>
    [AvaloniaFact]
    public void StateComesBackAfterARestart()
    {
        var model = new TestedModel();
        var window = Open(model);
        Assert.False(File.Exists(model.StatePath));
        Click(window, Ti30xKey.Digit1, Ti30xKey.Fraction, Ti30xKey.Digit3, Ti30xKey.Right, Ti30xKey.Store, Ti30xKey.Variable, Ti30xKey.Enter);
        Click(window, Ti30xKey.Data, Ti30xKey.Digit5, Ti30xKey.Enter);
        window.Close();
        Assert.Equal([model.StatePath], Directory.GetFiles(model.Folder)); // Also no file of the writing is left.

        window = Open(new TestedModel(model.Folder));
        Assert.Equal([""], Screen(window).Lines);
        Click(window, Ti30xKey.Second, Ti30xKey.Store);
        Assert.Equal("1:x=1/3", Screen(window).Lines[1]);
        Click(window, Ti30xKey.Clear, Ti30xKey.Data);
        Assert.Equal("›5|-------|-------", Screen(window).Lines[0]);
    }

    /// <summary>Own choice When it is written: only a key that changes what is kept writes the file.</summary>
    [AvaloniaFact]
    public void OnlyAChangeWritesTheFile()
    {
        var model = new TestedModel();
        var window = Open(model);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Add, Ti30xKey.Mode, Ti30xKey.Clear, Ti30xKey.Second, Ti30xKey.On, Ti30xKey.On);
        Assert.False(File.Exists(model.StatePath));
        Click(window, Ti30xKey.Digit1, Ti30xKey.Enter);
        Assert.True(File.Exists(model.StatePath));

        File.Delete(model.StatePath);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Clear);
        Assert.False(File.Exists(model.StatePath));
    }

    /// <summary>REQ-25: a missing or damaged file gives a reset calculator, and the next change replaces it.</summary>
    [AvaloniaTheory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not JSON")]
    [InlineData("""{"format": 2}""")]
    public void DamagedFileGivesAResetCalculator(string? text)
    {
        var model = new TestedModel();
        if (text is not null)
        {
            model.WriteState(text);
        }

        var window = Open(model);
        Assert.Equal([""], Screen(window).Lines);
        Click(window, Ti30xKey.Digit7, Ti30xKey.Enter);
        window.Close();

        window = Open(new TestedModel(model.Folder));
        Click(window, Ti30xKey.Up);
        Assert.Equal(["7|7", ""], Screen(window).Lines);
    }

    /// <summary>REQ-25: when the file cannot be written, the calculator works on, and a later key tries again.</summary>
    [AvaloniaFact]
    public void FailedWriteGoesUnnoticed()
    {
        var model = new TestedModel();
        Directory.CreateDirectory(Path.GetDirectoryName(model.Folder)!);
        File.WriteAllText(model.Folder, "a file where the folder belongs");
        var window = Open(model);
        Click(window, Ti30xKey.Digit7, Ti30xKey.Enter);
        Assert.Equal(["7|7", ""], Screen(window).Lines);
        Assert.False(Directory.Exists(model.Folder));

        File.Delete(model.Folder);
        Click(window, Ti30xKey.Digit8, Ti30xKey.Enter);
        Assert.Equal(["7|7", "8|8", ""], Screen(window).Lines);
        Assert.True(File.Exists(model.StatePath));
    }

    private static Ti30xView View(Window window) => window.GetVisualDescendants().OfType<Ti30xView>().Single();
}
