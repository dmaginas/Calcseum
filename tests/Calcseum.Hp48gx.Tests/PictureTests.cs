namespace Calcseum.Hp48gx.Tests;

/// <summary>REQ-04: the picture, hp48gx-hardware.md, sections 3 to 3.3. The pictures are our own.</summary>
public class PictureTests
{
    private const int DisplayOn = 8;
    private const int Main = 0x80400;
    private const int Menu = 0x81000;
    private const int Row = OwnRom.Row;

    [Fact]
    public void PixelsLieInTheBitsFromLeftToRight()
    {
        var machine = CreateMachine(DisplayOn, lineOffset: 0, lastRow: 63);
        SetPixels(machine, Main, 0, 5, 130);
        SetPixels(machine, Main + (63 * Row), 1);

        AssertPixels(machine, (0, 0), (5, 0), (130, 0), (1, 63));
    }

    /// <summary>Section 3.1: from an offset of 4 on, two more nibbles belong to each row.</summary>
    [Theory]
    [InlineData(3, Row)]
    [InlineData(4, Row + 2)]
    [InlineData(7, Row + 2)]
    public void OffsetMovesThePictureToTheLeft(int offset, int step)
    {
        var machine = CreateMachine(DisplayOn | offset, lineOffset: 0, lastRow: 63);
        SetPixels(machine, Main, offset - 1, offset, offset + 130);
        SetPixels(machine, Main + step, offset + 9);

        AssertPixels(machine, (0, 0), (130, 0), (9, 1));
    }

    /// <summary>Section 3.1: the line offset has a sign and is rounded down to an even number; the start too.</summary>
    [Theory]
    [InlineData(6, Row + 6)]
    [InlineData(7, Row + 6)]
    [InlineData(-4, Row - 4)]
    [InlineData(-2 * Row, -Row)]
    public void LineOffsetChangesTheStepBetweenTheRows(int lineOffset, int step)
    {
        var machine = CreateMachine(DisplayOn, lineOffset, lastRow: 63);
        machine.WriteRegister(0x20, 1);
        SetPixels(machine, Main + (10 * step), 100);

        Assert.True(PictureReader.Read(machine)[100, 10]);
    }

    /// <summary>Section 3.2: v + 1 rows of the main picture, then the menu without both offsets.</summary>
    [Theory]
    [InlineData(55)]
    [InlineData(2)]
    public void MenuFollowsTheMainPicture(int lastRow)
    {
        var machine = CreateMachine(DisplayOn | 4, lineOffset: 6, lastRow);
        const int step = Row + 6 + 2;
        SetPixels(machine, Main + (lastRow * step), 4 + 20);
        SetPixels(machine, Main + ((lastRow + 1) * step), 4 + 30);
        SetPixels(machine, Menu, 0);
        SetPixels(machine, Menu + Row, 7);

        AssertPixels(machine, (20, lastRow), (0, lastRow + 1), (7, lastRow + 2));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(63)]
    public void SmallestAndLargestHeightShowNoMenu(int lastRow)
    {
        var machine = CreateMachine(DisplayOn, lineOffset: 0, lastRow);
        SetPixels(machine, Main + (63 * Row), 3);
        SetPixels(machine, Menu, 0);

        AssertPixels(machine, (3, 63));
    }

    /// <summary>Section 3, DON. The signs do not depend on it (2.1).</summary>
    [Fact]
    public void DisplayWithoutDonIsEmpty()
    {
        var machine = CreateMachine(0, lineOffset: 0, lastRow: 55);
        SetPixels(machine, Main, 0, 1, 2);
        SetPixels(machine, Menu, 0, 1, 2);
        machine.WriteRegister(0x0B, 4, 8);
        machine.WriteRegister(0x2F, 1);

        AssertPixels(machine);
        Assert.Equal(Hp48gxAnnunciators.Alpha, PictureReader.Read(machine).Annunciators);
    }

    [Fact]
    public void PictureIsACopyAndDoesNotCountInTheCrc()
    {
        var machine = CreateMachine(DisplayOn, lineOffset: 0, lastRow: 55);
        var picture = PictureReader.Read(machine);

        SetPixels(machine, Main, 0);

        Assert.False(picture[0, 0]);
        Assert.True(PictureReader.Read(machine)[0, 0]);
        Assert.Equal(0, machine.ReadRegister(0x04, 4));
    }

    private static Hp48gxMachine CreateMachine(int control, int lineOffset, int lastRow)
    {
        var machine = Machines.Create();
        machine.WriteRegister(0x00, control);
        machine.WriteRegister(0x20, Split(Main, 5));
        machine.WriteRegister(0x25, Split(lineOffset, 3));
        machine.WriteRegister(0x28, Split(lastRow, 2));
        machine.WriteRegister(0x30, Split(Menu, 5));
        return machine;
    }

    private static int[] Split(int value, int nibbles) => [.. Enumerable.Range(0, nibbles).Select(i => (value >> (4 * i)) & 0xF)];

    /// <summary>Sets bits of the RAM, counted from this address.</summary>
    private static void SetPixels(Hp48gxMachine machine, int address, params int[] bits)
    {
        foreach (var bit in bits)
        {
            var nibble = address + (bit / 4);
            machine.Write(nibble, machine.Fetch(nibble) | (1 << (bit % 4)));
        }
    }

    private static void AssertPixels(Hp48gxMachine machine, params (int X, int Y)[] expected) =>
        Assert.Equal(expected.OrderBy(pixel => (pixel.Y, pixel.X)), Pictures.FindDarkPixels(PictureReader.Read(machine)));
}
