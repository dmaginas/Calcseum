using Calcseum.Sound;

namespace Calcseum.CasioCfx400;

/// <summary>
/// The tones of the watch, calculated and all with 2048 Hz (cfx400-behaviour.md, Alarm and sounds; decided 2026-12-29).
/// </summary>
internal static class Cfx400Tones
{
    private const double Frequency = 2048;
    private const int BeepsPerSecond = 4;

    /// <summary>The alarm beeps for 20 s.</summary>
    public static readonly TimeSpan AlarmTime = TimeSpan.FromSeconds(20);

    /// <summary>A beep, and the gap after it.</summary>
    private static readonly TimeSpan BeepTime = TimeSpan.FromSeconds(1.0 / BeepsPerSecond / 2);

    /// <summary>The hourly signal: one beep of 0.1 s.</summary>
    public static Tone Signal { get; } = Tone.Steady(Frequency, 0.1);

    /// <summary>The start and the stop of the stopwatch: one beep of 0.05 s.</summary>
    public static Tone Beep { get; } = Tone.Steady(Frequency, 0.05);

    /// <summary>The alarm from the time given after its start on: 4 beeps a second with equal gaps.</summary>
    public static Tone Alarm(TimeSpan elapsed = default)
    {
        var parts = new List<TonePart>();
        var volume = 1;
        for (var start = TimeSpan.Zero; start < AlarmTime; start += BeepTime)
        {
            var end = start + BeepTime;
            if (end > elapsed)
            {
                parts.Add(new TonePart(Frequency, Frequency, volume, end - (elapsed > start ? elapsed : start)));
            }

            volume = 1 - volume;
        }

        return new Tone(parts);
    }
}
