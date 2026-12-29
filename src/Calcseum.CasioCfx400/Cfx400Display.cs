namespace Calcseum.CasioCfx400;

/// <summary>The angle unit in the top row of the display.</summary>
public enum Cfx400AngleUnit
{
    Deg,
    Rad,
    Gra,
}

/// <summary>The lit quarter of the key function indicator.</summary>
public enum Cfx400KeyPosition
{
    /// <summary>The main labels; the lower left quarter.</summary>
    Home,

    /// <summary>The labels at the upper left of the keys; the upper left quarter.</summary>
    F1,

    /// <summary>The labels at the upper right of the keys; the upper right quarter.</summary>
    F2,

    /// <summary>Base-n only: the labels at the lower right of the keys; the lower right quarter (p. 11).</summary>
    Inv,
}

/// <summary>The number base of the base-n mode, shown below the number (p. 11).</summary>
public enum Cfx400Base
{
    Dec,
    Bin,
    Oct,
    Hex,
}

/// <summary>What the display of the calculator shows (cfx400-behaviour.md, Display).</summary>
/// <param name="Digits">
/// The lower row: up to 8 digits, always with a point, and a minus sign before them, for example <c>-0.3333333</c>. After
/// °′″ ←, degrees, minutes, and seconds with two small marks: <c>27°17′17</c>. With an error it is <c>0.</c>.
/// </param>
/// <param name="Exponent">The exponent at the right of the upper row: <c>""</c>, <c>"08"</c>, or <c>"-03"</c>.</param>
/// <param name="IsError">The sign <c>E</c> at the left of the lower row.</param>
/// <param name="HasMemory">The sign <c>M</c>: the memory is not 0.</param>
/// <param name="HasConstant">The sign <c>K</c>: an operation has a constant.</param>
/// <param name="Unit">The angle unit; not shown in the base-n mode.</param>
/// <param name="Base">
/// The base below the number in the base-n mode, or null in the scientific mode. In base-n, the digits are those of the
/// base, with the hex digits <c>A b C d E F</c>, and no exponent, angle unit, or <c>M</c> is shown.
/// </param>
/// <param name="ModeName">
/// <c>C1</c> or <c>C2</c> on entering a mode, or <c>""</c>. While it is shown, the display shows only the name, the key
/// function indicator, and the marks.
/// </param>
/// <param name="Time">
/// The time mode, or null in another mode. With the time, the display shows only the time and the marks: the fields of
/// the calculator are empty, without signs, and the unit is the kept one, which is not shown.
/// </param>
/// <param name="Alarm">The alarm mode, or null in another mode. The other fields are as with the time.</param>
/// <param name="IsAlarmOn">The alarm mark, five bars, in every mode (p. 5).</param>
/// <param name="IsSignalOn">The time-signal mark, a bell, in every mode (p. 5).</param>
/// <param name="Stopwatch">The stopwatch mode, or null in another mode. The other fields are as with the time.</param>
/// <param name="IsLit">The light, while L is held in the time mode (p. 2).</param>
public sealed record Cfx400Display(
    string Digits,
    string Exponent,
    bool IsError,
    bool HasMemory,
    bool HasConstant,
    Cfx400AngleUnit Unit,
    Cfx400KeyPosition Position,
    Cfx400Base? Base = null,
    string ModeName = "",
    Cfx400Time? Time = null,
    Cfx400Alarm? Alarm = null,
    bool IsAlarmOn = false,
    bool IsSignalOn = false,
    Cfx400StopwatchTime? Stopwatch = null,
    bool IsLit = false);

/// <summary>The positions of the setting, in the order of A (p. 4).</summary>
public enum Cfx400TimePart
{
    Second,
    Hour,
    Minute,
    Year,
    Month,
    Date,
}

/// <summary>What the display shows in the time mode (p. 2, p. 4): <c>TU 6-30 10:58 50</c> with <c>PM</c>.</summary>
/// <param name="Day">The day of the week in the upper row: <c>SU MO TU WE TH FR SA</c>.</param>
/// <param name="Date">Month and date in the upper row, without leading zeros: <c>6-30</c>, <c>7-4</c>.</param>
/// <param name="Clock">
/// Hours and minutes in the lower row, the hour without a leading zero: <c>10:58</c>, <c>0:05</c>. While the year
/// flashes, its four digits instead: <c>2026</c> (decided 2026-12-28).
/// </param>
/// <param name="Seconds">The seconds at the right of the lower row: <c>50</c>; dark (<c>""</c>) while the year flashes.</param>
/// <param name="Half"><c>AM</c> or <c>PM</c> in the 12-hour system; <c>""</c> in the 24-hour system.</param>
/// <param name="Setting">The position that flashes in the setting, or null outside the setting.</param>
public sealed record Cfx400Time(
    string Day,
    string Date,
    string Clock,
    string Seconds,
    string Half,
    Cfx400TimePart? Setting);

/// <summary>What the display shows in the alarm mode (p. 5): <c>AL 10:58</c> and <c>6:45</c> with <c>AM</c>.</summary>
/// <param name="Now">The time shown by the watch, small in the upper row, in the system set, without its half.</param>
/// <param name="Clock">The alarm time in the lower row, the hour without a leading zero: <c>6:45</c>.</param>
/// <param name="Half"><c>AM</c> or <c>PM</c> of the alarm time in the 12-hour system; <c>""</c> in the 24-hour system.</param>
/// <param name="Setting">The position that flashes in the setting, hour or minute, or null outside the setting.</param>
public sealed record Cfx400Alarm(string Now, string Clock, string Half, Cfx400TimePart? Setting);

/// <summary>What the display shows in the stopwatch mode (p. 3, p. 6): <c>ST 99</c> and <c>23:59 59</c>.</summary>
/// <param name="Hundredths">The 1/100 s at the right of the upper row, two digits, cut and not rounded: <c>99</c>.</param>
/// <param name="Clock">Hours and minutes in the lower row, the hour without a leading zero: <c>0:00</c>.</param>
/// <param name="Seconds">The seconds at the right of the lower row: <c>59</c>.</param>
/// <param name="IsSplit">The sign <c>SPLIT</c>: the time shown is a split time.</param>
public sealed record Cfx400StopwatchTime(string Hundredths, string Clock, string Seconds, bool IsSplit);
