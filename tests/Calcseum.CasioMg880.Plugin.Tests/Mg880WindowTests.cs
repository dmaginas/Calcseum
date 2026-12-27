using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Hp35.Plugin;
using static Calcseum.CasioMg880.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>
/// Plays in a window without a screen. The sources are those of mg880-behaviour.md; the requirements are those of the
/// story "Users play the invader game of an MG-880".
/// </summary>
public sealed class Mg880WindowTests : IDisposable
{
    private readonly TestedModel _model = new();

    public void Dispose() => _model.Dispose();

    /// <summary>
    /// REQ-26 of the story "Users load and save programs of the HP 48GX as files": this view offers no entries of its
    /// own, so its menu stays as before.
    /// </summary>
    [AvaloniaFact]
    public void ViewOffersNoMenuEntries() =>
        Assert.IsNotAssignableFrom<Calcseum.Plugins.IMenuEntrySource>(new Mg880Model().CreateView());

    /// <summary>The rows from top to bottom, each from left to right: photo.</summary>
    [AvaloniaFact]
    public void All23KeysAreAtTheirPlaces()
    {
        var keys = Keys(Open(_model));
        var rows = keys
            .GroupBy(key => key.Bounds.Y)
            .OrderBy(row => row.Key)
            .Select(row => string.Join(' ', row.OrderBy(key => key.Bounds.X).Select(key => key.Content)));

        Assert.Equal(["MR M− M+", "MELODY 7 8 9 ÷", "% 4 5 6 ×", "C 1 2 3 −", "AC 0 . = +"], rows);
        Assert.Equal(23, keys.Count);
        Assert.Equal(Enum.GetNames<Mg880Key>().Order(), keys.Select(key => key.Name!).Order());

        // MR is in the third column.
        double FindX(Mg880Key key) => keys.Single(k => k.Name == key.ToString()).Bounds.X;
        Assert.Equal(FindX(Mg880Key.Digit8), FindX(Mg880Key.MemoryRecall));
    }

    [AvaloniaFact]
    public void KeysAreInsideTheCaseWithoutOverlap()
    {
        var outline = _model.Outline.Bounds;
        var window = Open(_model);
        var places = Keys(window).Select(key => key.Bounds).ToList();
        Assert.True(outline.Contains(Switch(window).Bounds));

        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(outline.Contains(places[i]));
            Assert.False(places[i].Intersects(Display(window).Bounds));
            Assert.False(places[i].Intersects(Switch(window).Bounds));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>During a round, the game reacts only to AC, AIM, and FIRE (photo). GAME: own choice.</summary>
    [AvaloniaFact]
    public void OnlyTheFourKeysOfTheGameReact()
    {
        var window = Open(_model);
        StartGame(_model, window);
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.AllClear, Mg880Key.DecimalPoint, Mg880Key.Add]))
        {
            Click(window, key);
            Assert.Equal("0≡     0", Text(window));
        }

        Click(window, Mg880Key.DecimalPoint);
        Assert.Equal("1≡     0", Text(window));
        Click(window, Mg880Key.AllClear);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>
    /// REQ-02, REQ-04. One example of each kind, by the labels of the keys, with the signs of the display. Together the
    /// rows press each key but GAME.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("SL-880", "1 + 2 ÷ 3 × 4 − 5 . 5 =", "-1.5", "")]
    [InlineData("SL-880", "1 2 0 + 2 5 % −", "40.", "")]
    [InlineData("SL-880", "2 3 + + 1 2 = 4 5 =", "68.", "K")]
    [InlineData("SL-880", "8 0 × 9 M+ 5 0 × 6 M− 2 0 × 3 M+ MR", "480.", "M")]
    [InlineData("SL-880", "2 + 3 C 4 =", "6.", "")]
    [InlineData("CQ-1 p. 14", "1 2 + 3 − 4 5 . 6 × 8 9 ÷ 7 =", "-389.0571", "")]
    [InlineData("H-1 p. 6", "6 ÷ 0 =", "E      0.", "")]
    [InlineData("H-1 p. 4", "5 M+ + + AC", "0.", "")]
    public void KeysOfTheWindowCalculate(string source, string labels, string display, string signs)
    {
        var window = Open(_model);
        foreach (var label in labels.Split(' '))
        {
            Click(window, KeyPlace.All.Single(place => place.Label == label).Key);
        }

        var lcd = Display(window);
        Assert.True(display == Text(window), $"{source}: {labels} shows {Text(window)}");
        Assert.Equal(signs, (lcd.HasMemory ? "M" : "") + (lcd.HasConstant ? "K" : ""));
    }

    /// <summary>REQ-03. Own choice of the keys: each digit reaches the engine as itself.</summary>
    [AvaloniaFact]
    public void EachDigitAppears()
    {
        var window = Open(_model);
        for (var key = Mg880Key.Digit0; key <= Mg880Key.Digit9; key++)
        {
            Click(window, Mg880Key.AllClear);
            Click(window, key);
            Assert.Equal($"{(int)key}.", Text(window));
        }
    }

    /// <summary>REQ-02. Own choice: the point and + of the computer press the same keys outside the game.</summary>
    [AvaloniaFact]
    public void PointAndPlusOfTheComputerCalculate()
    {
        var window = Open(_model);
        Click(window, Mg880Key.Digit1);
        Type(window, Key.Decimal, ".");
        Click(window, Mg880Key.Digit5);
        Type(window, Key.Add, "+");
        Click(window, Mg880Key.Digit2);
        Click(window, Mg880Key.Equals);

        Assert.Equal("3.5", Text(window));
    }

    /// <summary>
    /// REQ-05, REQ-07, REQ-08, REQ-11, REQ-13. SL-880: the start, 60 points for the right place, and 30 shots.
    /// The computer has only the keys for AIM and FIRE in this story.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(false, ".")]
    [InlineData(true, ".")]
    [InlineData(true, ",")]
    public void GameCanBePlayed(bool byKeyboard, string point)
    {
        using var model = new TestedModel { Invader = 1 };
        var window = Open(model);
        StartGame(model, window);
        Assert.Equal("0≡     1", Text(window));

        Aim();
        Assert.Equal("1≡     1", Text(window));
        Fire();
        Assert.Equal("", Text(window));
        for (var i = 0; i < 29; i++)
        {
            Assert.False(Display(window).IsGameOver);
            Fire();
        }

        model.Wait(window, 0.1);
        Assert.Equal("1-000060", Text(window));
        Assert.True(Display(window).IsGameOver);
        Assert.Equal("60", File.ReadAllText(model.HighScorePath));

        Click(window, Mg880Key.AllClear);
        Assert.Equal("0.", Text(window));
        Assert.False(Display(window).IsGameOver);

        void Aim() => PressEither(Mg880Key.DecimalPoint, Key.Decimal, point);
        void Fire() => PressEither(Mg880Key.Add, Key.Add, "+");

        void PressEither(Mg880Key key, Key computerKey, string symbol)
        {
            if (byKeyboard)
            {
                Type(window, computerKey, symbol);
            }
            else
            {
                Click(window, key);
            }
        }
    }

    /// <summary>Own choice, as for the other models: a held key counts once.</summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceAndShowsThatItIsDown()
    {
        var window = Open(_model);
        StartGame(_model, window);
        var key = FindKey(window, Mg880Key.DecimalPoint);

        for (var i = 0; i < 3; i++)
        {
            window.KeyPress(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        }

        Assert.Equal('1', Text(window)[0]);
        Assert.True(key.IsDown);
        window.KeyRelease(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        Assert.False(key.IsDown);

        window.KeyPress(Key.OemPeriod, RawInputModifiers.None, PhysicalKey.Period, ".");
        Assert.Equal('2', Text(window)[0]);
        ((Mg880View)View(window)).ReleaseHeldKeys();
        Assert.False(key.IsDown);
    }

    /// <summary>A shortcut of the computer is no key of the calculator.</summary>
    [AvaloniaFact]
    public void ComputerKeyWithControlDoesNothing()
    {
        var window = Open(_model);
        StartGame(_model, window);
        Type(window, Key.OemPeriod, ".", RawInputModifiers.Control);

        Assert.Equal('0', Text(window)[0]);
    }

    /// <summary>The timer of the view and not a key brings the next picture. After a standstill, 0.1 s is made up.</summary>
    [AvaloniaFact]
    public async Task TimeOfTheClockPassesInTheGame()
    {
        var window = Open(_model);
        Click(window, Mg880Key.Game);
        _model.Wait(window, 1.8);

        _model.PassTime(TimeSpan.FromMinutes(1));
        await Task.Delay(200, TestContext.Current.CancellationToken);
        Assert.Equal("000000", Text(window));

        _model.PassTime(TimeSpan.FromMilliseconds(100));
        await WaitForText(window, "16-30");
    }

    /// <summary>Own choice: a view that nobody sees any more does not play.</summary>
    [AvaloniaFact]
    public async Task TimerStopsWithTheView()
    {
        var window = Open(_model);
        Click(window, Mg880Key.Game);
        _model.Wait(window, 1.9);
        var display = Display(window);

        window.Close();
        _model.PassTime(TimeSpan.FromMilliseconds(100));
        await Task.Delay(200, TestContext.Current.CancellationToken);

        Assert.Equal("000000", display.Text.Trim());
    }

    /// <summary>REQ-08. Own choice: a step that is due comes before the shot, also if the timer did not tick yet.</summary>
    [AvaloniaFact]
    public void KeyFirstGivesTheGameItsTime()
    {
        var window = Open(_model);
        StartGame(_model, window);
        _model.Wait(window, 1.1);
        _model.PassTime(TimeSpan.FromMilliseconds(80));
        Click(window, Mg880Key.Add);
        _model.Wait(window, 0.1);
        Assert.Equal("0≡     0", Text(window)); // Without the step, the field would be empty.
    }

    /// <summary>REQ-13. SL-880: the high score; that it outlives the app: own choice.</summary>
    [AvaloniaFact]
    public void HighScoreIsThereAfterANewStart()
    {
        var window = Open(_model);
        PlayFor60Points(window);
        window.Close();

        AssertHighScore("000060");
    }

    /// <summary>REQ-13. SL-880: only a higher score replaces it.</summary>
    [AvaloniaTheory]
    [InlineData("59", "000059", "60")]
    [InlineData("60\r\n", "000060", "60\r\n")]
    [InlineData("1390", "001390", "1390")]
    [InlineData("999999", "999999", "999999")]
    public void OnlyAHigherScoreReplacesTheFile(string before, string shown, string after)
    {
        _model.WriteHighScore(before);
        AssertHighScore(shown);
        PlayFor60Points(Open(_model));

        Assert.Equal(after, File.ReadAllText(_model.HighScorePath));
    }

    /// <summary>REQ-13. Own choice.</summary>
    [AvaloniaTheory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("12 34")]
    [InlineData("1.5")]
    [InlineData("-5")]
    [InlineData("1000000")]
    [InlineData("99999999999999999999")]
    public void DamagedFileCountsAsNoHighScore(string text)
    {
        _model.WriteHighScore(text);
        AssertHighScore("000000");
        PlayFor60Points(Open(_model));

        Assert.Equal("60", File.ReadAllText(_model.HighScorePath));
    }

    /// <summary>REQ-13. Own choice: the game runs, without a message, and the last value stays in memory.</summary>
    [AvaloniaFact]
    public void LockedFileDoesNotStopTheGame()
    {
        _model.WriteHighScore("1390");
        using (new FileStream(_model.HighScorePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var window = Open(_model);
            PlayFor60Points(window);
            Click(window, Mg880Key.Game);
            Assert.Equal("000060", Text(window));
            Assert.Empty(window.OwnedWindows);
        }

        Assert.Equal("1390", File.ReadAllText(_model.HighScorePath));
    }

    /// <summary>REQ-13. Own choice: the file was locked only at the start: its higher score is not lost.</summary>
    [AvaloniaFact]
    public void HigherScoreInAFileThatWasLockedStays()
    {
        _model.WriteHighScore("1390");
        MainWindow window;
        using (new FileStream(_model.HighScorePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            window = Open(_model);
        }

        PlayFor60Points(window);

        Assert.Equal("1390", File.ReadAllText(_model.HighScorePath));
    }

    /// <summary>REQ-13. Own choice: a file that is read-only is refused like one in a folder without the right to write.</summary>
    [AvaloniaFact]
    public void FileThatCannotBeWrittenDoesNotStopTheGame()
    {
        _model.WriteHighScore("5");
        File.SetAttributes(_model.HighScorePath, FileAttributes.ReadOnly);
        try
        {
            var window = Open(_model);
            PlayFor60Points(window);
            Click(window, Mg880Key.Game);
            Assert.Equal("000060", Text(window));
            Assert.Equal("5", File.ReadAllText(_model.HighScorePath));
        }
        finally
        {
            File.SetAttributes(_model.HighScorePath, FileAttributes.Normal);
        }
    }

    /// <summary>REQ-13. Own choice: a file in the place of the folder: the folder cannot be created.</summary>
    [AvaloniaFact]
    public void MissingFolderThatCannotBeCreatedDoesNotStopTheGame()
    {
        File.WriteAllText(_model.Folder, "");
        var window = Open(_model);
        PlayFor60Points(window);
        Click(window, Mg880Key.Game);

        Assert.Equal("000060", Text(window));
    }

    /// <summary>REQ-01. Own choice, as for the other models: the model appears afresh, and the high score stays.</summary>
    [AvaloniaFact]
    public void ModelStartsAfreshAfterASwitchToTheHp35AndBack()
    {
        var window = Open(_model, new Hp35Model());
        PlayFor60Points(window);
        StartGame(_model, window);

        ChooseModel(window, "HP-35");
        Assert.IsType<Hp35View>(View(window));
        ChooseModel(window, "Casio MG-880");

        Assert.Equal("0.", Text(window));
        Assert.False(Display(window).IsGameOver);
        Click(window, Mg880Key.Game);
        Assert.Equal("000060", Text(window));
    }

    /// <summary>REQ-01: the build puts the model beside the app, and <c>--model</c> finds it. This test plays no game.</summary>
    [AvaloniaFact]
    public void AppFindsAndStartsTheModel()
    {
        Assert.Contains("Casio MG-880", PluginFolder.LoadModels(PluginFolder.DefaultPath).Select(model => model.Name));
        Assert.True(File.Exists(Path.Combine(PluginFolder.DefaultPath, "casio-mg-880", "Calcseum.CasioMg880.dll")));

        var window = Assert.IsType<MainWindow>(
            StartWindow.Create(["--model", "Casio MG-880"], PluginFolder.DefaultPath, LastModel, SoundSetting));
        window.Show();
        Dispatcher.UIThread.RunJobs();

        Assert.IsType<Mg880View>(View(window));
        Assert.Equal("0.", Text(window));
    }

    /// <summary>Catalogue: 114 mm high. The HP-35 and the Datamath have 4.9 pixels for each millimetre.</summary>
    [AvaloniaFact]
    public void ModelHasTheScaleOfTheOthers()
    {
        var model = new Mg880Model();
        Assert.Equal(new Size(680, 1140), model.DrawingSize);
        Assert.Equal(4.9, model.StartHeight / 114, 0.01);
        Assert.Equal("Simulator", new Mg880View(_model.Folder, TimeProvider.System, () => 0, _ => { }).EngineLine);
    }

    /// <summary>Each character that the MG-880 can show is drawn, and each looks different, as does each sign. No view overwrites the text here.</summary>
    [AvaloniaFact]
    public void DisplayDrawsEachCharacterDifferently()
    {
        var display = new LiquidCrystalDisplay();
        var window = new Window { Content = new Canvas { Children = { display } }, Width = 700, Height = 400 };
        window.Show();
        var images = new HashSet<string>();
        string[] texts = ["", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "E", "n", "≡", "=", "-", "0."];
        foreach (var text in texts)
        {
            display.Text = text;
            images.Add(ReadPixels(window));
        }

        display.IsGameOver = true;
        images.Add(ReadPixels(window));
        display.HasMemory = true;
        images.Add(ReadPixels(window));
        display.HasConstant = true;
        images.Add(ReadPixels(window));
        display.HasMemory = false;
        images.Add(ReadPixels(window));

        Assert.Equal(texts.Length + 4, images.Count);
    }

    /// <summary>The high score and 16-30 take 2 s each.</summary>
    private static void StartGame(TestedModel model, MainWindow window)
    {
        Click(window, Mg880Key.Game);
        model.Wait(window, 4);
    }

    /// <summary>The first shot hits the first invader, 0; the other 29 find an empty field.</summary>
    private void PlayFor60Points(MainWindow window)
    {
        StartGame(_model, window);
        for (var i = 0; i < 30; i++)
        {
            Click(window, Mg880Key.Add);
        }

        _model.Wait(window, 0.1);
        Assert.Equal("1-000060", Text(window));
        Assert.True(Display(window).IsGameOver);
    }

    private void AssertHighScore(string expected)
    {
        var window = Open(_model);
        Click(window, Mg880Key.Game);
        Assert.Equal(expected, Text(window));
        window.Close();
    }

    private static async Task WaitForText(MainWindow window, string text)
    {
        for (var i = 0; i < 500 && Text(window) != text; i++)
        {
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }

        Assert.Equal(text, Text(window));
    }
}
