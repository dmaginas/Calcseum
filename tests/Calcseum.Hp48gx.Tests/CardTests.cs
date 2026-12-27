namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// REQ-23, REQ-24, REQ-25, INV-3: the slots with a program of our own. The cards go in and out through
/// <see cref="Hp48gxEmulator"/> as bytes only; the tests look at the machine behind it. The sections are those of
/// hp48gx-hardware.md.
/// </summary>
public class CardTests
{
    private const int Kilobyte = 1024, Megabyte = 1024 * Kilobyte;

    private const int CardDetect = 0x0E, CardStatus = 0x0F, LineCount = 0x29, Timer2Control = 0x2F;
    private const int DetectionOn = 8, Moved = 2, UpperRomBit = 8;

    /// <summary>Where the tests put port 1 and port 2: each window has 128 KB.</summary>
    private const int Port1 = 0xC0000, Port2 = 0x40000, BankSwitcher = 0x7F000;

    /// <summary>The empty card part of a state: the latch, the seen card bits, and the size 0 for each slot (section 12.4).</summary>
    private const int EmptyCardPart = 1 + 1 + 4 + 4;

    private static readonly Hp48gxRom OffRom = CreateSwitchedOff().ToRom();

    /// <summary>Section 1.1 and the story: slot 1 up to 128 KB, slot 2 up to 4 MB.</summary>
    [Fact]
    public void SlotsTakeTheSizesOfTheStory()
    {
        Assert.Equal([32 * Kilobyte, 128 * Kilobyte], Hp48gxEmulator.CardSizes(1));
        Assert.Equal([32 * Kilobyte, 128 * Kilobyte, 512 * Kilobyte, Megabyte, 2 * Megabyte, 4 * Megabyte], Hp48gxEmulator.CardSizes(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Hp48gxEmulator.CardSizes(3));
    }

    /// <summary>Section 2.4: with ECDT, 10F has bits 1 and 3 for port 1 and bits 0 and 2 for port 2; each card is writable.</summary>
    [Theory]
    [InlineData(1, 32 * Kilobyte, 0xA)]
    [InlineData(1, 128 * Kilobyte, 0xA)]
    [InlineData(2, 32 * Kilobyte, 0x5)]
    [InlineData(2, 128 * Kilobyte, 0x5)]
    [InlineData(2, 512 * Kilobyte, 0x5)]
    [InlineData(2, Megabyte, 0x5)]
    [InlineData(2, 2 * Megabyte, 0x5)]
    [InlineData(2, 4 * Megabyte, 0x5)]
    public void CardStatusShowsTheCard(int slot, int size, int status)
    {
        var emulator = CreateSwitchedOffEmulator();
        Assert.Equal(0, ReadCardStatus(emulator, isDetecting: true));

        Assert.Null(emulator.InsertCard(slot, null, size));

        Assert.Equal(status, ReadCardStatus(emulator, isDetecting: true));
        Assert.Equal(0, ReadCardStatus(emulator, isDetecting: false));
        Assert.Null(emulator.InsertCard(3 - slot, null, 32 * Kilobyte));
        Assert.Equal(0xF, ReadCardStatus(emulator, isDetecting: true));
        Assert.Null(emulator.RemoveCard(slot));
        Assert.Equal(0xF - status, ReadCardStatus(emulator, isDetecting: true));
    }

    /// <summary>Section 2.4: a change sets SMP once, while ECDT and RUN of TIMER2 are set; the program clears it.</summary>
    [Fact]
    public void ChangeOfASlotSetsSmpOnce()
    {
        var emulator = CreateSwitchedOffEmulator();
        var machine = emulator.Machine;
        machine.WriteRegister(Timer2Control, 1);
        machine.WriteRegister(CardDetect, DetectionOn);

        emulator.InsertCard(1, null, 32 * Kilobyte);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(DetectionOn | Moved, machine.ReadRegister(CardDetect));

        machine.WriteRegister(CardDetect, DetectionOn);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(DetectionOn, machine.ReadRegister(CardDetect));

        emulator.RemoveCard(1);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(DetectionOn | Moved, machine.ReadRegister(CardDetect));
    }

    /// <summary>Section 2.4: without ECDT or without RUN, the detection waits; it sees the change when both are set.</summary>
    [Theory]
    [InlineData(0, DetectionOn)]
    [InlineData(1, 0)]
    public void DetectionWaitsForEcdtAndRun(int run, int detection)
    {
        var emulator = CreateSwitchedOffEmulator();
        var machine = emulator.Machine;
        machine.WriteRegister(Timer2Control, run);
        machine.WriteRegister(CardDetect, detection);

        emulator.InsertCard(2, null, 128 * Kilobyte);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(detection, machine.ReadRegister(CardDetect));

        machine.WriteRegister(Timer2Control, 1);
        machine.WriteRegister(CardDetect, DetectionOn);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(DetectionOn | Moved, machine.ReadRegister(CardDetect));
    }

    /// <summary>
    /// REQ-24, sections 1.4 and 1.5: port 1 shows the bytes of the file, the lower nibble first, and again in a larger
    /// window. It can be written, and the change is in the card.
    /// </summary>
    [Fact]
    public void Port1ShowsItsCardWhereCe2IsConfigured()
    {
        var emulator = CreateSwitchedOffEmulator();
        var content = CreateContent(32 * Kilobyte, seed: 1);
        emulator.InsertCard(1, content, content.Length);
        ConfigurePorts(emulator.Machine);

        Assert.Equal(content[0] & 0xF, emulator.Machine.Read(Port1));
        Assert.Equal(content[0] >> 4, emulator.Machine.Read(Port1 + 1));
        Assert.Equal(content[^1] >> 4, emulator.Machine.Read(Port1 + 0xFFFF));
        // A card of 32 KB repeats in the window of 128 KB.
        Assert.Equal(content[0] & 0xF, emulator.Machine.Read(Port1 + 0x10000));

        emulator.Machine.Write(Port1 + 3, 0xC);
        var card = emulator.ReadCard(1)!;
        Assert.Equal((content[1] & 0xF) | 0xC0, card[1]);
        Assert.Equal(content[2..], card[2..]);
    }

    /// <summary>
    /// Section 1.3: a data read of 7F040 + 2n selects bank n of port 2, 7F000 switches it off. A fetch of code does not
    /// move the latch. Port 2 answers only with DA19 = 0.
    /// </summary>
    [Fact]
    public void BankSwitcherSelectsTheBankOfPort2()
    {
        var emulator = CreateSwitchedOffEmulator();
        var content = CreateContent(512 * Kilobyte, seed: 2);
        emulator.InsertCard(2, content, content.Length);
        var machine = emulator.Machine;
        ConfigurePorts(machine);

        Assert.Equal(0, machine.Read(Port2 + 0x123));
        for (var bank = 0; bank < 4; bank++)
        {
            machine.Read(BankSwitcher + 0x40 + (2 * bank));
            Assert.Equal(0x20 | bank, machine.BankLatch);
            var place = (bank * 128 * Kilobyte) + 0x91;
            Assert.Equal(content[place] >> 4, machine.Read(Port2 + (2 * 0x91) + 1));
        }

        machine.Fetch(BankSwitcher + 0x40);
        Assert.Equal(0x23, machine.BankLatch);

        machine.Write(Port2 + 0x10, 0x7);
        Assert.Equal(0x7, emulator.ReadCard(2)![(3 * 128 * Kilobyte) + 8] & 0xF);

        // Bank 5 of a card with 4 banks repeats bank 1.
        machine.Read(BankSwitcher + 0x40 + (2 * 5));
        Assert.Equal(content[128 * Kilobyte] & 0xF, machine.Read(Port2));

        machine.WriteRegister(LineCount, UpperRomBit);
        Assert.Equal(0xD, machine.Read(Port2));
        machine.WriteRegister(LineCount, 0);

        machine.Read(BankSwitcher);
        Assert.Equal(0, machine.BankLatch);
        Assert.Equal(0, machine.Read(Port2 + 1));
        machine.Write(Port2 + 0x20, 0x9);
        Assert.Equal(content, emulator.ReadCard(2)!.Select((value, i) => i == (3 * 128 * Kilobyte) + 8 ? content[i] : value));
    }

    /// <summary>Own choice, Design Notes: a new card holds zeros. ReadCard gives a copy.</summary>
    [Fact]
    public void NewCardHoldsZerosAndReadGivesACopy()
    {
        var emulator = CreateSwitchedOffEmulator();
        Assert.Null(emulator.ReadCard(1));

        emulator.InsertCard(1, null, 128 * Kilobyte);
        var card = emulator.ReadCard(1)!;
        Assert.Equal(128 * Kilobyte, card.Length);
        Assert.All(card, value => Assert.Equal(0, value));

        card[0] = 5;
        Assert.Equal(0, emulator.ReadCard(1)![0]);
    }

    /// <summary>
    /// REQ-23: only while off (section 5.3, off), not into a used slot, not out of an empty slot; nothing changes after a
    /// refusal. Source: the requirements Only while off and Slot in use of the story; the texts are an own choice.
    /// </summary>
    [Fact]
    public void RefusalsNameTheReasonAndChangeNothing()
    {
        var on = new Hp48gxEmulator(CreateRunning().ToRom());
        on.Advance(TimeSpan.FromMilliseconds(10));
        Assert.False(on.IsSwitchedOff);
        Assert.Equal("Switch the HP 48GX off before you insert a card into slot 1.", on.InsertCard(1, null, 32 * Kilobyte));
        Assert.Equal("Switch the HP 48GX off before you remove the card from slot 2.", on.RemoveCard(2));
        Assert.Equal("Switch the HP 48GX off before you insert a card into slot 2.", on.CheckCardSize(2, 64 * Kilobyte));
        Assert.Null(on.ReadCard(1));

        var off = CreateSwitchedOffEmulator();
        Assert.True(off.IsSwitchedOff);
        Assert.Equal("Slot 2 holds no card.", off.RemoveCard(2));
        var content = CreateContent(32 * Kilobyte, seed: 3);
        off.InsertCard(2, content, content.Length);
        Assert.Equal("Slot 2 already holds a card. Remove it first.", off.InsertCard(2, null, 128 * Kilobyte));
        Assert.Equal("Slot 2 already holds a card. Remove it first.", off.CheckCardSize(2, 64 * Kilobyte));
        Assert.Equal(content, off.ReadCard(2));
    }

    /// <summary>
    /// REQ-24: a size that the slot does not take is refused, and the reason names the allowed sizes. Source: the
    /// requirement Wrong size of the story and the sizes of section 12.6; the text is an own choice.
    /// </summary>
    [Theory]
    [InlineData(1, 64 * Kilobyte, "Slot 1 takes cards of 32 KB or 128 KB, not of 64 KB.")]
    [InlineData(1, 512 * Kilobyte, "Slot 1 takes cards of 32 KB or 128 KB, not of 512 KB.")]
    [InlineData(2, 8 * Megabyte, "Slot 2 takes cards of 32 KB, 128 KB, 512 KB, 1 MB, 2 MB, or 4 MB, not of 8 MB.")]
    [InlineData(2, 1000, "Slot 2 takes cards of 32 KB, 128 KB, 512 KB, 1 MB, 2 MB, or 4 MB, not of 1000 bytes.")]
    [InlineData(2, 0, "Slot 2 takes cards of 32 KB, 128 KB, 512 KB, 1 MB, 2 MB, or 4 MB, not of 0 bytes.")]
    public void WrongSizeNamesTheAllowedSizes(int slot, int size, string reason)
    {
        var emulator = CreateSwitchedOffEmulator();

        Assert.Equal(reason, emulator.InsertCard(slot, size == 0 ? [] : new byte[size], size));
        Assert.Equal(reason, emulator.CheckCardSize(slot, size));
        Assert.Null(emulator.ReadCard(slot));
        Assert.Null(emulator.CheckCardSize(slot, 32 * Kilobyte));
        Assert.NotNull(emulator.CheckCardSize(2, 4L * Megabyte * 1024));
    }

    /// <summary>REQ-25, section 12.4: the cards, their content, the latch, and the seen card bits are kept.</summary>
    [Fact]
    public void CardsAreKeptInTheState()
    {
        var emulator = CreateSwitchedOffEmulator();
        var card1 = CreateContent(128 * Kilobyte, seed: 4);
        var card2 = CreateContent(Megabyte, seed: 5);
        emulator.InsertCard(1, card1, card1.Length);
        emulator.InsertCard(2, card2, card2.Length);
        ConfigurePorts(emulator.Machine);
        emulator.Machine.Read(BankSwitcher + 0x4E);
        emulator.Machine.WriteRegister(Timer2Control, 1);
        emulator.Machine.WriteRegister(CardDetect, DetectionOn);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        var state = emulator.Save();

        var copy = Hp48gxEmulator.Restore(OffRom, state);

        Assert.NotNull(copy);
        Assert.Equal(state, copy.Save());
        Assert.Equal(card1, copy.ReadCard(1));
        Assert.Equal(card2, copy.ReadCard(2));
        Assert.Equal(0x27, copy.Machine.BankLatch);
        Assert.Equal(card2[(7 * 128 * Kilobyte) + 0x40] & 0xF, copy.Machine.Fetch(Port2 + 0x80));

        // The change was seen before the state was taken, so no second SMP comes.
        copy.Machine.WriteRegister(CardDetect, DetectionOn);
        copy.Advance(TimeSpan.FromMilliseconds(10));
        Assert.Equal(DetectionOn, copy.Machine.ReadRegister(CardDetect));
    }

    /// <summary>
    /// REQ-25, section 12.4: a state without cards is version 2 and has the content of version 1 and an empty card part.
    /// A state of version 1 goes on without cards and is saved again as version 2.
    /// </summary>
    [Fact]
    public void StateOfVersion1GoesOnWithoutCards()
    {
        var emulator = CreateSwitchedOffEmulator();
        var state = emulator.Save();
        var (version, content) = StateFrame.Unwrap(OffRom, state)!.Value;
        Assert.Equal(2, version);
        Assert.Equal(2, state[8]);
        Assert.Equal(new byte[EmptyCardPart], content[^EmptyCardPart..]);

        var earlier = StateFrame.Wrap(OffRom, content[..^EmptyCardPart], version: 1);
        var copy = Hp48gxEmulator.Restore(OffRom, earlier);

        Assert.NotNull(copy);
        Assert.Null(copy.ReadCard(1));
        Assert.Null(copy.ReadCard(2));
        Assert.Equal(state, copy.Save());

        // A version-1 frame around a content with cards has bytes left over, and is not usable.
        Assert.Null(Hp48gxEmulator.Restore(OffRom, StateFrame.Wrap(OffRom, content, version: 1)));
    }

    /// <summary>REQ-25 with REQ-14: a damaged state with cards is not usable.</summary>
    [Fact]
    public void DamagedStateWithCardsIsNotUsable()
    {
        var emulator = CreateSwitchedOffEmulator();
        emulator.InsertCard(2, CreateContent(512 * Kilobyte, seed: 6), 512 * Kilobyte);
        var state = emulator.Save();

        foreach (var place in new[] { 8, state.Length - (256 * Kilobyte), state.Length - 40 })
        {
            var changed = (byte[])state.Clone();
            changed[place] ^= 1;
            Assert.Null(Hp48gxEmulator.Restore(OffRom, changed));
        }

        Assert.Null(Hp48gxEmulator.Restore(OffRom, state.AsSpan(0, state.Length - 1)));
    }

    /// <summary>
    /// A program that switches the calculator off at once: OUT = 0, INTOFF, SHUTDN (section 5.3, off). The upper half of
    /// the ROM has a D under port 2.
    /// </summary>
    private static OwnRom CreateSwitchedOff()
    {
        var rom = new OwnRom().At(Port2).Add("D").At(0).Goto(OwnRom.Start).At(OwnRom.Start).Add("20", OwnRom.Reset)
            .LoadC(OwnRom.Registers, 5).Add(OwnRom.Configure)
            .Add(OwnRom.MaskKeys);
        var sleep = rom.Here;
        return rom.Add(OwnRom.Sleep).Goto(sleep).At(OwnRom.Interrupt).Add(OwnRom.ReturnFromInterrupt);
    }

    /// <summary>A program that never sleeps.</summary>
    private static OwnRom CreateRunning() =>
        new OwnRom().Goto(OwnRom.Start).At(OwnRom.Start).Goto(OwnRom.Start);

    private static Hp48gxEmulator CreateSwitchedOffEmulator()
    {
        var emulator = new Hp48gxEmulator(OffRom);
        emulator.Advance(TimeSpan.FromMilliseconds(10));
        return emulator;
    }

    /// <summary>The RAM at 80000, the bank switcher at 7F000, port 1 at C0000, port 2 at 40000 (own choice for the tests).</summary>
    private static void ConfigurePorts(Hp48gxMachine machine)
    {
        foreach (var value in new[] { 0xC0000, 0x80000, 0xFF000, BankSwitcher, 0xC0000, Port1, 0xC0000, Port2 })
        {
            machine.Configure(value);
        }

        Assert.Equal(0, machine.Identify());
    }

    private static int ReadCardStatus(Hp48gxEmulator emulator, bool isDetecting)
    {
        emulator.Machine.WriteRegister(CardDetect, isDetecting ? DetectionOn : 0);
        return emulator.Machine.ReadRegister(CardStatus);
    }

    private static byte[] CreateContent(int size, int seed)
    {
        var content = new byte[size];
        new Random(seed).NextBytes(content);
        return content;
    }
}
