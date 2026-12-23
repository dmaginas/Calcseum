using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.App.Tests;

/// <summary>
/// The entry <c>Sound</c> of the menu and its file: REQ-17 of the story "Users hear the sounds and the melody of an
/// MG-880". The cases are own choices of mg880-behaviour.md. The test model says that it has sound, and the HP-35 does not.
/// </summary>
public sealed class SoundTests : IDisposable
{
    private const string Hp35 = "HP-35";
    private const string Test = "Test model";

    private readonly TemporaryFolder _plugins = TemporaryFolder.WithBothModels();
    private readonly TemporaryFolder _profile = new();

    private string FilePath => Path.Combine(_profile.Path, "sound.txt");

    public void Dispose()
    {
        _plugins.Dispose();
        _profile.Dispose();
    }

    [AvaloniaFact]
    public void OnlyAModelWithSoundHasTheEntry()
    {
        var window = Start(Hp35);
        Assert.False(Item(window).IsVisible);

        SwitchTests.ChooseModel(window, Test);
        Assert.True(Item(window).IsVisible);
        Assert.Equal("Sound", Item(window).Header);

        SwitchTests.ChooseModel(window, Hp35);
        Assert.False(Item(window).IsVisible);
    }

    /// <summary>Clicks on the entry in the open menu like a person.</summary>
    [AvaloniaFact]
    public void EntryTurnsTheSoundOffAndOn()
    {
        var window = Start(Test);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        AssertSound(window, isOn: true);

        ClickInMenu(window);
        AssertSound(window, isOn: false);
        Assert.Equal("off", File.ReadAllText(FilePath));

        ClickInMenu(window);
        AssertSound(window, isOn: true);
        Assert.Equal("on", File.ReadAllText(FilePath));
    }

    [AvaloniaFact]
    public void SoundStaysOffForTheNextModelAndAfterANewStart()
    {
        var window = Start(Test);
        Choose(window);
        SwitchTests.ChooseModel(window, Hp35);
        SwitchTests.ChooseModel(window, Test);
        AssertSound(window, isOn: false);

        AssertSound(Start(Test), isOn: false);
        var next = Start(Hp35);
        SwitchTests.ChooseModel(next, Test);
        AssertSound(next, isOn: false);
    }

    /// <summary>null stands for no file.</summary>
    [AvaloniaTheory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("damaged", true)]
    [InlineData("on", true)]
    [InlineData("off", false)]
    [InlineData(" OFF\r\n", false)]
    public void OnlyAValidFileTurnsTheSoundOff(string? text, bool isOn)
    {
        if (text is not null)
        {
            File.WriteAllText(FilePath, text);
        }

        AssertSound(Start(Test), isOn);
    }

    /// <summary>A folder in the place of the file can be neither read nor written.</summary>
    [AvaloniaFact]
    public void ChoiceCountsWithoutAUsableFile()
    {
        Directory.CreateDirectory(FilePath);
        var window = Start(Test);
        AssertSound(window, isOn: true);

        Choose(window);
        SwitchTests.ChooseModel(window, Hp35);
        SwitchTests.ChooseModel(window, Test);

        AssertSound(window, isOn: false);
        Assert.Empty(window.OwnedWindows);
    }

    private MainWindow Start(string model) =>
        Assert.IsType<MainWindow>(StartTests.Start(_plugins, _profile, "--model", model));

    private static MenuItem Item(Window window) => window.FindControl<MenuItem>("SoundItem")!;

    private static void Choose(Window window) => Item(window).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));

    private static void ClickInMenu(Window window)
    {
        window.ContextMenu!.Open(window);
        Dispatcher.UIThread.RunJobs();
        var item = Item(window);
        var popup = TopLevel.GetTopLevel(item)!;
        var center = item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), popup)!.Value;
        popup.MouseMove(center);
        popup.MouseDown(center, MouseButton.Left);
        popup.MouseUp(center, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.False(window.ContextMenu.IsOpen);
    }

    private static void AssertSound(Window window, bool isOn)
    {
        Assert.Equal(isOn, Item(window).IsChecked);
        Assert.Equal(isOn, ((ISoundSource)SwitchTests.FindView(window)).IsSoundOn);
    }
}
