using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Hp35.Plugin;
using Calcseum.Plugins;
using static Calcseum.Datamath.Plugin.Tests.WindowDriver;

namespace Calcseum.Datamath.Plugin.Tests;

/// <summary>
/// The switch and the computer keyboard. The keyboard is our own choice, see datamath-behaviour.md, Computer keyboard.
/// "M p." is a page of the manual, T the museum.
/// </summary>
public class OperationTests
{
    /// <summary>ON at the start: decision in the plan of the story. The display: T.</summary>
    [AvaloniaFact]
    public void ModelAppearsSwitchedOn()
    {
        var window = Open();

        Assert.True(Switch(window).IsChecked);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>REQ-18; <c>0.</c> after switching on: T.</summary>
    [AvaloniaFact]
    public void SwitchedOffIgnoresAllKeys()
    {
        var window = Open();
        Click(window, DatamathKey.Digit5);
        ClickSwitch(window);
        Assert.Equal("", Text(window));

        Click(window, DatamathKey.Digit7);
        Assert.Equal("", Text(window));
        Type(window, Key.D7, "7");
        Assert.Equal("", Text(window));

        ClickSwitch(window);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>REQ-22: the pending <c>5+</c> is lost. The displays: T, and M p. 3 for the point after an integer.</summary>
    [AvaloniaFact]
    public void SwitchingOnStartsAfresh()
    {
        var window = Open();
        Click(window, DatamathKey.Digit5);
        Click(window, DatamathKey.Add);

        ClickSwitch(window);
        ClickSwitch(window);
        Assert.Equal("0.", Text(window));

        Click(window, DatamathKey.Digit3);
        Click(window, DatamathKey.Equals);
        Assert.Equal("3.", Text(window));
    }

    /// <summary>REQ-18; the sign of a division by zero: T.</summary>
    [AvaloniaFact]
    public void SwitchingOffEndsAnOverflow()
    {
        var window = Open();
        foreach (var key in new[] { DatamathKey.Digit1, DatamathKey.Divide, DatamathKey.Digit0, DatamathKey.Equals })
        {
            Click(window, key);
        }

        Assert.StartsWith("C", Text(window));

        ClickSwitch(window);
        Assert.Equal("", Text(window));

        ClickSwitch(window);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>
    /// REQ-04; ON when the model appears: decision in the plan of the story. <c>0.</c>: T; for the HP-35: page 24 of its manual.
    /// </summary>
    [AvaloniaFact]
    public void ModelIsOnAgainAfterASwitchToTheHp35AndBack()
    {
        var window = Open(new DatamathModel(), new Hp35Model());
        ClickSwitch(window);
        Assert.Equal("", Text(window));

        ChooseModel(window, "HP-35");
        AssertOutline(window, new Hp35Model());
        Assert.True(window.GetVisualDescendants().OfType<Hp35.Plugin.PowerSwitch>().Single().IsChecked);
        Assert.Equal("0.", window.GetVisualDescendants().OfType<Hp35.Plugin.SevenSegmentDisplay>().Single().Text.Trim());

        ChooseModel(window, "TI-Datamath");
        AssertOutline(window, new DatamathModel());
        Assert.True(Switch(window).IsChecked);
        Assert.Equal("0.", Text(window));
    }

    /// <summary>
    /// The window shows something just inside the outline and nothing just outside. A window without a screen cannot
    /// be cut, so this checks what is visible.
    /// </summary>
    private static void AssertOutline(MainWindow window, ICalculatorModel model)
    {
        const double distance = 5; // In pixels; the polygon has a margin of 1.5.
        window.UpdateLayout();
        var frame = LookTests.Pixels.Of(window);
        var center = new Point(window.ClientSize.Width / 2, window.ClientSize.Height / 2);

        foreach (var corner in WindowOutline.CreatePolygon(model.Outline, model.DrawingSize, window.ClientSize, scaling: 1))
        {
            var direction = (Vector)(corner - center);
            var step = direction / direction.Length * distance;
            Assert.True(frame.IsDrawn(corner - step));
            Assert.False(frame.IsDrawn(corner + step));
        }
    }

    /// <summary>The slot is narrow, so 50 units from the edge of the case count (datamath-look.md, Switch).</summary>
    [AvaloniaTheory]
    [InlineData(66, 170, true)]
    [InlineData(100, 115, true)]
    [InlineData(100, 225, true)]
    [InlineData(112, 170, false)]
    [InlineData(100, 240, false)]
    public void SwitchTakesClicksBesideItsSlot(double x, double y, bool isHit)
    {
        var window = OpenAtDrawingSize();

        Click(window, new Point(x, y));

        Assert.Equal(!isHit, Switch(window).IsChecked);
    }

    /// <summary>The computer key does the same as the calculator key; the keys after it show what it did to 8 − 2.</summary>
    [AvaloniaTheory]
    [InlineData(Key.D0, "0", DatamathKey.Digit0)]
    [InlineData(Key.D1, "1", DatamathKey.Digit1)]
    [InlineData(Key.D2, "2", DatamathKey.Digit2)]
    [InlineData(Key.D3, "3", DatamathKey.Digit3)]
    [InlineData(Key.D4, "4", DatamathKey.Digit4)]
    [InlineData(Key.D5, "5", DatamathKey.Digit5)]
    [InlineData(Key.D6, "6", DatamathKey.Digit6)]
    [InlineData(Key.D7, "7", DatamathKey.Digit7)]
    [InlineData(Key.D8, "8", DatamathKey.Digit8)]
    [InlineData(Key.D9, "9", DatamathKey.Digit9)]
    [InlineData(Key.NumPad0, "0", DatamathKey.Digit0)]
    [InlineData(Key.NumPad1, "1", DatamathKey.Digit1)]
    [InlineData(Key.NumPad2, "2", DatamathKey.Digit2)]
    [InlineData(Key.NumPad3, "3", DatamathKey.Digit3)]
    [InlineData(Key.NumPad4, "4", DatamathKey.Digit4)]
    [InlineData(Key.NumPad5, "5", DatamathKey.Digit5)]
    [InlineData(Key.NumPad6, "6", DatamathKey.Digit6)]
    [InlineData(Key.NumPad7, "7", DatamathKey.Digit7)]
    [InlineData(Key.NumPad8, "8", DatamathKey.Digit8)]
    [InlineData(Key.NumPad9, "9", DatamathKey.Digit9)]
    [InlineData(Key.OemPeriod, ".", DatamathKey.DecimalPoint)]
    [InlineData(Key.OemComma, ",", DatamathKey.DecimalPoint)]
    [InlineData(Key.Decimal, ",", DatamathKey.DecimalPoint)] // Number pad of a German keyboard
    [InlineData(Key.OemPlus, "+", DatamathKey.Add)]
    [InlineData(Key.OemMinus, "-", DatamathKey.Subtract)]
    [InlineData(Key.OemPlus, "*", DatamathKey.Multiply, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D7, "/", DatamathKey.Divide, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D0, "=", DatamathKey.Equals, RawInputModifiers.Shift)] // German keyboard
    [InlineData(Key.D5, "%", DatamathKey.Percent, RawInputModifiers.Shift)]
    [InlineData(Key.D8, "*", DatamathKey.Multiply, RawInputModifiers.Shift)] // US keyboard
    [InlineData(Key.OemPlus, "=", DatamathKey.Equals)] // US keyboard
    [InlineData(Key.Add, "+", DatamathKey.Add)]
    [InlineData(Key.Subtract, "-", DatamathKey.Subtract)]
    [InlineData(Key.Multiply, "*", DatamathKey.Multiply)]
    [InlineData(Key.Divide, "/", DatamathKey.Divide)]
    [InlineData(Key.Enter, "\r", DatamathKey.Equals)] // Also on the number pad
    [InlineData(Key.Back, "\b", DatamathKey.ClearEntry)]
    [InlineData(Key.Delete, null, DatamathKey.Clear)]
    public void ComputerKeyPressesTheCalculatorKey(
        Key key, string? symbol, DatamathKey expected, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        var typed = Open();
        var clicked = Open();
        ClickBoth(DatamathKey.Digit8);
        ClickBoth(DatamathKey.Subtract);
        ClickBoth(DatamathKey.Digit2);

        Type(typed, key, symbol, modifiers);
        Click(clicked, expected);
        Assert.Equal(Display(clicked).Text, Display(typed).Text);

        ClickBoth(DatamathKey.Digit3);
        ClickBoth(DatamathKey.Equals);

        void ClickBoth(DatamathKey next)
        {
            Click(typed, next);
            Click(clicked, next);
            Assert.Equal(Display(clicked).Text, Display(typed).Text);
        }
    }

    /// <summary>datamath-behaviour.md, Computer keyboard, has no other keys.</summary>
    [AvaloniaTheory]
    [InlineData(Key.Q, "q", RawInputModifiers.None)]
    [InlineData(Key.C, "c", RawInputModifiers.None)]
    [InlineData(Key.D5, "5", RawInputModifiers.Control)]
    [InlineData(Key.D5, "5", RawInputModifiers.Alt)]
    [InlineData(Key.Enter, "\r", RawInputModifiers.Alt)]
    [InlineData(Key.Escape, null, RawInputModifiers.None)]
    [InlineData(Key.Space, " ", RawInputModifiers.None)]
    [InlineData(Key.Tab, "\t", RawInputModifiers.None)]
    public void OtherComputerKeysDoNothing(Key key, string? symbol, RawInputModifiers modifiers)
    {
        var window = Open();
        Click(window, DatamathKey.Digit7);

        Type(window, key, symbol, modifiers);

        Assert.Equal("7.", Text(window));
        Assert.DoesNotContain(Keys(window), other => other.IsDown);
    }

    /// <summary>Our own choice, datamath-behaviour.md, Computer keyboard.</summary>
    [AvaloniaFact]
    public void HeldComputerKeyCountsOnce()
    {
        var window = Open();
        for (var i = 0; i < 4; i++)
        {
            window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        }

        Assert.Equal("5.", Text(window));

        window.KeyRelease(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.Equal("55.", Text(window));
    }

    /// <summary>The key goes up although Shift went up first. Our own choice, datamath-behaviour.md, Computer keyboard.</summary>
    [AvaloniaFact]
    public void KeyIsDownAsLongAsTheComputerKey()
    {
        var window = Open();
        var divide = FindKey(window, DatamathKey.Divide);

        window.KeyPress(Key.D7, RawInputModifiers.Shift, PhysicalKey.Digit7, "/");
        window.KeyPress(Key.Divide, RawInputModifiers.None, PhysicalKey.NumPadDivide, "/");
        Assert.True(divide.IsDown);

        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.True(divide.IsDown);

        window.KeyRelease(Key.Divide, RawInputModifiers.None, PhysicalKey.NumPadDivide, "/");
        Assert.False(divide.IsDown);
    }

    /// <summary>
    /// The window does not hear when the key goes up. Hiding it takes its focus.
    /// Our own choice, datamath-behaviour.md, Computer keyboard.
    /// </summary>
    [AvaloniaFact]
    public void HeldComputerKeyGoesUpWhenTheWindowLosesTheFocus()
    {
        var window = Open();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.True(FindKey(window, DatamathKey.Digit5).IsDown);

        window.Hide();
        Dispatcher.UIThread.RunJobs(); // The window hears that it lost the focus.
        Assert.False(FindKey(window, DatamathKey.Digit5).IsDown);

        window.Show();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.Equal("55.", Text(window));
    }

    /// <summary>Our own choice, datamath-behaviour.md, Computer keyboard: as on the HP-35.</summary>
    [AvaloniaFact]
    public void ClickCountsWhenTheKeyGoesDown()
    {
        var window = Open();
        var key = FindKey(window, DatamathKey.Digit5);

        window.MouseDown(Center(window, key), MouseButton.Left);
        Assert.True(key.IsDown);
        Assert.Equal("5.", Text(window));

        window.MouseUp(Center(window, key), MouseButton.Left);
        Assert.False(key.IsDown);
        Assert.Equal("5.", Text(window));
    }
}
