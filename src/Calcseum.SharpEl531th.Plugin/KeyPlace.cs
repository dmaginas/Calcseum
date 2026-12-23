using Avalonia;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>A key: its place in the drawing (el531th-look.md, Keys) and the texts of its labels.</summary>
/// <param name="Area">The outer edges.</param>
/// <param name="Radius">The radius of the corners. The arrow keys and RESET have their own shape.</param>
/// <param name="Second">The label for 2ndF, above the key.</param>
/// <param name="Alpha">The label for ALPHA, the logical operations, and the statistics, above the key.</param>
/// <param name="Below">A second name of the key itself, below it.</param>
public sealed record KeyPlace(
    El531thKey Key, string Label, Rect Area, double Radius, string Second, string Alpha, string Below)
{
    private const double RoundTop = 514.3;
    private const double SecondRoundTop = 684;
    private const double ThirdRoundTop = 755.9;

    /// <summary>The keys from top to bottom, each row from left to right (el531th-behaviour.md, Keys).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        CreateRound(El531thKey.Home, "HOME", 65.8, RoundTop),
        CreateRound(El531thKey.OnClear, "ON/C", 615.8, RoundTop, "OFF"),
        CreateShaped(El531thKey.Left, "◀", new Rect(143, 600, 159, 44)),
        CreateShaped(El531thKey.Right, "▶", new Rect(500, 600, 159, 44)),
        CreateShaped(El531thKey.Up, "▲", new Rect(305, 539, 192, 48)),
        CreateShaped(El531thKey.Down, "▼", new Rect(305, 657, 192, 48)),
        CreateRound(El531thKey.SecondFunction, "2ndF", 65.8, SecondRoundTop),
        CreateRound(El531thKey.Mode, "MODE", 615.8, SecondRoundTop, "CA"),

        CreateRound(El531thKey.Alpha, "ALPHA", 203.3, ThirdRoundTop, "STAT VAR"),
        CreateRound(El531thKey.SetUp, "SET UP", 340.8, ThirdRoundTop),
        CreateRound(El531thKey.Delete, "DEL", 478.3, ThirdRoundTop, "INS"),
        CreateShaped(El531thKey.Reset, "RESET", new Rect(694, 763.5, 30, 30)),

        CreateFunction(El531thKey.Hyperbolic, "hyp", 81.3, 842.7, "arc hyp", "NOT"),
        CreateFunction(El531thKey.Sine, "sin", 191.3, 842.7, "sin⁻¹", "AND"),
        CreateFunction(El531thKey.Cosine, "cos", 301.3, 842.7, "cos⁻¹", "OR"),
        CreateFunction(El531thKey.Tangent, "tan", 411.3, 842.7, "tan⁻¹", "XOR"),
        CreateFunction(El531thKey.Pi, "π", 521.3, 842.7, "DRG▶", "XNOR"),
        CreateFunction(El531thKey.AngularUnit, "DRG", 631.3, 842.7),

        CreateFunction(El531thKey.Power, "yˣ", 81.3, 934.5, "ˣ√", "A"),
        CreateFunction(El531thKey.SquareRoot, "√", 191.3, 934.5, alpha: "B"),
        CreateFunction(El531thKey.Square, "x²", 301.3, 934.5, "x⁻¹", "C"),
        CreateFunction(El531thKey.Cube, "x³", 411.3, 934.5, "³√", "D"),
        CreateFunction(El531thKey.Logarithm, "log", 521.3, 934.5, "10ˣ", "E"),
        CreateFunction(El531thKey.NaturalLogarithm, "ln", 631.3, 934.5, "eˣ", "F"),

        CreateFunction(El531thKey.Exponent, "Exp", 81.3, 1026.4, "←,→"),
        CreateFunction(El531thKey.Fraction, "a b/c", 191.3, 1026.4, "d/c"),
        CreateFunction(El531thKey.Sexagesimal, "D°M'S", 301.3, 1026.4, "↔DEG"),
        CreateFunction(El531thKey.Recall, "RCL", 411.3, 1026.4, alpha: "X"),
        CreateFunction(El531thKey.Store, "STO", 521.3, 1026.4, ",", "Y", "(x,y)"),
        CreateFunction(El531thKey.MemoryAdd, "M+", 631.3, 1026.4, "M−", "M", "DATA CD"),

        CreateDigit(El531thKey.Digit7, "7", 81.3, 1121.3, "RANDOM", "ȳ"),
        CreateDigit(El531thKey.Digit8, "8", 221.3, 1121.3, "→rθ", "sy"),
        CreateDigit(El531thKey.Digit9, "9", 361.3, 1121.3, "→xy", "σy"),
        CreateOperation(El531thKey.OpenParenthesis, "(", 507.3, 1132.8, "x'", "a"),
        CreateOperation(El531thKey.CloseParenthesis, ")", 625.3, 1132.8, "y'", "b"),

        CreateDigit(El531thKey.Digit4, "4", 81.3, 1235.1, "n!", "x̄"),
        CreateDigit(El531thKey.Digit5, "5", 221.3, 1235.1, "nCr", "sx"),
        CreateDigit(El531thKey.Digit6, "6", 361.3, 1235.1, "nPr", "σx"),
        CreateOperation(El531thKey.Multiply, "×", 507.3, 1246.6, "▶HEX", "c"),
        CreateOperation(El531thKey.Divide, "÷", 625.3, 1246.6, "▶BIN", "r"),

        CreateDigit(El531thKey.Digit1, "1", 81.3, 1348.9, "%", "Σxy"),
        CreateDigit(El531thKey.Digit2, "2", 221.3, 1348.9, alpha: "Σy"),
        CreateDigit(El531thKey.Digit3, "3", 361.3, 1348.9, alpha: "Σy²"),
        CreateOperation(El531thKey.Add, "+", 507.3, 1360.4, "▶PEN"),
        CreateOperation(El531thKey.Subtract, "−", 625.3, 1360.4, "▶OCT"),

        CreateDigit(El531thKey.Digit0, "0", 81.3, 1463.3, "MDF", "n"),
        CreateDigit(El531thKey.DecimalPoint, ".", 221.3, 1463.3, alpha: "Σx"),
        CreateDigit(El531thKey.ChangeSign, "+/−", 361.3, 1463.3, "M-CLR", "Σx²", "NEG"),
        CreateOperation(El531thKey.Equals, "=", 507.3, 1475.3, width: 211.4, second: "▶DEC", alpha: "ANS", below: "ENT"),
    ];

    private static KeyPlace CreateRound(
        El531thKey key, string label, double x, double y, string second = "", string alpha = "") =>
        new(key, label, new Rect(x, y, 118.4, 45.3), 22.6, second, alpha, "");

    private static KeyPlace CreateFunction(
        El531thKey key, string label, double x, double y, string second = "", string alpha = "", string below = "") =>
        new(key, label, new Rect(x, y, 87.4, 54.3), 11.7, second, alpha, below);

    private static KeyPlace CreateDigit(
        El531thKey key, string label, double x, double y, string second = "", string alpha = "", string below = "") =>
        new(key, label, new Rect(x, y, 115.4, 84.3), 21.7, second, alpha, below);

    private static KeyPlace CreateOperation(
        El531thKey key, string label, double x, double y, string second = "", string alpha = "", string below = "",
        double width = 93.4) =>
        new(key, label, new Rect(x, y, width, 61.3), 13.7, second, alpha, below);

    private static KeyPlace CreateShaped(El531thKey key, string label, Rect area) => new(key, label, area, 0, "", "", "");
}
