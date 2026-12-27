namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// REQ-21: the changes of the beeper, bit 11 of OUT (hp48gx-hardware.md, 4.2). The tests with the original program read
/// <c>roms/gxrom-k</c> and are skipped without it.
/// </summary>
public class BeeperTests
{
    /// <summary>The tolerance of the story, an own choice.</summary>
    private const double Tolerance = 0.02;

    private const int Beeper = 0x800;
    private const string SetShortOutput = "800";

    /// <summary>hp48gx-hardware.md, 4.2: OUT=C sets all 12 bits, OUT=CS only bits 0–3. A write of the same level is no change.</summary>
    [Fact]
    public void ReportsEachChangeOfBit11WithTheTimeOfItsInstruction()
    {
        var rom = new OwnRom().Goto(OwnRom.Start).At(OwnRom.Start);
        var changes = new List<(int Address, bool IsOn)>();
        void Output(int value, bool? change, string code = OwnRom.SetOutput)
        {
            rom.LoadC(value, 3);
            if (change is { } isOn)
            {
                changes.Add((rom.Here, isOn));
            }

            rom.Add(code);
        }

        Output(Beeper, true);
        Output(Beeper | 0x00F, null);
        Output(0x005, null, SetShortOutput);
        Output(0x1FF, false);
        Output(0x1FF, null);
        Output(Beeper | 0x1FF, true);
        var end = rom.Here;
        rom.Goto(end);
        var emulator = new Hp48gxEmulator(rom.ToRom());

        var times = new Dictionary<int, long>();
        while (emulator.Machine.Processor.PC != end)
        {
            times[emulator.Machine.Processor.PC] = emulator.Machine.Time;
            emulator.Machine.Step();
        }

        Assert.Equal(changes.Select(change => new Hp48gxBeeperChange(ToTimeSpan(times[change.Address]), change.IsOn)), emulator.TakeBeeperChanges());
        Assert.Equal(ToTimeSpan(emulator.Machine.Time), emulator.Time);
        Assert.Empty(emulator.TakeBeeperChanges());
    }

    /// <summary>Own choice: nobody takes the changes, so only the newest are kept.</summary>
    [Fact]
    public void KeepsOnlyTheNewestChanges()
    {
        var rom = new OwnRom().Goto(OwnRom.Start).At(OwnRom.Start);
        var loop = rom.Here;
        rom.LoadC(Beeper, 3).Add(OwnRom.SetOutput).LoadC(0, 3).Add(OwnRom.SetOutput).Goto(loop);
        var emulator = new Hp48gxEmulator(rom.ToRom());

        emulator.Advance(TimeSpan.FromSeconds(3));

        var changes = emulator.TakeBeeperChanges();
        Assert.Equal(65_536, changes.Count);
        Assert.InRange(emulator.Time - changes[^1].Time, TimeSpan.Zero, TimeSpan.FromMilliseconds(0.1));
        Assert.True(changes[0].Time > TimeSpan.FromSeconds(1));
        Assert.All(changes.Zip(changes.Skip(1)), pair => Assert.NotEqual(pair.First.IsOn, pair.Second.IsOn));
    }

    /// <summary>Own choice: the changes are not part of the kept state, and a restored state is no change.</summary>
    [Fact]
    public void RestoredStateReportsNoChange()
    {
        var rom = new OwnRom().Goto(OwnRom.Start).At(OwnRom.Start);
        var loop = rom.Here;
        rom.LoadC(Beeper, 3).Add(OwnRom.SetOutput).Goto(loop);
        var file = rom.ToRom();
        var emulator = new Hp48gxEmulator(file);
        emulator.Advance(TimeSpan.FromMilliseconds(10));

        var restored = Hp48gxEmulator.Restore(file, emulator.Save());
        Assert.NotNull(restored);
        restored.Advance(TimeSpan.FromMilliseconds(10));

        Assert.Single(emulator.TakeBeeperChanges());
        Assert.Empty(restored.TakeBeeperChanges());
    }

    /// <summary>
    /// The AUR, entry BEEP: frequency in hertz and duration in seconds. Measured on revision K in hp48gx-hardware.md, 4.2;
    /// the tolerance is the story's own choice.
    /// </summary>
    [Fact]
    public void BeepPlays440HertzForOneSecond()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Emulator.TakeBeeperChanges();

        program.Press("440 SPC 1 SPC α α B E E P ENTER");

        var changes = program.Emulator.TakeBeeperChanges();
        Assert.InRange((changes[^1].Time - changes[0].Time).TotalSeconds, 1 - Tolerance, 1 + Tolerance);
        AssertHalfPeriods(changes, 1 / (2 * 440.0));
    }

    /// <summary>
    /// hp48gx-behaviour.md, C42: <c>1 ENTER +</c> beeps with the message, and flag −56 set turns the error beep off
    /// (UG D-5). The tone is the one measured on revision K in hp48gx-hardware.md, 4.2.
    /// </summary>
    [Fact]
    public void ErrorBeepsUntilFlag56IsSet()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Emulator.TakeBeeperChanges();

        program.Press("1 ENTER +");
        var changes = program.Emulator.TakeBeeperChanges();
        Assert.True(program.Read().Shows("Too Few Arguments"));
        Assert.InRange((changes[^1].Time - changes[0].Time).TotalSeconds, 0.07 * (1 - Tolerance), 0.075 * (1 + Tolerance));
        AssertHalfPeriods(changes, 0.0003545);

        program.Press("ON LS(DEL) 56 +/- SPC α α S F ENTER");
        program.Emulator.TakeBeeperChanges();
        program.Press("1 ENTER +");
        Assert.True(program.Read().Shows("Too Few Arguments"));
        Assert.Empty(program.Emulator.TakeBeeperChanges());
    }

    private static void AssertHalfPeriods(IReadOnlyList<Hp48gxBeeperChange> changes, double seconds)
    {
        Assert.True(changes.Count > 2);
        Assert.All(
            changes.Zip(changes.Skip(1), (first, second) => (second.Time - first.Time).TotalSeconds),
            half => Assert.InRange(half, seconds * (1 - Tolerance), seconds * (1 + Tolerance)));
    }

    private static TimeSpan ToTimeSpan(long units) =>
        TimeSpan.FromTicks((long)((Int128)units * TimeSpan.TicksPerSecond / Hp48gxMachine.UnitsPerSecond));
}
