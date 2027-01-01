#:property PublishAot=false

// Packs a folder as a tar.gz file for Linux or macOS. A zip file made on Windows loses the right to run a program, so
// this file sets it: 755 for the named programs and for folders, 644 for all other files. scripts/package.ps1 calls it.
// Usage: dotnet run --file scripts/pack-tar.cs -- <folder> <file.tar.gz> <top folder in the archive> [<program> ...]
// A program is a path inside the folder, with / between its parts.
using System.Formats.Tar;
using System.IO.Compression;

var folder = Path.GetFullPath(args[0]);
var target = args[1];
var top = args[2];
var programs = args.Skip(3).ToHashSet(StringComparer.Ordinal);

const UnixFileMode Runnable = (UnixFileMode)0b111_101_101;
const UnixFileMode Readable = (UnixFileMode)0b110_100_100;

var files = Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
    .Select(file => Path.GetRelativePath(folder, file).Replace('\\', '/')).Order(StringComparer.Ordinal).ToList();
var missing = programs.Where(program => !files.Contains(program)).ToList();
if (missing.Count > 0) { return Fail($"These programs are not in the folder: {string.Join(", ", missing)}"); }

using (var output = File.Create(target))
using (var zipped = new GZipStream(output, CompressionLevel.SmallestSize))
using (var writer = new TarWriter(zipped, TarEntryFormat.Pax))
{
    var written = new HashSet<string>(StringComparer.Ordinal);
    foreach (var file in files)
    {
        // Each folder as its own entry, so that it gets the right to be entered.
        var parts = $"{top}/{file}".Split('/');
        for (var depth = 1; depth < parts.Length; depth++)
        {
            var directory = string.Join('/', parts[..depth]) + "/";
            if (written.Add(directory)) { writer.WriteEntry(new PaxTarEntry(TarEntryType.Directory, directory) { Mode = Runnable }); }
        }
        using var content = File.OpenRead(Path.Combine(folder, file));
        writer.WriteEntry(new PaxTarEntry(TarEntryType.RegularFile, $"{top}/{file}")
        {
            Mode = programs.Contains(file) ? Runnable : Readable,
            ModificationTime = File.GetLastWriteTimeUtc(Path.Combine(folder, file)),
            DataStream = content,
        });
    }
}

// Reads the file again: the same files in it, and the programs can run.
using (var input = File.OpenRead(target))
using (var unzipped = new GZipStream(input, CompressionMode.Decompress))
using (var reader = new TarReader(unzipped))
{
    var packed = new List<string>();
    while (reader.GetNextEntry() is { } entry)
    {
        if (entry.EntryType != TarEntryType.RegularFile) { continue; }
        var name = entry.Name[(top.Length + 1)..];
        packed.Add(name);
        var expected = programs.Contains(name) ? Runnable : Readable;
        if (entry.Mode != expected) { return Fail($"{entry.Name} has the mode {entry.Mode}, not {expected}."); }
    }
    if (!packed.SequenceEqual(files)) { return Fail("The archive does not hold the same files as the folder."); }
}

Console.WriteLine($"Packed {files.Count} files into {target}");
return 0;

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}
