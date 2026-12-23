namespace Calcseum.Hp35.Emulator;

/// <summary>The codes of the keys (hp35-processor.md, Keys).</summary>
internal static class Hp35KeyCode
{
    public static int Find(Hp35Key key) => key switch
    {
        Hp35Key.Power => Octal(0, 6),
        Hp35Key.CommonLogarithm => Octal(0, 4),
        Hp35Key.NaturalLogarithm => Octal(0, 3),
        Hp35Key.Exponential => Octal(0, 2),
        Hp35Key.Clear => Octal(0, 0),
        Hp35Key.SquareRoot => Octal(5, 6),
        Hp35Key.Arc => Octal(5, 4),
        Hp35Key.Sine => Octal(5, 3),
        Hp35Key.Cosine => Octal(5, 2),
        Hp35Key.Tangent => Octal(5, 0),
        Hp35Key.Reciprocal => Octal(1, 6),
        Hp35Key.ExchangeXY => Octal(1, 4),
        Hp35Key.RollDown => Octal(1, 3),
        Hp35Key.Store => Octal(1, 2),
        Hp35Key.Recall => Octal(1, 0),
        Hp35Key.Enter => Octal(7, 6),
        Hp35Key.ChangeSign => Octal(7, 3),
        Hp35Key.EnterExponent => Octal(7, 2),
        Hp35Key.ClearX => Octal(7, 0),
        Hp35Key.Subtract => Octal(6, 6),
        Hp35Key.Digit7 => Octal(6, 4),
        Hp35Key.Digit8 => Octal(6, 3),
        Hp35Key.Digit9 => Octal(6, 2),
        Hp35Key.Add => Octal(2, 6),
        Hp35Key.Digit4 => Octal(2, 4),
        Hp35Key.Digit5 => Octal(2, 3),
        Hp35Key.Digit6 => Octal(2, 2),
        Hp35Key.Multiply => Octal(3, 6),
        Hp35Key.Digit1 => Octal(3, 4),
        Hp35Key.Digit2 => Octal(3, 3),
        Hp35Key.Digit3 => Octal(3, 2),
        Hp35Key.Divide => Octal(4, 6),
        Hp35Key.Digit0 => Octal(4, 4),
        Hp35Key.DecimalPoint => Octal(4, 3),
        Hp35Key.Pi => Octal(4, 2),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "The HP-35 does not have this key."),
    };

    private static int Octal(int high, int low) => high * 8 + low;
}
