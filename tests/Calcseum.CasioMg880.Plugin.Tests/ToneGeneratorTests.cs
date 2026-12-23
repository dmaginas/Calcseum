using Calcseum.CasioMg880.Plugin.Sound;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>
/// Measures the calculated samples. The tones are those of mg880-behaviour.md, Sound and Melody mode; the limits against
/// clicks and aliasing are own choices.
/// </summary>
public class ToneGeneratorTests
{
    private const int Rate = ToneGenerator.SampleRate;

    [Theory]
    [InlineData(420, 0.5)]
    [InlineData(495, 0.03)]
    [InlineData(736, 1.95)]
    [InlineData(1088, 0.05)]
    [InlineData(1128, 0.5)]
    public void ToneHasItsPitchAndItsLength(double frequency, double seconds)
    {
        var samples = Render(Tone.Steady(frequency, seconds), seconds + 0.1);

        Assert.Equal(seconds, (double)(LastSound(samples) + 1) / Rate, 0.002);
        Assert.Equal(frequency, MeasureFrequency(samples, 0.002, seconds - 0.002), frequency * 0.005);
    }

    /// <summary>Video A, 92.9 s: from 2060 to 1540 Hz.</summary>
    [Fact]
    public void SweepFallsEvenly()
    {
        var samples = Render(new Tone(new TonePart(2060, 1540, 1, TimeSpan.FromSeconds(0.4))), 0.4);

        Assert.Equal(2027.5, MeasureFrequency(samples, 0, 0.05), 15.0);
        Assert.Equal(1800, MeasureFrequency(samples, 0.175, 0.225), 15.0);
        Assert.Equal(1572.5, MeasureFrequency(samples, 0.35, 0.4), 15.0);
    }

    /// <summary>Collector page and video A: 7 steps of 10 %, one each 0.11 s, down to 30 %.</summary>
    [Fact]
    public void NoteBecomesQuieterAndStays()
    {
        var samples = Render(Tone.Fading(500, TimeSpan.FromSeconds(0.11)), 3);
        var full = Loudness(samples, 0.01, 0.1);

        for (var step = 1; step <= 7; step++)
        {
            var start = step * 0.11;
            Assert.Equal(1 - step * 0.1, Loudness(samples, start + 0.01, start + 0.1) / full, 0.01);
        }

        Assert.Equal(0.3, Loudness(samples, 2.9, 3) / full, 0.01);
    }

    /// <summary>Video A, 77.4 s: gaps between the four tones.</summary>
    [Fact]
    public void GapIsSilent()
    {
        var part = new TonePart(1088, 1088, 1, TimeSpan.FromSeconds(0.21));
        var samples = Render(new Tone(part, part with { Volume = 0, Length = TimeSpan.FromSeconds(0.22) }, part), 0.7);

        Assert.True(Loudness(samples, 0.05, 0.2) > 1000);
        Assert.Equal(0, Loudness(samples, 0.22, 0.42));
        Assert.True(Loudness(samples, 0.44, 0.6) > 1000);
        Assert.Equal(0, Loudness(samples, 0.65, 0.7));
    }

    /// <summary>A sudden start or end would click. The volume needs 1 to 2 ms for it.</summary>
    [Fact]
    public void VolumeRisesAndFallsGradually()
    {
        var generator = new ToneGenerator();
        var samples = new short[Rate / 10];
        generator.Play(Tone.Fading(2000, TimeSpan.FromSeconds(1))); // Each half of the wave lasts 0.25 ms.
        generator.Read(samples);
        var full = Loudest(samples, 0.01, 0.02);
        Assert.InRange(Loudest(samples, 0, 0.0005), full * 0.1, full * 0.5);
        Assert.InRange(Loudest(samples, 0.0005, 0.001), full * 0.4, full * 0.8);
        Assert.InRange(Loudest(samples, 0.002, 0.003), full * 0.95, full * 1.05);

        generator.Play(Tone.Silence);
        generator.Read(samples);
        Assert.InRange(Loudest(samples, 0.0005, 0.001), full * 0.4, full * 0.8);
        Assert.InRange((double)LastSound(samples) / Rate, 0.001, 0.002);
    }

    /// <summary>The wave goes on when one tone replaces another: no half of it is shorter or longer than in both tones.</summary>
    [Fact]
    public void NewToneContinuesTheWave()
    {
        var generator = new ToneGenerator();
        var samples = new List<short>();
        for (var i = 0; i < 40; i++)
        {
            generator.Play(Tone.Fading(i % 2 == 0 ? 500 : 1000, TimeSpan.FromSeconds(1)));
            var block = new short[1237]; // The tones change at any place of the wave.
            generator.Read(block);
            samples.AddRange(block);
        }

        var changes = Enumerable.Range(1, samples.Count - 1).Where(i => samples[i - 1] < 0 != samples[i] < 0).ToList();
        Assert.All(changes.Zip(changes.Skip(1), (a, b) => b - a), length => Assert.InRange(length, 23, 49));
    }

    /// <summary>Harmonics above half of the sample rate would come back as false tones. All others are 60 dB below the tone.</summary>
    [Theory]
    [InlineData(420)]
    [InlineData(1088)]
    [InlineData(2060)]
    public void SquareWaveHasOnlyItsOddHarmonics(int frequency)
    {
        var samples = Render(Tone.Steady(frequency, 2), 2)[(Rate / 2)..(Rate * 3 / 2)]; // One second: whole periods.
        var fundamental = Strength(samples, frequency);

        Assert.Equal(1.0 / 3, Strength(samples, 3 * frequency) / fundamental, 0.01); // Equal halves.
        Assert.Equal(1.0 / 5, Strength(samples, 5 * frequency) / fundamental, 0.01);
        for (var other = 50; other < 20_000; other += 50)
        {
            if (other % frequency != 0 || other / frequency % 2 == 0)
            {
                Assert.True(Strength(samples, other) / fundamental < 0.001, $"{other} Hz");
            }
        }
    }

    [Fact]
    public void GeneratorIsSilentAfterTheTone()
    {
        var generator = new ToneGenerator();
        Assert.True(generator.IsSilent);
        generator.Play(Tone.Steady(1088, 0.03));
        Assert.False(generator.IsSilent);
        generator.Read(new short[Rate / 10]);
        Assert.True(generator.IsSilent);

        generator.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        generator.Read(new short[Rate * 60]);
        Assert.False(generator.IsSilent);
        generator.Play(Tone.Silence);
        var end = new short[Rate / 100];
        generator.Read(end);
        Assert.True(generator.IsSilent);
        Assert.All(end[(Rate / 500)..], sample => Assert.Equal(0, sample));
    }

    /// <summary>A gap needs no frequency. Alone, it only opens the device: own choice.</summary>
    [Fact]
    public void GapWithoutAFrequencyIsSilent()
    {
        var gap = new TonePart(0, 0, 0, TimeSpan.FromSeconds(0.01));
        Assert.All(Render(new Tone(gap), 0.1), sample => Assert.Equal(0, sample));

        var samples = Render(new Tone(new TonePart(1088, 1088, 1, TimeSpan.FromSeconds(0.05)), gap), 0.1);
        Assert.Equal(0.0515, (double)LastSound(samples) / Rate, 0.0005);
    }

    private static short[] Render(Tone tone, double seconds)
    {
        var generator = new ToneGenerator();
        generator.Play(tone);
        var samples = new short[(int)(seconds * Rate)];
        generator.Read(samples);
        return samples;
    }

    private static int LastSound(short[] samples) => Array.FindLastIndex(samples, sample => sample != 0);

    /// <summary>The time between the first and the last start of a wave.</summary>
    private static double MeasureFrequency(short[] samples, double start, double end)
    {
        var places = new List<double>();
        for (var i = (int)(start * Rate) + 1; i < (int)(end * Rate); i++)
        {
            if (samples[i - 1] < 0 && samples[i] >= 0)
            {
                places.Add(i - (double)samples[i] / (samples[i] - samples[i - 1]));
            }
        }

        return (places.Count - 1) * Rate / (places[^1] - places[0]);
    }

    private static double Loudness(short[] samples, double start, double end)
    {
        var part = samples[(int)(start * Rate)..(int)(end * Rate)];
        return Math.Sqrt(part.Average(sample => (double)sample * sample));
    }

    private static int Loudest(short[] samples, double start, double end) =>
        samples[(int)(start * Rate)..(int)(end * Rate)].Max(sample => Math.Abs((int)sample));

    /// <summary>The amplitude of one frequency in one second of samples.</summary>
    private static double Strength(short[] samples, int frequency)
    {
        var (real, imaginary) = (0.0, 0.0);
        for (var i = 0; i < samples.Length; i++)
        {
            var angle = 2 * Math.PI * ((long)frequency * i % samples.Length) / samples.Length;
            real += samples[i] * Math.Cos(angle);
            imaginary += samples[i] * Math.Sin(angle);
        }

        return 2 * Math.Sqrt(real * real + imaginary * imaginary) / samples.Length;
    }
}
