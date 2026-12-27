using Calcseum.Hp48gx.Tests;
using Calcseum.Sound;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// REQ-21: the changes of the beeper become tones of a square wave (hp48gx-hardware.md, 4.2). How they are grouped, and
/// when a tone counts as running, are own choices of the story.
/// </summary>
public class BeeperTonesTests
{
    [Fact]
    public void SquareWaveBecomesOnePartOfTheSameFrequencyAndLength()
    {
        var tones = new BeeperTones();

        var tone = tones.Next(Wave(Ms(5), 440, Ms(100)), Ms(150));

        var part = Assert.Single(tone!.Parts);
        Assert.Equal(440, part.StartFrequency, 0.01);
        Assert.Equal(440, part.EndFrequency, 0.01);
        Assert.Equal(1, part.Volume);
        Assert.Equal(100, part.Length!.Value.TotalMilliseconds, 0.01);
        Assert.Null(tones.Next([], Ms(170)));
    }

    [Fact]
    public void EachFrequencyGetsItsOwnPart()
    {
        var first = Wave(Ms(0), 1000, Ms(50));
        var changes = first.Concat(Wave(first[^1].Time, 600, Ms(50), !first[^1].IsOn).Skip(1)).ToList();

        var tone = new BeeperTones().Next(changes, Ms(200));

        Assert.Equal([1000, 600], tone!.Parts.Select(part => Math.Round(part.StartFrequency, 1)));
        Assert.All(tone.Parts, part => Assert.Equal(50, part.Length!.Value.TotalMilliseconds, 0.01));
    }

    /// <summary>
    /// Two tones with a pause between them in one step: the pause is a part without volume, also a short one that is
    /// longer than two half periods.
    /// </summary>
    [Theory]
    [InlineData(60)]
    [InlineData(5)]
    public void PauseIsSilent(double pause)
    {
        var changes = Wave(Ms(0), 1000, Ms(20)).Concat(Wave(Ms(20 + pause), 1000, Ms(20), isFirstOn: false)).ToList();

        var tone = new BeeperTones().Next(changes, Ms(200));

        Assert.Equal([1, 0, 1], tone!.Parts.Select(part => part.Volume));
        Assert.Equal([20, pause, 20], tone.Parts.Select(part => Math.Round(part.Length!.Value.TotalMilliseconds, 3)));
    }

    /// <summary>A tone that runs at the end of the step stays open; it ends with silence or with its last part.</summary>
    [Fact]
    public void RunningToneStaysOpenUntilItStops()
    {
        var tones = new BeeperTones();
        var changes = Wave(Ms(0), 500, Ms(100));

        var first = tones.Next(changes.TakeWhile(change => change.Time <= Ms(16)).ToList(), Ms(16.5));
        Assert.Null(Assert.Single(first!.Parts).Length);
        Assert.Equal(500, first.Parts[0].StartFrequency, 0.01);

        // A step without a change, shorter than two half periods: the tone goes on.
        Assert.Null(tones.Next([], Ms(17)));

        var second = tones.Next(changes.Where(change => change.Time > Ms(16) && change.Time <= Ms(33)).ToList(), Ms(33.5));
        Assert.Null(Assert.Single(second!.Parts).Length);

        // The tone stopped at 100 ms, in this step: its rest from the step before is heard, then nothing.
        var third = tones.Next(changes.Where(change => change.Time > Ms(33)).ToList(), Ms(150));
        Assert.Equal(100 - 33.5, Assert.Single(third!.Parts).Length!.Value.TotalMilliseconds, 0.01);
        Assert.Null(tones.Next([], Ms(170)));
    }

    [Fact]
    public void OpenToneThatStopsBetweenTwoStepsEndsWithSilence()
    {
        var tones = new BeeperTones();
        var changes = Wave(Ms(0), 500, Ms(16));
        Assert.Null(tones.Next(changes, Ms(16.5))!.Parts[^1].Length);

        Assert.Same(Tone.Silence, tones.Next([], Ms(33)));
        Assert.Null(tones.Next([], Ms(50)));
    }

    /// <summary>A level that stays is no tone, also when the bit is up.</summary>
    [Fact]
    public void SingleChangeIsSilence()
    {
        var tones = new BeeperTones();

        Assert.Null(tones.Next([new Hp48gxBeeperChange(Ms(3), true)], Ms(16)));
        Assert.Null(tones.Next([new Hp48gxBeeperChange(Ms(500), false)], Ms(516)));
        Assert.Null(tones.Next([], Ms(533)));
    }

    /// <summary>The changes from the second step on continue the first part.</summary>
    [Fact]
    public void ToneThatStartsAfterSilenceBeginsAtItsFirstChange()
    {
        var tones = new BeeperTones();
        Assert.Null(tones.Next([], Ms(16)));

        var tone = tones.Next(Wave(Ms(20), 2000, Ms(5)), Ms(50));

        Assert.Equal(5, Assert.Single(tone!.Parts).Length!.Value.TotalMilliseconds, 0.01);
    }

    /// <summary>
    /// The AUR, entry BEEP, with the original program in steps of the view: each tone is 440 Hz within 2 %, and the tones
    /// end about 1 s after the first one, a step later at most. Skipped without <c>roms/gxrom-k</c>.
    /// </summary>
    [Fact]
    public void BeepOfTheOriginalProgramIsOneSecondOf440Hertz()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("440 SPC 1 SPC α α B E E P");
        var emulator = program.Emulator;
        var tones = new BeeperTones();
        tones.Next(emulator.TakeBeeperChanges(), emulator.Time);
        var step = TimeSpan.FromSeconds(1.0 / 60);
        var heard = new List<(TimeSpan Time, Tone Tone)>();

        emulator.Press(Hp48gxKey.Enter);
        for (var time = TimeSpan.Zero; time < TimeSpan.FromSeconds(3); time += step)
        {
            if (time >= TimeSpan.FromMilliseconds(50))
            {
                emulator.Release(Hp48gxKey.Enter);
            }

            emulator.Advance(step);
            if (tones.Next(emulator.TakeBeeperChanges(), emulator.Time) is { } tone)
            {
                heard.Add((time, tone));
            }
        }

        Assert.All(heard.SelectMany(pair => pair.Tone.Parts), part => Assert.InRange(part.StartFrequency, 440 * 0.98, 440 * 1.02));
        var (end, last) = heard[^1];
        var lastLength = last.Parts.Aggregate(TimeSpan.Zero, (sum, part) => sum + (part.Length ?? TimeSpan.Zero));
        Assert.True(last.Parts.Count == 0 || last.Parts[^1].Length is not null);
        Assert.InRange((end + lastLength - heard[0].Time).TotalSeconds, 0.98, 1.02 + step.TotalSeconds);
    }

    private static TimeSpan Ms(double milliseconds) => TimeSpan.FromTicks((long)Math.Round(milliseconds * TimeSpan.TicksPerMillisecond));

    /// <summary>The changes of a square wave: the first goes up, the last ends the length.</summary>
    private static List<Hp48gxBeeperChange> Wave(TimeSpan start, double frequency, TimeSpan length, bool isFirstOn = true)
    {
        var halves = (int)Math.Round(length.TotalSeconds * 2 * frequency);
        return [.. Enumerable.Range(0, halves + 1).Select(i =>
            new Hp48gxBeeperChange(start + (length * i / halves), isFirstOn == (i % 2 == 0)))];
    }
}
