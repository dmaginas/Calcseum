namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>
/// Plays the tones on a thread of its own, so nobody waits for the device. If the computer cannot play sound, nothing is
/// heard, and the next tone tries again.
/// </summary>
/// <param name="openDevice">Opens the device. It is open only while there is something to hear and shortly after.</param>
public sealed class SoundOutput(Func<ISoundDevice> openDevice)
{
    /// <summary>The samples that a device gets at once: 5 ms.</summary>
    public const int BlockLength = ToneGenerator.SampleRate / 200;

    /// <summary>
    /// The device closes after 30 s of silence: an open one can keep the computer from sleeping. Until then, the next tone
    /// starts without the 0.2 s that Windows needs to open it.
    /// </summary>
    private const int SilentBlocks = 30 * ToneGenerator.SampleRate / BlockLength;

    /// <summary>What is heard of a tone that ended while the device was still opening.</summary>
    private static readonly TimeSpan ShortestTone = TimeSpan.FromMilliseconds(50);

    /// <summary>Protects the fields below.</summary>
    private readonly Lock _lock = new();

    private ToneGenerator _generator = new();
    private Tone _tone = Tone.Silence;

    /// <summary>Counts the tones, so that the thread notices a new one.</summary>
    private int _toneNumber;

    private bool _isRunning;

    /// <summary>False while the device opens and closes. A tone then waits for the device.</summary>
    private bool _isDeviceOpen;

    /// <summary>
    /// Replaces the current tone. It returns at once and never fails. Silence does not discard a tone that still waits for
    /// the device: it is heard briefly.
    /// </summary>
    public void Play(Tone tone)
    {
        lock (_lock)
        {
            if (tone.Parts.Count == 0 && _isRunning && !_isDeviceOpen && !_generator.IsSilent)
            {
                // It is the same tone, so it does not get a try of its own.
                _tone = Shorten(_tone);
                _generator.Play(_tone);
                return;
            }

            _tone = tone;
            _generator.Play(tone);
            _toneNumber++;
            if (_isRunning || _generator.IsSilent)
            {
                return;
            }

            _isRunning = true;
        }

        new Thread(Run) { IsBackground = true, Name = "Sound", Priority = ThreadPriority.Highest }.Start();
    }

    private void Run()
    {
        while (true)
        {
            var lastTone = PlayTones();
            lock (_lock)
            {
                _isDeviceOpen = false;

                // A new tone that came while the device failed or closed gets its own try.
                if (_toneNumber == lastTone || _generator.IsSilent)
                {
                    _generator = new ToneGenerator();
                    _isRunning = false;
                    return;
                }
            }
        }
    }

    /// <summary>Plays until the device fails or nothing was to be heard for 30 s.</summary>
    /// <returns>The number of the last tone that had its try.</returns>
    private int PlayTones()
    {
        var toneNumber = 0;
        try
        {
            lock (_lock)
            {
                toneNumber = _toneNumber;
            }

            using var device = openDevice();
            var block = new short[BlockLength];
            var silentBlocks = 0;
            lock (_lock)
            {
                _isDeviceOpen = true;
            }

            while (true)
            {
                lock (_lock)
                {
                    toneNumber = _toneNumber;
                    silentBlocks = _generator.IsSilent ? silentBlocks + 1 : 0;
                    if (silentBlocks > SilentBlocks)
                    {
                        _isDeviceOpen = false;
                        return toneNumber;
                    }

                    _generator.Read(block);
                }

                device.Write(block);
            }
        }
        catch (Exception)
        {
            // No device, a device that was unplugged, or a missing library of the system: the calculator works without sound.
            return toneNumber;
        }
    }

    /// <summary>The start of a tone, so that an open tone ends too.</summary>
    private static Tone Shorten(Tone tone)
    {
        var parts = new List<TonePart>();
        var timeLeft = ShortestTone;
        foreach (var part in tone.Parts.TakeWhile(_ => timeLeft > TimeSpan.Zero))
        {
            var length = part.Length is { } whole && whole < timeLeft ? whole : timeLeft;
            var share = part.Length is { } full && full > TimeSpan.Zero ? length / full : 1;
            var endFrequency = part.StartFrequency + (part.EndFrequency - part.StartFrequency) * share;
            parts.Add(part with { EndFrequency = endFrequency, Length = length });
            timeLeft -= length;
        }

        return new Tone(parts);
    }
}
