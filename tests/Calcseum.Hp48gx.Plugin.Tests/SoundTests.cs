using Avalonia.Headless.XUnit;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using Calcseum.Sound;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// REQ-21, REQ-22: the view plays the beeper, with a program of our own that beeps all the time and shows the keys. When
/// the tone stops and what the entry Sound does are own choices, after the pattern of the MG-880.
/// </summary>
public sealed class SoundTests : IDisposable
{
    private const int Beeper = 0x800, AllRows = 0x1FF;

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");
    private readonly ManualClock _clock = new();

    public SoundTests()
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllBytes(Path.Combine(RomFolder, "hp-48gx.rom"), CreateBeeper().ToFile());
    }

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string StateFolder => Path.Combine(_folder.FullName, "Calcseum");

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>REQ-21 and REQ-22, the entry: the tone comes in the step of its instructions.</summary>
    [AvaloniaFact]
    public async Task PlaysTheBeeperWithTheEntrySound()
    {
        var model = CreateModel();
        var window = Open(model);
        Assert.True(SoundItem(window).IsVisible);
        Assert.True(SoundItem(window).IsChecked);

        await PassTime(TimeSpan.FromMilliseconds(17));

        Assert.Contains(model.Tones, IsHeard);
    }

    /// <summary>REQ-21, Leaving: another model or the closed window ends the tone.</summary>
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ToneEndsWithTheView(bool closes)
    {
        var model = CreateModel();
        var window = Open(model, CreateModel());
        await PassTime(TimeSpan.FromMilliseconds(17));
        model.Tones.Clear();

        if (closes)
        {
            window.Close();
        }
        else
        {
            ChooseModel(window, 1);
        }

        Assert.Same(Tone.Silence, Assert.Single(model.Tones));
    }

    /// <summary>REQ-22, Mute: nothing is heard, the keys and the display work, and the sound comes back.</summary>
    [AvaloniaFact]
    public async Task SoundOffPlaysNothingAndTheCalculatorWorks()
    {
        var model = CreateModel();
        var window = Open(new SoundFile(Path.Combine(_folder.FullName, "sound")), model);
        await PassTime(TimeSpan.FromMilliseconds(17));
        model.Tones.Clear();

        ChooseSound(window);
        Assert.Same(Tone.Silence, Assert.Single(model.Tones));
        HoldKey(window, Hp48gxKey.Add);
        await PassTime(TimeSpan.FromMilliseconds(50));
        Assert.True(FindDisplay(window).Picture![0, 0]);
        LetKeyGo(window, Hp48gxKey.Add);
        await PassTime(TimeSpan.FromMilliseconds(100));
        Assert.False(FindDisplay(window).Picture![0, 0]);
        Assert.Single(model.Tones);

        ChooseSound(window);
        await PassTime(TimeSpan.FromMilliseconds(17));
        Assert.Contains(model.Tones, IsHeard);
    }

    /// <summary>REQ-22, No sound output: the calculator works silently and shows no message.</summary>
    [AvaloniaFact]
    public async Task EverythingWorksWithoutASoundDevice()
    {
        var output = new SoundOutput(() => throw new DllNotFoundException());
        var window = Open(new TestedModel(RomFolder, StateFolder, _clock) { Play = output.Play });
        await PassTime(TimeSpan.FromMilliseconds(17));

        HoldKey(window, Hp48gxKey.Add);
        await PassTime(TimeSpan.FromMilliseconds(50));

        Assert.True(FindDisplay(window).Picture![0, 0]);
        Assert.Empty(window.OwnedWindows);
    }

    private static bool IsHeard(Tone tone) => tone.Parts.Any(part => part.Volume > 0);

    /// <summary>
    /// Switches bit 11 on and off with all rows selected, and writes the keys of the rows into the first byte of the
    /// display. An interrupt starts it again, without a return.
    /// </summary>
    private static OwnRom CreateBeeper()
    {
        var rom = OwnRom.CreateWithDisplay();
        var on = rom.Here;
        Half(Beeper | AllRows);
        Half(AllRows);
        rom.Goto(on);
        return rom.At(OwnRom.Interrupt).Goto(OwnRom.Start);

        void Half(int output) =>
            rom.LoadC(output, 3).Add(OwnRom.SetOutput, OwnRom.ReadInputToC).PointTo(OwnRom.Ram).Add(OwnRom.WriteByte);
    }

    private TestedModel CreateModel() => new(RomFolder, StateFolder, _clock);

    /// <summary>Lets the time pass and waits until the view has had its step.</summary>
    private async Task PassTime(TimeSpan time)
    {
        _clock.Advance(time);
        var before = _clock.Looks;
        for (var i = 0; i < 1000 && _clock.Looks == before; i++)
        {
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }

        Assert.NotEqual(before, _clock.Looks);
    }
}
