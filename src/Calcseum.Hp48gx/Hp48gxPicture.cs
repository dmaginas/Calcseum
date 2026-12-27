namespace Calcseum.Hp48gx;

/// <summary>What the display shows at one moment. It is a copy and does not change.</summary>
public sealed class Hp48gxPicture
{
    public const int Width = 131;
    public const int Height = 64;

    private readonly bool[] _pixels;

    /// <summary>The pixels row by row, true = dark.</summary>
    public Hp48gxPicture(IEnumerable<bool> pixels, Hp48gxAnnunciators annunciators)
    {
        _pixels = [.. pixels];
        if (_pixels.Length != Width * Height)
        {
            throw new ArgumentException($"{Width * Height} pixels are needed, not {_pixels.Length}.", nameof(pixels));
        }

        Annunciators = annunciators;
    }

    public Hp48gxAnnunciators Annunciators { get; }

    /// <summary>Whether the pixel is dark. The first one is at the top left.</summary>
    public bool this[int x, int y] => _pixels[(y * Width) + x];
}
