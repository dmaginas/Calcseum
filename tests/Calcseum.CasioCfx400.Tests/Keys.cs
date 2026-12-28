using System.Globalization;
using System.Text.RegularExpressions;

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

    /// <summary>Presses the keys on a new watch and checks each display in brackets.</summary>
    /// <param name="name">Names the case in the message of a failure, together with the steps.</param>
    public static void AssertDisplays(string name, string steps)
    {
        var start = Step().Match(steps) is { Groups: var groups } && groups["time"].Success
            ? ReadTime(groups["time"].Value, null)
            : (DateTime?)null;
        var calculator = start is { } startTime ? new Cfx400Watch(startTime, null) : NewCalculator();
        var now = start ?? Start;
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
            else if (step.Value == "H")
            {
                calculator.Press(Cfx400Key.B);
                calculator.Hold(Cfx400Key.B);
            }
            else
            {
                calculator.Press(Find(step.Value[0]));
            }
        }

        Assert.True(string.IsNullOrWhiteSpace(steps[end..]), $"{name}: {steps} has an unknown key at the end");
        Assert.True(checks > 0, $"{name}: {steps} has no display");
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
        if (display.Time is { } time)
        {
            var digits = $"{time.Day} {time.Date} {time.Clock}" + (time.Seconds.Length > 0 ? " " + time.Seconds : "");
            var lit = new[] { time.Half, time.Setting?.ToString() ?? "" }.Where(sign => sign.Length > 0).ToList();
            return digits + (lit.Count > 0 ? ":" + string.Join(' ', lit) : "");
        }

        if (display.ModeName.Length > 0)
        {
            return display.ModeName;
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
        return number + (signs.Count > 0 ? ":" + string.Join(' ', signs) : "");
    }

    /// <summary><c>2026-06-30 22:58:50</c>, or <c>22:59:40</c> on the date of the time before.</summary>
    private static DateTime ReadTime(string text, DateTime? before) => before is { } date && text.Length == 8
        ? date.Date + TimeSpan.ParseExact(text, @"hh\:mm\:ss", CultureInfo.InvariantCulture)
        : DateTime.ParseExact(text, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\[(?<display>[^\]]+)\]|\{(?<time>[^}]+)\}|[0-9.+−×÷=BCLAH]")]
    private static partial Regex Step();
}
