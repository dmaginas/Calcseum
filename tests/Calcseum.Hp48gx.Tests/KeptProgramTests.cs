using System.Globalization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// Speed, clock, switching off, and the kept state with the original program, see <see cref="OriginalProgram"/>. The
/// sections are those of hp48gx-hardware.md, the pages those of the guides in hp48gx-behaviour.md.
/// </summary>
public class KeptProgramTests
{
    private static readonly DateTime Monday = new(2026, 12, 28, 14, 0, 0);

    /// <summary>The clock may differ by 1 s (REQ-11).</summary>
    private static readonly TimeSpan Tolerance = TimeSpan.FromSeconds(1);

    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(25);

    /// <summary>
    /// REQ-10: section 6: run times of real devices, "less than 28 seconds" and 117 s ± 10 %. The lower limit of the first
    /// one is that of the story.
    /// </summary>
    [Theory]
    [InlineData("LS(−) 1 SPC 10000 SPC α α F O R SPC I SPC N E X T ENTER", 24, 28)]
    [InlineData(
        "LS(MTH) LS(−) 1 SPC 1 SPC 2499 SPC α α S T A R T α SPC √x LS(√x) RS(1/x) LS(1/x) LS(TAN) TAN SPC 1 + SPC α α N E X T ENTER",
        105, 129)]
    public void ProgramsNeedTheTimeOfTheDevice(string keys, int shortest, int longest)
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press(keys);

        var start = program.Elapsed;
        StartCalculation(program);
        var end = program.Elapsed;
        for (var idle = 0; idle < 4;)
        {
            Assert.True(program.Elapsed - start < TimeSpan.FromSeconds(200), "The program does not end.");
            program.Advance(Step);
            if (program.IsBusy)
            {
                (idle, end) = (0, program.Elapsed);
            }
            else
            {
                idle++;
            }
        }

        Assert.InRange((end - start).TotalSeconds, shortest, longest);
    }

    /// <summary>REQ-11: section 6.1: a time that is set at the question stays after NO.</summary>
    [Fact]
    public void FirstStartKeepsTheGivenTime()
    {
        var program = OriginalProgram.StartWithEmptyStack(Monday);

        AssertClock(program, Monday, TimeSpan.Zero);
    }

    /// <summary>
    /// REQ-11, REQ-13: section 6.1. The program does not ask for the memory, the stack is there, and the calculator is on
    /// or off as before. That it stays on is an own choice (section 12, automatic switch-off).
    /// </summary>
    [Theory]
    [InlineData(2, true)]
    [InlineData(2, false)]
    [InlineData(-365, true)]
    [InlineData(-365, false)]
    public void ReturnShowsTheNewTimeAndTheOldStack(int days, bool isOn)
    {
        var before = OriginalProgram.StartWithEmptyStack(Monday);
        before.Press("7 ENTER 8 ENTER");
        if (!isOn)
        {
            before.Press("RS(ON)");
        }

        var program = before.CloseAndOpen();
        var time = Monday.AddDays(days).AddHours(3);
        program.Emulator.SetClock(time);

        program.Advance(TimeSpan.FromSeconds(5));
        Assert.Equal(!isOn, IsDark(program));
        if (!isOn)
        {
            program.Press("ON");
        }

        AssertStack(program, "4:", "3:", "2: 7", "1: 8");
        AssertClock(program, time, TimeSpan.Zero);
    }

    /// <summary>
    /// REQ-12: section 6.1: after the setting of the clock, the program of a calculator that is off works for about 0.1 s.
    /// ON counts before, during, and after that; the own rules of the key queue (12.1) say that ON is never dropped.
    /// </summary>
    [Theory]
    [InlineData(0)]
    [InlineData(20)]
    [InlineData(80)]
    [InlineData(300)]
    public void OnCountsAtEachMomentAfterTheReturn(int milliseconds)
    {
        var before = OriginalProgram.StartWithEmptyStack(Monday);
        before.Press("7 ENTER 8 ENTER RS(ON)");
        var program = before.CloseAndOpen();
        program.Emulator.SetClock(Monday.AddDays(2));
        program.Advance(TimeSpan.FromMilliseconds(milliseconds));

        PressOnAsAPerson(program);
        program.Advance(TimeSpan.FromSeconds(3));

        Assert.False(IsDark(program));
        AssertStack(program, "4:", "3:", "2: 7", "1: 8");
    }

    /// <summary>
    /// REQ-11: section 6.1 allows the setting only while the processor sleeps. A jump that comes while the first setting
    /// still waits is added.
    /// </summary>
    [Fact]
    public void CalculationEndsBeforeTheClockIsSet()
    {
        var before = OriginalProgram.StartWithEmptyStack(Monday);
        before.Press("LS(−) 0 SPC 1 SPC 2000 SPC α α F O R SPC I SPC I SPC α + SPC α α N E X T ENTER");
        StartCalculation(before);
        before.Advance(TimeSpan.FromSeconds(1));
        Assert.True(before.IsBusy);

        var program = before.CloseAndOpen();
        var time = Monday.AddDays(2);
        program.Emulator.SetClock(time);
        program.Advance(TimeSpan.FromSeconds(2));
        Assert.True(program.IsBusy);
        program.Emulator.AddTime(TimeSpan.FromHours(1));
        program.Advance(TimeSpan.FromSeconds(1));
        Assert.True(program.IsBusy);
        program.WaitUntilIdle();

        // The sum of 1 to 2000 is 2000 × 2001 / 2.
        AssertStack(program, "1: 2001000");
        AssertClock(program, time, TimeSpan.FromHours(1));
    }

    /// <summary>REQ-11: section 6.1, measured with revision K: the alarm comes at its time after the clock was set.</summary>
    [Theory]
    [InlineData(10, true)]
    [InlineData(10, false)]
    [InlineData(120, true)]
    [InlineData(120, false)]
    public void AlarmComesAtItsTimeAfterTheReturn(int seconds, bool isOn)
    {
        var program = OpenWithAlarm(isOn);
        program.Emulator.SetClock(AlarmTime.AddSeconds(-seconds));

        while (!IsAlertShown(program))
        {
            Assert.True(program.Elapsed < TimeSpan.FromSeconds(seconds + 5), "The alarm does not come.");
            program.Advance(Step);
        }

        Assert.InRange(program.Elapsed.TotalSeconds, seconds - 1, seconds + 1);
    }

    /// <summary>REQ-11: section 6.1, measured with revision K: an alarm that has passed is reported at once.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PassedAlarmIsReportedAfterTheReturn(bool isOn)
    {
        var program = OpenWithAlarm(isOn);
        program.Emulator.SetClock(AlarmTime.AddDays(1));

        program.Advance(TimeSpan.FromSeconds(1));

        Assert.True(IsAlertShown(program), program.Look().Draw());
    }

    /// <summary>
    /// REQ-11, REQ-12: an alarm switches the display on. ON counts while it comes and shortly after it, because it is never
    /// dropped (section 12.1).
    /// </summary>
    [Theory]
    [InlineData(-50)]
    [InlineData(5)]
    [InlineData(20)]
    [InlineData(80)]
    [InlineData(150)]
    [InlineData(1000)]
    public void OnCountsWhileAnAlarmComes(int milliseconds)
    {
        var program = OpenWithAlarm(isOn: false);
        program.Emulator.SetClock(AlarmTime.AddSeconds(-10));
        program.Advance(TimeSpan.FromSeconds(10) + TimeSpan.FromMilliseconds(milliseconds));

        PressOnAsAPerson(program);
        program.Advance(TimeSpan.FromSeconds(60));

        Assert.False(IsDark(program));
        AssertStack(program, "1: 1");
    }

    /// <summary>REQ-05: section 12.1: ON during a calculation stops it. The program itself takes about 0.7 s of the 27 s (K).</summary>
    [Fact]
    public void OnStopsACalculation()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("LS(−) 1 SPC 10000 SPC α α F O R SPC I SPC N E X T ENTER");
        StartCalculation(program);
        program.Advance(TimeSpan.FromSeconds(1));
        Assert.True(program.IsBusy);

        PressOnAsAPerson(program);
        program.Advance(TimeSpan.FromSeconds(1));

        Assert.False(program.IsBusy);
    }

    /// <summary>REQ-05: UG 5-16 (ON-C clears the stack), section 5.3 (ON-SPC, coma). ON-D is in <see cref="OriginalProgramTests"/>.</summary>
    [Fact]
    public void OnWorksTogetherWithOtherKeys()
    {
        var program = OriginalProgram.StartWithEmptyStack(Monday);
        program.Press("7 ENTER");
        program.TapWithOn(Hp48gxKey.C);
        // The program starts again and needs a moment until it draws the stack.
        program.Advance(TimeSpan.FromSeconds(2));
        AssertStack(program, "4:", "3:", "2:", "1:");

        program.Press("8 ENTER");
        program.TapWithOn(Hp48gxKey.Space);
        Assert.True(IsDark(program));
        program.Press("ON");
        Assert.False(IsDark(program));
    }

    /// <summary>
    /// REQ-11: section 6: the clock follows TIMER2 and so the real time, also when the calculator switches off in between
    /// (QSG 1-3) and its processor becomes faster.
    /// </summary>
    [Fact]
    public void ClockIsRightAfterAnHour()
    {
        var program = OriginalProgram.StartWithEmptyStack(Monday);

        for (var time = TimeSpan.Zero; time < TimeSpan.FromHours(1); time += TimeSpan.FromMilliseconds(16))
        {
            program.Advance(TimeSpan.FromMilliseconds(16));
        }

        Assert.True(IsDark(program));
        program.Press("ON");
        AssertClock(program, Monday, TimeSpan.Zero);
    }

    /// <summary>REQ-11: section 6.1: the time that the calculator missed, and a clock of the computer that was set back.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void ClockFollowsAJump(int hours)
    {
        var program = OriginalProgram.StartWithEmptyStack(Monday);

        program.Emulator.AddTime(TimeSpan.FromHours(hours));

        program.Advance(TimeSpan.FromSeconds(5));
        Assert.False(IsDark(program));
        AssertClock(program, Monday, TimeSpan.FromHours(hours));
    }

    /// <summary>REQ-12: QSG 1-3 (switching off), section 5.3 (the program looks only at ON).</summary>
    [Fact]
    public void SwitchedOffProgramStaysDarkUntilOn()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER 8 ENTER RS(ON)");
        Assert.True(IsDark(program));

        program.Press("5");
        Assert.True(IsDark(program));

        program.Press("ON");
        Assert.False(IsDark(program));
        AssertStack(program, "4:", "3:", "2: 7", "1: 8");
    }

    /// <summary>
    /// REQ-12: QSG 1-3: the calculator switches itself off after 10 minutes. That these go on over a return and a jump of
    /// the clock is an own choice (section 12, automatic switch-off).
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData(2)]
    [InlineData(-365)]
    public void SwitchesItselfOffAfterTenMinutes(int? daysOfJump)
    {
        var program = OriginalProgram.StartWithEmptyStack(Monday);
        program.Press("7 ENTER");
        program.Advance(TimeSpan.FromMinutes(4));
        if (daysOfJump is { } days)
        {
            program = program.CloseAndOpen();
            program.Emulator.SetClock(Monday.AddDays(days));
        }

        program.Advance(TimeSpan.FromSeconds((5 * 60) + 45));
        Assert.False(IsDark(program));

        program.Advance(TimeSpan.FromSeconds(30));
        Assert.True(IsDark(program));

        program.Press("ON");
        AssertStack(program, "1: 7");
    }

    private static DateTime AlarmTime => Monday.AddMinutes(30);

    /// <summary>
    /// The state with an alarm at <see cref="AlarmTime"/>. STOALARM takes the time as HH.MMSS, for the present day.
    /// </summary>
    private static OriginalProgram OpenWithAlarm(bool isOn)
    {
        var before = OriginalProgram.StartWithEmptyStack(Monday);
        before.Press("14.3 SPC α α S T O A L A R M ENTER");
        AssertStack(before, "1: 1");
        if (!isOn)
        {
            before.Press("RS(ON)");
        }

        Assert.False(IsAlertShown(before));
        Assert.Equal(!isOn, IsDark(before));
        return before.CloseAndOpen();
    }

    private static bool IsAlertShown(OriginalProgram program) =>
        program.Emulator.ReadPicture().Annunciators.HasFlag(Hp48gxAnnunciators.Alert);

    /// <summary>No pixel and no annunciator.</summary>
    private static bool IsDark(OriginalProgram program)
    {
        var screen = program.Look();
        return screen.IsLight && screen.Picture.Annunciators == Hp48gxAnnunciators.None;
    }

    private static void PressOnAsAPerson(OriginalProgram program)
    {
        program.Emulator.Press(Hp48gxKey.On);
        program.Advance(TimeSpan.FromMilliseconds(80));
        program.Emulator.Release(Hp48gxKey.On);
    }

    /// <summary>Starts the program on the stack, and does not wait for its end.</summary>
    private static void StartCalculation(OriginalProgram program)
    {
        program.Emulator.Press(Hp48gxKey.Eval);
        program.Advance(TimeSpan.FromMilliseconds(50));
        program.Emulator.Release(Hp48gxKey.Eval);
        program.Advance(TimeSpan.FromMilliseconds(100));
        Assert.True(program.IsBusy);
    }

    private static void AssertStack(OriginalProgram program, params string[] lines)
    {
        var text = program.Read();
        Assert.True(lines.SequenceEqual(text.Lines.Select(line => line.Text).TakeLast(lines.Length)), text.ToString());
    }

    /// <summary>DATE gives MM.DDYYYY and TIME gives HH.MMSS with the parts of a second behind it (section 4 of the behaviour).</summary>
    /// <param name="start">The time of the clock when <paramref name="program"/> was at zero.</param>
    /// <param name="jump">What was added since then.</param>
    private static void AssertClock(OriginalProgram program, DateTime start, TimeSpan jump)
    {
        program.Press("α α D A T E ENTER");
        var date = ReadNumber(program);
        program.Press("α α T I M E");
        var earliest = start + jump + program.Elapsed - Tolerance;
        program.Press("ENTER");
        var latest = start + jump + program.Elapsed + Tolerance;
        var time = ReadNumber(program);

        var day = DateTime.ParseExact(date.ToString("00.000000", CultureInfo.InvariantCulture), "MM.ddyyyy", CultureInfo.InvariantCulture);
        var hours = decimal.Truncate(time);
        var minutes = decimal.Truncate((time - hours) * 100);
        var seconds = (((time - hours) * 100) - minutes) * 100;
        Assert.InRange(day.AddHours((double)hours).AddMinutes((double)minutes).AddSeconds((double)seconds), earliest, latest);
    }

    private static decimal ReadNumber(OriginalProgram program)
    {
        var text = program.Read();
        var line = text.Lines[^1].Text;
        Assert.True(line.StartsWith("1: ", StringComparison.Ordinal), text.ToString());
        Assert.True(decimal.TryParse(line[3..], NumberStyles.Float, CultureInfo.InvariantCulture, out var number), text.ToString());
        return number;
    }
}
