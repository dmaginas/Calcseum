using System.Security.Cryptography;
using Calcseum.Saturn;

namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-13, REQ-14, INV-1: the state as bytes, hp48gx-hardware.md, section 12.4.</summary>
public class StateTests
{
    private const int HashSize = SHA256.HashSizeInBytes;

    /// <summary>Behind the mark of 8 bytes.</summary>
    private const int VersionPlace = 8;

    private const int CounterPlace = 0x100;

    private static readonly Hp48gxRom Rom = CreateCounter().ToRom();

    [Fact]
    public void CopyGoesOnLikeTheOriginal()
    {
        for (var moment = 1; moment <= 20; moment++)
        {
            var original = new Hp48gxEmulator(Rom);
            // Not a whole number of units, so that a rest stays.
            original.Advance(TimeSpan.FromTicks(moment * 171_717));
            var state = original.Save();

            var copy = Restore(state);
            Assert.Equal(state, copy.Save());

            original.Advance(TimeSpan.FromSeconds(1));
            copy.Advance(TimeSpan.FromSeconds(1));
            var later = original.Save();
            Assert.NotEqual(state, later);
            Assert.Equal(later, copy.Save());
        }
    }

    [Theory]
    [InlineData("awake")]
    [InlineData("asleep")]
    [InlineData("just woken")]
    [InlineData("in an interrupt")]
    [InlineData("half configured")]
    public void CopyOfASpecialMomentGoesOnLikeTheOriginal(string moment)
    {
        var original = new Hp48gxMachine(Rom);
        var wasAsleep = false;
        for (var steps = 0; !IsReached(); steps++)
        {
            Assert.True(steps < 1_000_000, "The moment does not come.");
            wasAsleep = original.Processor.IsAsleep;
            original.Step();
        }

        var start = original.Time;
        var copy = Copy(original);
        for (var i = 0; i < 200_000; i++)
        {
            original.Step();
            copy.Step();
        }

        Assert.Equal(original.Time - start, copy.Time);
        Assert.Equal(Save(original), Save(copy));

        bool IsReached() => moment switch
        {
            "awake" => original.Ram[CounterPlace] == 2 && !original.Processor.IsAsleep,
            "asleep" => original.Processor.IsAsleep,
            "just woken" => wasAsleep && !original.Processor.IsAsleep,
            "in an interrupt" => original.Processor.IsInInterrupt,
            // The RAM has its size and waits for its address (section 1.5).
            _ => (original.Identify() & 0xFF) == 0xF4,
        };
    }

    /// <summary>Finds a value of the processor that is forgotten, also a new one.</summary>
    [Fact]
    public void AllValuesOfTheProcessorAreKept()
    {
        var original = new Hp48gxMachine(Rom);
        var properties = typeof(SaturnProcessor).GetProperties().Where(property => property.CanWrite).ToArray();
        var number = 1;
        foreach (var property in properties)
        {
            number++;
            property.SetValue(original.Processor, property.GetValue(original.Processor) switch
            {
                bool value => !value,
                int => number % 15,
                long => (long)number,
                ulong => ulong.MaxValue - (ulong)number,
                ulong[] values => values.Select((_, i) => ulong.MaxValue - (ulong)(number * (i + 2))).ToArray(),
                int[] values => values.Select((_, i) => 0xF0000 + (number * (i + 1))).ToArray(),
                KeyInterruptState => KeyInterruptState.Served,
                var value => throw new InvalidOperationException($"{property.Name} has the unknown type {value?.GetType()}."),
            });
        }

        var copy = Copy(original);

        // The time of the processor counts only as a difference.
        Assert.All(
            properties.Where(property => property.Name != nameof(SaturnProcessor.Time)),
            property => Assert.Equal(property.GetValue(original.Processor), property.GetValue(copy.Processor)));
    }

    /// <summary>A change of the clock that still waits is not lost.</summary>
    [Fact]
    public void WaitingTimeIsKept()
    {
        var original = new Hp48gxEmulator(Rom);
        var plain = original.Save();
        original.SetClock(new DateTime(2026, 12, 27));
        original.AddTime(TimeSpan.FromMilliseconds(1.23));
        var state = original.Save();

        Assert.NotEqual(plain, state);
        Assert.Equal(state, Restore(state).Save());
    }

    [Fact]
    public void StateHasNoHeldOrWaitingKey()
    {
        // This program shows the keys: OUT bit 2 and IN bit 2 are the key 5 (section 4.1).
        var rom = Hp48gxRomFile.Parse(OwnRom.Create()).Rom!;
        var original = new Hp48gxEmulator(rom);
        original.Advance(TimeSpan.FromSeconds(0.1));
        var before = original.Save();

        original.Press(Hp48gxKey.Digit5);
        original.Press(Hp48gxKey.On);
        Assert.Equal(before, original.Save());

        original.Advance(TimeSpan.FromSeconds(0.1));
        Assert.True(original.ReadPicture()[2, 2]);
        var copy = Hp48gxEmulator.Restore(rom, original.Save())!;
        copy.Advance(TimeSpan.FromSeconds(0.1));
        Assert.False(copy.ReadPicture()[2, 2]);
        Assert.False(copy.ReadPicture()[15, 9]);

        copy.Press(Hp48gxKey.Digit5);
        copy.Advance(TimeSpan.FromSeconds(0.1));
        Assert.True(copy.ReadPicture()[2, 2]);

        // The first key waits 70 ms, because the program has not seen the release yet.
        var next = Hp48gxEmulator.Restore(rom, original.Save())!;
        next.Press(Hp48gxKey.Digit5);
        next.Advance(TimeSpan.FromMilliseconds(65));
        Assert.False(next.ReadPicture()[2, 2]);
        next.Advance(TimeSpan.FromMilliseconds(15));
        Assert.True(next.ReadPicture()[2, 2]);
    }

    /// <summary>
    /// The processor does not note a key that goes down while the interrupt of a timer is in service. The first key after
    /// the return waits 70 ms all the same.
    /// </summary>
    [Fact]
    public void FirstKeyWaitsAlsoAfterOnInAnInterrupt()
    {
        // TIMER1 interrupts once. The routine never ends and shows IN in the first row, with ON at pixel 15.
        var program = OwnRom.CreateWithDisplay().Store(0x0012F, 1).Store(0x00137, 0).Store(0x0012E, 2);
        program.Goto(program.Here).At(OwnRom.Interrupt).PointTo(OwnRom.Ram);
        var round = program.Here;
        var rom = program.Add(OwnRom.ReadInputToC, "15C3").Goto(round).ToRom();
        var original = new Hp48gxEmulator(rom);
        original.Advance(TimeSpan.FromSeconds(0.2));
        original.Press(Hp48gxKey.On);
        original.Advance(TimeSpan.FromSeconds(0.1));
        Assert.True(original.ReadPicture()[15, 0]);

        var copy = Hp48gxEmulator.Restore(rom, original.Save())!;
        copy.Press(Hp48gxKey.On);
        copy.Advance(TimeSpan.FromMilliseconds(65));
        Assert.False(copy.ReadPicture()[15, 0]);
        copy.Advance(TimeSpan.FromMilliseconds(15));
        Assert.True(copy.ReadPicture()[15, 0]);
    }

    [Fact]
    public void DamagedStateIsNotUsable()
    {
        var state = new Hp48gxEmulator(Rom).Save();

        Assert.Null(Hp48gxEmulator.Restore(Rom, []));
        Assert.Null(Hp48gxEmulator.Restore(Rom, new byte[state.Length]));
        Assert.Null(Hp48gxEmulator.Restore(Rom, [.. state, 0]));
        foreach (var length in new[] { 1, HashSize, 2 * HashSize, state.Length / 2, state.Length - 1 })
        {
            Assert.Null(Hp48gxEmulator.Restore(Rom, state.AsSpan(0, length)));
        }

        foreach (var place in new[] { 0, VersionPlace, VersionPlace + 1, 100, state.Length / 2, state.Length - HashSize - 1, state.Length - 1 })
        {
            var changed = (byte[])state.Clone();
            changed[place] ^= 1;
            Assert.Null(Hp48gxEmulator.Restore(Rom, changed));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(VersionPlace)]
    public void StateWithAnotherMarkOrVersionIsNotUsable(int place)
    {
        var state = new Hp48gxEmulator(Rom).Save();
        state[place]++;
        SHA256.HashData(state.AsSpan(0, state.Length - HashSize), state.AsSpan(state.Length - HashSize));

        Assert.Null(Hp48gxEmulator.Restore(Rom, state));
    }

    [Fact]
    public void StateOfAnotherRomIsNotUsable()
    {
        var other = Hp48gxRomFile.Parse(CreateCounter().ToFile('Y')).Rom!;

        Assert.Null(Hp48gxEmulator.Restore(other, new Hp48gxEmulator(Rom).Save()));
    }

    /// <summary>INV-1: no 64 successive nibbles of the ROM, apart from runs of one value. The ROM has different nibbles everywhere.</summary>
    [Fact]
    public void StateHoldsNoPartOfTheRom()
    {
        const int length = 64;
        var filled = new OwnRom();
        var random = new Random(48);
        while (filled.Here < Hp48gxRom.Size)
        {
            filled.Add(random.Next(16).ToString("X"));
        }

        var file = filled.At(0).Goto(0).ToFile();
        var emulator = new Hp48gxEmulator(Hp48gxRomFile.Parse(file).Rom!);
        emulator.Advance(TimeSpan.FromSeconds(0.1));

        var parts = new HashSet<string>();
        var rom = Convert.ToHexString([.. file.Select(SwapNibbles)]);
        for (var start = 0; start <= rom.Length - length; start++)
        {
            parts.Add(rom.Substring(start, length));
        }

        var state = Convert.ToHexString([.. emulator.Save().Select(SwapNibbles)]);
        for (var start = 0; start <= state.Length - length; start++)
        {
            var part = state.Substring(start, length);
            Assert.False(part.Distinct().Count() > 1 && parts.Contains(part), $"The nibbles from {start} are in the ROM.");
        }
    }

    private static byte SwapNibbles(byte value) => (byte)((value << 4) | (value >> 4));

    private static Hp48gxEmulator Restore(byte[] state)
    {
        var emulator = Hp48gxEmulator.Restore(Rom, state);
        Assert.NotNull(emulator);
        return emulator;
    }

    private static byte[] Save(Hp48gxMachine machine)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        machine.Save(writer);
        writer.Flush();
        return stream.ToArray();
    }

    private static Hp48gxMachine Copy(Hp48gxMachine machine)
    {
        var copy = new Hp48gxMachine(Rom);
        using var reader = new BinaryReader(new MemoryStream(Save(machine)));
        copy.Load(reader);
        return copy;
    }

    /// <summary>
    /// A program that counts in the RAM, works for a while, and sleeps until TIMER1 wakes it and interrupts, again and again.
    /// </summary>
    private static OwnRom CreateCounter()
    {
        var rom = OwnRom.CreateWithDisplay().Store(0x0012F, 1);
        var round = rom.Here;
        // C=DAT0 A, C=C+1 A, DAT0=C A; then C counts down.
        rom.PointTo(OwnRom.Ram + CounterPlace).Add("146", "E6", OwnRom.WriteAddressField).LoadC(5000, 5);
        var wait = rom.Here;
        return rom
            // C=C-1 A, and GONC back.
            .Add("CE").GotoIf("5", wait)
            // One step of TIMER1, WKE, and INT.
            .Store(0x00137, 0).Store(0x0012E, 6).Add(OwnRom.Sleep)
            .Goto(round)
            .At(OwnRom.Interrupt).Store(0x0012E, 0).Add(OwnRom.ReturnFromInterrupt);
    }
}
