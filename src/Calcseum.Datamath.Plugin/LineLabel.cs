using Avalonia;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>
/// All labels are drawn as lines with an even stroke and round ends, like the engraved ones of the original
/// (datamath-look.md, Keys and Name strip). So the plugin needs no font.
/// </summary>
internal static class LineLabel
{
    private const double Stroke = 5;

    /// <summary>The labels of the keys, 40 high with their stroke, around the centre of the key.</summary>
    private static readonly Dictionary<string, Shape> KeyShapes = new()
    {
        ["0"] = new("M 0,-17.5 C 10.5,-17.5 15.5,-10 15.5,0 C 15.5,10 10.5,17.5 0,17.5 C -10.5,17.5 -15.5,10 -15.5,0 C -15.5,-10 -10.5,-17.5 0,-17.5 Z"),
        ["1"] = new("M -7.5,-12.5 Q -2,-14 0,-17.5 V 17.5 M -8.5,17.5 H 8.5"),
        ["2"] = new("M -12,-9 C -11.5,-14.5 -7,-17.5 0,-17.5 C 7.5,-17.5 12,-13.5 12,-8.5 C 12,-1 -10,6 -12.5,17.5 H 12.5"),
        ["3"] = new(
            "M -12.5,-12 C -10,-16 -5,-17.5 0,-17.5 C 7.5,-17.5 12.5,-14 12.5,-9.5 C 12.5,-4.5 7.5,-1.5 0,-1.5 H -3.5 " +
            "M 0,-1.5 C 8.5,-1.5 13.5,2.5 13.5,8 C 13.5,14 8,17.5 0,17.5 C -6,17.5 -11,16 -13.5,11.5"),
        ["4"] = new("M 6.5,17.5 V -17.5 L -14,7.5 H 14"),
        ["5"] = new(
            "M 10,-17.5 H -8.5 L -11,-1.5 C -7.5,-4.5 -4,-5.5 0,-5.5 C 8,-5.5 12.5,-0.5 12.5,6 " +
            "C 12.5,13 7.5,17.5 0,17.5 C -5.5,17.5 -10,15.5 -12.5,11.5"),
        ["6"] = new(
            "M 11,-14.5 C 8.5,-16.5 5,-17.5 1.5,-17.5 C -9,-17.5 -14,-9 -14,2 C -14,12 -9,17.5 0,17.5 " +
            "C 8.5,17.5 14,13 14,6.5 C 14,0 8.5,-4 0.5,-4 C -7,-4 -14,0 -14,5"),
        ["7"] = new("M -12.5,-17.5 H 12.5 L -4.5,17.5"),
        ["8"] = new(
            "M 0,-1.5 C -7,-1.5 -11.5,-4.5 -11.5,-9.5 C -11.5,-14.5 -7,-17.5 0,-17.5 C 7,-17.5 11.5,-14.5 11.5,-9.5 " +
            "C 11.5,-4.5 7,-1.5 0,-1.5 C -8,-1.5 -13.5,2 -13.5,8 C -13.5,14 -8,17.5 0,17.5 C 8,17.5 13.5,14 13.5,8 " +
            "C 13.5,2 8,-1.5 0,-1.5 Z"),
        ["9"] = new(
            "M -11,14.5 C -8.5,16.5 -5,17.5 -1.5,17.5 C 9,17.5 14,9 14,-2 C 14,-12 9,-17.5 0,-17.5 " +
            "C -8.5,-17.5 -14,-13 -14,-6.5 C -14,0 -8.5,4 -0.5,4 C 7,4 14,0 14,-5"),
        ["C"] = new("M 12,-11 C 10,-15.5 6,-17.5 1,-17.5 C -7,-17.5 -12,-10 -12,0 C -12,10 -7,17.5 1,17.5 C 6,17.5 10,15.5 12,11"),
        ["CE"] = new(
            "M -4.5,-11 C -6.5,-15.5 -11.5,-17.5 -16.5,-17.5 C -26,-17.5 -31.5,-10 -31.5,0 C -31.5,10 -26,17.5 -16.5,17.5 " +
            "C -11.5,17.5 -6.5,15.5 -4.5,11 M 31.5,-17.5 H 10 V 17.5 H 31.5 M 10,0 H 28"),
        ["%"] = new(
            "M 11,-17.5 L -11,17.5 M -17,-10.5 a 6,6 0 1 0 12,0 a 6,6 0 1 0 -12,0 M 5,10.5 a 6,6 0 1 0 12,0 a 6,6 0 1 0 -12,0"),
        ["÷"] = new("M -16.5,0 H 16.5", 5.5, new Point(0, -12.5), new Point(0, 12.5)),
        ["×"] = new("M -13,-13 L 13,13 M 13,-13 L -13,13"),
        ["−"] = new("M -16.5,0 H 16.5"),
        ["+"] = new("M -16.5,0 H 16.5 M 0,-16.5 V 16.5"),
        ["="] = new("M -16.5,-8.5 H 16.5 M -16.5,8.5 H 16.5"),
        ["."] = new("", 6.5, new Point(0, 0)),
    };

    /// <summary>"Calcseum": the capital is 33 high with its stroke, and the baseline is y = 0.</summary>
    private static readonly Shape Name = new(
        "M 20,-24.5 C 18,-28.5 15,-30.5 11.5,-30.5 C 5.5,-30.5 2.5,-25 2.5,-16.5 C 2.5,-8 5.5,-2.5 11.5,-2.5 C 15,-2.5 18,-4.5 20,-8.5 " +
        "M 31,-18 C 33,-20.5 35,-21.5 37.5,-21.5 C 42,-21.5 44,-19 44,-15 V -2.5 " +
        "M 44,-12.5 H 38 C 33,-12.5 30,-11 30,-7.5 C 30,-4.5 32.5,-2.5 36,-2.5 C 40,-2.5 44,-5 44,-9 " +
        "M 54,-30.5 V -2.5 " +
        "M 77,-17.5 C 75.5,-20 73.5,-21.5 71,-21.5 C 66.5,-21.5 64,-17.5 64,-12 C 64,-6.5 66.5,-2.5 71,-2.5 C 73.5,-2.5 75.5,-4 77,-6.5 " +
        "M 98,-18.5 C 96.5,-20.5 94.5,-21.5 92.5,-21.5 C 89,-21.5 87,-19.5 87,-17 C 87,-11.5 98.5,-13 98.5,-7 C 98.5,-4.5 96,-2.5 92.5,-2.5 C 90,-2.5 88,-3.5 86.5,-5.5 " +
        "M 108,-12 H 122 C 122,-18 119.5,-21.5 115,-21.5 C 110.5,-21.5 108,-17.5 108,-12 C 108,-6.5 110.5,-2.5 115.5,-2.5 C 118,-2.5 120,-3.5 121.5,-5.5 " +
        "M 132,-21.5 V -8.5 C 132,-4.5 134,-2.5 137.5,-2.5 C 141.5,-2.5 145,-5.5 145,-9.5 M 145,-21.5 V -2.5 " +
        "M 155,-2.5 V -21.5 M 155,-14 C 155,-18.5 157.5,-21.5 161,-21.5 C 164.5,-21.5 166,-19.5 166,-15.5 V -2.5 " +
        "M 166,-14 C 166,-18.5 168.5,-21.5 172,-21.5 C 175.5,-21.5 177,-19.5 177,-15.5 V -2.5");

    /// <summary>"II", 28 wide: two upright bars, joined at the top and at the bottom.</summary>
    private static readonly Shape Two = new("M 2.5,-30.5 H 25.5 M 2.5,-2.5 H 25.5 M 8.5,-30.5 V -2.5 M 19.5,-30.5 V -2.5");

    public static void DrawOnKey(DrawingContext context, string label, Point center, IBrush brush) =>
        KeyShapes[label].Draw(context, center, brush);

    public static void DrawName(DrawingContext context, Point origin, IBrush brush) => Name.Draw(context, origin, brush);

    public static void DrawTwo(DrawingContext context, Point origin, IBrush brush) => Two.Draw(context, origin, brush);

    private sealed class Shape(string lines, double dotRadius = 0, params Point[] dots)
    {
        private readonly Geometry _lines = Geometry.Parse(lines);

        public void Draw(DrawingContext context, Point origin, IBrush brush)
        {
            using var position = context.PushTransform(Matrix.CreateTranslation(origin.X, origin.Y));
            context.DrawGeometry(null, Paint.Line(brush, Stroke), _lines);
            foreach (var dot in dots)
            {
                context.DrawEllipse(brush, null, dot, dotRadius, dotRadius);
            }
        }
    }
}
