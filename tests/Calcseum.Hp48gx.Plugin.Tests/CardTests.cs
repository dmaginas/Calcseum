using System.Security.Cryptography;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Calcseum.App;
using Calcseum.Hp48gx.Tests;
using Calcseum.Plugins;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The submenus Slot 1 and Slot 2 of the view, and the files of cards. The requirements are those of the story "Users
/// insert memory cards into the HP 48GX"; the programs are our own, so no card of another author is needed (INV-1).
/// </summary>
public sealed class CardTests : IDisposable
{
    private const int Kilobyte = 1024, Megabyte = 1024 * Kilobyte;

    /// <summary>The empty card part at the end of a state of version 2 (hp48gx-hardware.md, 12.4).</summary>
    private const int EmptyCardPart = 10;

    private const string Slot1Sizes = "32 KB or 128 KB", Slot2Sizes = "32 KB, 128 KB, 512 KB, 1 MB, 2 MB, or 4 MB";

    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    private string RomFolder => Path.Combine(_folder.FullName, "rom");

    private string StateFolder => Path.Combine(_folder.FullName, "Calcseum");

    private string FilePath(string name) => Path.Combine(_folder.FullName, name);

    public void Dispose() => _folder.Delete(recursive: true);

    /// <summary>
    /// REQ-23: the submenus after Save object… and before Sound, with the entries and sizes of the story. Source: the
    /// requirements Entries and Sizes and the decision of 2026-12-27 in the Notes of the story.
    /// </summary>
    [AvaloniaFact]
    public void ViewOffersASubmenuForEachSlot()
    {
        var window = Open(new ManualClock());
        var entries = Assert.IsAssignableFrom<IMenuEntrySource>(FindView(window)).MenuEntries;

        Assert.Equal(["Load object…", "Save object…", "Slot 1", "Slot 2"], entries.Select(entry => entry.Header));
        Assert.Equal(
            ["New RAM card 32 KB", "New RAM card 128 KB", "Card from file…", "Save card…", "Remove card"],
            Slot(window, 1).Entries.Select(entry => entry.Header));
        Assert.Equal(
            ["New RAM card 32 KB", "New RAM card 128 KB", "New RAM card 512 KB", "New RAM card 1 MB", "New RAM card 2 MB",
                "New RAM card 4 MB", "Card from file…", "Save card…", "Remove card"],
            Slot(window, 2).Entries.Select(entry => entry.Header));
        Assert.Equal([FileMenuKind.Open, FileMenuKind.Save], Slot(window, 2).Entries.OfType<FileMenuEntry>().Select(entry => entry.Kind));

        var headers = window.ContextMenu!.Items.OfType<MenuItem>().ToList();
        var save = headers.FindIndex(item => item.Header as string == "Save object…");
        Assert.Equal("Slot 1", headers[save + 1].Header);
        Assert.Equal("Slot 2", headers[save + 2].Header);
        Assert.True(headers.IndexOf(SoundItem(window)) > save + 2);
    }

    /// <summary>REQ-23: without a ROM each entry gives a reason, and no file is written. Source: own choice.</summary>
    [AvaloniaFact]
    public async Task EntriesAreRefusedWithoutARom()
    {
        var window = Open(new ManualClock());
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, new byte[32 * Kilobyte]);
        var target = FilePath("saved.bin");

        Assert.Contains("no program", await Command(window, 1, "New RAM card 32 KB"), StringComparison.Ordinal);
        Assert.Contains("no program", await FileEntry(window, 1, "Card from file…").Run(path), StringComparison.Ordinal);
        Assert.Contains("no program", await FileEntry(window, 2, "Save card…").Run(target), StringComparison.Ordinal);
        Assert.Contains("no program", await Command(window, 2, "Remove card"), StringComparison.Ordinal);
        Assert.False(File.Exists(target));
    }

    /// <summary>
    /// REQ-23, Only while off: the program of our own never sleeps, so it is on (hp48gx-hardware.md, 5.3). Nothing changes,
    /// and a file of a wrong size gets the same reason. Source: the requirement Only while off of the story.
    /// </summary>
    [AvaloniaFact]
    public async Task CardsAreRefusedWhileTheCalculatorIsOn()
    {
        WriteRom(OwnRom.Create());
        var window = Open(new ManualClock());
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, new byte[128 * Kilobyte]);

        Assert.Equal("Switch the HP 48GX off before you insert a card into slot 1.", await Command(window, 1, "New RAM card 32 KB"));
        Assert.Equal("Switch the HP 48GX off before you insert a card into slot 2.", await FileEntry(window, 2, "Card from file…").Run(path));
        Assert.Equal("Switch the HP 48GX off before you remove the card from slot 2.", await Command(window, 2, "Remove card"));
        var wrongSize = FilePath("wrong.bin");
        File.WriteAllBytes(wrongSize, new byte[64 * Kilobyte]);
        Assert.Equal("Switch the HP 48GX off before you insert a card into slot 1.", await FileEntry(window, 1, "Card from file…").Run(wrongSize));

        Assert.Equal("Slot 1 holds no card, so there is nothing to save.", await FileEntry(window, 1, "Save card…").Run(FilePath("saved.bin")));
        Assert.Equal("Slot 2 holds no card, so there is nothing to save.", await FileEntry(window, 2, "Save card…").Run(FilePath("saved.bin")));
    }

    /// <summary>
    /// REQ-23, REQ-33: a new card holds zeros; a used slot refuses another; a removed card leaves the slot empty. Source:
    /// the requirements New card, Slot in use, Remove, and Empty slot of the story; zeros are an own choice
    /// (hp48gx-hardware.md, 12.6).
    /// </summary>
    [AvaloniaFact]
    public async Task NewCardCanBeSavedAndRemoved()
    {
        var window = await OpenSwitchedOff(new ManualClock());
        var saved = FilePath("saved.bin");

        Assert.Equal("Slot 1 holds no card, so there is nothing to save.", await FileEntry(window, 1, "Save card…").Run(saved));
        Assert.False(File.Exists(saved));
        Assert.Null(await Command(window, 1, "New RAM card 128 KB"));
        Assert.Equal("Slot 1 already holds a card. Remove it first.", await Command(window, 1, "New RAM card 32 KB"));

        Assert.Null(await FileEntry(window, 1, "Save card…").Run(saved));
        Assert.Equal(new byte[128 * Kilobyte], File.ReadAllBytes(saved));

        Assert.Null(await Command(window, 1, "Remove card"));
        Assert.Equal("Slot 1 holds no card.", await Command(window, 1, "Remove card"));
        Assert.Contains("nothing to save", await FileEntry(window, 1, "Save card…").Run(FilePath("other.bin")), StringComparison.Ordinal);
    }

    /// <summary>
    /// REQ-24, REQ-33: each allowed size goes in from a file and comes out as the same bytes. Source: the requirements
    /// Format and Save a card of the story, the sizes of hp48gx-hardware.md, 12.6.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(1, 32 * Kilobyte)]
    [InlineData(1, 128 * Kilobyte)]
    [InlineData(2, 32 * Kilobyte)]
    [InlineData(2, 128 * Kilobyte)]
    [InlineData(2, 512 * Kilobyte)]
    [InlineData(2, Megabyte)]
    [InlineData(2, 2 * Megabyte)]
    [InlineData(2, 4 * Megabyte)]
    public async Task CardFileOfEachSizeComesBackTheSame(int slot, int size)
    {
        var window = await OpenSwitchedOff(new ManualClock());
        var content = CreateContent(size, seed: size + slot);
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, content);

        Assert.Null(await FileEntry(window, slot, "Card from file…").Run(path));
        var saved = FilePath("saved.bin");
        Assert.Null(await FileEntry(window, slot, "Save card…").Run(saved));

        Assert.Equal(content, File.ReadAllBytes(saved));
    }

    /// <summary>
    /// REQ-24, Wrong size: the reason names the allowed sizes, and the slot stays empty. 8 MB is not read at all. Source:
    /// the requirement Wrong size of the story; the text is an own choice.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(1, 64 * Kilobyte, $"Slot 1 takes cards of {Slot1Sizes}, not of 64 KB.")]
    [InlineData(1, 512 * Kilobyte, $"Slot 1 takes cards of {Slot1Sizes}, not of 512 KB.")]
    [InlineData(2, 8 * Megabyte, $"Slot 2 takes cards of {Slot2Sizes}, not of 8 MB.")]
    [InlineData(2, 0, $"Slot 2 takes cards of {Slot2Sizes}, not of 0 bytes.")]
    [InlineData(2, 32 * Kilobyte + 1, $"Slot 2 takes cards of {Slot2Sizes}, not of 32769 bytes.")]
    public async Task FileOfAWrongSizeIsRefused(int slot, int size, string reason)
    {
        var window = await OpenSwitchedOff(new ManualClock());
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, new byte[size]);

        Assert.Equal(reason, await FileEntry(window, slot, "Card from file…").Run(path));
        Assert.Contains("holds no card", await FileEntry(window, slot, "Save card…").Run(FilePath("saved.bin")), StringComparison.Ordinal);
    }

    /// <summary>
    /// REQ-24, Unreadable file: a missing file and a folder give the reason, and nothing changes. Source: the requirement
    /// Unreadable file of the story; the text is an own choice, as for objects.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("missing")]
    [InlineData("folder")]
    public async Task FileThatCannotBeReadIsRefused(string defect)
    {
        var window = await OpenSwitchedOff(new ManualClock());
        var path = FilePath("card.bin");
        if (defect == "folder")
        {
            Directory.CreateDirectory(path);
        }

        Assert.StartsWith("The file cannot be read: ", await FileEntry(window, 2, "Card from file…").Run(path), StringComparison.Ordinal);
        Assert.Contains("holds no card", await FileEntry(window, 2, "Save card…").Run(FilePath("saved.bin")), StringComparison.Ordinal);
    }

    /// <summary>REQ-33: a place that cannot be written gives the reason and leaves no file. Source: own choice, as for objects.</summary>
    [AvaloniaFact]
    public async Task CardThatCannotBeWrittenGivesTheReason()
    {
        var window = await OpenSwitchedOff(new ManualClock());
        await Command(window, 2, "New RAM card 32 KB");
        var path = Path.Combine(FilePath("missing folder"), "saved.bin");

        Assert.StartsWith("The file cannot be written: ", await FileEntry(window, 2, "Save card…").Run(path), StringComparison.Ordinal);
        Assert.False(Directory.Exists(FilePath("missing folder")));
    }

    /// <summary>
    /// REQ-33, REQ-24: the saved card of slot 1 goes into slot 2 with the same bytes. Source: the verification table of the
    /// story, row REQ-33.
    /// </summary>
    [AvaloniaFact]
    public async Task SavedCardGoesIntoTheOtherSlot()
    {
        var window = await OpenSwitchedOff(new ManualClock());
        var content = CreateContent(128 * Kilobyte, seed: 7);
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, content);
        await FileEntry(window, 1, "Card from file…").Run(path);

        var saved = FilePath("saved.bin");
        Assert.Null(await FileEntry(window, 1, "Save card…").Run(saved));
        Assert.Null(await FileEntry(window, 2, "Card from file…").Run(saved));
        var again = FilePath("again.bin");
        Assert.Null(await FileEntry(window, 2, "Save card…").Run(again));

        Assert.Equal(content, File.ReadAllBytes(again));
    }

    /// <summary>
    /// REQ-25: cards in both slots are there with their content after the window was closed and opened. Source: the
    /// requirement Cards kept of the story, hp48gx-hardware.md, 12.4.
    /// </summary>
    [AvaloniaFact]
    public async Task CardsAreKept()
    {
        var clock = new ManualClock();
        var window = await OpenSwitchedOff(clock);
        var content = CreateContent(2 * Megabyte, seed: 8);
        var path = FilePath("card.bin");
        File.WriteAllBytes(path, content);
        await Command(window, 1, "New RAM card 32 KB");
        await FileEntry(window, 2, "Card from file…").Run(path);
        window.Close();

        window = Open(clock);
        var saved1 = FilePath("saved1.bin");
        var saved2 = FilePath("saved2.bin");
        Assert.Null(await FileEntry(window, 1, "Save card…").Run(saved1));
        Assert.Null(await FileEntry(window, 2, "Save card…").Run(saved2));

        Assert.Equal(new byte[32 * Kilobyte], File.ReadAllBytes(saved1));
        Assert.Equal(content, File.ReadAllBytes(saved2));
    }

    /// <summary>
    /// REQ-25, Earlier state: a file of version 1, from the story before, goes on with its memory and without cards, and is
    /// not set aside. The view writes it again as version 2. Source: the requirement Earlier state of the story,
    /// hp48gx-hardware.md, 12.4.
    /// </summary>
    [AvaloniaFact]
    public async Task StateFileOfVersion1GoesOnWithoutCards()
    {
        WriteRom(MemoryTests.CreateCounter());
        var clock = new ManualClock();
        var window = Open(clock);
        await MemoryTests.Count(window, clock);
        var count = MemoryTests.ReadCounter(window);
        window.Close();
        var statePath = Path.Combine(StateFolder, StateFile.Name);
        var state = File.ReadAllBytes(statePath);
        Assert.Equal(2, state[8]);
        File.WriteAllBytes(statePath, ToVersion1(state));

        window = Open(clock);

        Assert.True(MemoryTests.ReadCounter(window) >= count);
        Assert.Contains("holds no card", await FileEntry(window, 2, "Save card…").Run(FilePath("saved.bin")), StringComparison.Ordinal);
        window.Close();
        Assert.Equal(2, File.ReadAllBytes(statePath)[8]);
        Assert.Empty(Directory.GetFiles(StateFolder, "*unusable*"));
    }

    /// <summary>
    /// REQ-25, State not usable, with REQ-14: a file of version 2 with cards and a wrong hash. The view starts with both slots
    /// empty, and the file is set aside. Source: the requirement State not usable of the story, hp48gx-hardware.md, 12.5.
    /// </summary>
    [AvaloniaFact]
    public async Task DamagedStateWithCardsStartsWithoutCards()
    {
        var clock = new ManualClock();
        var window = await OpenSwitchedOff(clock);
        await Command(window, 1, "New RAM card 32 KB");
        await Command(window, 2, "New RAM card 512 KB");
        window.Close();
        var statePath = Path.Combine(StateFolder, StateFile.Name);
        var state = File.ReadAllBytes(statePath);
        state[state.Length - (100 * Kilobyte)] ^= 1;
        File.WriteAllBytes(statePath, state);

        window = Open(clock);
        await MemoryTests.PassTime(clock, TimeSpan.FromMilliseconds(20));

        Assert.Contains("holds no card", await FileEntry(window, 1, "Save card…").Run(FilePath("saved.bin")), StringComparison.Ordinal);
        Assert.Contains("holds no card", await FileEntry(window, 2, "Save card…").Run(FilePath("saved.bin")), StringComparison.Ordinal);

        // The file is set aside before the next state is written (hp48gx-hardware.md, 12.5).
        window.Close();
        Assert.Equal(state, File.ReadAllBytes(Path.Combine(StateFolder, "hp-48gx-state.unusable-1.bin")));
    }

    /// <summary>The same state as version 1: without the empty card part, with the version 1 and a new checksum.</summary>
    private static byte[] ToVersion1(byte[] state)
    {
        var hashed = state[..^SHA256.HashSizeInBytes];
        Assert.Equal(new byte[EmptyCardPart], hashed[^EmptyCardPart..]);
        var earlier = hashed[..^EmptyCardPart];
        earlier[8] = 1;
        return [.. earlier, .. SHA256.HashData(earlier)];
    }

    /// <summary>A program that switches the calculator off at once: OUT = 0, INTOFF, SHUTDN (hp48gx-hardware.md, 5.3).</summary>
    private static OwnRom CreateSwitchedOff()
    {
        var rom = new OwnRom().Goto(OwnRom.Start).At(OwnRom.Start).Add("20", OwnRom.Reset)
            .LoadC(OwnRom.Registers, 5).Add(OwnRom.Configure)
            .Add(OwnRom.MaskKeys);
        var sleep = rom.Here;
        return rom.Add(OwnRom.Sleep).Goto(sleep).At(OwnRom.Interrupt).Add(OwnRom.ReturnFromInterrupt);
    }

    private static SubmenuEntry Slot(Window window, int slot) =>
        Assert.IsType<SubmenuEntry>(Assert.IsAssignableFrom<IMenuEntrySource>(FindView(window)).MenuEntries.Single(entry => entry.Header == $"Slot {slot}"));

    private static Task<string?> Command(Window window, int slot, string header) =>
        Assert.IsType<CommandMenuEntry>(Slot(window, slot).Entries.Single(entry => entry.Header == header)).Run();

    private static FileMenuEntry FileEntry(Window window, int slot, string header) =>
        Assert.IsType<FileMenuEntry>(Slot(window, slot).Entries.Single(entry => entry.Header == header));

    private static byte[] CreateContent(int size, int seed)
    {
        var content = new byte[size];
        new Random(seed).NextBytes(content);
        return content;
    }

    /// <summary>Opens the view with a program that switches off, and lets it run until it is off.</summary>
    private async Task<MainWindow> OpenSwitchedOff(ManualClock clock)
    {
        WriteRom(CreateSwitchedOff());
        var window = Open(clock);
        await MemoryTests.PassTime(clock, TimeSpan.FromMilliseconds(20));
        return window;
    }

    private MainWindow Open(ManualClock clock) => WindowDriver.Open(new TestedModel(RomFolder, StateFolder, clock));

    private void WriteRom(OwnRom rom) => WriteRom(rom.ToFile());

    private void WriteRom(byte[] bytes)
    {
        Directory.CreateDirectory(RomFolder);
        File.WriteAllBytes(Path.Combine(RomFolder, "hp-48gx.rom"), bytes);
    }
}
