namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-10: the speed, hp48gx-processor.md, Cycles.</summary>
public class SpeedTests
{
    private const int DisplayOn = 8;

    // The time of a quarter cycle in units of the machine.
    private const int UnitsWithDisplay = 7_868, UnitsWithoutDisplay = 7_083;

    private const int LongestInstruction = 200;

    /// <summary>"7,868,000 per second with the display off and 7,083,000 with the display on". TIMER2 does not depend on it.</summary>
    [Theory]
    [InlineData(DisplayOn, DisplayOn, 7_083_000)]
    [InlineData(0, 0, 7_868_000)]
    [InlineData(DisplayOn, 0, (7_083_000 + 7_868_000) / 2)]
    [InlineData(0, DisplayOn, (7_083_000 + 7_868_000) / 2)]
    public void SecondHasTheQuarterCyclesOfTheDisplay(int firstHalf, int secondHalf, int expected)
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x38, 0, 0, 0, 4);
        machine.WriteRegister(0x2F, 1);

        machine.WriteRegister(0, firstHalf);
        machine.Run(0.5);
        machine.WriteRegister(0, secondHalf);
        machine.Run(0.5);

        Assert.InRange(machine.Processor.Time, expected - LongestInstruction, expected + LongestInstruction);
        Assert.Equal(0x4000 - 8192, machine.ReadRegister(0x38, 4));
    }

    /// <summary>Own choice, hp48gx-hardware.md, 12.2: DON counts as it is before the instruction.</summary>
    [Theory]
    [InlineData(DisplayOn, 0, UnitsWithDisplay)]
    [InlineData(0, DisplayOn, UnitsWithoutDisplay)]
    public void InstructionThatSwitchesTheDisplayHasTheSpeedBefore(int before, int after, int units)
    {
        var machine = Machines.Create();
        machine.WriteRegister(0, before);
        machine.Processor.C = (ulong)after;

        // DAT0=C with one nibble: 52 + 2 quarter cycles in the registers.
        Execute(machine, OwnRom.Registers, 1, 5, 0xC, 0);

        Assert.Equal(after, machine.ReadRegister(0));
        Assert.Equal(54 * units, machine.Time);
    }

    /// <summary>
    /// Memory on the GX: "Reading the address 00138 costs 5 more", on top of 54 + 2n in the registers. A read that begins
    /// before it: hp48gx-hardware.md, 12.2.
    /// </summary>
    [Theory]
    [InlineData(0x00138, 1, 56 + 5)]
    [InlineData(0x00139, 1, 56)]
    [InlineData(0x00138, 8, 70 + 5)]
    [InlineData(0x00137, 2, 58 + 5)]
    [InlineData(0x80038, 1, 61)]
    public void ReadOfTheFirstNibbleOfTimer2IsSlow(int address, int nibbles, int expected)
    {
        var machine = Machines.Create();

        // A=DAT0 with this number of nibbles.
        Execute(machine, address, 1, 5, 0xA, nibbles - 1);

        Assert.Equal((long)expected * UnitsWithoutDisplay, machine.Time);
    }

    [Fact]
    public void WriteOfTimer2IsNotSlow()
    {
        var machine = Machines.Create();

        Execute(machine, 0x00138, 1, 5, 0xC, 0);

        Assert.Equal(54L * UnitsWithoutDisplay, machine.Time);
    }

    /// <summary>One long step and many short ones let the same time pass; a long one does not overflow.</summary>
    [Fact]
    public void AdvanceLosesNoTime()
    {
        var rom = new OwnRom().Goto(0).ToRom();
        var once = new Hp48gxEmulator(rom);
        var often = new Hp48gxEmulator(rom);

        once.Advance(TimeSpan.FromSeconds(20));
        for (var i = 0; i < 20_000; i++)
        {
            often.Advance(TimeSpan.FromMilliseconds(1));
        }

        Assert.Equal(once.Save(), often.Save());
    }

    /// <summary>Executes this code in the RAM, with the address in D0.</summary>
    private static void Execute(Hp48gxMachine machine, int address, params int[] code)
    {
        const int place = OwnRom.Ram + 0x1000;
        machine.WriteNibbles(place, code);
        machine.Processor.PC = place;
        machine.Processor.D0 = address;
        machine.Step();
    }
}
