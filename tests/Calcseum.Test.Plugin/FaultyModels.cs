using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Test.Plugin;

/// <summary>A model that works, for the faults below. The app must find none of the classes in this file.</summary>
public abstract class AbstractModel : ICalculatorModel
{
    public virtual string Name => GetType().Name;

    public Size DrawingSize => new(100, 100);

    public Geometry Outline => Geometry.Parse("M 0,0 H 100 V 100 H 0 Z");

    public double StartHeight => 100;

    public CalculatorView CreateView() => new TestView(Outline);
}

public sealed class ModelWithParameter(string name) : AbstractModel
{
    public override string Name => name;
}

public sealed class ModelWithPrivateConstructor : AbstractModel
{
    private ModelWithPrivateConstructor()
    {
    }
}

public sealed class ModelWithEmptyName : AbstractModel
{
    public override string Name => " ";
}

public sealed class ModelWithFailingName : AbstractModel
{
    public override string Name => throw new InvalidOperationException("This name always fails.");
}

public struct ModelWithoutClass : ICalculatorModel
{
    public readonly string Name => "Structure";

    public readonly Size DrawingSize => default;

    public readonly Geometry Outline => throw new NotSupportedException();

    public readonly double StartHeight => 0;

    public readonly CalculatorView CreateView() => throw new NotSupportedException();
}
