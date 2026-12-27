using System.Globalization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-03: the registers, hp48gx-hardware.md, section 2 with 2.1 to 2.5, 3.4, and 12.2.</summary>
public class HardwareRegistersTests
{
    /// <summary>Each line: first and last register, the value after a reset, and what F leaves.</summary>
    private const string Table = """
        100 102 0 F
        103 103 0 E
        104 107 0 F
        108 108 0 0
        109 109 1 F
        10A 10A 0 0
        10B 10C 0 F
        10D 10D 0 7
        10E 10E 0 F
        10F 10F 0 0
        110 110 0 F
        111 111 8 8
        112 112 0 0
        113 119 0 0
        11A 11A 0 6
        11B 11B 0 F
        11C 11C 0 C
        11D 11D 0 1
        11E 11F 0 F
        120 127 0 F
        128 128 F F
        129 129 3 F
        12A 12D 0 F
        12E 12F 0 7
        130 13F 0 F
        """;

    public static TheoryData<int, int, int> Registers()
    {
        var data = new TheoryData<int, int, int>();
        foreach (var line in Table.Split('\n'))
        {
            var values = line.Split(' ').Select(text => int.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToArray();
            for (var address = values[0]; address <= values[1]; address++)
            {
                data.Add(address, values[2], values[3]);
            }
        }

        return data;
    }

    [Fact]
    public void TableNamesAll64Registers() => Assert.Equal(64, Registers().Count);

    [Theory]
    [MemberData(nameof(Registers))]
    public void RegisterHasItsStartValueAndKeepsItsBits(int address, int start, int written)
    {
        var registers = new HardwareRegisters();

        Assert.Equal(start, registers.Read(address - 0x100));
        registers.Write(address - 0x100, 0xF);
        Assert.Equal(written, registers.Read(address - 0x100));
    }

    /// <summary>Section 2.5: SON = 0 clears 112 and the rest of 110.</summary>
    [Fact]
    public void SerialPortIsClearedWhenItIsSwitchedOff()
    {
        var registers = new HardwareRegisters();
        registers.Write(0x10, 0xF);
        registers.Write(0x12, 0xF);
        Assert.Equal(0xC, registers.Read(0x12));

        registers.Write(0x10, 0x7);
        Assert.Equal((0, 0), (registers.Read(0x10), registers.Read(0x12)));
    }

    /// <summary>Sections 2.5 and 12.2: a program that sends must not wait for ever.</summary>
    [Theory]
    [InlineData(0x10, 0xC, 0x18, 2)]
    [InlineData(0x1C, 0x4, 0x19, 5)]
    public void EmptySendBufferRequestsAnInterrupt(int control, int value, int request, int bits)
    {
        var registers = new HardwareRegisters();
        registers.Write(control, value);

        Assert.True(registers.IsNint2Active(isAsleep: true));
        Assert.Equal(bits, registers.Read(request));
        registers.Write(control, 0);
        Assert.False(registers.IsNint2Active(isAsleep: false));
        Assert.Equal(0, registers.Read(request));
    }

    /// <summary>Section 2, 118 and 119.</summary>
    [Fact]
    public void ServiceRequestsShowTimerKeyAndSoftwareInterrupt()
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x37, 8);
        machine.WriteRegister(0x2E, 2);
        Assert.Equal((4, 4), (machine.ReadRegister(0x18), machine.ReadRegister(0x19)));

        machine.WriteRegister(0x2E, 0);
        machine.WriteRegister(0x0E, 1);
        Assert.Equal((0, 2), (machine.ReadRegister(0x18), machine.ReadRegister(0x19)));

        machine.WriteRegister(0x0E, 0);
        machine.Keys.Set(Hp48gxKey.A, true);
        machine.Step();
        Assert.Equal(0, machine.ReadRegister(0x19));
        machine.Processor.Out = 0x002;
        machine.Step();
        Assert.Equal(8, machine.ReadRegister(0x19));
    }

    /// <summary>Section 2.1. The signs of the table, in its order.</summary>
    [Theory]
    [InlineData(0x0B, 1, Hp48gxAnnunciators.LeftShift)]
    [InlineData(0x0B, 2, Hp48gxAnnunciators.RightShift)]
    [InlineData(0x0B, 4, Hp48gxAnnunciators.Alpha)]
    [InlineData(0x0B, 8, Hp48gxAnnunciators.Alert)]
    [InlineData(0x0C, 1, Hp48gxAnnunciators.Busy)]
    [InlineData(0x0C, 2, Hp48gxAnnunciators.Transmitting)]
    [InlineData(0x0C, 4, Hp48gxAnnunciators.None)]
    public void AnnunciatorNeedsItsBitAndBothSwitches(int offset, int bit, Hp48gxAnnunciators expected)
    {
        const int annunciatorsOn = 8;
        var machine = Machines.Create();
        machine.WriteRegister(0x0C, annunciatorsOn);
        machine.WriteRegister(offset, bit | (offset == 0x0C ? annunciatorsOn : 0));
        machine.WriteRegister(0x2F, 1);
        Assert.Equal(expected, PictureReader.Read(machine).Annunciators);

        machine.WriteRegister(0x2F, 0);
        Assert.Equal(Hp48gxAnnunciators.None, PictureReader.Read(machine).Annunciators);

        machine.WriteRegister(0x2F, 1);
        machine.WriteRegister(0x0C, offset == 0x0C ? bit : 0);
        Assert.Equal(Hp48gxAnnunciators.None, PictureReader.Read(machine).Annunciators);
    }

    /// <summary>Section 2.2: the check values of source C.</summary>
    [Theory]
    [InlineData("A", 0x538D)]
    [InlineData("Preston Brown", 0xF577)]
    public void CrcOfATextIsRight(string text, int expected)
    {
        var machine = Machines.Create();
        var nibbles = text.SelectMany(letter => new[] { letter & 0xF, letter >> 4 }).ToArray();
        machine.WriteNibbles(0x80000, nibbles);
        machine.WriteRegister(0x04, 0, 0, 0, 0);

        for (var i = 0; i < nibbles.Length; i++)
        {
            machine.Read(0x80000 + i);
        }

        Assert.Equal(expected, machine.ReadRegister(0x04, 4));
    }

    /// <summary>Section 2.2: neither instructions nor registers count. The program runs in the RAM.</summary>
    [Fact]
    public void CrcCountsOnlyData()
    {
        var machine = Machines.Create();
        // D0=(5) 00100, C=DAT0 B, D0=(5) 80100, C=DAT0 B, with the letter A at 80100.
        machine.WriteNibbles(0x80000, 1, 0xB, 0, 0, 1, 0, 0, 1, 4, 0xE, 1, 0xB, 0, 0, 1, 0, 8, 1, 4, 0xE);
        machine.WriteNibbles(0x80100, 1, 4);
        machine.WriteRegister(0x00, 5, 5);
        machine.Processor.PC = 0x80000;

        machine.Step();
        machine.Step();
        machine.Step();
        Assert.Equal(0, machine.ReadRegister(0x04, 4));
        machine.Step();
        Assert.Equal(0x538D, machine.ReadRegister(0x04, 4));
    }

    /// <summary>Section 3.4: 64 rows in 1/64 s, counted down. DA19 and M32 stay.</summary>
    [Fact]
    public void LineCounterFollowsTheRefresh()
    {
        var registers = new HardwareRegisters();
        registers.Write(0x29, 0x8);
        var lines = new List<int>();
        for (var i = 0; i < 65; i++)
        {
            Assert.Equal(8, registers.Read(0x29) & 0xC);
            lines.Add(registers.Read(0x28) | ((registers.Read(0x29) & 3) << 4));
            registers.CountDown(HardwareRegisters.StepsPerSecond / 4096);
        }

        Assert.Equal([.. Enumerable.Range(0, 64).Reverse(), 63], lines);
    }
}
