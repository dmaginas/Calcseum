using Calcseum.Sound;

namespace Calcseum.CasioCfx400.Tests;

/// <summary>
/// The time mode, the hold of B, and the kept state, from the story "Users tell the time on a Casio CFX-400"; the rest of
/// a tone and the kept alarm, from the story "Users wake to the alarm of a Casio CFX-400". The cases of the time, the
/// alarm, and the stopwatch in the file are in the groups named in <see cref="SharedCase"/>.
/// </summary>
public class Cfx400WatchTests
{
    private static readonly DateTime Tuesday = new(2026, 6, 30, 22, 58, 50);

    /// <summary>REQ-10, own choice of the build: the hold counts only for a B with no key since, outside the setting.</summary>
    [Fact]
    public void OnlyAHeldBWithNoKeySinceStartsTheSetting()
    {
        var watch = new Cfx400Watch(Tuesday, null);
        watch.Hold(Cfx400Key.B);
        Assert.Null(watch.Display.Time!.Setting);

        watch.Press(Cfx400Key.B);
        watch.Press(Cfx400Key.Digit5);
        watch.Hold(Cfx400Key.B);
        Assert.Null(watch.Display.Time!.Setting);

        watch.Press(Cfx400Key.B);
        watch.Hold(Cfx400Key.A);
        Assert.Null(watch.Display.Time!.Setting);

        watch.SetComputerTime(Tuesday.AddSeconds(2));
        watch.Hold(Cfx400Key.B);
        Assert.Equal(Cfx400TimePart.Second, watch.Display.Time!.Setting);

        // A second hold of the same press, and a B that ends the setting, start nothing.
        watch.Press(Cfx400Key.A);
        watch.Hold(Cfx400Key.B);
        Assert.Equal(Cfx400TimePart.Hour, watch.Display.Time!.Setting);
        watch.Press(Cfx400Key.B);
        watch.Hold(Cfx400Key.B);
        Assert.Null(watch.Display.Time!.Setting);
    }

    /// <summary>REQ-10, own choice of the build: a B pressed in a calculator mode and held does nothing.</summary>
    [Fact]
    public void HoldDoesNothingInTheCalculator()
    {
        var watch = Keys.Press("5");
        watch.Press(Cfx400Key.B);
        watch.Hold(Cfx400Key.B);
        Assert.Equal("0.", Keys.Read(watch.Display));
    }

    /// <summary>REQ-10, decided 2026-12-28: the setting keeps the difference while the computer's time goes on.</summary>
    [Fact]
    public void SettingKeepsTheDifference()
    {
        var watch = new Cfx400Watch(new DateTime(2026, 6, 30, 22, 50, 50), null);
        Press(watch, Cfx400Key.B);
        watch.Hold(Cfx400Key.B);
        Press(watch, Cfx400Key.A, Cfx400Key.A, Cfx400Key.Digit5, Cfx400Key.Digit5, Cfx400Key.B);

        Assert.Equal(TimeSpan.FromMinutes(5), watch.Kept.Difference);
        watch.SetComputerTime(new DateTime(2026, 6, 30, 23, 50, 50));
        Assert.Equal("TU 6-30 11:55 50:PM", Keys.Read(watch.Display));
    }

    /// <summary>REQ-17, decided 2026-12-28: the watch keeps the memory, the unit, the 12/24 choice, and the difference.</summary>
    [Fact]
    public void KeptStateComesBack()
    {
        var watch = new Cfx400Watch(Tuesday, null);
        Assert.Equal(Cfx400KeptState.New, watch.Kept);
        Press(watch, Cfx400Key.B);
        watch.Hold(Cfx400Key.B);
        Press(watch, Cfx400Key.A, Cfx400Key.A, Cfx400Key.Digit0, Cfx400Key.Digit3, Cfx400Key.B, Cfx400Key.A);
        Press(watch, Cfx400Key.C, Cfx400Key.Digit5, Cfx400Key.L, Cfx400Key.Multiply, Cfx400Key.A, Cfx400Key.Multiply);
        Press(watch, Cfx400Key.Digit7, Cfx400Key.Add);

        var kept = watch.Kept;
        Assert.Equal(TimeSpan.FromMinutes(-55), kept.Difference);
        Assert.True(kept.Is24Hour);
        Assert.Equal(Cfx400AngleUnit.Rad, kept.Unit);
        var text = kept.ToText();
        Assert.Equal("""{"difference": -33000000000, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": 0, "isAlarmOn": false, "isSignalOn": false}""", text);
        Assert.Equal(kept, Cfx400KeptState.FromText(text));

        var again = new Cfx400Watch(Tuesday.AddHours(1), Cfx400KeptState.FromText(text));
        Assert.Equal("TU 6-30 23:03 50", Keys.Read(again.Display));
        Press(again, Cfx400Key.C, Cfx400Key.L, Cfx400Key.Divide);
        Assert.Equal("5.:M RAD", Keys.Read(again.Display));
    }

    /// <summary>REQ-17: the memory keeps all 12 digits and its sign, beyond the 8 shown.</summary>
    [Theory]
    [InlineData("0E0")]
    [InlineData("-123456789012E-110")]
    [InlineData("999999999999E88")]
    [InlineData("1E-99")]
    public void MemoryTextComesBack(string memory)
    {
        var text = $$"""{"difference": 0, "is24Hour": false, "unit": "Gra", "memory": "{{memory}}", "alarm": 0, "isAlarmOn": false, "isSignalOn": false}""";
        var kept = Cfx400KeptState.FromText(text);

        Assert.NotNull(kept);
        Assert.Equal(text, kept.ToText());
    }

    /// <summary>REQ-18, decided 2026-12-28: a damaged state is no state; the watch starts as a new one.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("not JSON")]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("""{"is24Hour": true, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": "0", "is24Hour": true, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": 1.5, "is24Hour": true, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": 31622400000000001, "is24Hour": true, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": -31622400000000001, "is24Hour": true, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": 1, "unit": "Rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "rad", "memory": "5E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "1", "memory": "5E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": 5}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "1234567890123E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "1E100"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "1E-100"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5-E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": " 5E0"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E99999999999"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": -1}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": 1440}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": 7.5}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": "6:45"}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": null}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "isAlarmOn": 1}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "isAlarmOn": null}""")]
    [InlineData("""{"difference": 0, "is24Hour": true, "unit": "Rad", "memory": "5E0", "isSignalOn": "true"}""")]
    [InlineData("{\"difference\": 0, \"is24Hour\": true, \"unit\": \"Rad\", \"memory\": \"5E0\"")]
    public void DamagedTextIsNoState(string text)
    {
        Assert.Null(Cfx400KeptState.FromText(text));
        Assert.Equal(new Cfx400Watch(Tuesday, null).Display, new Cfx400Watch(Tuesday, Cfx400KeptState.FromText(text)).Display);
    }

    /// <summary>REQ-17, own choice: the alarm time and both states come back, and the marks with them.</summary>
    [Fact]
    public void AlarmComesBack()
    {
        var watch = new Cfx400Watch(Tuesday, null);
        Press(watch, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C, Cfx400Key.B, Cfx400Key.Digit7, Cfx400Key.A);
        Press(watch, Cfx400Key.Digit3, Cfx400Key.Digit0, Cfx400Key.B, Cfx400Key.L);
        var text = watch.Kept.ToText();
        Assert.Equal(
            """{"difference": 0, "is24Hour": false, "unit": "Deg", "memory": "0E0", "alarm": 450, "isAlarmOn": true, "isSignalOn": false}""",
            text);

        var again = new Cfx400Watch(Tuesday, Cfx400KeptState.FromText(text));
        Assert.Equal(watch.Kept, again.Kept);
        Press(again, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C);
        Assert.Equal("AL 10:58 7:30:AM Alarm", Keys.Read(again.Display));
        Press(again, Cfx400Key.L);
        Assert.Equal("AL 10:58 7:30:AM Signal", Keys.Read(Reopen(again)));

        static Cfx400Display Reopen(Cfx400Watch watch)
        {
            var next = new Cfx400Watch(Tuesday, Cfx400KeptState.FromText(watch.Kept.ToText()));
            Press(next, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C);
            return next.Display;
        }
    }

    /// <summary>REQ-17, own choice: a state from before the alarm mode keeps its values and gets the alarm of a new watch.</summary>
    [Fact]
    public void StateWithoutTheAlarmIsNotDamaged()
    {
        var kept = Cfx400KeptState.FromText(
            """{"difference": 600000000, "is24Hour": true, "unit": "Rad", "memory": "5E0"}""");

        Assert.NotNull(kept);
        Assert.Equal(TimeSpan.FromMinutes(1), kept.Difference);
        Assert.True(kept.Is24Hour);
        Assert.Equal(Cfx400AngleUnit.Rad, kept.Unit);
        Assert.Equal((0, false, false), (kept.AlarmMinute, kept.IsAlarmOn, kept.IsSignalOn));
        var watch = new Cfx400Watch(Tuesday, kept);
        Press(watch, Cfx400Key.C, Cfx400Key.L, Cfx400Key.Divide);
        Assert.Equal("5.:M RAD", Keys.Read(watch.Display));
    }

    /// <summary>
    /// REQ-19, own choice: for a listener who turns the sound on meanwhile, the rest of the alarm of 20 s, and of the
    /// demonstration; a signal does not come back.
    /// </summary>
    [Fact]
    public void CurrentToneIsTheRestOfTheAlarm()
    {
        var start = new DateTime(2026, 6, 30, 6, 44, 59);
        var kept = Cfx400KeptState.FromText(
            """{"difference": 0, "is24Hour": true, "unit": "Deg", "memory": "0E0", "alarm": 405, "isAlarmOn": true, "isSignalOn": true}""");
        var watch = new Cfx400Watch(start, kept);
        Assert.Same(Tone.Silence, watch.CurrentTone);
        watch.SetComputerTime(start.AddSeconds(1));
        Assert.Equal("Alarm", Keys.Name(watch.CurrentTone));

        watch.SetComputerTime(start.AddSeconds(1 + 5.05)); // 0.075 s of a beep are left.
        var rest = watch.CurrentTone.Parts;
        Assert.Equal(0.075, rest[0].Length!.Value.TotalSeconds, 6);
        Assert.Equal(1, rest[0].Volume);
        Assert.Equal(0.125, rest[1].Length!.Value.TotalSeconds, 6);
        Assert.Equal(0, rest[1].Volume);
        Assert.Equal(20 - 5.05, rest.Sum(part => part.Length!.Value.TotalSeconds), 6);

        watch.SetComputerTime(start.AddSeconds(21));
        Assert.Same(Tone.Silence, watch.CurrentTone);

        Press(watch, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C, Cfx400Key.A);
        watch.SetComputerTime(start.AddSeconds(23));
        Assert.Equal(18, watch.CurrentTone.Parts.Sum(part => part.Length!.Value.TotalSeconds), 6);
        watch.Release(Cfx400Key.A);
        Assert.Same(Tone.Silence, watch.CurrentTone);

        var hour = new DateTime(2026, 6, 30, 10, 0, 0);
        watch.SetComputerTime(hour.AddSeconds(-1));
        var tones = new List<Tone>();
        watch.ToneChanged += tones.Add;
        watch.SetComputerTime(hour);
        Assert.Equal("Signal", Keys.Name(Assert.Single(tones)));
        Assert.Same(Tone.Silence, watch.CurrentTone);
    }

    /// <summary>
    /// REQ-14, REQ-17, decided 2026-12-29: the stopwatch is not kept, and a beep does not come back when the sound is
    /// turned on.
    /// </summary>
    [Fact]
    public void StopwatchIsNotKept()
    {
        var watch = new Cfx400Watch(Tuesday, null);
        Press(watch, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C, Cfx400Key.C, Cfx400Key.A);
        Assert.Same(Tone.Silence, watch.CurrentTone);
        Assert.True(watch.ShowsCountingStopwatch);
        watch.SetRunningTime(TimeSpan.FromSeconds(5));
        Assert.Equal("ST 00 0:00 05", Keys.Read(watch.Display));
        Assert.Equal(Cfx400KeptState.New, watch.Kept);
    }

    /// <summary>Own choice of the build: other values are ignored, so that a later story may add some.</summary>
    [Fact]
    public void OtherValuesAreIgnored()
    {
        var kept = Cfx400KeptState.FromText(
            """{"stopwatch": "6:45", "difference": 600000000, "is24Hour": true, "unit": "Deg", "memory": "25E-1"}""");

        Assert.NotNull(kept);
        Assert.Equal(TimeSpan.FromMinutes(1), kept.Difference);
    }

    private static void Press(Cfx400Watch watch, params Cfx400Key[] keys)
    {
        foreach (var key in keys)
        {
            watch.Press(key);
        }
    }
}
