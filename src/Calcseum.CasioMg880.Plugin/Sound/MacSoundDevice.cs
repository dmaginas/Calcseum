using System.Runtime.InteropServices;

namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>
/// Plays with an AudioQueue of macOS. The queue uses the buffers one after the other, in a circle. Nobody has tried this
/// class on a Mac yet.
/// </summary>
internal sealed unsafe partial class MacSoundDevice : ISoundDevice
{
    private const string AudioToolbox = "/System/Library/Frameworks/AudioToolbox.framework/AudioToolbox";

    private const uint LinearPcm = 0x6C70636D; // "lpcm"
    private const uint SignedAndPacked = 4 | 8;
    private const uint BlockSize = SoundOutput.BlockLength * sizeof(short);
    private const int BufferCount = SystemSoundDevice.BufferedBlocks;

    private readonly SemaphoreSlim _freeBuffers = new(BufferCount);
    private readonly QueueBuffer*[] _buffers = new QueueBuffer*[BufferCount];

    /// <summary>The queue calls it, so it must live as long as the queue.</summary>
    private readonly BufferCallback _callback;

    private readonly nint _queue;
    private int _nextBuffer;

    public MacSoundDevice()
    {
        _callback = (_, _, _) => _freeBuffers.Release();
        var format = new StreamDescription
        {
            SampleRate = ToneGenerator.SampleRate,
            Format = LinearPcm,
            Flags = SignedAndPacked,
            BytesPerPacket = sizeof(short),
            FramesPerPacket = 1,
            BytesPerFrame = sizeof(short),
            ChannelsPerFrame = 1,
            BitsPerChannel = 8 * sizeof(short),
        };

        // Without a run loop, the queue uses a thread of its own for the callback.
        Check(AudioQueueNewOutput(format, _callback, 0, runLoop: 0, runLoopMode: 0, flags: 0, out _queue));
        try
        {
            for (var i = 0; i < BufferCount; i++)
            {
                Check(AudioQueueAllocateBuffer(_queue, BlockSize, out _buffers[i]));
            }

            Check(AudioQueueStart(_queue, startTime: 0));
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void BufferCallback(nint userData, nint queue, nint buffer);

    public void Write(ReadOnlySpan<short> samples)
    {
        if (!_freeBuffers.Wait(SystemSoundDevice.Timeout))
        {
            throw new TimeoutException();
        }

        var buffer = _buffers[_nextBuffer];
        samples.CopyTo(new Span<short>(buffer->Data, SoundOutput.BlockLength));
        buffer->Size = BlockSize;
        Check(AudioQueueEnqueueBuffer(_queue, buffer, descriptionCount: 0, descriptions: 0));
        _nextBuffer = (_nextBuffer + 1) % BufferCount;
    }

    /// <summary>The queue frees its buffers itself and does not call back any more.</summary>
    public void Dispose()
    {
        AudioQueueDispose(_queue, immediate: 1);
        GC.KeepAlive(_callback);
    }

    private static void Check(int result)
    {
        if (result != 0)
        {
            throw new IOException($"The AudioQueue reports the error {result}.");
        }
    }

    [LibraryImport(AudioToolbox)]
    private static partial int AudioQueueNewOutput(
        in StreamDescription format, BufferCallback callback, nint userData, nint runLoop, nint runLoopMode, uint flags,
        out nint queue);

    [LibraryImport(AudioToolbox)]
    private static partial int AudioQueueAllocateBuffer(nint queue, uint size, out QueueBuffer* buffer);

    [LibraryImport(AudioToolbox)]
    private static partial int AudioQueueStart(nint queue, nint startTime);

    [LibraryImport(AudioToolbox)]
    private static partial int AudioQueueEnqueueBuffer(
        nint queue, QueueBuffer* buffer, uint descriptionCount, nint descriptions);

    [LibraryImport(AudioToolbox)]
    private static partial int AudioQueueDispose(nint queue, byte immediate);

    /// <summary>AudioStreamBasicDescription.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct StreamDescription
    {
        public double SampleRate;
        public uint Format;
        public uint Flags;
        public uint BytesPerPacket;
        public uint FramesPerPacket;
        public uint BytesPerFrame;
        public uint ChannelsPerFrame;
        public uint BitsPerChannel;
        public uint Reserved;
    }

    /// <summary>The start of AudioQueueBuffer; the queue creates it.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct QueueBuffer
    {
        public uint Capacity;
        public short* Data;
        public uint Size;
    }
}
