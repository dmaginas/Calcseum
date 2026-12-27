namespace Calcseum.Hp48gx;

/// <summary>The CRC of the hardware registers and of the ROM (hp48gx-hardware.md, 2.2 and 9.3).</summary>
internal static class Checksum
{
    public static int Add(int crc, int nibble) => (crc >> 4) ^ (((crc ^ nibble) & 0xF) * 0x1081);
}
