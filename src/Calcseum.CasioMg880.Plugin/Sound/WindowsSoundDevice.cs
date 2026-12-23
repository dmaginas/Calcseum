using System.Runtime.InteropServices;

namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>Plays with the functions waveOut of Windows. The device uses the buffers one after the other, in a circle.</summary>
internal sealed unsafe partial class WindowsSoundDevice : ISoundDevice
{
    private const uint DefaultDevice = uint.MaxValue;
    private const uint NotifyByEvent = 0x50000;
    private const ushort Pcm = 1;
    private const uint InQueue = 0x10;

    private const int BufferCount = SystemSoundDevice.BufferedBlocks;

    private readonly AutoResetEvent _bufferIsFree = new(false);
    private readonly WaveHeader* _headers;
    private readonly short* _samples;
    private readonly nint _device;
    private int _nextBuffer;

    /// <summary>The device waits until all buffers are full. Else the first tone would have a gap after its first samples.</summary>
    private bool _isWaiting = true;

    public WindowsSoundDevice()
    {
        var format = new WaveFormat
        {
            Tag = Pcm,
            Channels = 1,
            SamplesPerSecond = ToneGenerator.SampleRate,
            BytesPerSecond = ToneGenerator.SampleRate * sizeof(short),
            BlockAlign = sizeof(short),
            BitsPerSample = 8 * sizeof(short),
        };
        Check(waveOutOpen(
            out _device, DefaultDevice, format, _bufferIsFree.SafeWaitHandle.DangerousGetHandle(), 0, NotifyByEvent));

        _headers = (WaveHeader*)NativeMemory.AllocZeroed(BufferCount, (nuint)sizeof(WaveHeader));
        _samples = (short*)NativeMemory.AllocZeroed(BufferCount * SoundOutput.BlockLength, sizeof(short));
        try
        {
            for (var i = 0; i < BufferCount; i++)
            {
                _headers[i].Data = _samples + i * SoundOutput.BlockLength;
                _headers[i].Length = SoundOutput.BlockLength * sizeof(short);
                Check(waveOutPrepareHeader(_device, _headers + i, (uint)sizeof(WaveHeader)));
            }

            Check(waveOutPause(_device));
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    public void Write(ReadOnlySpan<short> samples)
    {
        var header = _headers + _nextBuffer;
        while ((Volatile.Read(ref header->Flags) & InQueue) != 0)
        {
            if (!_bufferIsFree.WaitOne(SystemSoundDevice.Timeout))
            {
                throw new TimeoutException();
            }
        }

        samples.CopyTo(new Span<short>(header->Data, SoundOutput.BlockLength));
        Check(waveOutWrite(_device, header, (uint)sizeof(WaveHeader)));
        _nextBuffer = (_nextBuffer + 1) % BufferCount;
        if (_isWaiting && _nextBuffer == 0)
        {
            _isWaiting = false;
            Check(waveOutRestart(_device));
        }
    }

    public void Dispose()
    {
        // After the reset, Windows uses no buffer any more.
        waveOutReset(_device);
        for (var i = 0; i < BufferCount; i++)
        {
            waveOutUnprepareHeader(_device, _headers + i, (uint)sizeof(WaveHeader));
        }

        waveOutClose(_device);
        NativeMemory.Free(_headers);
        NativeMemory.Free(_samples);
        _bufferIsFree.Dispose();
    }

    private static void Check(uint result)
    {
        if (result != 0)
        {
            throw new IOException($"The sound output of Windows reports the error {result}.");
        }
    }

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutOpen(
        out nint device, uint id, in WaveFormat format, nint callback, nint instance, uint flags);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutPrepareHeader(nint device, WaveHeader* header, uint size);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutWrite(nint device, WaveHeader* header, uint size);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutUnprepareHeader(nint device, WaveHeader* header, uint size);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutPause(nint device);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutRestart(nint device);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutReset(nint device);

    [LibraryImport("winmm.dll")]
    private static partial uint waveOutClose(nint device);

    /// <summary>WAVEFORMATEX.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct WaveFormat
    {
        public ushort Tag;
        public ushort Channels;
        public uint SamplesPerSecond;
        public uint BytesPerSecond;
        public ushort BlockAlign;
        public ushort BitsPerSample;
        public ushort ExtraSize;
    }

    /// <summary>WAVEHDR.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct WaveHeader
    {
        public short* Data;
        public uint Length;
        public uint Recorded;
        public nint User;
        public uint Flags;
        public uint Loops;
        public nint Next;
        public nint Reserved;
    }
}
