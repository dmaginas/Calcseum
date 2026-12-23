using Avalonia;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// A small label of the front or a sign of the LCD, drawn as lines with an even stroke (mg880-look.md, Front labels), so
/// the plugin needs no font. The letters are stretched to the measured size; the stroke and the gaps are not.
/// </summary>
internal sealed class LineLabel
{
    private const double LetterHeight = 10;
    private const double SpaceWidth = 5;

    /// <summary>The middle of the lines: x from 0, y from 0 at the top of a capital to 10 at the baseline.</summary>
    private static readonly Dictionary<char, Geometry> Letters = new()
    {
        ['A'] = Geometry.Parse("M 0,10 L 5.5,0 L 11,10 M 2,6.5 H 9"),
        ['C'] = Geometry.Parse("M 9.7,2.6 C 8.8,0.8 7.2,0 5.2,0 C 2,0 0,2 0,5 C 0,8 2,10 5.2,10 C 7.2,10 8.8,9.2 9.7,7.4"),
        ['D'] = Geometry.Parse("M 0,0 H 4.5 C 8,0 9.5,2 9.5,5 C 9.5,8 8,10 4.5,10 H 0 Z"),
        ['E'] = Geometry.Parse("M 8,0 H 0 V 10 H 8 M 0,5 H 7.5"),
        ['F'] = Geometry.Parse("M 8,0 H 0 V 10 M 0,5 H 7"),
        ['G'] = Geometry.Parse("M 9.8,2.4 C 8.8,0.8 7.2,0 5.2,0 C 2,0 0,2 0,5 C 0,8 2,10 5.2,10 C 8,10 10,8.5 10.2,5.5 H 5.8"),
        ['I'] = Geometry.Parse("M 0,0 V 10"),
        ['K'] = Geometry.Parse("M 0,0 V 10 M 9,0 L 0,6 M 3.4,3.8 L 9,10"),
        ['L'] = Geometry.Parse("M 0,0 V 10 H 7.5"),
        ['M'] = Geometry.Parse("M 0,10 V 0 L 5.75,9 L 11.5,0 V 10"),
        ['N'] = Geometry.Parse("M 0,10 V 0 L 9.5,10 V 0"),
        ['O'] = Geometry.Parse("M 5.5,0 C 2,0 0,2 0,5 C 0,8 2,10 5.5,10 C 9,10 11,8 11,5 C 11,2 9,0 5.5,0 Z"),
        ['P'] = Geometry.Parse("M 0,10 V 0 H 5.5 C 7.5,0 8.5,1.2 8.5,2.9 C 8.5,4.6 7.5,5.8 5.5,5.8 H 0"),
        ['R'] = Geometry.Parse("M 0,10 V 0 H 6 C 8,0 9,1 9,2.7 C 9,4.4 8,5.4 6,5.4 H 0 M 5,5.4 L 9,10"),
        ['S'] = Geometry.Parse(
            "M 8.6,2.4 C 8,0.7 6.6,0 4.5,0 C 2,0 0.3,0.9 0.3,2.6 C 0.3,4.3 2,4.7 4.5,5 " +
            "C 7.4,5.3 9,5.8 9,7.4 C 9,9.2 7,10 4.5,10 C 2,10 0.6,9.2 0,7.4"),
        ['T'] = Geometry.Parse("M 0,0 H 9.5 M 4.75,0 V 10"),
        ['U'] = Geometry.Parse("M 0,0 V 6 C 0,8.8 1.8,10 4.5,10 C 7.2,10 9,8.8 9,6 V 0"),
        ['V'] = Geometry.Parse("M 0,0 L 5.25,10 L 10.5,0"),
        ['W'] = Geometry.Parse("M 0,0 L 3.75,10 L 7.5,0 L 11.25,10 L 15,0"),
        ['Y'] = Geometry.Parse("M 0,0 L 5,5.4 L 10,0 M 5,5.4 V 10"),
        ['0'] = Geometry.Parse("M 4,0 C 1.2,0 0,2 0,5 C 0,8 1.2,10 4,10 C 6.8,10 8,8 8,5 C 8,2 6.8,0 4,0 Z"),
        ['8'] = Geometry.Parse(
            "M 4.25,4.6 C 2,4.6 0.5,3.9 0.5,2.3 C 0.5,0.8 2,0 4.25,0 C 6.5,0 8,0.8 8,2.3 C 8,3.9 6.5,4.6 4.25,4.6 " +
            "C 1.6,4.6 0,5.6 0,7.3 C 0,9 1.6,10 4.25,10 C 6.9,10 8.5,9 8.5,7.3 C 8.5,5.6 6.9,4.6 4.25,4.6 Z"),
        ['-'] = Geometry.Parse("M 0,5.2 H 3.5"),
        ['a'] = Geometry.Parse(
            "M 0.5,4.3 C 1.3,3.3 2.4,3 3.6,3 C 5.8,3 7,3.9 7,5.6 V 10 " +
            "M 7,6.3 H 3.4 C 1,6.3 0,7 0,8.2 C 0,9.4 1.2,10 2.8,10 C 5,10 7,9.3 7,7.3"),
        ['c'] = Geometry.Parse("M 7,4.6 C 6.2,3.5 5.1,3 3.8,3 C 1.4,3 0,4.4 0,6.5 C 0,8.6 1.4,10 3.8,10 C 5.1,10 6.2,9.5 7,8.4"),
        ['e'] = Geometry.Parse(
            "M 0,6.5 H 7.5 C 7.5,4.2 6.1,3 3.8,3 C 1.4,3 0,4.4 0,6.5 C 0,8.6 1.4,10 3.9,10 C 5.4,10 6.5,9.5 7.2,8.5"),
        ['i'] = Geometry.Parse("M 0,3.6 V 10 M 0,0 V 0.3"),
        ['l'] = Geometry.Parse("M 0,0 V 10"),
        ['m'] = Geometry.Parse(
            "M 0,10 V 3 M 0,5.6 C 0,4 1.2,3 2.9,3 C 4.8,3 5.75,4 5.75,5.8 V 10 " +
            "M 5.75,5.6 C 5.75,4 7,3 8.6,3 C 10.6,3 11.5,4 11.5,5.8 V 10"),
        ['o'] = Geometry.Parse("M 3.75,3 C 1.4,3 0,4.4 0,6.5 C 0,8.6 1.4,10 3.75,10 C 6.1,10 7.5,8.6 7.5,6.5 C 7.5,4.4 6.1,3 3.75,3 Z"),
        ['s'] = Geometry.Parse(
            "M 6.1,4.6 C 5.5,3.5 4.5,3 3.2,3 C 1.4,3 0.3,3.7 0.3,4.8 C 0.3,6 1.6,6.2 3.2,6.5 " +
            "C 5.2,6.8 6.5,7.1 6.5,8.3 C 6.5,9.4 5.2,10 3.3,10 C 1.7,10 0.6,9.4 0,8.3"),
        ['u'] = Geometry.Parse("M 0,3 V 7 C 0,9 1,10 3,10 C 5.3,10 7,8.9 7,7 M 7,3 V 10"),
    };

    private readonly GeometryGroup _lines = new();
    private readonly IPen _pen;

    /// <param name="center">The centre of the label at the height of a capital.</param>
    /// <param name="size">The width of the label and the height of a capital, both with the stroke.</param>
    /// <param name="gap">The free space between two letters.</param>
    public LineLabel(string text, Point center, Size size, IBrush brush, double stroke = 1.8, double gap = 1.8)
    {
        _pen = Paint.Line(brush, stroke);
        var distance = stroke + gap;
        var scaleX = (size.Width - stroke - (text.Length - 1) * distance) / text.Sum(FindWidth);
        var scaleY = (size.Height - stroke) / LetterHeight;
        var x = center.X - (size.Width - stroke) / 2;
        var top = center.Y - (size.Height - stroke) / 2;
        foreach (var character in text)
        {
            if (character != ' ')
            {
                var letter = Letters[character].Clone();
                letter.Transform = new MatrixTransform(new Matrix(scaleX, 0, 0, scaleY, x, top));
                _lines.Children.Add(letter);
            }

            x += FindWidth(character) * scaleX + distance;
        }
    }

    public void Draw(DrawingContext context) => context.DrawGeometry(null, _pen, _lines);

    private static double FindWidth(char character) => character == ' ' ? SpaceWidth : Letters[character].Bounds.Right;
}
