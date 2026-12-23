using System.Xml.Linq;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Calcseum.Hp35.Plugin.Tests;

namespace Calcseum.App.Tests;

/// <summary>The icon of the app, which scripts/draw-icon.py draws.</summary>
public class IconTests
{
    private static readonly Uri IconFile = new("avares://Calcseum.App/Assets/calcseum.ico");

    [AvaloniaFact]
    public void EachWindowHasTheIcon()
    {
        Assert.NotNull(WindowDriver.Open().Icon);
        Assert.NotNull(new MessageWindow("Text").Icon);
    }

    /// <summary>Windows takes the size that fits: from 16 in a list to 256 in the Explorer.</summary>
    [AvaloniaFact]
    public void IconHasAllSizesAndIsTransparent()
    {
        using var stream = AssetLoader.Open(IconFile);
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var file = memory.ToArray();

        var count = BitConverter.ToUInt16(file, 4);
        var sizes = new List<int>();
        for (var i = 0; i < count; i++)
        {
            var entry = 6 + i * 16;
            var size = file[entry] == 0 ? 256 : file[entry]; // The format writes 256 as 0.
            sizes.Add(size);
            var picture = file.AsSpan(BitConverter.ToInt32(file, entry + 12), BitConverter.ToInt32(file, entry + 8)).ToArray();
            using var bitmap = WriteableBitmap.Decode(new MemoryStream(picture));
            Assert.Equal(size, bitmap.PixelSize.Width);
            Assert.InRange(ReadAlpha(bitmap, 0, 0), 0, 10); // Beside the round corner
            Assert.InRange(ReadAlpha(bitmap, 0, size / 2), 0, 10); // Beside the calculator
            Assert.Equal(255, ReadAlpha(bitmap, size * 15 / 100, size / 2)); // Its outline
        }

        Assert.Equal([16, 20, 24, 32, 40, 48, 64, 128, 256], sizes.Order());
    }

    /// <summary>macOS finds the program and the icon of the bundle by the names in Info.plist.</summary>
    [Fact]
    public void BundleOfMacNamesTheProgramAndTheIcon()
    {
        var app = Path.Combine(FindRepository(), "src", "Calcseum.App");
        var entries = XDocument.Load(Path.Combine(app, "Platforms", "Info.plist")).Descendants("dict").Single().Elements().ToList();
        string Read(string key) => entries[entries.FindIndex(entry => entry.Value == key) + 1].Value;

        Assert.Equal(typeof(MainWindow).Assembly.GetName().Name, Read("CFBundleExecutable"));
        var icon = File.ReadAllBytes(Path.Combine(app, "Assets", Read("CFBundleIconFile")));
        Assert.Equal("icns"u8, icon.AsSpan(0, 4));
    }

    private static string FindRepository()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder!.FullName, "Calcseum.slnx")))
        {
            folder = folder.Parent;
        }

        return folder.FullName;
    }

    private static byte ReadAlpha(WriteableBitmap bitmap, int x, int y)
    {
        using var buffer = bitmap.Lock();
        return System.Runtime.InteropServices.Marshal.ReadByte(buffer.Address, y * buffer.RowBytes + x * 4 + 3);
    }
}
