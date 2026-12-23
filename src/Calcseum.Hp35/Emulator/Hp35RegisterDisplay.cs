namespace Calcseum.Hp35.Emulator;

/// <summary>Reads the 15 positions of the display from the registers A and B (hp35-processor.md, Display).</summary>
internal static class Hp35RegisterDisplay
{
    private const int MantissaSign = 13;
    private const int LowestMantissaDigit = 3;
    private const int ExponentSign = 2;

    private const int Dark = 9;
    private const int WithPoint = 2;
    private const int Minus = 9;

    public static string AllDark { get; } = new(' ', Hp35Processor.Digits + 1);

    public static string Format(IReadOnlyList<int> digits, IReadOnlyList<int> mask)
    {
        var text = "";
        var hasPoint = false;
        for (var i = Hp35Processor.Digits - 1; i >= 0; i--)
        {
            // Without a point, its place stays free behind the mantissa.
            if (i == ExponentSign && !hasPoint)
            {
                text += ' ';
            }

            text += ReadDigit(i, digits[i], mask[i]);

            // The display has one place for a point, so only the first one counts; that is our own choice.
            if (mask[i] == WithPoint && i >= LowestMantissaDigit && !hasPoint)
            {
                text += '.';
                hasPoint = true;
            }
        }

        return text;
    }

    private static char ReadDigit(int position, int digit, int mask) => position switch
    {
        _ when mask == Dark => ' ',
        MantissaSign or ExponentSign => digit == Minus ? '-' : ' ',
        _ => digit <= 9 ? (char)('0' + digit) : ' ', // A program can load a digit above 9.
    };
}
