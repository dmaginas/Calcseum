namespace Calcseum.Hp35.Emulator;

/// <summary>The program of an HP-35: 3 banks of 256 words with 10 bits each (hp35-processor.md, Parts).</summary>
public sealed class Hp35Rom
{
    public const int Banks = 3;
    public const int BankSize = 256;
    public const int Size = Banks * BankSize;
    public const int LargestWord = 0b11_1111_1111;

    private readonly int[] _words;

    public Hp35Rom(IEnumerable<int> words)
    {
        _words = [.. words];
        if (_words.Length != Size || _words.Any(word => word is < 0 or > LargestWord))
        {
            throw new ArgumentException($"A ROM has {Size} words with 10 bits each.", nameof(words));
        }
    }

    /// <summary>An instruction can select 8 banks. The missing ones contain only "no operation"; that is our own choice.</summary>
    public int Read(int bank, int address) => bank < Banks ? _words[bank * BankSize + address] : 0;
}
