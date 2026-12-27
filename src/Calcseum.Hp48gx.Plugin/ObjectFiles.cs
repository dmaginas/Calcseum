namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// Reads and writes the files of objects for the menu entries. An error is a reason for the user, not an exception. Larger
/// files are refused before they are read (own choice, hp48gx-objects.md, 9).
/// </summary>
public static class ObjectFiles
{
    /// <summary>512 KB: more than the whole RAM of the calculator holds.</summary>
    public const long LargestSize = 512 * 1024;

    /// <summary>The bytes of the file, or the reason why it cannot be read.</summary>
    public static (byte[]? Bytes, string? Reason) Read(string path)
    {
        try
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (file.Length > LargestSize)
            {
                return (null, $"The file is larger than {LargestSize / 1024} KB, so it holds no object of the HP 48GX.");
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

    /// <summary>
    /// Writes the whole file, or gives the reason why it cannot be written. It writes a new file beside it first, so that
    /// a file that it replaces stays as it was if the writing fails.
    /// </summary>
    public static string? Write(string path, byte[] bytes)
    {
        string? newFile = null;
        try
        {
            var folder = Path.GetDirectoryName(Path.GetFullPath(path)) ?? "";
            newFile = Path.Combine(folder, $".{Path.GetFileName(path)}.{Guid.NewGuid():N}.tmp");
            File.WriteAllBytes(newFile, bytes);
            File.Move(newFile, path, overwrite: true);
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            if (newFile is not null)
            {
                try
                {
                    File.Delete(newFile);
                }
                catch (Exception other) when (other is IOException or UnauthorizedAccessException)
                {
                    // The reason of the first error counts.
                }
            }

            return $"The file cannot be written: {e.Message}";
        }
    }
}
