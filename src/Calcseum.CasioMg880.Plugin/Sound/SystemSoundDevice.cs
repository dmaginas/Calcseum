namespace Calcseum.CasioMg880.Plugin.Sound;

/// <summary>The standard sound output of the operating system.</summary>
internal static class SystemSoundDevice
{
    /// <summary>
    /// The samples on their way to the device: 40 ms. More would delay each tone, less could leave gaps on a busy computer.
    /// </summary>
    public const int BufferedBlocks = 8;

    /// <summary>A device that takes no samples for so long does not work any more.</summary>
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(1);

    public static ISoundDevice Open() =>
        OperatingSystem.IsWindows() ? new WindowsSoundDevice()
        : OperatingSystem.IsLinux() ? new LinuxSoundDevice()
        : OperatingSystem.IsMacOS() ? new MacSoundDevice()
        : throw new PlatformNotSupportedException();
}
