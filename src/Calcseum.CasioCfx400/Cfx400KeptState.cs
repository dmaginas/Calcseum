using System.Globalization;
using System.Numerics;
using System.Text.Json;

namespace Calcseum.CasioCfx400;

/// <summary>
/// What the watch keeps after the app is closed (decided 2026-12-28): the memory, the angle unit, the 12/24 choice,
/// the difference to the computer's time, and the alarm with the states of alarm and signal. A calculation in progress is not kept. The plugin writes the text into a file.
/// </summary>
public sealed record Cfx400KeptState
{
    /// <summary>
    /// A difference beyond it is damaged (own choice of the build): the years 1980 to 2079 lie within 100 years of
    /// any computer time until 2079.
    /// </summary>
    private static readonly long MaxDifferenceTicks = TimeSpan.FromDays(36_600).Ticks;

    private const int MinutesPerDay = 24 * 60;

    internal Cfx400KeptState(
        TimeSpan difference, bool is24Hour, Cfx400AngleUnit unit, Cfx400Number memory,
        int alarmMinute, bool isAlarmOn, bool isSignalOn)
    {
        Difference = difference;
        Is24Hour = is24Hour;
        Unit = unit;
        Memory = memory;
        AlarmMinute = alarmMinute;
        IsAlarmOn = isAlarmOn;
        IsSignalOn = isSignalOn;
    }

    /// <summary>
    /// A new watch (decided 2026-12-28 and 2026-12-29): 12 hours, no difference, DEG, an empty memory, and the alarm at
    /// 0:00, with alarm and signal off.
    /// </summary>
    public static Cfx400KeptState New { get; } =
        new(TimeSpan.Zero, false, Cfx400AngleUnit.Deg, Cfx400Number.Zero, 0, false, false);

    /// <summary>The shown time minus the computer's time.</summary>
    public TimeSpan Difference { get; }

    public bool Is24Hour { get; }

    public Cfx400AngleUnit Unit { get; }

    internal Cfx400Number Memory { get; }

    /// <summary>The alarm time in minutes of the day.</summary>
    public int AlarmMinute { get; }

    public bool IsAlarmOn { get; }

    /// <summary>The hourly signal is on.</summary>
    public bool IsSignalOn { get; }

    /// <summary>
    /// JSON: <c>{"difference": ticks, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": minutes of the day,
    /// "isAlarmOn": true, "isSignalOn": false}</c>.
    /// </summary>
    public string ToText() => string.Create(
        CultureInfo.InvariantCulture,
        $$"""{"difference": {{Difference.Ticks}}, "is24Hour": {{ToText(Is24Hour)}}, "unit": "{{Unit}}", "memory": "{{Memory}}", "alarm": {{AlarmMinute}}, "isAlarmOn": {{ToText(IsAlarmOn)}}, "isSignalOn": {{ToText(IsSignalOn)}}}""");

    /// <summary>
    /// The state of <see cref="ToText"/>, or null when the text is damaged: not JSON, a value missing or of the wrong
    /// kind, an unknown unit, a memory with more than 12 digits or beyond the range, a difference over 36 600 days, or an
    /// alarm outside the day. The three values of the alarm may be missing, as in a file from before the alarm mode: they
    /// are those of a new watch. Other values are ignored.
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
                || ReadNumber(memoryText.GetString()!) is not { } memory
                || ReadAlarm(root) is not { } alarmMinute
                || ReadOptionalBoolean(root, "isAlarmOn") is not { } isAlarmOn
                || ReadOptionalBoolean(root, "isSignalOn") is not { } isSignalOn)
            {
                return null;
            }

            return new Cfx400KeptState(
                TimeSpan.FromTicks(ticks), is24Hour.GetBoolean(), unit, memory, alarmMinute, isAlarmOn, isSignalOn);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string ToText(bool value) => value ? "true" : "false";

    /// <summary>The minutes of the day, 0 if they are missing, or null if they are damaged.</summary>
    private static int? ReadAlarm(JsonElement root) =>
        !root.TryGetProperty("alarm", out var alarm) ? New.AlarmMinute
        : alarm.ValueKind == JsonValueKind.Number && alarm.TryGetInt32(out var minute) && minute is >= 0 and < MinutesPerDay
            ? minute
            : null;

    /// <summary>The value, false if it is missing, or null if it is damaged.</summary>
    private static bool? ReadOptionalBoolean(JsonElement root, string name) =>
        !root.TryGetProperty(name, out var value) ? false
        : value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean()
        : null;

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
