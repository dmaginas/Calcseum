namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-03: the controllers, hp48gx-hardware.md, sections 1.1 to 1.6, 7, and 12.2.</summary>
public class MemoryMapTests
{
    private const int UpperRomBit = 8;

    /// <summary>Section 1.5, the table of C=ID, from one CONFIG to the next.</summary>
    [Fact]
    public void ConfigurationGoesThroughTheChainAndIdentifiesTheNextValue()
    {
        var machine = CreateMachine();
        var values = new[] { 0x00100, 0xC0000, 0x80000, 0xFF000, 0x7F000, 0xFE000, 0x7E000, 0xFD000, 0x7C000 };
        var identities = new List<int> { machine.Identify() };

        foreach (var value in values)
        {
            machine.Configure(value);
            identities.Add(machine.Identify());
        }

        Assert.Equal([0x00019, 0x00003, 0x000F4, 0x00005, 0x000F6, 0x00007, 0x000F8, 0x00001, 0x000F2, 0x00000], identities);
    }

    /// <summary>Section 1.5: after UNCNFG the old values are still there.</summary>
    [Fact]
    public void UnconfiguredDeviceCanBeRestoredWithItsIdentity()
    {
        var machine = CreateMachine();
        machine.Configure(0x00123);
        machine.Configure(0xC0FFF);
        machine.Configure(0x81234);
        machine.Write(0x80005, 7);

        machine.Unconfigure(0x9FFFF);

        Assert.Equal(0xC0003, machine.Identify());
        Assert.Equal(0, machine.Read(0x80005));
        machine.Configure(0xC0000);
        Assert.Equal(0x800F4, machine.Identify());
        machine.Configure(0x80000);
        Assert.Equal(7, machine.Read(0x80005));

        machine.Unconfigure(0x0013F);
        Assert.Equal(0x00119, machine.Identify());
    }

    [Fact]
    public void ConfigurationHasNoEffectIfAllAreConfigured()
    {
        var machine = CreateMachine();
        ConfigureAll(machine, port2: 0xC0000);
        machine.Write(0x80000, 5);

        machine.Configure(0xC0000);
        machine.Configure(0x40000);

        Assert.Equal(0, machine.Identify());
        Assert.Equal(5, machine.Read(0x80000));
    }

    /// <summary>Section 1.5: a half-configured device does not answer, and the chain does not go on behind it.</summary>
    [Fact]
    public void HalfConfiguredDeviceDoesNotAnswer()
    {
        var machine = CreateMachine(rom => rom.At(0x80000).Add("9"));
        machine.Configure(0x00100);
        machine.WriteNibbles(0x00129, UpperRomBit);
        machine.Configure(0xC0000);

        machine.Write(0x80000, 5);
        machine.Unconfigure(0x80000);

        Assert.Equal(9, machine.Read(0x80000));
        Assert.Equal(0x000F4, machine.Identify());
    }

    /// <summary>Section 1.5, RESET: only the ROM stays. RAM and registers keep their contents.</summary>
    [Fact]
    public void ResetLeavesOnlyTheRom()
    {
        var machine = CreateMachine();
        ConfigureAll(machine, port2: 0x7E000);
        machine.Write(0x80000, 5);
        machine.Write(0x0011E, 3);

        machine.Reset();

        // The ROM, which has zeros there, not the register.
        Assert.Equal(0, machine.Read(0x0011E));
        Assert.Equal(0x00119, machine.Identify());
        machine.Configure(0x00200);
        Assert.Equal(3, machine.Read(0x0021E));
        machine.Configure(0xC0000);
        machine.Configure(0x80000);
        Assert.Equal(5, machine.Read(0x80000));
    }

    /// <summary>Section 1.4, priority: registers, RAM, port 1, bank switcher, port 2, ROM. All windows cover 7F000 here.</summary>
    [Fact]
    public void UnconfigureRemovesTheDeviceWithTheHighestPriority()
    {
        var machine = CreateMachine(rom => rom.At(0x7F000).Add("4"));
        foreach (var value in new[] { 0x7F000, 0xC0000, 0x40000, 0xFF000, 0x7F000, 0xFF000, 0x7F000, 0xFF000, 0x7F000 })
        {
            machine.Configure(value);
        }

        AssertNextIs(0x7F019, 0x00100);
        AssertNextIs(0xC0003, 0xC0000, 0x80000);
        AssertNextIs(0xFF007, 0xFF000, 0x7E000);
        AssertNextIs(0xFF005, 0xFF000, 0x7D000);
        AssertNextIs(0xFF001, 0xFF000, 0x7C000);
        Assert.Equal(4, machine.Read(0x7F000));

        void AssertNextIs(int identity, params int[] newPlace)
        {
            machine.Unconfigure(0x7F000);
            Assert.Equal(identity, machine.Identify());
            Array.ForEach(newPlace, machine.Configure);
        }
    }

    /// <summary>Section 1.5: the chip sees the low address bits, so a small window shows the part that the address selects.</summary>
    [Fact]
    public void WindowOfTheRamShowsThePartThatTheAddressSelects()
    {
        var machine = CreateMachine(rom => rom.At(0x41000).Add("6"));
        machine.Configure(0x00100);
        machine.Configure(0xC0000);
        machine.Configure(0x80000);
        machine.Write(0x83000, 5);

        machine.Unconfigure(0x80000);
        machine.Configure(0xFF000);
        machine.Configure(0x43000);

        Assert.Equal(5, machine.Read(0x43000));
        Assert.Equal(6, machine.Read(0x41000));
    }

    /// <summary>Section 1.2.</summary>
    [Fact]
    public void Da19ShowsTheUpperHalfOfTheRom()
    {
        var machine = CreateMachine(rom => rom.At(0x54321).Add("3").At(0xD4321).Add("7"));
        machine.Configure(0x00100);

        Assert.Equal((3, 3), (machine.Read(0x54321), machine.Read(0xD4321)));
        machine.Write(0x00129, UpperRomBit);
        Assert.Equal((3, 7), (machine.Read(0x54321), machine.Read(0xD4321)));
    }

    /// <summary>Sections 1.6, 7, and 12.2: a window without a chip reads as 0. The one of port 2 depends on DA19.</summary>
    [Fact]
    public void EmptyWindowsHideTheRomAndReadAsZero()
    {
        var machine = CreateMachine(rom => rom.At(0x7D000).Add("1").At(0x7E000).Add("2").At(0x7F000).Add("3"));
        ConfigureAll(machine, port2: 0x7D000);
        machine.Write(0x7D000, 9);
        machine.Write(0x7E000, 9);
        machine.Write(0x7F000, 9);

        Assert.Equal((0, 0, 0), (machine.Read(0x7D000), machine.Read(0x7E000), machine.Read(0x7F000)));
        machine.Write(0x00129, UpperRomBit);
        Assert.Equal((1, 0, 0), (machine.Read(0x7D000), machine.Read(0x7E000), machine.Read(0x7F000)));
    }

    [Fact]
    public void RomIgnoresWrites()
    {
        var machine = CreateMachine(rom => rom.At(0x54321).Add("3"));

        machine.Write(0x54321, 9);

        Assert.Equal(3, machine.Read(0x54321));
    }

    /// <summary>Section 1.5: the base of the registers has steps of 40 (hexadecimal), and they win against the RAM.</summary>
    [Fact]
    public void RegistersAnswerOnlyInTheir64Nibbles()
    {
        var machine = CreateMachine();
        machine.Configure(0x8017F);
        machine.Configure(0xC0000);
        machine.Configure(0x80000);

        machine.Write(0x8013F, 1);
        machine.Write(0x8015E, 2);
        machine.Write(0x80180, 3);

        Assert.Equal([false, true, true, false], new[] { 0x8013F, 0x80140, 0x8017F, 0x80180 }.Select(machine.IsRegisterMemory));
        machine.Unconfigure(0x80140);
        Assert.Equal((1, 0, 3), (machine.Read(0x8013F), machine.Read(0x8015E), machine.Read(0x80180)));
    }

    private static Hp48gxMachine CreateMachine(Action<OwnRom>? add = null)
    {
        var rom = new OwnRom();
        add?.Invoke(rom);
        return new Hp48gxMachine(rom.ToRom());
    }

    /// <summary>The places after the start of the original program: registers, RAM, bank switcher, and both ports.</summary>
    private static void ConfigureAll(Hp48gxMachine machine, int port2)
    {
        foreach (var value in new[] { 0x00100, 0xC0000, 0x80000, 0xFF000, 0x7F000, 0xFF000, 0x7E000, 0xFF000, port2 })
        {
            machine.Configure(value);
        }
    }
}
