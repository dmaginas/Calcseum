using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Hp35;

namespace Calcseum.App;

/// <summary>The HP-35: passes clicks and the computer keyboard to the engine and shows its display.</summary>
public sealed partial class MainWindow : Window
{
    /// <summary>Every key darkens the display for a moment; the original takes 30 to 65 ms.</summary>
    private static readonly TimeSpan KeyPressDarkTime = TimeSpan.FromMilliseconds(50);

    private static readonly TimeSpan BlinkTime = TimeSpan.FromMilliseconds(200);

    /// <summary>The factor for one step of the mouse wheel.</summary>
    private const double SizeStep = 1.1;

    private readonly double _startHeight;

    private readonly Dictionary<Hp35Key, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Hp35Key?> _heldKeys = [];

    private readonly DispatcherTimer _displayTimer = new();

    /// <summary>Null while the switch is OFF: the original loses its stack and memory.</summary>
    private Hp35Calculator? _calculator;
    private bool _isDark;

    public MainWindow()
    {
        InitializeComponent();
        _startHeight = Height;
        AddKeys();
        ResetSizeItem.Click += (_, _) => ChangeHeight(_startHeight);
        MinimizeItem.Click += (_, _) => WindowState = WindowState.Minimized;
        CloseItem.Click += (_, _) => Close();
        ContextMenu!.Opened += (_, _) => ReleaseHeldKeys();
        Opened += (_, _) => FitScreen();
        Resized += (_, _) => WindowOutline.Apply(this);
        ScalingChanged += (_, _) => WindowOutline.Apply(this);
        _displayTimer.Tick += (_, _) => ChangeDisplayPhase();
        Closed += (_, _) => _displayTimer.Stop();
        Deactivated += (_, _) => ReleaseHeldKeys();
        PowerSwitch.IsCheckedChanged += (_, _) => ApplySwitch();
        ApplySwitch();
    }

    /// <summary>The keys and the switch handle their clicks, so only the case arrives here.</summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && e.Pointer.IsPrimary)
        {
            BeginMoveDrag(e);
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.KeyModifiers == KeyModifiers.Control)
        {
            ChangeHeight(Height * Math.Pow(SizeStep, e.Delta.Y));
            e.Handled = true;
        }
    }

    /// <summary>The height at which the whole drawing just fits into an area of the screen.</summary>
    public static double FindLargestHeight(PixelSize area, double scaling) =>
        Math.Min(area.Height, area.Width * CaseDrawing.DrawingHeight / CaseDrawing.DrawingWidth) / scaling;

    private double FindLargestHeight() => Screens.ScreenFromWindow(this) is { } screen
        ? FindLargestHeight(screen.WorkingArea.Size, screen.Scaling)
        : double.PositiveInfinity;

    /// <summary>A small screen has no room for the start size.</summary>
    private void FitScreen()
    {
        if (Height > FindLargestHeight())
        {
            ChangeHeight(Height);
        }

        WindowOutline.Apply(this);
    }

    /// <summary>Keeps the proportions and the centre.</summary>
    private void ChangeHeight(double height)
    {
        var smallest = _startHeight / 2;
        height = Math.Clamp(height, smallest, Math.Max(smallest, FindLargestHeight()));

        var width = height * CaseDrawing.DrawingWidth / CaseDrawing.DrawingHeight;
        var shift = new Point(Width - width, Height - height) * (RenderScaling / 2);
        Width = width;
        Height = height;
        Position += PixelPoint.FromPoint(shift, 1);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var key = ComputerKeyboard.Find(e);

        // The system repeats a key that is held down. It counts once; that is our own choice.
        if (_heldKeys.TryAdd(IdentifyKey(e), key) && key is { } pressed)
        {
            _keys[pressed].IsHeld = true;
            PressKey(pressed);
        }

        e.Handled |= key is not null;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (_heldKeys.Remove(IdentifyKey(e), out var key) && key is { } released)
        {
            _keys[released].IsHeld = _heldKeys.ContainsValue(released);
        }
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    /// <summary>A window in the background or behind its menu does not hear when a key goes up.</summary>
    private void ReleaseHeldKeys()
    {
        _heldKeys.Clear();
        foreach (var key in _keys.Values)
        {
            key.IsHeld = false;
        }
    }

    private void AddKeys()
    {
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            _keys.Add(place.Key, key);
            Drawing.Children.Add(key);
        }
    }

    private void ApplySwitch()
    {
        _displayTimer.Stop();
        _calculator = PowerSwitch.IsChecked == true ? new Hp35Calculator() : null;
        SetDark(_calculator is null);
    }

    private void PressKey(Hp35Key key)
    {
        if (_calculator is null)
        {
            return;
        }

        _calculator.Press(key);
        SetDark(true);
        RestartTimer(KeyPressDarkTime);
    }

    private void ChangeDisplayPhase()
    {
        SetDark(!_isDark);
        if (_calculator is { IsBlinking: true })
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
        DisplayText.Text = isDark ? "" : _calculator?.Display ?? "";
    }

    private void RestartTimer(TimeSpan interval)
    {
        _displayTimer.Stop();
        _displayTimer.Interval = interval;
        _displayTimer.Start();
    }
}
