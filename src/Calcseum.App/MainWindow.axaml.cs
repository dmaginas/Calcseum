using Avalonia.Controls;
using Avalonia.Threading;
using Calcseum.Hp35;

namespace Calcseum.App;

/// <summary>A simple window for the HP-35: it passes the keys to the engine and shows its display.</summary>
public sealed partial class MainWindow : Window
{
    /// <summary>Rows of five keys and rows of four keys share these columns.</summary>
    private const int GridColumns = 20;

    /// <summary>Every key darkens the display for a moment; the original takes 30 to 65 ms.</summary>
    private static readonly TimeSpan KeyPressDarkTime = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan BlinkTime = TimeSpan.FromMilliseconds(200);

    /// <summary>The keys at their places on the original (manual, cover).</summary>
    private static readonly (Hp35Key Key, string Label, int Row, int Column, int Span)[] KeyPlaces =
    [
        (Hp35Key.Power, "x^y", 0, 0, 4),
        (Hp35Key.CommonLogarithm, "log", 0, 4, 4),
        (Hp35Key.NaturalLogarithm, "ln", 0, 8, 4),
        (Hp35Key.Exponential, "e^x", 0, 12, 4),
        (Hp35Key.Clear, "CLR", 0, 16, 4),
        (Hp35Key.SquareRoot, "√x", 1, 0, 4),
        (Hp35Key.Arc, "arc", 1, 4, 4),
        (Hp35Key.Sine, "sin", 1, 8, 4),
        (Hp35Key.Cosine, "cos", 1, 12, 4),
        (Hp35Key.Tangent, "tan", 1, 16, 4),
        (Hp35Key.Reciprocal, "1/x", 2, 0, 4),
        (Hp35Key.ExchangeXY, "x⇄y", 2, 4, 4),
        (Hp35Key.RollDown, "R↓", 2, 8, 4),
        (Hp35Key.Store, "STO", 2, 12, 4),
        (Hp35Key.Recall, "RCL", 2, 16, 4),
        (Hp35Key.Enter, "ENTER↑", 3, 0, 8),
        (Hp35Key.ChangeSign, "CHS", 3, 8, 4),
        (Hp35Key.EnterExponent, "EEX", 3, 12, 4),
        (Hp35Key.ClearX, "CLx", 3, 16, 4),
        (Hp35Key.Subtract, "−", 4, 0, 5),
        (Hp35Key.Digit7, "7", 4, 5, 5),
        (Hp35Key.Digit8, "8", 4, 10, 5),
        (Hp35Key.Digit9, "9", 4, 15, 5),
        (Hp35Key.Add, "+", 5, 0, 5),
        (Hp35Key.Digit4, "4", 5, 5, 5),
        (Hp35Key.Digit5, "5", 5, 10, 5),
        (Hp35Key.Digit6, "6", 5, 15, 5),
        (Hp35Key.Multiply, "×", 6, 0, 5),
        (Hp35Key.Digit1, "1", 6, 5, 5),
        (Hp35Key.Digit2, "2", 6, 10, 5),
        (Hp35Key.Digit3, "3", 6, 15, 5),
        (Hp35Key.Divide, "÷", 7, 0, 5),
        (Hp35Key.Digit0, "0", 7, 5, 5),
        (Hp35Key.DecimalPoint, ".", 7, 10, 5),
        (Hp35Key.Pi, "π", 7, 15, 5),
    ];

    private readonly Hp35Calculator _calculator = new();
    private readonly DispatcherTimer _displayTimer = new();
    private bool _isDark;

    public MainWindow()
    {
        InitializeComponent();
        AddKeys();
        _displayTimer.Tick += (_, _) => ChangeDisplayPhase();
        Closed += (_, _) => _displayTimer.Stop();
        SetDark(false);
    }

    private void AddKeys()
    {
        for (var column = 0; column < GridColumns; column++)
        {
            KeyGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (var row = 0; row <= KeyPlaces.Max(place => place.Row); row++)
        {
            KeyGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }

        foreach (var (key, label, row, column, span) in KeyPlaces)
        {
            var button = new Button { Name = key.ToString(), Content = label };
            Grid.SetRow(button, row);
            Grid.SetColumn(button, column);
            Grid.SetColumnSpan(button, span);
            button.Click += (_, _) => PressKey(key);
            KeyGrid.Children.Add(button);
        }
    }

    private void PressKey(Hp35Key key)
    {
        _calculator.Press(key);
        SetDark(true);
        RestartTimer(KeyPressDarkTime);
    }

    private void ChangeDisplayPhase()
    {
        SetDark(!_isDark);
        if (_calculator.IsBlinking)
        {
            RestartTimer(BlinkTime);
        }
        else
        {
            _displayTimer.Stop();
        }
    }

    private void SetDark(bool isDark)
    {
        _isDark = isDark;
        DisplayText.Text = isDark ? "" : _calculator.Display;
    }

    private void RestartTimer(TimeSpan interval)
    {
        _displayTimer.Stop();
        _displayTimer.Interval = interval;
        _displayTimer.Start();
    }
}
