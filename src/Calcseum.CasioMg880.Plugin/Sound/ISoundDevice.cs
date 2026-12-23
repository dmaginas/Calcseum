namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>
/// An open sound output of the operating system for one channel of 16-bit samples at
/// <see cref="ToneGenerator.SampleRate"/>. Each of its operations can fail with an exception of any kind.
/// </summary>
public interface ISoundDevice : IDisposable
{
    /// <summary>Hands over the next samples, <see cref="SoundOutput.BlockLength"/>, and waits until there is room for them.</summary>
    void Write(ReadOnlySpan<short> samples);
}
