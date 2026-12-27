namespace Calcseum.Hp48gx;

/// <summary>Reads the picture from the memory, as the display controller does (hp48gx-hardware.md, section 3).</summary>
internal static class PictureReader
{
    private const int NibblesPerRow = 34;
    private const int AddressMask = 0xFFFFF;

    public static Hp48gxPicture Read(Hp48gxMachine machine)
    {
        var registers = machine.Registers;
        var pixels = new bool[Hp48gxPicture.Width * Hp48gxPicture.Height];
        if (registers.IsDisplayOn)
        {
            // A height of 0 or 1 means no menu.
            var lastMainRow = registers.LastMainRow < 2 ? Hp48gxPicture.Height - 1 : registers.LastMainRow;
            var offset = registers.PixelOffset;

            // From an offset of 4 on, the controller reads one more byte in each row.
            var step = (NibblesPerRow + registers.LineNibbles + (offset >= 4 ? 2 : 0)) & ~1;
            for (var y = 0; y < Hp48gxPicture.Height; y++)
            {
                if (y <= lastMainRow)
                {
                    ReadRow(y, registers.MainAddress + (y * step), offset);
                }
                else
                {
                    ReadRow(y, registers.MenuAddress + ((y - lastMainRow - 1) * NibblesPerRow), 0);
                }
            }
        }

        return new Hp48gxPicture(pixels, registers.VisibleAnnunciators);

        void ReadRow(int y, int address, int offset)
        {
            for (var x = 0; x < Hp48gxPicture.Width; x++)
            {
                var bit = x + offset;
                var nibble = machine.Fetch((address + (bit >> 2)) & AddressMask);
                pixels[(y * Hp48gxPicture.Width) + x] = (nibble & (1 << (bit & 3))) != 0;
            }
        }
    }
}
