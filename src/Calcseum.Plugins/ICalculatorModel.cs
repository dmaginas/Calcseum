using Avalonia;
using Avalonia.Media;

namespace Calcseum.Plugins;

/// <summary>
/// A calculator model. The app finds each class with this interface and a constructor without parameters
/// in the files <c>*.Plugin.dll</c> of the subfolders of its folder <c>plugins</c>.
/// </summary>
public interface ICalculatorModel
{
    /// <summary>The name in the menu and on the command line.</summary>
    string Name { get; }

    /// <summary>The size of the drawing area. All measures of the drawing and the outline are in its units.</summary>
    Size DrawingSize { get; }

    /// <summary>The outline of the whole device; the window is cut to it.</summary>
    Geometry Outline { get; }

    /// <summary>The height of the window at the start.</summary>
    double StartHeight { get; }

    /// <summary>Creates a calculator. It is switched on and has no earlier numbers, or it goes on with a memory that the model keeps itself.</summary>
    CalculatorView CreateView();
}
