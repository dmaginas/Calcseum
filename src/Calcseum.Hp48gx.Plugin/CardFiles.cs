namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// Reads the files of cards for the menu entries of the slots. An error is a reason for the user, not an exception. A file
/// that the emulator would refuse, for example because of its size or because the calculator is on, is not read at all.
/// </summary>
public static class CardFiles
{
    /// <summary>The bytes of the file, or the reason why the slot does not take it now.</summary>
    public static (byte[]? Bytes, string? Reason) Read(string path, Hp48gxEmulator emulator, int slot)
    {
        try
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (emulator.CheckCardSize(slot, file.Length) is { } reason)
            {
                return (null, reason);
            }

            var bytes = new byte[file.Length];
            file.ReadExactly(bytes);
            return (bytes, null);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return (null, $"The file cannot be read: {e.Message}");
        }
    }

    /// <summary>The size as the menu shows it, for example <c>128 KB</c> or <c>4 MB</c>.</summary>
    public static string FormatSize(int bytes) => bytes >= 1024 * 1024 ? $"{bytes / (1024 * 1024)} MB" : $"{bytes / 1024} KB";
}
