namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>Calculates the samples of the tones: a square wave with equal halves (mg880-behaviour.md, Sound).</summary>
public sealed class ToneGenerator
{
    /// <summary>For each second.</summary>
    public const int SampleRate = 48_000;

    /// <summary>A square wave is loud, so a full volume uses only a part of the range.</summary>
    private const double Loudness = 0.2 * short.MaxValue;

    /// <summary>Each change of the volume takes 1.5 ms; a jump would click.</summary>
    private const int RampLength = SampleRate * 3 / 2000;

    // Above half of the sample rate, a harmonic would come back as a wrong tone. They end before that, and gradually, so
    // that none appears suddenly during a sweep.
    private const double FadingHarmonics = 16_000;
    private const double HighestHarmonic = 20_000;

    private Tone _tone = Tone.Silence;
    private int _part;

    /// <summary>The samples of the current part that are over.</summary>
    private int _partPosition;

    /// <summary>The current place in the wave, from 0 to 1. It goes on from tone to tone, so there is no jump.</summary>
    private double _phase;

    private double _frequency;

    private double _volume;
    private double _nextVolume;
    private double _volumeStep;
    private int _rampLeft;

    /// <summary>The tone is over, and so is its ramp.</summary>
    public bool IsSilent => _part == _tone.Parts.Count && _rampLeft == 0;

    /// <summary>Replaces the current tone.</summary>
    public void Play(Tone tone)
    {
        _tone = tone;
        EnterPart(0);
    }

    /// <summary>Calculates the next samples. After the tone come zeros.</summary>
    public void Read(Span<short> samples)
    {
        for (var i = 0; i < samples.Length; i++)
        {
            samples[i] = (short)Math.Round(ReadSample() * Loudness);
        }
    }

    private double ReadSample()
    {
        while (_part < _tone.Parts.Count)
        {
            var part = _tone.Parts[_part];
            var length = part.Length is { } time ? (int)Math.Round(time.TotalSeconds * SampleRate) : int.MaxValue;
            if (_partPosition < length)
            {
                if (part.Volume > 0) // A gap ends the tone before at its own pitch.
                {
                    var progress = (double)_partPosition / length;
                    _frequency = part.StartFrequency + (part.EndFrequency - part.StartFrequency) * progress;
                }

                _partPosition += part.Length is null ? 0 : 1; // An open part has no end, so its position does not matter.
                break;
            }

            EnterPart(_part + 1);
        }

        if (_rampLeft > 0)
        {
            _rampLeft--;
            _volume = _nextVolume - _volumeStep * _rampLeft;
        }

        if (_volume == 0)
        {
            return 0;
        }

        _phase = (_phase + _frequency / SampleRate) % 1;
        return _volume * ReadSquareWave();
    }

    private void EnterPart(int part)
    {
        _part = part;
        _partPosition = 0;
        _nextVolume = part < _tone.Parts.Count ? _tone.Parts[part].Volume : 0;
        _rampLeft = _nextVolume == _volume ? 0 : RampLength;
        _volumeStep = (_nextVolume - _volume) / RampLength;
    }

    /// <summary>The sum of the odd harmonics, each with its share.</summary>
    private double ReadSquareWave()
    {
        var angle = 2 * Math.PI * _phase;
        var factor = 2 * Math.Cos(2 * angle);
        var sum = 0.0;
        var (before, sine) = (-Math.Sin(angle), Math.Sin(angle));
        for (var harmonic = 1; harmonic * _frequency < HighestHarmonic; harmonic += 2)
        {
            var share = (HighestHarmonic - harmonic * _frequency) / (HighestHarmonic - FadingHarmonics);
            sum += sine / harmonic * Math.Min(share, 1);
            (before, sine) = (sine, factor * sine - before); // The sine of the next odd multiple of the angle.
        }

        return sum * 4 / Math.PI;
    }
}
