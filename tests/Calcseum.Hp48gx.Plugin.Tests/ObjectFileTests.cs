using System.Text;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using Calcseum.Plugins;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The menu entries Load object… and Save object… of the view, and their files. The requirements are those of the story
/// "Users load and save programs of the HP 48GX as files"; the sections are those of hp48gx-objects.md.
/// </summary>
public sealed class ObjectFileTests : IDisposable
{
    /// <summary>The real 42.5 in a binary file, measured on revision K (1.3), and the pad nibble 0 (section 9).</summary>
    private static readonly byte[] RealFile = BinaryFile("33920" + "100" + "000000000524" + "0" + "0");

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string StateFolder => Path.Combine(_folder.FullName, "Calcseum");

    private string FilePath(string name) => Path.Combine(_folder.FullName, name);

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>REQ-18, REQ-19: the two entries, in this order. Source: REQ-18 of the story file, which names them.</summary>
    [AvaloniaFact]
    public void ViewOffersTheTwoEntries()
    {
        var entries = Entries(Open(new ManualClock()));

        Assert.Equal(["Load object…", "Save object…"], entries.Select(entry => entry.Header));
        Assert.Equal([FileMenuKind.Open, FileMenuKind.Save], entries.Select(entry => entry.Kind));
    }

    /// <summary>REQ-20, No ROM: both entries give a reason, and no file is written.</summary>
    [AvaloniaFact]
    public async Task BothEntriesAreRefusedWithoutARom()
    {
        var entries = Entries(Open(new ManualClock()));
        var path = FilePath("object.hp");
        File.WriteAllBytes(path, RealFile);
        var target = FilePath("saved.hp");

        Assert.Contains("no program", await entries[0].Run(path), StringComparison.Ordinal);
        Assert.Contains("no program", await entries[1].Run(target), StringComparison.Ordinal);
        Assert.False(File.Exists(target));
    }

    /// <summary>REQ-20, File error: a missing file, a folder, and a file over 512 KB (own choice, section 9).</summary>
    [AvaloniaTheory]
    [InlineData("missing")]
    [InlineData("folder")]
    [InlineData("large")]
    public async Task FileThatCannotBeReadIsRefused(string defect)
    {
        WriteRom(OwnRom.Create());
        var window = Open(new ManualClock());
        var path = FilePath("object.hp");
        switch (defect)
        {
            case "folder":
                Directory.CreateDirectory(path);
                break;
            case "large":
                File.WriteAllBytes(path, [.. RealFile, .. new byte[ObjectFiles.LargestSize]]);
                break;
        }

        var reason = await Entries(window)[0].Run(path);

        Assert.False(string.IsNullOrEmpty(reason));
        Assert.Contains(defect == "large" ? "larger than" : "cannot be read", reason, StringComparison.Ordinal);
    }

    /// <summary>REQ-20: a ROM of another revision than K refuses both entries, and no file is written (3.8).</summary>
    [AvaloniaFact]
    public async Task OtherRevisionIsRefused()
    {
        WriteRom(OwnRom.Create());
        var clock = new SteadyClock();
        var window = Open(clock);
        var path = FilePath("object.hp");
        File.WriteAllBytes(path, RealFile);
        var target = FilePath("saved.hp");

        Assert.Contains("revision K", await Run(window, Entries(window)[0], path, clock), StringComparison.Ordinal);
        Assert.Contains("revision K", await Run(window, Entries(window)[1], target, clock), StringComparison.Ordinal);
        Assert.False(File.Exists(target));
    }

    /// <summary>
    /// REQ-18, REQ-19, REQ-20 File error: the verification of the story through the entries, with revision K. A folder in
    /// the place of the file cannot be written. A load that waits when the view leaves the window ends with a reason
    /// (acceptance criterion of the plan). Pages of the User's Guide: 29-7 (programs), 3-3 (DROP).
    /// </summary>
    [AvaloniaFact]
    public async Task ProgramGoesIntoAFileAndBack()
    {
        Assert.NotNull(OriginalProgram.ReadFile().Rom); // Skips the test without the file.
        WriteRom(File.ReadAllBytes(Path.Combine(MemoryTests.FindRepository(), "roms", "gxrom-k")));
        var clock = new SteadyClock(100);
        var window = Open(clock);
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(3));
        await MemoryTests.Press(window, clock, "F");
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(5));
        await MemoryTests.Press(window, clock, "ON LS(−) 2 SPC × ENTER");
        var entries = Entries(window);

        var folder = FilePath("folder");
        Directory.CreateDirectory(folder);
        Assert.Contains("cannot be written", await Run(window, entries[1], folder, clock), StringComparison.Ordinal);

        var path = FilePath("double.hp");
        Assert.Null(await Run(window, entries[1], path, clock));
        var file = File.ReadAllBytes(path);
        Assert.Equal("HPHP48-K", Encoding.ASCII.GetString(file, 0, 8));

        await MemoryTests.Press(window, clock, "← 5 ENTER");
        MemoryTests.AssertLastLine("1: 5", window);
        Assert.Null(await Run(window, entries[0], path, clock));
        await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(500));
        MemoryTests.AssertLastLine("1: « 2 * »", window);
        await MemoryTests.Press(window, clock, "EVAL");
        MemoryTests.AssertLastLine("1: 10", window);

        // A text file with the translation mode 3 and the trigraphs of « and » (hp48gx-objects.md, 2.1–2.3).
        var text = FilePath("triple.txt");
        File.WriteAllText(text, "%%HP: T(3)A(D)F(.);\r\n\\<< 3 * \\>>\r\n", Encoding.ASCII);
        Assert.Null(await Run(window, entries[0], text, clock));
        await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(500));
        MemoryTests.AssertLastLine("1: « 3 * »", window);
        await MemoryTests.Press(window, clock, "EVAL");
        MemoryTests.AssertLastLine("1: 30", window);

        // The view leaves the window while the load waits for the program: it ends with a reason and loads nothing.
        var waiting = entries[0].Run(path);
        Assert.False(waiting.IsCompleted);
        window.Close();
        Assert.Contains("cancelled", await waiting, StringComparison.Ordinal);
        window = Open(clock);
        await MemoryTests.Run(window, clock, TimeSpan.FromSeconds(1));
        MemoryTests.AssertLastLine("1: 30", window);
    }

    /// <summary>The entries with a file at the top of the menu; the slots of the cards follow them.</summary>
    private static IReadOnlyList<FileMenuEntry> Entries(Window window) =>
        [.. Assert.IsAssignableFrom<IMenuEntrySource>(FindView(window)).MenuEntries.TakeWhile(entry => entry is FileMenuEntry).Cast<FileMenuEntry>()];

    /// <summary>Runs an entry and lets the view work until it ends: the emulator waits for the program.</summary>
    private static async Task<string?> Run(Window window, FileMenuEntry entry, string path, SteadyClock clock)
    {
        var task = entry.Run(path);
        for (var i = 0; i < 100 && !task.IsCompleted; i++)
        {
            await MemoryTests.Run(window, clock, TimeSpan.FromMilliseconds(100));
        }

        Assert.True(task.IsCompleted, "The entry does not end.");
        return await task;
    }

    /// <summary>The header of revision K and the nibbles, the lowest first, two in each byte.</summary>
    private static byte[] BinaryFile(string nibbles) =>
    [
        .. Encoding.ASCII.GetBytes("HPHP48-K"),
        .. Convert.FromHexString(string.Concat(nibbles.Chunk(2).Select(pair => $"{pair[1]}{pair[0]}"))),
    ];

    private MainWindow Open(ManualClock clock) => WindowDriver.Open(new TestedModel(RomFolder, StateFolder, clock));

    private void WriteRom(byte[] rom)
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllBytes(Path.Combine(RomFolder, "hp-48gx.rom"), rom);
    }
}
