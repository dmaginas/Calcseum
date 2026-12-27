namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// The emulator with the ROM file that a person has put into the folder <c>roms</c> of the repository. Git ignores this
/// folder; without the file the tests that need it are skipped.
/// </summary>
internal sealed class OriginalProgram
{
    private const string RomName = "gxrom-k";

    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(25);
    private static readonly TimeSpan Longest = TimeSpan.FromSeconds(60);

    private static readonly string RomPath = Path.Combine(FindRepository(), "roms", RomName);

    private static readonly Lazy<Hp48gxRomFile> File = new(() => Hp48gxRomFile.Read(RomPath));

    private static readonly Lazy<DisplayReader> SharedReader = new(() => DisplayReader.Learn(StartWithEmptyStack()));

    private OriginalProgram(Hp48gxEmulator emulator) => Emulator = emulator;

    public Hp48gxEmulator Emulator { get; }

    /// <summary>The time that this class let pass, without the time that a test gave to the emulator itself.</summary>
    public TimeSpan Elapsed { get; private set; }

    public static DisplayReader Reader => SharedReader.Value;

    public static Hp48gxRomFile ReadFile()
    {
        Assert.SkipUnless(System.IO.File.Exists(RomPath), $"There is no file roms/{RomName}.");
        Assert.True(File.Value.IsValid, File.Value.Problem);
        return File.Value;
    }

    /// <summary>The first start with an empty memory, up to the question.</summary>
    /// <param name="time">The clock is set to this time before the program starts.</param>
    public static OriginalProgram Start(DateTime? time = null)
    {
        var program = new OriginalProgram(new Hp48gxEmulator(ReadFile().Rom!));
        if (time is { } localTime)
        {
            program.Emulator.SetClock(localTime);
        }

        program.Advance(TimeSpan.FromSeconds(3));
        program.WaitUntilIdle();
        return program;
    }

    /// <summary>Answers NO to the question of the first start and clears the message.</summary>
    public static OriginalProgram StartWithEmptyStack(DateTime? time = null)
    {
        var program = Start(time);
        program.AnswerNo();
        program.Press("ON");
        return program;
    }

    /// <summary>Drives an emulator that a test restored itself.</summary>
    public static OriginalProgram Continue(Hp48gxEmulator emulator) => new(emulator);

    /// <summary>A new emulator that goes on in the state of this one, as after the app was closed and opened.</summary>
    public OriginalProgram CloseAndOpen()
    {
        var emulator = Hp48gxEmulator.Restore(ReadFile().Rom!, Emulator.Save());
        Assert.NotNull(emulator);
        return new OriginalProgram(emulator);
    }

    public bool IsBusy => Emulator.ReadPicture().Annunciators.HasFlag(Hp48gxAnnunciators.Busy);

    public void Advance(TimeSpan time)
    {
        Emulator.Advance(time);
        Elapsed += time;
    }

    /// <summary>
    /// NO clears the memory and starts a tone, without the sign for busy. The program takes keys in the first 1.4 s, but
    /// then clears them with the memory (hp48gx-hardware.md, 12.1).
    /// </summary>
    public void AnswerNo()
    {
        Press("F");
        Advance(TimeSpan.FromSeconds(5));
        WaitUntilIdle();
    }

    /// <summary>Presses the keys one by one, and each only when the program has finished the one before.</summary>
    public void Press(string keys)
    {
        foreach (var (key, label) in KeyText.Parse(keys))
        {
            Tap(label is null ? key : FindMenuKey(label));
        }
    }

    public void Tap(Hp48gxKey key)
    {
        Emulator.Press(key);
        Advance(TimeSpan.FromMilliseconds(50));
        Emulator.Release(key);
        Advance(TimeSpan.FromMilliseconds(50));
        WaitUntilIdle();
    }

    /// <summary>Holds ON while the other key is pressed.</summary>
    public void TapWithOn(Hp48gxKey key)
    {
        Emulator.Press(Hp48gxKey.On);
        Advance(TimeSpan.FromMilliseconds(200));
        Emulator.Press(key);
        Advance(TimeSpan.FromMilliseconds(200));
        Emulator.Release(key);
        Advance(TimeSpan.FromMilliseconds(200));
        Emulator.Release(Hp48gxKey.On);
        Advance(TimeSpan.FromSeconds(1));
        WaitUntilIdle();
    }

    /// <summary>Waits until the sign for busy has been off for a while.</summary>
    public void WaitUntilIdle()
    {
        var idle = 0;
        for (var time = TimeSpan.Zero; idle < 4; time += Step)
        {
            Assert.True(time < Longest, "The program is still busy.");
            Advance(Step);
            idle = IsBusy ? 0 : idle + 1;
        }
    }

    /// <summary>Watches the display long enough to see what blinks.</summary>
    public Screen Look()
    {
        WaitUntilIdle();
        var pictures = new List<Hp48gxPicture>();
        for (var i = 0; i < 60; i++)
        {
            Advance(Step);
            pictures.Add(Emulator.ReadPicture());
        }

        return new Screen(pictures);
    }

    public DisplayText Read() => Reader.Read(Look());

    private Hp48gxKey FindMenuKey(string label)
    {
        var text = Read();
        var index = Array.FindIndex(text.Menu, text.IsLabel(label));
        Assert.True(index >= 0, $"No menu key has the label {label}.\n{text}");
        return Hp48gxKey.A + index;
    }

    internal static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !System.IO.File.Exists(Path.Combine(folder.FullName, "Calcseum.slnx")))
        {
            folder = folder.Parent;
        }

        return folder?.FullName ?? AppContext.BaseDirectory;
    }
}
