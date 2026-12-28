using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The CFX-400: passes clicks on the keys and the buttons to the watch, shows its display, and ends the name of a mode,
/// <c>C1</c> or <c>C2</c>, after 1 s (decided 2026-12-28).
/// </summary>
public sealed class Cfx400View : CalculatorView
{
    private static readonly TimeSpan ModeNameTime = TimeSpan.FromSeconds(1);

    /// <summary>The name is checked about 20 times per second while it is shown.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromMilliseconds(50);

    private readonly TimeProvider _clock;

    private readonly Cfx400Watch _watch = new();

    private readonly LiquidCrystalDisplay _display = new() { Name = "DisplayText" };

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };

    private long _modeNameShownAt;

    private bool _isAttached;

    /// <param name="clock">Tells how much time has passed.</param>
    public Cfx400View(TimeProvider clock)
    {
        _clock = clock;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.Keys.Concat(KeyPlace.Buttons))
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => Press(place.Key);
            Children.Add(key);
        }

        _timer.Tick += (_, _) => AdvanceTime();
        ShowState();
    }

    public override string EngineLine => "Simulator";

    private bool IsShowingModeName => _watch.Display.ModeName.Length > 0;

    /// <summary>The computer keyboard comes with the look true to the watch (story 5).</summary>
    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
    }

    /// <summary>Ends the name of the mode once it has been shown for 1 s. The timer calls it; tests may too.</summary>
    internal void AdvanceTime()
    {
        if (IsShowingModeName && _clock.GetElapsedTime(_modeNameShownAt) >= ModeNameTime)
        {
            _watch.EndModeName();
            ShowState();
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        ShowState();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _isAttached = false;
        _timer.Stop();
    }

    private void Press(Cfx400Key key)
    {
        _watch.Press(key);
        if (IsShowingModeName)
        {
            _modeNameShownAt = _clock.GetTimestamp();
        }

        ShowState();
    }

    /// <summary>The timer runs only while a name of a mode is shown in a window.</summary>
    private void ShowState()
    {
        _display.State = _watch.Display;
        if (IsShowingModeName && _isAttached)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }
}
