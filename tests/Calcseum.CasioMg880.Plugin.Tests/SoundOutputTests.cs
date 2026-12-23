using System.Collections.Concurrent;
using Calcseum.CasioMg880.Plugin.Sound;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>
/// The thread that plays, with a device of the test: REQ-14 and REQ-18. When the device closes: Design Notes of the story,
/// own choice.
/// </summary>
public class SoundOutputTests
{
    private static readonly Tone Tone = Tone.Steady(1088, 0.05);

    [Fact]
    public void ToneReachesTheDeviceThatClosesAfterThirtySecondsOfSilence()
    {
        var devices = new Devices();
        var output = new SoundOutput(devices.Open);
        output.Play(Tone.Silence);
        Assert.Empty(devices.Opened); // Nothing to hear, so no device.

        output.Play(Tone);
        var device = devices.WaitForDevice(1);
        Wait(() => device.IsClosed); // The device of the test plays much faster.

        var samples = device.Samples.ToArray();
        var end = Array.FindLastIndex(samples, sample => sample != 0) + 1;
        Assert.Equal(0.05, (double)end / ToneGenerator.SampleRate, 0.002);
        Assert.Equal(30, (double)(samples.Length - end) / ToneGenerator.SampleRate, 0.05);

        output.Play(Tone);
        Assert.NotEmpty(devices.WaitForDevice(2).WaitForSound());
    }

    /// <summary>REQ-15. Own choice.</summary>
    [Fact]
    public void SilenceEndsAnOpenTone()
    {
        var devices = new Devices();
        var output = new SoundOutput(devices.Open);
        output.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        var device = devices.WaitForDevice(1);
        device.WaitForSound();

        output.Play(Tone.Silence);
        Wait(() => device.IsClosed); // An open tone would go on for ever.
    }

    /// <summary>REQ-15. Own choice: the key goes up while the device opens, and the note is heard for 0.05 s.</summary>
    [Fact]
    public void ToneThatEndsWhileTheDeviceOpensIsHeardBriefly()
    {
        using var gate = new ManualResetEventSlim();
        var devices = new Devices { OpenGate = gate };
        var output = new SoundOutput(devices.Open);
        output.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        Wait(() => devices.Tries == 1);
        output.Play(Tone.Silence);
        output.Play(Tone.Silence);
        gate.Set();

        AssertShortTone(devices.WaitForDevice(1));
    }

    /// <summary>REQ-15. Own choice: the same while the device closes after the silence, because it has to open again.</summary>
    [Fact]
    public void ToneThatEndsWhileTheDeviceClosesIsHeardBriefly()
    {
        using var gate = new ManualResetEventSlim();
        var devices = new Devices { CloseGate = gate };
        var output = new SoundOutput(devices.Open);
        output.Play(Tone);
        Wait(() => devices.WaitForDevice(1).IsClosed);
        output.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        output.Play(Tone.Silence);
        gate.Set();

        AssertShortTone(devices.WaitForDevice(2));
    }

    /// <summary>REQ-18. Own choice: a tone that ended while the device failed to open gets no second try.</summary>
    [Fact]
    public void ToneThatEndsWhileTheDeviceFailsStaysSilent()
    {
        using var gate = new ManualResetEventSlim();
        var devices = new Devices { OpenGate = gate, OpenFailure = new IOException() };
        var output = new SoundOutput(devices.Open);
        output.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        Wait(() => devices.Tries == 1);
        output.Play(Tone.Silence);
        gate.Set();
        Thread.Sleep(200);
        Assert.Equal(1, devices.Tries);

        devices.OpenFailure = null;
        output.Play(Tone);
        Assert.NotEmpty(devices.WaitForDevice(1).WaitForSound());
        Assert.Equal(2, devices.Tries);
    }

    /// <summary>REQ-18. Own choice: the next tone tries again. DllNotFoundException stands for a missing library of the system.</summary>
    [Theory]
    [InlineData(typeof(IOException))]
    [InlineData(typeof(DllNotFoundException))]
    [InlineData(typeof(EntryPointNotFoundException))]
    [InlineData(typeof(PlatformNotSupportedException))]
    public void NextToneTriesAgainAfterAFailureAtTheStart(Type failure)
    {
        var devices = new Devices { OpenFailure = (Exception)Activator.CreateInstance(failure)! };
        var output = new SoundOutput(devices.Open);
        output.Play(Tone);
        Wait(() => devices.Tries == 1);
        output.Play(Tone);
        Wait(() => devices.Tries == 2);

        devices.OpenFailure = null;
        output.Play(Tone);
        Assert.NotEmpty(devices.WaitForDevice(1).WaitForSound());
    }

    /// <summary>REQ-18. Own choice.</summary>
    [Fact]
    public void NextToneTriesAgainAfterAFailureDuringATone()
    {
        var devices = new Devices();
        var output = new SoundOutput(devices.Open);
        output.Play(Tone.Fading(500, TimeSpan.FromSeconds(0.11)));
        var first = devices.WaitForDevice(1);
        first.WaitForSound();
        first.IsBroken = true;
        Wait(() => first.IsClosed);

        output.Play(Tone);

        Assert.NotEmpty(devices.WaitForDevice(2).WaitForSound());
    }

    /// <summary>It also closes, so the tone does not stay on.</summary>
    private static void AssertShortTone(Device device)
    {
        Wait(() => device.IsClosed);
        var samples = device.Samples.ToArray();
        var end = Array.FindLastIndex(samples, sample => sample != 0) + 1;
        Assert.Equal(0.05, (double)end / ToneGenerator.SampleRate, 0.002);
    }

    private static void Wait(Func<bool> condition) =>
        Assert.True(SpinWait.SpinUntil(condition, TimeSpan.FromSeconds(20)), "This did not come.");

    private sealed class Devices
    {
        private int _tries;
        private volatile Exception? _openFailure;

        public ConcurrentQueue<Device> Opened { get; } = [];

        /// <summary>A device opens or fails only after this.</summary>
        public ManualResetEventSlim? OpenGate { get; init; }

        /// <summary>A device is closed only after this.</summary>
        public ManualResetEventSlim? CloseGate { get; init; }

        public int Tries => Volatile.Read(ref _tries);

        public Exception? OpenFailure
        {
            get => _openFailure;
            set => _openFailure = value;
        }

        public ISoundDevice Open()
        {
            Interlocked.Increment(ref _tries);
            OpenGate?.Wait();
            if (OpenFailure is { } failure)
            {
                throw failure;
            }

            var device = new Device(CloseGate);
            Opened.Enqueue(device);
            return device;
        }

        public Device WaitForDevice(int number)
        {
            Wait(() => Opened.Count >= number);
            return Opened.ElementAt(number - 1);
        }
    }

    /// <summary>Collects the samples much faster than a real device plays them.</summary>
    private sealed class Device(ManualResetEventSlim? closeGate) : ISoundDevice
    {
        private volatile bool _isBroken;
        private volatile bool _isClosed;

        public ConcurrentQueue<short> Samples { get; } = [];

        public bool IsClosed => _isClosed;

        public bool IsBroken
        {
            set => _isBroken = value;
        }

        public void Write(ReadOnlySpan<short> samples)
        {
            Assert.Equal(SoundOutput.BlockLength, samples.Length);
            if (_isBroken)
            {
                throw new IOException();
            }

            foreach (var sample in samples)
            {
                Samples.Enqueue(sample);
            }

            Thread.Yield();
        }

        public short[] WaitForSound()
        {
            Wait(() => Samples.Any(sample => sample != 0));
            return [.. Samples];
        }

        public void Dispose()
        {
            _isClosed = true;
            closeGate?.Wait();
        }
    }
}
