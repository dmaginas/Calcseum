using System.Globalization;
using System.Text.RegularExpressions;
using Calcseum.Sound;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// Presses keys that are written as on the watch: the digits, <c>.</c>, <c>+ − × ÷ =</c> (the minus is U+2212), and the
/// buttons <c>B C L A</c>; so <c>L=</c> is (, and <c>A0</c> is °′″ ←. A display in brackets is expected at this point:
/// the digits, the exponent after <c>|</c>, and after a colon the signs that are lit, separated by spaces: <c>M</c>,
/// <c>K</c>, the unit if it is not DEG, and the key position if it is not home. An error is <c>E</c>:
/// <c>.8A1−.9A2=A0[27°17′17]</c>, <c>99999999+1=[1.|08]</c>, <c>12××2.3=[27.6:K]</c>, <c>70A8[E]</c>. In the base-n
/// mode the signs are <c>K</c>, the base, and <c>Inv</c>, without a unit or <c>M</c>: <c>C[C2]A÷7A5A5A5A7[32767.:DEC]</c>,
/// <c>C[C2]A[0.:DEC Inv]</c>. The name of a mode stands alone: <c>C[C2]=[0.:DEC]</c> The keys run on a new
/// <see cref="Cfx400Watch"/>. Spaces outside the brackets do not count.
/// <para>
/// Steps that begin with a computer time in braces, <c>{2026-06-30 22:58:50}</c>, start in the time mode at that time;
/// later braces set a new computer time, <c>{22:59:40}</c> on the same date or with a date of their own. <c>H</c> is B
/// pressed and held 2 s. Any other steps start in the scientific mode, cleared, as after C and the end of <c>C1</c>. The
/// time shows the digits, then after a colon <c>AM</c> or <c>PM</c> and the flashing position:
/// <c>{2026-06-30 22:58:50}[TU 6-30 10:58 50:PM]H[TU 6-30 10:58 50:PM Second]</c>; while the year flashes, the lower row
/// shows the year without the seconds: <c>[TU 6-30 2026:PM Year]</c>.
/// </para>
/// <para>
/// The alarm mode shows the current time, the alarm time, its half, and the flashing position:
/// <c>[AL 10:58 6:45:AM Hour]</c>. In every mode, the marks are the last signs: <c>Alarm</c>, <c>Signal</c>, as in
/// <c>[C1:Alarm Signal]</c>. The tones that the watch reported since the last such check stand in angle brackets:
/// <c>&lt;Alarm&gt;</c>, the whole alarm of 20 s; <c>&lt;Signal&gt;</c>; <c>&lt;End&gt;</c>, silence; more than one with
/// spaces; and <c>&lt;&gt;</c> for none. An alarm that runs to its end reports nothing. <c>U</c> lets go the last key.
/// </para>
/// <para>
/// The stopwatch mode shows the 1/100 s, hours, minutes, and seconds, and the sign of a split time:
/// <c>[ST 34 0:00 12:Split]</c>. A number in round brackets lets the computer time and the running time go on by so many
/// seconds, <c>(2.34)</c>, in steps of at most 5 s, so that an alarm between sounds; braces set only the computer time, as
/// a person who sets the computer's clock. <c>&lt;Beep&gt;</c> is the start or the stop. <c>Light</c> is the last sign of
/// all, while the display is lit.
/// </para>
/// </summary>
internal static partial class Keys
{
    private static readonly Dictionary<char, Cfx400Key> Names = new()
    {
        ['.'] = Cfx400Key.Point,
        ['+'] = Cfx400Key.Add,
        ['−'] = Cfx400Key.Subtract,
        ['×'] = Cfx400Key.Multiply,
        ['÷'] = Cfx400Key.Divide,
        ['='] = Cfx400Key.Equals,
        ['B'] = Cfx400Key.B,
        ['C'] = Cfx400Key.C,
        ['L'] = Cfx400Key.L,
        ['A'] = Cfx400Key.A,
    };

    /// <summary>The computer time of steps that do not name one.</summary>
    private static readonly DateTime Start = new(2026, 6, 30, 12, 0, 0);

    /// <summary>A longer step of the computer time is a jump for the watch (cfx400-behaviour.md, own choice).</summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromSeconds(5);

    /// <summary>Presses the keys on a new watch and checks each display in brackets.</summary>
    /// <param name="name">Names the case in the message of a failure, together with the steps.</param>
    public static void AssertDisplays(string name, string steps)
    {
        var start = Step().Match(steps) is { Groups: var groups } && groups["time"].Success
            ? ReadTime(groups["time"].Value, null)
            : (DateTime?)null;
        var calculator = start is { } startTime ? new Cfx400Watch(startTime, null) : NewCalculator();
        var now = start ?? Start;
        var runningTime = TimeSpan.Zero;
        var tones = new List<string>();
        calculator.ToneChanged += tone => tones.Add(Name(tone));
        var lastKey = Cfx400Key.C;
        var end = 0;
        var checks = 0;
        foreach (Match step in Step().Matches(steps))
        {
            Assert.True(string.IsNullOrWhiteSpace(steps[end..step.Index]), $"{name}: {steps} has an unknown key");
            var isFirst = end == 0;
            end = step.Index + step.Length;
            if (step.Groups["display"] is { Success: true } expected)
            {
                var actual = Read(calculator.Display);
                Assert.True(expected.Value == actual, $"{name}: {steps} shows {actual} after {steps[..end]}");
                checks++;
            }
            else if (step.Groups["time"] is { Success: true } time)
            {
                if (!isFirst)
                {
                    now = ReadTime(time.Value, now);
                    calculator.SetComputerTime(now);
                }
            }
            else if (step.Groups["wait"] is { Success: true } wait)
            {
                var seconds = decimal.Parse(wait.Value, CultureInfo.InvariantCulture);
                var rest = TimeSpan.FromTicks((long)(seconds * TimeSpan.TicksPerSecond));
                while (rest > TimeSpan.Zero)
                {
                    var length = rest < LongestStep ? rest : LongestStep;
                    rest -= length;
                    runningTime += length;
                    now += length;
                    calculator.SetRunningTime(runningTime);
                    calculator.SetComputerTime(now);
                }
            }
            else if (step.Groups["tones"] is { Success: true } expectedTones)
            {
                var actual = string.Join(' ', tones);
                Assert.True(expectedTones.Value == actual, $"{name}: {steps} sounds <{actual}> after {steps[..end]}");
                tones.Clear();
                checks++;
            }
            else if (step.Value == "U")
            {
                calculator.Release(lastKey);
            }
            else if (step.Value == "H")
            {
                lastKey = Cfx400Key.B;
                calculator.Press(lastKey);
                calculator.Hold(Cfx400Key.B);
            }
            else
            {
                lastKey = Find(step.Value[0]);
                calculator.Press(lastKey);
            }
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]), $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no display");
    }

    /// <summary>
    /// The name of a tone in the notation, or its length if it is none of the four (decided 2026-12-29): the alarm has 80
    /// beeps of 0.125 s with equal gaps, the signal one beep of 0.1 s, the stopwatch one of 0.05 s, all with 2048 Hz.
    /// </summary>
    public static string Name(Tone tone)
    {
        var beep = new TonePart(2048, 2048, 1, TimeSpan.FromSeconds(0.125));
        return tone.Parts.Count == 0 ? "End"
            : tone.Parts.SequenceEqual([beep with { Length = TimeSpan.FromSeconds(0.1) }]) ? "Signal"
            : tone.Parts.SequenceEqual([beep with { Length = TimeSpan.FromSeconds(0.05) }]) ? "Beep"
            : tone.Parts.SequenceEqual(Enumerable.Range(0, 160).Select(i => beep with { Volume = 1 - (i % 2) })) ? "Alarm"
            : $"{tone.Parts.Count} parts";
    }

    public static Cfx400Key Find(char key) =>
        Names.TryGetValue(key, out var named) ? named : Cfx400Key.Digit0 + (key - '0');

    /// <summary>Presses the keys, written as in <see cref="AssertDisplays"/> but without displays.</summary>
    public static Cfx400Watch Press(string keys)
    {
        var calculator = NewCalculator();
        foreach (var key in keys.Where(key => !char.IsWhiteSpace(key)))
        {
            calculator.Press(Find(key));
        }

        return calculator;
    }

    /// <summary>A new watch in the scientific mode, cleared, as after C and the end of <c>C1</c>.</summary>
    public static Cfx400Watch NewCalculator()
    {
        var watch = new Cfx400Watch(Start, null);
        watch.Press(Cfx400Key.C);
        watch.EndModeName();
        return watch;
    }

    /// <summary>The display in the notation of the brackets.</summary>
    public static string Read(Cfx400Display display)
    {
        var (text, signs) = ReadMode(display);
        if (display.IsAlarmOn)
        {
            signs.Add("Alarm");
        }

        if (display.IsSignalOn)
        {
            signs.Add("Signal");
        }

        if (display.IsLit)
        {
            signs.Add("Light");
        }

        return text + (signs.Count > 0 ? ":" + string.Join(' ', signs) : "");
    }

    /// <summary>The text and the signs without the marks.</summary>
    private static (string Text, List<string> Signs) ReadMode(Cfx400Display display)
    {
        static List<string> Lit(string half, Cfx400TimePart? setting) =>
            [.. new[] { half, setting?.ToString() ?? "" }.Where(sign => sign.Length > 0)];

        if (display.Time is { } time)
        {
            var digits = $"{time.Day} {time.Date} {time.Clock}" + (time.Seconds.Length > 0 ? " " + time.Seconds : "");
            return (digits, Lit(time.Half, time.Setting));
        }

        if (display.Alarm is { } alarm)
        {
            return ($"AL {alarm.Now} {alarm.Clock}", Lit(alarm.Half, alarm.Setting));
        }

        if (display.Stopwatch is { } stopwatch)
        {
            return ($"ST {stopwatch.Hundredths} {stopwatch.Clock} {stopwatch.Seconds}", stopwatch.IsSplit ? ["Split"] : []);
        }

        if (display.ModeName.Length > 0)
        {
            return (display.ModeName, []);
        }

        var signs = new List<string>();
        if (display.HasMemory && display.Base is null)
        {
            signs.Add("M");
        }

        if (display.HasConstant)
        {
            signs.Add("K");
        }

        if (display.Base is { } numberBase)
        {
            signs.Add(numberBase.ToString().ToUpperInvariant());
        }
        else if (display.Unit != Cfx400AngleUnit.Deg)
        {
            signs.Add(display.Unit.ToString().ToUpperInvariant());
        }

        if (display.Position != Cfx400KeyPosition.Home)
        {
            signs.Add(display.Position.ToString());
        }

        var number = display.IsError ? "E" : display.Digits + (display.Exponent.Length > 0 ? "|" + display.Exponent : "");
        return (number, signs);
    }

    /// <summary><c>2026-06-30 22:58:50</c>, or <c>22:59:40</c> on the date of the time before.</summary>
    private static DateTime ReadTime(string text, DateTime? before) => before is { } date && text.Length == 8
        ? date.Date + TimeSpan.ParseExact(text, @"hh\:mm\:ss", CultureInfo.InvariantCulture)
        : DateTime.ParseExact(text, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\[(?<display>[^\]]+)\]|\{(?<time>[^}]+)\}|\((?<wait>[0-9.]+)\)|<(?<tones>[^>]*)>|[0-9.+−×÷=BCLAHU]")]
    private static partial Regex Step();
}
