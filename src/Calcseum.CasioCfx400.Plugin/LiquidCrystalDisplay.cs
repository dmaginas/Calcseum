using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The LCD with its own segments (cfx400-look.md, Display); unlit segments are invisible. It draws only what
/// <see cref="Cfx400Display"/> holds. The indicator row at the top shows <c>PM</c> or <c>AM</c>, and the angle unit, or
/// in the base-n mode the base in its place (decided 2026-12-28). The upper row shows the two characters of the day or
/// of the mode name at the left, the date or the exponent at the right, and <c>M</c>, <c>K</c>, and the key function
/// indicator <c>KEY</c> in a calculator mode. The lower row shows the time, or the minus sign, the 8 digits with their
/// point, and <c>E</c> after an error. In the setting, the flashing position is dark while <see cref="HidesSetting"/> is
/// true. All places are in the units of cfx400-look.md.
/// </summary>
public sealed class LiquidCrystalDisplay : Control
{
    public static readonly StyledProperty<Cfx400Display?> StateProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, Cfx400Display?>(nameof(State));

    public static readonly StyledProperty<bool> HidesSettingProperty =
        AvaloniaProperty.Register<LiquidCrystalDisplay, bool>(nameof(HidesSetting));

    /// <summary>The LCD in the units of cfx400-look.md, Drawing area.</summary>
    internal static readonly Rect Pane = new(57, 39, 226, 113);

    /// <summary>The indicator row, with its slightly darker shade (own choice: no line below it).</summary>
    internal static readonly Rect IndicatorRow = new(57, 39, 226, 23);

    /// <summary>The key function indicator: a box of four quarters (M p. 7).</summary>
    internal static readonly Rect KeyBox = new(154, 68, 29, 15);

    internal static readonly Rect MemoryBox = new(75, 69, 5, 7);
    internal static readonly Rect ConstantBox = new(75, 82, 5, 6);

    /// <summary>The centres of the half of the day (PM, AM) and of the angle unit or the base, in the indicator row.</summary>
    internal static readonly Point HalfCenter = new(96, 50);

    internal static readonly Point UnitCenter = new(127, 50);

    /// <summary>The two characters of the day and of <c>C1</c>, <c>C2</c> (cfx400-look.md, Display: own choice, both 17 wide, the second centred on x 118.5).</summary>
    internal static readonly SegmentCharacter[] DayCharacters =
        [new(new Rect(80, 70.5, 17, 23), 2.2, hasFourteen: true), new(new Rect(110, 70.5, 17, 23), 2.2, hasFourteen: true)];

    /// <summary>Month and date, or the two digits of the exponent at the places of the date.</summary>
    internal static readonly SegmentCharacter[] DateDigits = CreateRow([198, 214.5, 240, 258.5], 70.5, 14, 23, 2.6);

    internal static readonly SegmentCharacter[] TimeDigits =
        CreateRow([84, 115.5, 159.5, 190.5, 236.5, 264], 106.5, 16, 37.5, 4.5);

    /// <summary>The 8 places of the calculator, distance 21.4; the width of a segment is our own choice.</summary>
    internal static readonly SegmentCharacter[] CalculatorDigits =
        CreateRow([.. Enumerable.Range(0, 8).Select(i => 107 + (21.4 * i))], 101, 15, 33, 3.5);

    /// <summary>
    /// The <c>E</c> of an error at the left of the lower row, over the place of the minus, as high as the digits and
    /// wide enough to be read: own choice.
    /// </summary>
    internal static readonly SegmentCharacter ErrorCharacter = new(new Rect(68, 101, 12, 33), 2.6);

    /// <summary>
    /// The short dash between month and date, and the minus of the exponent: x 227–234 at y 82, moved 1 to the left so
    /// that it does not touch the digit after it (own choice).
    /// </summary>
    internal static readonly Geometry DateDash = SegmentCharacter.Across(226, 233, 82, 2.6);

    /// <summary>The minus left of the digits (M p. 7).</summary>
    internal static readonly Geometry Minus = SegmentCharacter.Across(72, 79, 117, 3.5);

    private const double PointSize = 3;
    private const double PointDistance = 11;
    private const double ColonX = 137;
    private const double ColonSize = 3.5;

    private static readonly IBrush PaneBrush = Paint.Solid("#DADBC8");
    private static readonly IBrush ShadeBrush = Paint.Solid("#CFCDB4");
    private static readonly IBrush SegmentBrush = Paint.Solid("#3A3B33");
    private static readonly IPen FramePen = Paint.Line(SegmentBrush, 0.8);
    private static readonly IPen MarkPen = Paint.Line(SegmentBrush, 1);

    private static readonly LetterStyle Letters = new(Paint.Sans, Stroke: 0.5);

    private static readonly Geometry ShadeShape = Paint.RoundedRect(IndicatorRow, 2, 0);

    private static readonly Dictionary<string, Label> Words = new[]
        { "PM", "AM", "DEG", "RAD", "GRA", "DEC", "BIN", "OCT", "HEX" }
        .ToDictionary(word => word, word => new Label(SegmentBrush, LabelPart.Write(
            word is "PM" or "AM" ? HalfCenter.X : UnitCenter.X, HalfCenter.Y + 3, 6, 30, new Run(word, Letters))));

    private static readonly Label MemorySign = new(SegmentBrush, LabelPart.Text("M", Letters, MemoryBox));
    private static readonly Label ConstantSign = new(SegmentBrush, LabelPart.Text("K", Letters, ConstantBox));
    private static readonly Label KeyWord = new(
        SegmentBrush, LabelPart.Write(KeyBox.Center.X, 91, 5, 29, new Run("KEY", Letters)));

    static LiquidCrystalDisplay() => AffectsRender<LiquidCrystalDisplay>(StateProperty, HidesSettingProperty);

    public LiquidCrystalDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, CaseDrawing.DisplayWindow.X);
        Canvas.SetTop(this, CaseDrawing.DisplayWindow.Y);
    }

    public Cfx400Display? State
    {
        get => GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>The flashing position of the setting is dark: in the second half of each second.</summary>
    public bool HidesSetting
    {
        get => GetValue(HidesSettingProperty);
        set => SetValue(HidesSettingProperty, value);
    }

    /// <summary>
    /// The digits as the display shows them, for tests: <c>E 0.</c> after an error, the name of a mode, or the time:
    /// <c>TU 6-30 10:58 50 PM</c>, and while the year flashes <c>TU 6-30 2026 PM</c>.
    /// </summary>
    public string Text => State is not { } state ? ""
        : state.Time is { } time ? string.Join(' ', new[] { time.Day, time.Date, time.Clock, time.Seconds, time.Half }
            .Where(part => part.Length > 0))
        : state.ModeName.Length > 0 ? state.ModeName
        : (state.IsError ? "E " : "") + state.Digits;

    /// <summary>The digits of a text, right-aligned in the places, and the marks after each digit.</summary>
    internal static IEnumerable<(int Place, char Digit, string Marks)> Arrange(string digits, int places)
    {
        var pieces = new List<(char Digit, string Marks)>();
        foreach (var character in digits)
        {
            if (character is '.' or '°' or '′' && pieces.Count > 0)
            {
                pieces[^1] = (pieces[^1].Digit, pieces[^1].Marks + character);
            }
            else
            {
                pieces.Add((character, ""));
            }
        }

        return pieces.Select((piece, i) => (places - pieces.Count + i, piece.Digit, piece.Marks)).Where(piece => piece.Item1 >= 0);
    }

    public override void Render(DrawingContext context)
    {
        using var places = context.PushTransform(Matrix.CreateTranslation(-Pane.X, -Pane.Y));
        context.DrawRectangle(PaneBrush, null, Pane, 2, 2);
        context.DrawGeometry(ShadeBrush, null, ShadeShape);
        if (State is not { } state)
        {
            return;
        }

        if (state.Time is { } time)
        {
            DrawTime(context, time, HidesSetting ? time.Setting : null);
            return;
        }

        DrawIndicator(context, state.Position);
        if (state.ModeName.Length > 0)
        {
            DrawDay(context, state.ModeName);
            return;
        }

        if (state.HasMemory && state.Base is null)
        {
            MemorySign.Draw(context);
        }

        if (state.HasConstant)
        {
            ConstantSign.Draw(context);
        }

        if (state.Base is { } numberBase)
        {
            Words[numberBase.ToString().ToUpperInvariant()].Draw(context);
        }
        else
        {
            Words[state.Unit.ToString().ToUpperInvariant()].Draw(context);
            DrawExponent(context, state.Exponent);
        }

        if (state.IsError)
        {
            ErrorCharacter.Draw(context, SegmentBrush, SegmentCharacter.LitSegments('E'));
        }

        var digits = state.Digits;
        if (digits.StartsWith('-'))
        {
            context.DrawGeometry(SegmentBrush, null, Minus);
            digits = digits[1..];
        }

        foreach (var (place, digit, marks) in Arrange(digits, CalculatorDigits.Length))
        {
            var character = CalculatorDigits[place];
            character.Draw(context, SegmentBrush, SegmentCharacter.LitSegments(digit));
            var x = character.Box.Center.X + PointDistance;
            foreach (var mark in marks)
            {
                DrawMark(context, mark, x, character.Box);
            }
        }
    }

    private static SegmentCharacter[] CreateRow(double[] centers, double top, double width, double height, double stroke) =>
        [.. centers.Select(center => new SegmentCharacter(new Rect(center - (width / 2), top, width, height), stroke))];

    /// <summary>The point low after the digit; ° and ′ of °′″ ← small at the top (cfx400-behaviour.md, own choice).</summary>
    private static void DrawMark(DrawingContext context, char mark, double x, Rect digit)
    {
        switch (mark)
        {
            case '.':
                context.DrawRectangle(SegmentBrush, null, new Rect(x - (PointSize / 2), digit.Bottom - PointSize, PointSize, PointSize));
                break;
            case '°':
                context.DrawEllipse(null, MarkPen, new Point(x, digit.Top + 2), 1.6, 1.6);
                break;
            default:
                context.DrawLine(Paint.Line(SegmentBrush, 1.3), new Point(x + 0.8, digit.Top), new Point(x - 0.6, digit.Top + 5));
                break;
        }
    }

    /// <summary>The two characters of the day or of the mode name, at the left of the upper row.</summary>
    private static void DrawDay(DrawingContext context, string text)
    {
        for (var i = 0; i < Math.Min(text.Length, DayCharacters.Length); i++)
        {
            DayCharacters[i].Draw(context, SegmentBrush, SegmentCharacter.LitSegmentsOfFourteen(text[i]));
        }
    }

    /// <summary>The exponent at the places of the date: its minus at the dash, its two digits at those of the date.</summary>
    private static void DrawExponent(DrawingContext context, string exponent)
    {
        if (exponent.StartsWith('-'))
        {
            context.DrawGeometry(SegmentBrush, null, DateDash);
            exponent = exponent[1..];
        }

        DrawDigits(context, exponent, DateDigits[2..]);
    }

    /// <summary>Digits right-aligned in the places.</summary>
    private static void DrawDigits(DrawingContext context, string digits, SegmentCharacter[] places)
    {
        foreach (var (place, digit, _) in Arrange(digits, places.Length))
        {
            places[place].Draw(context, SegmentBrush, SegmentCharacter.LitSegments(digit));
        }
    }

    /// <summary>The time; the hidden position, if any, is left dark in its place.</summary>
    private static void DrawTime(DrawingContext context, Cfx400Time time, Cfx400TimePart? hidden)
    {
        DrawDay(context, time.Day);
        var date = time.Date.Split('-');
        DrawPart(date[0], DateDigits[..2], Cfx400TimePart.Month);
        context.DrawGeometry(SegmentBrush, null, DateDash);
        DrawPart(date[1], DateDigits[2..], Cfx400TimePart.Date);
        if (time.Half.Length > 0)
        {
            Words[time.Half].Draw(context);
        }

        if (time.Setting == Cfx400TimePart.Year)
        {
            DrawPart(time.Clock, TimeDigits[..4], Cfx400TimePart.Year);
            return;
        }

        var clock = time.Clock.Split(':');
        DrawPart(clock[0], TimeDigits[..2], Cfx400TimePart.Hour);
        foreach (var y in new[] { 116.0, 133.0 })
        {
            context.DrawRectangle(SegmentBrush, null, new Rect(ColonX - (ColonSize / 2), y - (ColonSize / 2), ColonSize, ColonSize));
        }

        DrawPart(clock[1], TimeDigits[2..4], Cfx400TimePart.Minute);
        DrawPart(time.Seconds, TimeDigits[4..], Cfx400TimePart.Second);

        void DrawPart(string digits, SegmentCharacter[] places, Cfx400TimePart part)
        {
            if (hidden != part)
            {
                DrawDigits(context, digits, places);
            }
        }
    }

    /// <summary>The box of four quarters with the word KEY below it; one quarter is lit.</summary>
    private static void DrawIndicator(DrawingContext context, Cfx400KeyPosition position)
    {
        context.DrawRectangle(null, FramePen, KeyBox);
        KeyWord.Draw(context);
        var (width, height) = (KeyBox.Width / 2, KeyBox.Height / 2);
        var quarter = position switch
        {
            Cfx400KeyPosition.F1 => new Rect(KeyBox.X, KeyBox.Y, width, height),
            Cfx400KeyPosition.F2 => new Rect(KeyBox.X + width, KeyBox.Y, width, height),
            Cfx400KeyPosition.Inv => new Rect(KeyBox.X + width, KeyBox.Y + height, width, height),
            _ => new Rect(KeyBox.X, KeyBox.Y + height, width, height),
        };
        context.DrawRectangle(SegmentBrush, null, quarter.Deflate(1.4));
    }
}
