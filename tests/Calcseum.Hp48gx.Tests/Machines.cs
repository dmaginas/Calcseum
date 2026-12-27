namespace Calcseum.Hp48gx.Tests;

/// <summary>Machines whose devices stand where the original program puts them.</summary>
internal static class Machines
{
    /// <summary>The registers at 00100 and the RAM at 80000. The ROM contains a loop at 00000, the interrupt address, and 00200.</summary>
    public static Hp48gxMachine Create()
    {
        var rom = new OwnRom().Goto(0).At(OwnRom.Interrupt).Goto(OwnRom.Interrupt).At(OwnRom.Start).Goto(OwnRom.Start);
        var machine = new Hp48gxMachine(rom.ToRom());
        machine.Configure(OwnRom.Registers);
        machine.Configure(0xC0000);
        machine.Configure(OwnRom.Ram);
        return machine;
    }

    /// <summary>Writes a register; the offset counts from the base.</summary>
    public static void WriteRegister(this Hp48gxMachine machine, int offset, params int[] nibbles) =>
        machine.WriteNibbles(OwnRom.Registers + offset, nibbles);

    public static int ReadRegister(this Hp48gxMachine machine, int offset, int nibbles = 1) =>
        Enumerable.Range(0, nibbles).Sum(i => machine.Fetch(OwnRom.Registers + offset + i) << (4 * i));

    public static void WriteNibbles(this Hp48gxMachine machine, int address, params int[] nibbles)
    {
        for (var i = 0; i < nibbles.Length; i++)
        {
            machine.Write(address + i, nibbles[i]);
        }
    }

    /// <summary>Lets the machine run for this part of a second.</summary>
    public static void Run(this Hp48gxMachine machine, double seconds)
    {
        var end = machine.Time + (long)(seconds * Hp48gxMachine.UnitsPerSecond);
        while (machine.Time < end)
        {
            machine.Step();
        }
    }
}
