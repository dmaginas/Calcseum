using System.Globalization;

namespace Calcseum.Hp48gx;

/// <summary>
/// The two slots for RAM cards (hp48gx-hardware.md, 1.3, 2.4, and 12.6). Slot 1 is port 1 behind CE2, slot 2 is port 2
/// behind NCE3 and the bank switcher. A card is kept as bytes with the lower nibble first, as in its file.
/// </summary>
internal sealed class CardSlots
{
    public const int Count = 2;

    private const int Kilobyte = 1024, Megabyte = 1024 * Kilobyte;

    private static readonly int[] Port1Sizes = [32 * Kilobyte, 128 * Kilobyte];

    private static readonly int[] Port2Sizes = [32 * Kilobyte, 128 * Kilobyte, 512 * Kilobyte, 1 * Megabyte, 2 * Megabyte, 4 * Megabyte];

    private readonly byte[]?[] _cards = new byte[]?[Count];

    /// <summary>The sizes of a card in bytes that this slot takes, the smallest first.</summary>
    public static IReadOnlyList<int> Sizes(int slot) => CheckSlot(slot) == 1 ? Port1Sizes : Port2Sizes;

    /// <summary>A size as the user reads it, for example <c>128 KB</c> or <c>1 MB</c>.</summary>
    public static string FormatSize(long bytes) => bytes switch
    {
        > 0 when bytes % Megabyte == 0 => string.Create(CultureInfo.InvariantCulture, $"{bytes / Megabyte} MB"),
        > 0 when bytes % Kilobyte == 0 => string.Create(CultureInfo.InvariantCulture, $"{bytes / Kilobyte} KB"),
        1 => "1 byte",
        _ => string.Create(CultureInfo.InvariantCulture, $"{bytes} bytes"),
    };

    /// <summary>The sizes as a list for a sentence, for example <c>32 KB or 128 KB</c>.</summary>
    public static string FormatSizes(IReadOnlyList<int> sizes)
    {
        var names = sizes.Select(size => FormatSize(size)).ToList();
        return names.Count < 3 ? string.Join(" or ", names) : $"{string.Join(", ", names[..^1])}, or {names[^1]}";
    }

    /// <summary>
    /// The bits of 10F with the numbering of the GX (hp48gx-hardware.md, 2.4): port 1 has bit 1 (card) and bit 3
    /// (writable), port 2 has bit 0 and bit 2. Each card is writable.
    /// </summary>
    public int Status => (_cards[0] is null ? 0 : 0xA) | (_cards[1] is null ? 0 : 0x5);

    /// <summary>The card in the slot, or null. The array is the card itself, not a copy.</summary>
    public byte[]? this[int slot] => _cards[CheckSlot(slot) - 1];

    /// <summary>The number of nibbles of the card in the slot, 0 if it is empty.</summary>
    public int NibbleCount(int slot) => 2 * (this[slot]?.Length ?? 0);

    public void Insert(int slot, byte[] card) => _cards[CheckSlot(slot) - 1] = card;

    public void Remove(int slot) => _cards[CheckSlot(slot) - 1] = null;

    /// <summary>A nibble of the card; the address counts from its start and must lie within it.</summary>
    public static int ReadNibble(byte[] card, int address) => (card[address >> 1] >> ((address & 1) << 2)) & 0xF;

    public static void WriteNibble(byte[] card, int address, int nibble)
    {
        var shift = (address & 1) << 2;
        ref var pair = ref card[address >> 1];
        pair = (byte)((pair & (0xF0 >> shift)) | ((nibble & 0xF) << shift));
    }

    /// <summary>For each slot the size in bytes, 0 if it is empty, and the bytes of the card (hp48gx-hardware.md, 12.4).</summary>
    public void Save(BinaryWriter writer)
    {
        foreach (var card in _cards)
        {
            writer.Write(card?.Length ?? 0);
            if (card is not null)
            {
                writer.Write(card);
            }
        }
    }

    public void Load(BinaryReader reader)
    {
        for (var i = 0; i < Count; i++)
        {
            var size = reader.ReadInt32();
            if (size != 0 && !Sizes(i + 1).Contains(size))
            {
                throw new InvalidDataException($"A card of {size} bytes does not fit slot {i + 1}.");
            }

            _cards[i] = size == 0 ? null : reader.ReadBytes(size);
            if (_cards[i]?.Length < size)
            {
                throw new EndOfStreamException();
            }
        }
    }

    private static int CheckSlot(int slot) =>
        slot is >= 1 and <= Count ? slot : throw new ArgumentOutOfRangeException(nameof(slot), slot, "There are the slots 1 and 2.");
}
