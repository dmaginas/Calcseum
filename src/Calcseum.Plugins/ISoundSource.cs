namespace Calcseum.Plugins;

/// <summary>
/// A <see cref="CalculatorView"/> that makes sounds implements this too. Then the menu offers an entry that turns them off
/// and on, and the app sets the choice of the user before it shows the view.
/// </summary>
public interface ISoundSource
{
    /// <summary>True at the start. While it is false, nothing is heard; everything else stays the same.</summary>
    bool IsSoundOn { get; set; }
}
