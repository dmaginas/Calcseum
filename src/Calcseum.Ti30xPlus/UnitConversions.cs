using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Two units, which one row converts in both directions: <c>to = (from + offset) × factor</c>.
/// </summary>
/// <param name="Offset">What is added before the factor; 0 for all but the temperatures.</param>
internal sealed record UnitPair(string From, string To, Rational Factor, Rational Offset)
{
    public UnitConversion Forward => new(this, IsBack: false);

    public UnitConversion Back => new(this, IsBack: true);
}

/// <summary>One direction of a pair, for example <c>in▸cm</c>.</summary>
internal sealed record UnitConversion(UnitPair Pair, bool IsBack)
{
    /// <summary>The text of its symbol, without the free place before it.</summary>
    public string Text => IsBack ? $"{Pair.To}▸{Pair.From}" : $"{Pair.From}▸{Pair.To}";

    /// <summary>Converts all digits of the value and rounds once; the result is always decimal (own choice Value).</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public Value Convert(Value value)
    {
        var number = Trigonometry.Approximate(value);
        return Value.Decimal(IsBack ? (number / Pair.Factor) - Pair.Offset : (number + Pair.Offset) * Pair.Factor);
    }
}

/// <summary>A page of 2nd [convert]; each pair is a row with both directions.</summary>
internal sealed record ConversionPage(string Title, ImmutableArray<UnitPair> Pairs)
{
    /// <summary>The conversion in a row, at the left the one there and at the right the one back.</summary>
    public UnitConversion this[int row, int column] => column == 0 ? Pairs[row].Forward : Pairs[row].Back;
}

/// <summary>
/// The 40 conversions with their pages (section Conversions of units of ti30x-behaviour.md). The factors come from NIST SP 811, Appendix B,
/// with all digits of the definitions.
/// </summary>
internal static class UnitConversions
{
    public static readonly ImmutableArray<ConversionPage> Pages =
    [
        new("English-Metric",
        [
            Pair("in", "cm", "2.54"),
            Pair("ft", "m", "0.3048"),
            Pair("yd", "m", "0.9144"),
            Pair("mile", "km", "1.609344"),
            Pair("acre", "m²", "4046.8564224"),
            Pair("gal US", "L", "3.785411784"),
            Pair("gal UK", "L", "4.54609"),
            Pair("oz", "gm", "28.349523125"),
            Pair("lb", "kg", "0.45359237"),
        ]),
        new("Temperature",
        [
            Pair("°F", "°C", Rational.Create(5, 9), "-32"),
            Pair("°C", "K", Rational.One, "273.15"),
        ]),
        new("Speed, Length",
        [
            Pair("km/h", "m/s", Rational.Create(1000, 3600)),
            Pair("LitYr", "m", "9460730472580800"),
            Pair("pc", "m", Rational.FromInteger(648000) / Trigonometry.Pi * Rational.FromInteger(149597870700)),
            Pair("Ang", "m", "1E-10"),
        ]),
        new("Pressure",
        [
            Pair("atm", "Pa", "101325"),
            Pair("mmHg", "Pa", "133.322387415"),
        ]),
        new("Power, Energy",
        [
            Pair("J", "kWh", Rational.Create(1, 3600000)),
            Pair("J", "cal", Rational.One / Rational.Parse("4.1868")),

            // 550 pounds of force by a foot in a second.
            Pair("hp", "kW", Rational.Parse("0.45359237") * Rational.Parse("9.80665") * Rational.Parse("0.3048") * Rational.Parse("0.55")),
        ]),
    ];

    private static readonly FrozenDictionary<string, UnitConversion> ByText = Pages
        .SelectMany(page => page.Pairs)
        .SelectMany(pair => new[] { pair.Forward, pair.Back })
        .ToFrozenDictionary(conversion => conversion.Text);

    /// <summary>The conversion with this text; null for the text of any other symbol.</summary>
    public static UnitConversion? Find(string text) => ByText.GetValueOrDefault(text);

    private static UnitPair Pair(string from, string to, string factor) => Pair(from, to, Rational.Parse(factor));

    private static UnitPair Pair(string from, string to, Rational factor, string offset = "0") =>
        new(from, to, factor, Rational.Parse(offset));
}

/// <summary>
/// The chosen conversion of a page, and the first row that it shows; the default value is the first one. The cursor stops at
/// the edges (own choice).
/// </summary>
internal readonly record struct ConversionChoice(int Row, int Column, int Top)
{
    /// <summary>The rows that fit below the title.</summary>
    public const int RowsShown = 4;

    /// <summary>▲ keeps the column.</summary>
    public ConversionChoice Up() => Row == 0 ? this : this with { Row = Row - 1, Top = Math.Min(Top, Row - 1) };

    /// <summary>▼ keeps the column.</summary>
    /// <param name="count">The rows of the page.</param>
    public ConversionChoice Down(int count) =>
        Row == count - 1 ? this : this with { Row = Row + 1, Top = Math.Max(Top, Row + 1 - (RowsShown - 1)) };

    public ConversionChoice Left() => this with { Column = 0 };

    public ConversionChoice Right() => this with { Column = 1 };
}
