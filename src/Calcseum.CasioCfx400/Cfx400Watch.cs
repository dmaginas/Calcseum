namespace Calcseum.CasioCfx400;

/// <summary>
/// The watch above its two calculator modes, without a user interface, a clock, or a sound. Until the time, the alarm,
/// and the stopwatch come (story 3), C on a cleared display switches between the scientific and the base-n mode, with
/// <c>C2</c> on the way in and <c>C1</c> on the way out (decided 2026-12-28). The memory and the angle unit stay; the
/// base-n mode starts in DEC. The name stays until the next key or until <see cref="EndModeName"/>: the plugin calls it
/// after 1 s.
/// </summary>
public sealed class Cfx400Watch
{
    private readonly Cfx400Calculator _scientific = new();
    private Cfx400BaseNCalculator _baseN = new();
    private bool _isBaseN;
    private string _modeName = "";

    public Cfx400Display Display
    {
        get
        {
            var display = _isBaseN ? _baseN.Display : _scientific.Display;
            return _modeName.Length > 0 ? display with { ModeName = _modeName } : display;
        }
    }

    /// <summary>A key during <c>C1</c> or <c>C2</c> ends the name and then acts as usual (own choice).</summary>
    public void Press(Cfx400Key key)
    {
        _modeName = "";
        if (key == Cfx400Key.C && (_isBaseN ? _baseN.IsCleared : _scientific.IsCleared))
        {
            SwitchMode();
        }
        else if (_isBaseN)
        {
            _baseN.Press(key);
        }
        else
        {
            _scientific.Press(key);
        }
    }

    /// <summary>The name of the mode gives way to <c>0.</c>.</summary>
    public void EndModeName() => _modeName = "";

    private void SwitchMode()
    {
        _isBaseN = !_isBaseN;
        if (_isBaseN)
        {
            _baseN = new Cfx400BaseNCalculator();
            _modeName = "C2";
        }
        else
        {
            _scientific.Press(Cfx400Key.C); // The display was cleared; this brings the indicator home.
            _modeName = "C1";
        }
    }
}
