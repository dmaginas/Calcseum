using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>Plays with ALSA, the sound library of Linux.</summary>
internal sealed unsafe partial class LinuxSoundDevice : ISoundDevice
{
    private const string Alsa = "libasound.so.2";

    private const int Playback = 0;
    private const int NonBlocking = 1;
    private const int Blocking = 0;
    private const int LittleEndian16Bit = 2;
    private const int Interleaved = 3;

    private const uint BufferedMicroseconds =
        (uint)(1_000_000L * SystemSoundDevice.BufferedBlocks * SoundOutput.BlockLength / ToneGenerator.SampleRate);

    private readonly nint _device;

    public LinuxSoundDevice()
    {
        // Without a device, ALSA would write messages to the terminal, again with each tone.
        snd_lib_error_set_handler(&IgnoreMessage);

        // A blocking open would wait for a device that another program uses, maybe for ever. Only the writing may wait.
        Check(snd_pcm_open(out _device, "default", Playback, NonBlocking));
        try
        {
            Check(snd_pcm_nonblock(_device, Blocking));
            Check(snd_pcm_set_params(
                _device, LittleEndian16Bit, Interleaved, channels: 1, ToneGenerator.SampleRate, convertRate: 1,
                BufferedMicroseconds));
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void Write(ReadOnlySpan<short> samples)
    {
        while (samples.Length > 0)
        {
            nint written;
            fixed (short* start = samples)
            {
                written = snd_pcm_writei(_device, start, (nuint)samples.Length);
            }

            if (written < 0)
            {
                Check(snd_pcm_recover(_device, (int)written, silent: 1)); // For example, the samples did not come in time.
            }
            else
            {
                samples = samples[(int)written..];
            }
        }
    }

    public void Dispose() => snd_pcm_close(_device);

    private static void Check(int result)
    {
        if (result < 0)
        {
            throw new IOException($"ALSA reports the error {result}.");
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void IgnoreMessage(byte* file, int line, byte* function, int error, byte* format)
    {
    }

    [LibraryImport(Alsa)]
    private static partial int snd_lib_error_set_handler(
        delegate* unmanaged[Cdecl]<byte*, int, byte*, int, byte*, void> handler);

    [LibraryImport(Alsa, StringMarshalling = StringMarshalling.Utf8)]
    private static partial int snd_pcm_open(out nint device, string name, int direction, int mode);

    [LibraryImport(Alsa)]
    private static partial int snd_pcm_nonblock(nint device, int mode);

    [LibraryImport(Alsa)]
    private static partial int snd_pcm_set_params(
        nint device, int format, int access, uint channels, uint rate, int convertRate, uint latency);

    [LibraryImport(Alsa)]
    private static partial nint snd_pcm_writei(nint device, short* samples, nuint count);

    [LibraryImport(Alsa)]
    private static partial int snd_pcm_recover(nint device, int error, int silent);

    [LibraryImport(Alsa)]
    private static partial int snd_pcm_close(nint device);
}
