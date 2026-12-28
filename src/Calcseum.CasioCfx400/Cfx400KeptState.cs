using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Calcseum.CasioCfx400;

/// <summary>
/// What the watch keeps after the app is closed (decided 2026-12-28): the memory, the angle unit, the 12/24 choice, and
/// the difference to the computer's time. A calculation in progress is not kept. The plugin writes the text into a file.
/// </summary>
public sealed record Cfx400KeptState
{
    /// <summary>
    /// A difference beyond it is damaged (own choice of the build): the years 1980 to 2079 lie within 100 years of
    /// any computer time until 2079.
    /// </summary>
    private static readonly long MaxDifferenceTicks = TimeSpan.FromDays(36_600).Ticks;

    internal Cfx400KeptState(TimeSpan difference, bool is24Hour, Cfx400AngleUnit unit, Cfx400Number memory)
    {
        Difference = difference;
        Is24Hour = is24Hour;
        Unit = unit;
        Memory = memory;
    }

    /// <summary>A new watch (decided 2026-12-28): 12 hours, no difference, DEG, and an empty memory.</summary>
    public static Cfx400KeptState New { get; } = new(TimeSpan.Zero, false, Cfx400AngleUnit.Deg, Cfx400Number.Zero);

    /// <summary>The shown time minus the computer's time.</summary>
    public TimeSpan Difference { get; }

    public bool Is24Hour { get; }

    public Cfx400AngleUnit Unit { get; }

    internal Cfx400Number Memory { get; }

    /// <summary>JSON: <c>{"difference": ticks, "is24Hour": true, "unit": "Rad", "memory": "5E0"}</c>.</summary>
    public string ToText() => string.Create(
        CultureInfo.InvariantCulture,
        $$"""{"difference": {{Difference.Ticks}}, "is24Hour": {{(Is24Hour ? "true" : "false")}}, "unit": "{{Unit}}", "memory": "{{Memory}}"}""");

    /// <summary>
    /// The state of <see cref="ToText"/>, or null when the text is damaged: not JSON, a value missing or of the wrong
    /// kind, an unknown unit, a memory with more than 12 digits or beyond the range, or a difference over 36 600 days.
    /// Other values are ignored.
    /// </summary>
    public static Cfx400KeptState? FromText(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("difference", out var difference)
                || difference.ValueKind != JsonValueKind.Number
                || !difference.TryGetInt64(out var ticks)
                || ticks < -MaxDifferenceTicks || ticks > MaxDifferenceTicks
                || !root.TryGetProperty("is24Hour", out var is24Hour)
                || is24Hour.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
                || !root.TryGetProperty("unit", out var unitText)
                || unitText.ValueKind != JsonValueKind.String
                || ReadUnit(unitText.GetString()!) is not { } unit
                || !root.TryGetProperty("memory", out var memoryText)
                || memoryText.ValueKind != JsonValueKind.String
                || ReadNumber(memoryText.GetString()!) is not { } memory)
            {
                return null;
            }

            return new Cfx400KeptState(TimeSpan.FromTicks(ticks), is24Hour.GetBoolean(), unit, memory);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static Cfx400AngleUnit? ReadUnit(string text) => text switch
    {
        nameof(Cfx400AngleUnit.Deg) => Cfx400AngleUnit.Deg,
        nameof(Cfx400AngleUnit.Rad) => Cfx400AngleUnit.Rad,
        nameof(Cfx400AngleUnit.Gra) => Cfx400AngleUnit.Gra,
        _ => null,
    };

    /// <summary>The number as <see cref="Cfx400Number.ToString"/> writes it: <c>-125E-2</c>.</summary>
    private static Cfx400Number? ReadNumber(string text)
    {
        var parts = text.Split('E');
        if (parts.Length != 2
            || parts[0].Length == 0 || !parts[0].TrimStart('-').All(char.IsAsciiDigit) || parts[0].LastIndexOf('-') > 0
            || !BigInteger.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var mantissa)
            || !int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var exponent)
            || Math.Abs((long)exponent) > 1000)
        {
            return null;
        }

        if (mantissa.IsZero)
        {
            return Cfx400Number.Zero;
        }

        while (mantissa % 10 == 0)
        {
            mantissa /= 10;
            exponent++;
        }

        if (Cfx400Number.CountDigits(mantissa) > Cfx400Number.Digits)
        {
            return null;
        }

        try
        {
            var number = Cfx400Number.Create(mantissa, exponent);
            return number.IsZero ? null : number; // Below 10^-99, which no memory can hold.
        }
        catch (ArithmeticException)
        {
            return null;
        }
    }
}
