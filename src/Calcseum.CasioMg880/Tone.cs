namespace Calcseum.CasioMg880;

/// <summary>
/// What the MG-880 sounds like from one moment on: parts that follow each other. It is a square wave with equal halves.
/// The device plays one tone at a time, so a new tone replaces the old one.
/// </summary>
public sealed class Tone(params IReadOnlyList<TonePart> parts)
{
    private const int LoudestTenths = 10;
    private const int QuietestTenths = 3;

    /// <summary>Ends the tone before.</summary>
    public static Tone Silence { get; } = new();

    public IReadOnlyList<TonePart> Parts { get; } = parts;

    public static Tone Steady(double frequency, double seconds) =>
        new(new TonePart(frequency, frequency, 1, TimeSpan.FromSeconds(seconds)));

    /// <summary>
    /// A note: it starts at full volume and loses 10 % with each of 7 steps. At 30 % it stays until it is ended.
    /// </summary>
    /// <param name="stepTime">The time until the next step.</param>
    /// <param name="elapsed">The part of the note that is over.</param>
    public static Tone Fading(double frequency, TimeSpan stepTime, TimeSpan elapsed = default)
    {
        var parts = new List<TonePart>();
        for (var tenths = LoudestTenths; tenths >= QuietestTenths; tenths--)
        {
            var end = stepTime * (LoudestTenths - tenths + 1);
            var isLast = tenths == QuietestTenths;
            if (isLast || end > elapsed)
            {
                var start = end - stepTime;
                TimeSpan? length = isLast ? null : end - (elapsed > start ? elapsed : start);
                parts.Add(new TonePart(frequency, frequency, tenths / 10.0, length));
            }
        }

        return new Tone(parts);
    }
}

/// <summary>A part of a tone. Its frequency changes evenly from the start to the end.</summary>
/// <param name="StartFrequency">In hertz.</param>
/// <param name="EndFrequency">In hertz.</param>
/// <param name="Volume">From 0, a gap, to 1.</param>
/// <param name="Length">Without a length, the last part stays until the next tone.</param>
public readonly record struct TonePart(double StartFrequency, double EndFrequency, double Volume, TimeSpan? Length);
