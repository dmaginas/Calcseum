using Calcseum.Sound;

namespace Calcseum.CasioCfx400;

/// <summary>
/// The watch with its time mode, its two calculator modes, its alarm mode, and its stopwatch, without a user interface, a
/// clock, a file, or a sound device (cfx400-behaviour.md, Modes, Time and calendar, Alarm and sounds, and Stopwatch and
/// light). C steps through the modes in the order time, scientific, base-n, alarm, stopwatch, and back to the time, but
/// after an operation in a mode it goes straight to the time (p. 2); in a calculator mode only when the display is cleared. The plugin passes the computer's local time with
/// <see cref="SetComputerTime"/> and the running time with <see cref="SetRunningTime"/>, calls <see cref="Hold"/> when B was held 2 s and <see cref="Release"/> when a key goes
/// up, plays the tones of <see cref="ToneChanged"/>, ends <c>C1</c> and <c>C2</c> after 1 s with
/// <see cref="EndModeName"/>, and keeps <see cref="Kept"/> in a file.
/// </summary>
public sealed class Cfx400Watch
{
    /// <summary>The calculator modes return at the 6th change of the minute after the last key (decided 2026-12-28).</summary>
    private const int ReturnMinutes = 6;

    /// <summary>The alarm mode and its setting return at the 3rd change of the minute (decided 2026-12-28).</summary>
    private const int AlarmReturnMinutes = 3;

    private const int MinutesPerDay = 24 * 60;

    /// <summary>
    /// A longer step of the computer time is a jump, as after a sleep, and sounds nothing. A shorter one is running, so a
    /// short stall of the app loses no alarm (own choice of the build).
    /// </summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromSeconds(5);

    private const string DayNames = "SUMOTUWETHFRSA";

    private readonly Cfx400Calculator _scientific;
    private readonly Cfx400Stopwatch _stopwatch = new();
    private Cfx400BaseNCalculator _baseN = new();
    private Mode _mode = Mode.Time;
    private string _modeName = "";

    /// <summary>
    /// A key other than C was pressed since the watch entered the mode, so that C leaves it for the time (p. 2). A key that
    /// only ends the alarm does not count (decided 2026-12-29).
    /// </summary>
    private bool _isUsed;

    private DateTime _computerTime;
    private TimeSpan _difference;
    private bool _is24Hour;

    /// <summary>In minutes of the day.</summary>
    private int _alarmMinute;

    private bool _isAlarmOn;
    private bool _isSignalOn;

    /// <summary>The computer time at which the sounding alarm began, or null while it does not sound.</summary>
    private DateTime? _alarmStart;

    /// <summary>
    /// The computer time at which the sound demonstration last began its 20 s, or null while A is not held in the alarm
    /// mode.
    /// </summary>
    private DateTime? _demonstrationStart;

    /// <summary>The flashing position in the time or the alarm mode, or null outside the setting.</summary>
    private Cfx400TimePart? _setting;

    /// <summary>The last key was a B in the time mode outside the setting, so that holding it starts the setting.</summary>
    private bool _canHold;

    /// <summary>L is held since it was pressed in the time mode, and the watch is still in that mode.</summary>
    private bool _isLit;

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
        _alarmMinute = kept.AlarmMinute;
        _isAlarmOn = kept.IsAlarmOn;
        _isSignalOn = kept.IsSignalOn;
        _scientific = new Cfx400Calculator(kept.Memory, kept.Unit);
        _lastKeyMinute = MinuteOf(Shown);
    }

    private enum Mode
    {
        Time,
        Scientific,
        BaseN,
        Alarm,
        Stopwatch,
    }

    /// <summary>
    /// A new tone starts now and replaces the one before; <see cref="Tone.Silence"/> only ends it. A tone that has run to
    /// its end is not reported. The engine plays nothing itself.
    /// </summary>
    public event Action<Tone>? ToneChanged;

    /// <summary>
    /// The memory, the angle unit, the 12/24 choice, the difference to the computer's time, and the alarm with the two
    /// states of alarm and signal.
    /// </summary>
    public Cfx400KeptState Kept => new(
        _difference, _is24Hour, _scientific.Unit, _scientific.Memory, _alarmMinute, _isAlarmOn, _isSignalOn);

    public Cfx400Display Display
    {
        get
        {
            var display = _mode switch
            {
                Mode.Scientific => _scientific.Display,
                Mode.BaseN => _baseN.Display,
                _ => new Cfx400Display(
                    "", "", false, false, false, _scientific.Unit, Cfx400KeyPosition.Home,
                    Time: _mode == Mode.Time ? ShowTime() : null, Alarm: _mode == Mode.Alarm ? ShowAlarm() : null,
                    Stopwatch: _mode == Mode.Stopwatch ? ShowStopwatch() : null),
            };
            return display with
            {
                ModeName = _modeName, IsAlarmOn = _isAlarmOn, IsSignalOn = _isSignalOn, IsLit = _isLit,
            };
        }
    }

    /// <summary>The display shows a stopwatch that counts, so that its 1/100 s change all the time.</summary>
    public bool ShowsCountingStopwatch => _mode == Mode.Stopwatch && _stopwatch is { IsRunning: true, IsSplit: false };

    /// <summary>
    /// The rest of the alarm or of the demonstration that sounds now, for a listener who turns the sound on meanwhile; else
    /// <see cref="Tone.Silence"/>. A signal that was missed does not come back.
    /// </summary>
    public Tone CurrentTone =>
        (_alarmStart ?? _demonstrationStart) is { } start ? Cfx400Tones.Alarm(_computerTime - start) : Tone.Silence;

    /// <summary>The time shown: the computer's time and the difference.</summary>
    private DateTime Shown => _computerTime + _difference;

    /// <summary>The stopwatch runs on in every mode.</summary>
    /// <param name="runningTime">
    /// The time since the watch was opened. It never goes back, and setting the computer's clock does not change it.
    /// </param>
    public void SetRunningTime(TimeSpan runningTime) => _stopwatch.Advance(runningTime);

    /// <summary>
    /// The time runs on; a calculator mode left alone returns to the time at the 6th change of the minute after the last
    /// key, the alarm mode at the 3rd, the stopwatch mode never (decided 2026-12-29). If the time goes back, the minutes count from the new minute (own choice of the
    /// build). A time that runs into the alarm minute or a full hour sounds, a time that jumps does not.
    /// </summary>
    public void SetComputerTime(DateTime computerTime)
    {
        var step = computerTime - _computerTime;
        var minuteBefore = MinuteOf(Shown);
        _computerTime = computerTime;
        var minute = MinuteOf(Shown);
        var isRunning = step > TimeSpan.Zero && step <= LongestStep;
        EndTonesThatAreOver(isRunning);
        if (isRunning && minute != minuteBefore)
        {
            StartMinute(minute);
        }

        if (minute < _lastKeyMinute)
        {
            _lastKeyMinute = minute;
        }

        if (_mode is not (Mode.Time or Mode.Stopwatch)
            && minute - _lastKeyMinute >= (_mode == Mode.Alarm ? AlarmReturnMinutes : ReturnMinutes))
        {
            // The calculation is cleared on the way: entering the scientific mode presses C, and base-n starts anew.
            _mode = Mode.Time;
            _modeName = "";
            _setting = null; // That of the alarm; its value stays.
            _canHold = false;
            EndDemonstration();
        }

        if (_typedDay is { } typed && typed.Date != Shown.Date)
        {
            _typedDay = null;
        }
    }

    /// <summary>
    /// A key while the alarm sounds only ends it (decided 2026-12-29). A key during <c>C1</c> or <c>C2</c> ends the name
    /// and then acts as usual, and so does a key during the demonstration (own choice).
    /// </summary>
    public void Press(Cfx400Key key)
    {
        if (_alarmStart is not null)
        {
            _alarmStart = null;
            _demonstrationStart = null;
            _canHold = false;
            _lastKeyMinute = MinuteOf(Shown); // It counts as a key for the return.
            Report(Tone.Silence);
            return;
        }

        EndDemonstration();
        _modeName = "";
        var canHold = false;
        var mode = _mode;
        switch (_mode)
        {
            case Mode.Time:
                canHold = PressInTime(key);
                break;
            case Mode.Scientific or Mode.BaseN when _isUsed && key == Cfx400Key.C
                && (_mode == Mode.Scientific ? _scientific.IsCleared : _baseN.IsCleared):
                _mode = Mode.Time;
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
                _mode = Mode.Alarm;
                break;
            case Mode.BaseN:
                _baseN.Press(key);
                break;
            case Mode.Alarm:
                PressInAlarm(key);
                break;
            case Mode.Stopwatch:
                PressInStopwatch(key);
                break;
        }

        _isUsed = _mode == mode && (_isUsed || key != Cfx400Key.C);
        _canHold = canHold;
        _isLit &= _mode == Mode.Time;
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

    /// <summary>
    /// The plugin tells that the key goes up. A that goes up ends the demonstration, and L the light.
    /// </summary>
    public void Release(Cfx400Key key)
    {
        if (key == Cfx400Key.A)
        {
            EndDemonstration();
        }
        else if (key == Cfx400Key.L)
        {
            _isLit = false;
        }
    }

    /// <summary>The name of the mode gives way to <c>0.</c>.</summary>
    public void EndModeName() => _modeName = "";

    private static long MinuteOf(DateTime time) => time.Ticks / TimeSpan.TicksPerMinute;

    private void Report(Tone tone) => ToneChanged?.Invoke(tone);

    /// <summary>
    /// The alarm sounds for 20 s, and the demonstration starts anew each 20 s. An alarm that ran to its end ended by
    /// itself; one that a jump of the time ended may still be heard.
    /// </summary>
    private void EndTonesThatAreOver(bool isRunning)
    {
        if (_alarmStart is { } alarmStart && IsOver(alarmStart))
        {
            _alarmStart = null;
            if (!isRunning && _demonstrationStart is null)
            {
                Report(Tone.Silence);
            }
        }

        if (_demonstrationStart is { } start && IsOver(start))
        {
            _demonstrationStart = _computerTime;
            Report(Cfx400Tones.Alarm());
        }

        bool IsOver(DateTime start) => _computerTime < start || _computerTime - start >= Cfx400Tones.AlarmTime;
    }

    /// <summary>
    /// The shown time runs into this minute. If the alarm and the signal fall together, only the alarm sounds; the signal
    /// also does not break off a demonstration.
    /// </summary>
    private void StartMinute(long minute)
    {
        if (_isAlarmOn && minute % MinutesPerDay == _alarmMinute)
        {
            _alarmStart = _computerTime;
            if (_demonstrationStart is not null)
            {
                _demonstrationStart = _computerTime; // Both are the same tone, which starts anew.
            }

            Report(Cfx400Tones.Alarm());
        }
        else if (_isSignalOn && minute % 60 == 0 && _alarmStart is null && _demonstrationStart is null)
        {
            Report(Cfx400Tones.Signal);
        }
    }

    /// <summary>The demonstration ends, but not an alarm that began meanwhile.</summary>
    private void EndDemonstration()
    {
        if (_demonstrationStart is not null)
        {
            _demonstrationStart = null;
            if (_alarmStart is null)
            {
                Report(Tone.Silence);
            }
        }
    }

    /// <summary>
    /// A key in the alarm mode (p. 5): B starts and ends the setting at once, L steps through the states, a held A
    /// sounds the alarm, and C goes on to the stopwatch, or after an operation to the time. In the setting, A and C change between hour and minute, the digits
    /// enter as in the setting of the time, and L does nothing (decided 2026-12-29).
    /// </summary>
    private void PressInAlarm(Cfx400Key key)
    {
        if (_setting is { } setting)
        {
            switch (key)
            {
                case Cfx400Key.B:
                    _setting = null;
                    break;
                case Cfx400Key.A or Cfx400Key.C:
                    _setting = setting == Cfx400TimePart.Hour ? Cfx400TimePart.Minute : Cfx400TimePart.Hour;
                    break;
                case <= Cfx400Key.Digit9:
                    EnterAlarm(setting, key - Cfx400Key.Digit0);
                    break;
            }

            return;
        }

        switch (key)
        {
            case Cfx400Key.B:
                _setting = Cfx400TimePart.Hour;
                break;
            case Cfx400Key.C:
                _mode = _isUsed ? Mode.Time : Mode.Stopwatch;
                break;
            case Cfx400Key.L:
                // Both on, both off, only the alarm, only the signal, and back to both on.
                (_isAlarmOn, _isSignalOn) = (_isAlarmOn, _isSignalOn) switch
                {
                    (true, true) => (false, false),
                    (false, false) => (true, false),
                    (true, false) => (false, true),
                    (false, true) => (true, true),
                };
                break;
            case Cfx400Key.A:
                _demonstrationStart = _computerTime;
                Report(Cfx400Tones.Alarm());
                break;
        }
    }

    /// <summary>
    /// A key in the stopwatch mode (p. 6): A starts and stops with a beep, L takes and releases a split time and resets,
    /// and C goes on to the time. Other keys do nothing (own choice).
    /// </summary>
    private void PressInStopwatch(Cfx400Key key)
    {
        switch (key)
        {
            case Cfx400Key.A:
                if (_stopwatch.StartOrStop())
                {
                    Report(Cfx400Tones.Beep);
                }

                break;
            case Cfx400Key.L:
                _stopwatch.SplitOrReset();
                break;
            case Cfx400Key.C:
                _mode = Mode.Time;
                break;
        }
    }

    private void EnterAlarm(Cfx400TimePart setting, int digit)
    {
        var (hour, minute) = (_alarmMinute / 60, _alarmMinute % 60);
        if (setting == Cfx400TimePart.Hour)
        {
            hour = Fit(hour, digit, 0, 23) ?? hour;
        }
        else
        {
            minute = Fit(minute, digit, 0, 59) ?? minute;
        }

        _alarmMinute = (hour * 60) + minute;
    }

    /// <summary>
    /// A key in the time mode. L lights the display, also in the setting (own choice of the build). True for a B that may
    /// be held to start the setting.
    /// </summary>
    private bool PressInTime(Cfx400Key key)
    {
        _isLit |= key == Cfx400Key.L;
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
        var dayOfWeek = (int)shown.DayOfWeek;
        return new Cfx400Time(
            DayNames.Substring(dayOfWeek * 2, 2),
            $"{shown.Month}-{TypedDay(shown) ?? shown.Day}",
            isYear ? shown.Year.ToString("0000", System.Globalization.CultureInfo.InvariantCulture) : ShowClock(shown.Hour, shown.Minute),
            isYear ? "" : $"{shown.Second:00}",
            ShowHalf(shown.Hour),
            _setting);
    }

    private Cfx400Alarm ShowAlarm()
    {
        var shown = Shown;
        var (hour, minute) = (_alarmMinute / 60, _alarmMinute % 60);
        return new Cfx400Alarm(ShowClock(shown.Hour, shown.Minute), ShowClock(hour, minute), ShowHalf(hour), _setting);
    }

    private Cfx400StopwatchTime ShowStopwatch()
    {
        var shown = _stopwatch.Shown; // Below 24 hours, and each part is cut.
        return new Cfx400StopwatchTime(
            $"{shown.Milliseconds / 10:00}", $"{shown.Hours}:{shown.Minutes:00}", $"{shown.Seconds:00}", _stopwatch.IsSplit);
    }

    /// <summary>Hours and minutes in the system set, the hour without a leading zero.</summary>
    private string ShowClock(int hour, int minute) => $"{(_is24Hour ? hour : (hour + 11) % 12 + 1)}:{minute:00}";

    private string ShowHalf(int hour) => _is24Hour ? "" : hour < 12 ? "AM" : "PM";
}
