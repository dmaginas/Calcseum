namespace Calcseum.CasioCfx400;

/// <summary>
/// The watch with its time mode and its two calculator modes, without a user interface, a clock, a file, or a sound
/// (cfx400-behaviour.md, Modes and Time and calendar). C steps through the modes in the order time, scientific, base-n,
/// and back to the time (decided 2026-12-28; story 4 puts the alarm and the stopwatch after base-n); in a calculator
/// mode only when the display is cleared. The plugin passes the computer's local time with
/// <see cref="SetComputerTime"/> and calls <see cref="Hold"/> when B was held 2 s; it ends <c>C1</c> and <c>C2</c> after
/// 1 s with <see cref="EndModeName"/>, and keeps <see cref="Kept"/> in a file.
/// </summary>
public sealed class Cfx400Watch
{
    /// <summary>The calculator modes return at the 6th change of the minute after the last key (decided 2026-12-28).</summary>
    private const int ReturnMinutes = 6;

    private const string DayNames = "SUMOTUWETHFRSA";

    private readonly Cfx400Calculator _scientific;
    private Cfx400BaseNCalculator _baseN = new();
    private Mode _mode = Mode.Time;
    private string _modeName = "";

    private DateTime _computerTime;
    private TimeSpan _difference;
    private bool _is24Hour;

    /// <summary>The flashing position, or null outside the setting.</summary>
    private Cfx400TimePart? _setting;

    /// <summary>The last key was a B in the time mode outside the setting, so that holding it starts the setting.</summary>
    private bool _canHold;

    /// <summary>The minute of the shown time at the last key, counted from year 1.</summary>
    private long _lastKeyMinute;

    /// <summary>
    /// A typed date that the month does not have, such as 31 in June, and the date that stands for it, the last day of
    /// the month. It is shown until B or until the date changes by itself (own choice of the build).
    /// </summary>
    private (int Day, DateTime Date)? _typedDay;

    /// <param name="computerTime">The computer's local time.</param>
    /// <param name="kept">What the watch kept when the app was last closed, or null for a new watch.</param>
    public Cfx400Watch(DateTime computerTime, Cfx400KeptState? kept)
    {
        kept ??= Cfx400KeptState.New;
        _computerTime = computerTime;
        _difference = kept.Difference;
        _is24Hour = kept.Is24Hour;
        _scientific = new Cfx400Calculator(kept.Memory, kept.Unit);
        _lastKeyMinute = MinuteOf(Shown);
    }

    private enum Mode
    {
        Time,
        Scientific,
        BaseN,
    }

    /// <summary>The memory, the angle unit, the 12/24 choice, and the difference to the computer's time.</summary>
    public Cfx400KeptState Kept => new(_difference, _is24Hour, _scientific.Unit, _scientific.Memory);

    public Cfx400Display Display
    {
        get
        {
            if (_mode == Mode.Time)
            {
                return new Cfx400Display(
                    "", "", false, false, false, _scientific.Unit, Cfx400KeyPosition.Home, Time: ShowTime());
            }

            var display = _mode == Mode.BaseN ? _baseN.Display : _scientific.Display;
            return _modeName.Length > 0 ? display with { ModeName = _modeName } : display;
        }
    }

    /// <summary>The time shown: the computer's time and the difference.</summary>
    private DateTime Shown => _computerTime + _difference;

    /// <summary>
    /// The time runs on; a calculator mode left alone returns to the time at the 6th change of the minute after the last
    /// key. If the time goes back, the minutes count from the new minute (own choice of the build).
    /// </summary>
    public void SetComputerTime(DateTime computerTime)
    {
        _computerTime = computerTime;
        var minute = MinuteOf(Shown);
        if (minute < _lastKeyMinute)
        {
            _lastKeyMinute = minute;
        }

        if (_mode != Mode.Time && minute - _lastKeyMinute >= ReturnMinutes)
        {
            // The calculation is cleared on the way: entering the scientific mode presses C, and base-n starts anew.
            _mode = Mode.Time;
            _modeName = "";
            _canHold = false;
        }

        if (_typedDay is { } typed && typed.Date != Shown.Date)
        {
            _typedDay = null;
        }
    }

    /// <summary>A key during <c>C1</c> or <c>C2</c> ends the name and then acts as usual (own choice).</summary>
    public void Press(Cfx400Key key)
    {
        _modeName = "";
        var canHold = false;
        switch (_mode)
        {
            case Mode.Time:
                canHold = PressInTime(key);
                break;
            case Mode.Scientific when key == Cfx400Key.C && _scientific.IsCleared:
                _mode = Mode.BaseN;
                _baseN = new Cfx400BaseNCalculator();
                _modeName = "C2";
                break;
            case Mode.Scientific:
                _scientific.Press(key);
                break;
            case Mode.BaseN when key == Cfx400Key.C && _baseN.IsCleared:
                _mode = Mode.Time;
                break;
            case Mode.BaseN:
                _baseN.Press(key);
                break;
        }

        _canHold = canHold;
        _lastKeyMinute = MinuteOf(Shown);
    }

    /// <summary>
    /// The plugin tells that the key has been held 2 s. Only a B pressed in the time mode outside the setting, with no
    /// key since, starts the setting at the seconds (own choice of the build).
    /// </summary>
    public void Hold(Cfx400Key key)
    {
        if (key == Cfx400Key.B && _canHold && _mode == Mode.Time && _setting is null)
        {
            _setting = Cfx400TimePart.Second;
            _canHold = false;
        }
    }

    /// <summary>The name of the mode gives way to <c>0.</c>.</summary>
    public void EndModeName() => _modeName = "";

    private static long MinuteOf(DateTime time) => time.Ticks / TimeSpan.TicksPerMinute;

    /// <summary>A key in the time mode. True for a B that may be held to start the setting.</summary>
    private bool PressInTime(Cfx400Key key)
    {
        if (_setting is not { } setting)
        {
            switch (key)
            {
                case Cfx400Key.A:
                    _is24Hour = !_is24Hour;
                    break;
                case Cfx400Key.C:
                    _mode = Mode.Scientific;
                    _scientific.Press(Cfx400Key.C); // The display was cleared; this brings the indicator home.
                    _modeName = "C1";
                    break;
                case Cfx400Key.B:
                    return true;
            }

            return false;
        }

        const int parts = 6;
        switch (key)
        {
            case Cfx400Key.B:
                _setting = null;
                _typedDay = null; // A date that does not exist becomes the last day of the month.
                break;
            case Cfx400Key.A:
                _setting = (Cfx400TimePart)(((int)setting + 1) % parts);
                break;
            case Cfx400Key.C:
                _setting = (Cfx400TimePart)(((int)setting + parts - 1) % parts);
                break;
            case <= Cfx400Key.Digit9:
                Enter(setting, key - Cfx400Key.Digit0);
                break;
        }

        return false;
    }

    /// <summary>
    /// A digit enters from the right into the two digits of the position, else the digit alone, else nothing; the hour
    /// is typed in 24 hours. On the seconds, only 0 works: it sets 00, from 30 s on one minute more. Each digit changes
    /// the difference at once (decided 2026-12-28).
    /// </summary>
    private void Enter(Cfx400TimePart setting, int digit)
    {
        var shown = Shown;
        var day = TypedDay(shown) ?? shown.Day;
        switch (setting)
        {
            case Cfx400TimePart.Second when digit == 0:
                // Setting the seconds also sets the parts of a second to 0 (own choice of the build).
                var minute = shown.AddTicks(-(shown.Ticks % TimeSpan.TicksPerMinute));
                MoveTo(shown, shown.Second >= 30 ? minute.AddMinutes(1) : minute);
                break;
            case Cfx400TimePart.Hour when Fit(shown.Hour, digit, 0, 23) is { } hour:
                MoveTo(shown, shown.AddHours(hour - shown.Hour));
                break;
            case Cfx400TimePart.Minute when Fit(shown.Minute, digit, 0, 59) is { } minutes:
                MoveTo(shown, shown.AddMinutes(minutes - shown.Minute));
                break;
            case Cfx400TimePart.Year when Fit(shown.Year % 100, digit, 0, 99) is { } year:
                // The two digits stand for 1980 to 2079 (decided 2026-12-28).
                SetDate(shown, year >= 80 ? 1900 + year : 2000 + year, shown.Month, day);
                break;
            case Cfx400TimePart.Month when Fit(shown.Month, digit, 1, 12) is { } month:
                SetDate(shown, shown.Year, month, day);
                break;
            case Cfx400TimePart.Date when Fit(day, digit, 1, 31) is { } date:
                SetDate(shown, shown.Year, shown.Month, date);
                break;
        }
    }

    private static int? Fit(int value, int digit, int from, int to)
    {
        var twoDigits = value % 10 * 10 + digit;
        return twoDigits >= from && twoDigits <= to ? twoDigits
            : digit >= from && digit <= to ? digit
            : null;
    }

    /// <summary>
    /// A date that the month does not have is shown as typed and counts as the last day of the month (own choice of
    /// the build); B makes it the last day.
    /// </summary>
    private void SetDate(DateTime shown, int year, int month, int day)
    {
        var lastDay = DateTime.DaysInMonth(year, month);
        var date = new DateTime(year, month, Math.Min(day, lastDay), 0, 0, 0, shown.Kind);
        MoveTo(shown, date + shown.TimeOfDay);
        _typedDay = day > lastDay ? (day, date) : null;
    }

    private void MoveTo(DateTime shown, DateTime target) => _difference += target - shown;

    private int? TypedDay(DateTime shown) => _typedDay is { } typed && typed.Date == shown.Date ? typed.Day : null;

    private Cfx400Time ShowTime()
    {
        var shown = Shown;
        var isYear = _setting == Cfx400TimePart.Year;
        var hour = _is24Hour ? shown.Hour : (shown.Hour + 11) % 12 + 1;
        var dayOfWeek = (int)shown.DayOfWeek;
        return new Cfx400Time(
            DayNames.Substring(dayOfWeek * 2, 2),
            $"{shown.Month}-{TypedDay(shown) ?? shown.Day}",
            isYear ? shown.Year.ToString("0000", System.Globalization.CultureInfo.InvariantCulture) : $"{hour}:{shown.Minute:00}",
            isYear ? "" : $"{shown.Second:00}",
            _is24Hour ? "" : shown.Hour < 12 ? "AM" : "PM",
            _setting);
    }
}
