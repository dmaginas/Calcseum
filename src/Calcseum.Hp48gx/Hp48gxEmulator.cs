namespace Calcseum.Hp48gx;

/// <summary>The HP 48GX: runs its original program. It reads no clock and no file: the caller gives the time and keeps the state.</summary>
public sealed class Hp48gxEmulator
{
    private readonly Hp48gxRom _rom;
    private readonly Hp48gxMachine _machine;
    private readonly KeyQueue _keys;
    private readonly ClockSetting _clock;
    private readonly ObjectTransfer _transfer;

    /// <summary>The time that the caller let pass, in units of the machine.</summary>
    private long _targetTime;

    /// <summary>The time that is too short for a unit, in ticks times units of a second.</summary>
    private long _remainder;

    /// <summary>Starts with an empty memory.</summary>
    public Hp48gxEmulator(Hp48gxRom rom)
    {
        _rom = rom;
        _machine = new Hp48gxMachine(rom);
        _keys = new KeyQueue(_machine);
        _clock = new ClockSetting(_machine);
        _transfer = new ObjectTransfer(_machine, _keys, rom.Revision);
    }

    /// <summary>The key goes down. Presses and releases take effect in their order, as fast as the program can follow.</summary>
    public void Press(Hp48gxKey key) => _keys.Press(key);

    public void Release(Hp48gxKey key) => _keys.Release(key);

    /// <summary>Lets this time pass in the calculator.</summary>
    public void Advance(TimeSpan elapsed)
    {
        var (units, remainder) = Int128.DivRem(((Int128)elapsed.Ticks * Hp48gxMachine.UnitsPerSecond) + _remainder, TimeSpan.TicksPerSecond);
        _targetTime += checked((long)units);
        _remainder = (long)remainder;
        while (_machine.Time < _targetTime)
        {
            _keys.Update();
            _clock.Update();
            _transfer.Update();
            _machine.Step();
        }
    }

    /// <summary>
    /// Puts the object of a binary or a text file on level 1 of the stack (hp48gx-objects.md, 3.7), as soon as the program
    /// waits for a key at the stack, and presses ON so that the display shows it. Text is parsed by the ROM, not evaluated.
    /// The transfer is done at once if it is refused. At most one transfer waits; it is not part of the kept state.
    /// </summary>
    public Hp48gxTransfer LoadObject(byte[] file) => _transfer.Load(file);

    /// <summary>Gives the object on level 1 as a binary file, as soon as the program waits for a key at the stack.</summary>
    public Hp48gxTransfer SaveObject() => _transfer.Save();

    /// <summary>Ends a transfer that has not yet changed the memory, with a reason. A started text parse is finished first.</summary>
    public void CancelTransfer() => _transfer.Cancel();

    public Hp48gxPicture ReadPicture() => PictureReader.Read(_machine);

    /// <summary>The time of the machine now, on the same base as <see cref="Hp48gxBeeperChange.Time"/>. It starts at 0, also after <see cref="Restore"/>.</summary>
    public TimeSpan Time => Beeper.ToTimeSpan(_machine.Time);

    /// <summary>
    /// The changes of the beeper since the last call, oldest first. If nobody takes them, only the newest
    /// 65,536 are kept. A restored state reports none of its own.
    /// </summary>
    public IReadOnlyList<Hp48gxBeeperChange> TakeBeeperChanges() => _machine.Beeper.Take();

    /// <summary>
    /// Goes on in a state that <see cref="Save"/> gave. The result is null if the state is damaged or belongs to another ROM.
    /// A state of version 1, from before the cards, goes on with both slots empty.
    /// </summary>
    public static Hp48gxEmulator? Restore(Hp48gxRom rom, ReadOnlySpan<byte> state)
    {
        if (StateFrame.Unwrap(rom, state) is not var (version, content))
        {
            return null;
        }

        var emulator = new Hp48gxEmulator(rom);
        using var reader = new BinaryReader(new MemoryStream(content));
        try
        {
            emulator.Load(reader, hasCards: version >= 2);
        }
        catch (Exception exception) when (exception is EndOfStreamException or InvalidDataException)
        {
            return null;
        }

        return reader.BaseStream.Position == content.Length ? emulator : null;
    }

    /// <summary>The sizes in bytes of the cards that the slot 1 or 2 takes, the smallest first (hp48gx-hardware.md, 1.1).</summary>
    public static IReadOnlyList<int> CardSizes(int slot) => CardSlots.Sizes(slot);

    /// <summary>
    /// Null if a card of this size in bytes can go into slot 1 or 2 now, otherwise the reason, in the order of
    /// <see cref="InsertCard"/>: the calculator is on, the slot holds a card, or the slot does not take the size, and then
    /// the reason names the allowed sizes. A caller can check a file this way before it reads it.
    /// </summary>
    public string? CheckCardSize(int slot, long size)
    {
        var sizes = CardSlots.Sizes(slot);
        if (!_machine.IsSwitchedOff)
        {
            return $"Switch the HP 48GX off before you insert a card into slot {slot}.";
        }

        if (_machine.Cards[slot] is not null)
        {
            return $"Slot {slot} already holds a card. Remove it first.";
        }

        return size <= int.MaxValue && sizes.Contains((int)size)
            ? null
            : $"Slot {slot} takes cards of {CardSlots.FormatSizes(sizes)}, not of {CardSlots.FormatSize(size)}.";
    }

    /// <summary>The program sleeps and looks at no key but ON: the calculator is off.</summary>
    public bool IsSwitchedOff => _machine.IsSwitchedOff;

    /// <summary>
    /// Puts a card into slot 1 or 2. The content is bytes with the lower nibble first, as in a card file, or null for a new
    /// card of zeros. The result is null, or the reason why nothing changed: the calculator is on, the slot holds a card,
    /// or the size does not fit the slot. The program sees the card when it next looks (hp48gx-hardware.md, 2.4).
    /// </summary>
    /// <param name="size">The size of the card in bytes; if <paramref name="content"/> is given, its length.</param>
    public string? InsertCard(int slot, byte[]? content, int size)
    {
        if (CheckCardSize(slot, size) is { } reason)
        {
            return reason;
        }

        if (content is not null && content.Length != size)
        {
            throw new ArgumentException("The content must have the given size.", nameof(content));
        }

        _machine.Cards.Insert(slot, content is null ? new byte[size] : (byte[])content.Clone());
        _machine.UpdateCards();
        return null;
    }

    /// <summary>Takes the card out of slot 1 or 2; its content is gone. The result is null, or the reason why nothing changed.</summary>
    public string? RemoveCard(int slot)
    {
        _ = CardSlots.Sizes(slot);
        if (!_machine.IsSwitchedOff)
        {
            return $"Switch the HP 48GX off before you remove the card from slot {slot}.";
        }

        if (_machine.Cards[slot] is null)
        {
            return $"Slot {slot} holds no card.";
        }

        _machine.Cards.Remove(slot);
        _machine.UpdateCards();
        return null;
    }

    /// <summary>A copy of the card in slot 1 or 2, as bytes with the lower nibble first, or null if the slot is empty.</summary>
    public byte[]? ReadCard(int slot) => _machine.Cards[slot] is { } card ? (byte[])card.Clone() : null;

    /// <summary>The whole state as bytes, without the ROM and without held keys.</summary>
    public byte[] Save()
    {
        using var content = new MemoryStream();
        using var writer = new BinaryWriter(content);
        _machine.Save(writer);
        _clock.Save(writer);
        writer.Write(_targetTime - _machine.Time);
        writer.Write(_remainder);
        _machine.SaveCards(writer);
        writer.Flush();
        return StateFrame.Wrap(_rom, content.ToArray());
    }

    /// <summary>Sets the clock of the calculator, as soon as its program sleeps.</summary>
    public void SetClock(DateTime localTime) => _clock.Set(localTime);

    /// <summary>Adds time to the clock that the calculator missed. It can be negative.</summary>
    public void AddTime(TimeSpan missed) => _clock.Add(missed);

    /// <summary>The machine, for the tests that read its memory.</summary>
    internal Hp48gxMachine Machine => _machine;

    private void Load(BinaryReader reader, bool hasCards)
    {
        _machine.Load(reader);
        _clock.Load(reader);
        _targetTime = reader.ReadInt64();
        _remainder = reader.ReadInt64();
        if (hasCards)
        {
            _machine.LoadCards(reader);
        }

        // If a key was down, the program has to see that it is not any more, before the next one goes down.
        _keys.WaitAfterRelease();
    }
}
