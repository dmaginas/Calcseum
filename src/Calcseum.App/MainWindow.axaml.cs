using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.App;

/// <summary>Shows one calculator without a window around it and switches between the models.</summary>
public sealed partial class MainWindow : Window
{
    /// <summary>The factor for one step of the mouse wheel.</summary>
    private const double SizeStep = 1.1;

    private readonly LastModelFile _lastModel;
    private readonly SoundFile _sound;
    private readonly Dictionary<ICalculatorModel, MenuItem> _modelItems = [];

    private ICalculatorModel _model;
    private CalculatorView _view;

    /// <summary>The choice for all models. The file is no source for it, because it can be unwritable.</summary>
    private bool _isSoundOn;

    /// <summary>
    /// The height that the user chose in relation to the start height. The height of the window is no source for it:
    /// it has whole pixels, and the screen can limit it for one model and not for the next.
    /// </summary>
    private double _scaleFactor = 1;

    public MainWindow(
        IReadOnlyList<ICalculatorModel> models, ICalculatorModel start, LastModelFile lastModel, SoundFile sound)
    {
        InitializeComponent();
        _lastModel = lastModel;
        _sound = sound;
        _isSoundOn = sound.Read();
        AddModelItems(models);
        ShowModel(start);
        Height = start.StartHeight;
        Width = Math.Round(FindWidth(start.StartHeight)); // A window has whole pixels.
        SoundItem.Click += (_, _) => SwitchSound();
        ResetSizeItem.Click += (_, _) => ScaleTo(_model.StartHeight);
        MinimizeItem.Click += (_, _) => WindowState = WindowState.Minimized;
        CloseItem.Click += (_, _) => Close();
        ContextMenu!.Opening += (_, _) => ShowEngineLine(); // Before the menu gets its size.
        ContextMenu.Opened += (_, _) => _view.ReleaseHeldKeys();
        Opened += (_, _) => FitScreen();
        Resized += (_, _) => ApplyOutline();
        ScalingChanged += (_, _) => ApplyOutline();
        Deactivated += (_, _) => _view.ReleaseHeldKeys();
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
            ScaleTo(Height * Math.Pow(SizeStep, e.Delta.Y));
            e.Handled = true;
        }
    }

    /// <summary>The height at which the whole drawing just fits into an area of the screen.</summary>
    public static double FindLargestHeight(PixelSize area, double scaling, Size drawing) =>
        Math.Min(area.Height, area.Width * drawing.Height / drawing.Width) / scaling;

    private double FindLargestHeight() => Screens.ScreenFromWindow(this) is { } screen
        ? FindLargestHeight(screen.WorkingArea.Size, screen.Scaling, _model.DrawingSize)
        : double.PositiveInfinity;

    /// <summary>A small screen has no room for the start size.</summary>
    private void FitScreen()
    {
        if (Height > FindLargestHeight())
        {
            ChangeHeight(Height);
        }

        ApplyOutline();
    }

    /// <summary>The user chooses a size; it also counts for the models that follow.</summary>
    private void ScaleTo(double height)
    {
        _scaleFactor = LimitHeight(height) / _model.StartHeight;
        ChangeHeight(height);
    }

    private double LimitHeight(double height)
    {
        var smallest = _model.StartHeight / 2;
        return Math.Clamp(height, smallest, Math.Max(smallest, FindLargestHeight()));
    }

    /// <summary>Keeps the proportions and the centre.</summary>
    private void ChangeHeight(double height)
    {
        height = LimitHeight(height);

        // The window has whole pixels. Without the rounding, its centre would move a little with each change.
        var width = RoundToPixels(FindWidth(height));
        height = RoundToPixels(height);
        var shift = new Point(Width - width, Height - height) * (RenderScaling / 2);
        Width = width;
        Height = height;
        Position += PixelPoint.FromPoint(shift, 1);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        _view.PressComputerKey(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        _view.ReleaseComputerKey(e);
    }

    private void AddModelItems(IReadOnlyList<ICalculatorModel> models)
    {
        for (var i = 0; i < models.Count; i++)
        {
            var model = models[i];
            var item = new MenuItem { Header = model.Name, ToggleType = MenuItemToggleType.Radio };
            item.Click += (_, _) => SwitchTo(model);
            _modelItems.Add(model, item);
            ContextMenu!.Items.Insert(i, item);
        }
    }

    /// <summary>A single underscore in a menu marks an access key and disappears; a double one shows one.</summary>
    private void ShowEngineLine() => EngineItem.Header = _view.EngineLine.Replace("_", "__");

    private void SwitchSound()
    {
        _isSoundOn = !_isSoundOn;
        _sound.Write(_isSoundOn);
        ApplySound();
    }

    private void ApplySound()
    {
        SoundItem.IsVisible = _view is ISoundSource;
        SoundItem.IsChecked = _isSoundOn;
        if (_view is ISoundSource source)
        {
            source.IsSoundOn = _isSoundOn;
        }
    }

    /// <summary>Keeps the centre and the scale factor: an enlarged calculator is followed by an enlarged one.</summary>
    private void SwitchTo(ICalculatorModel model)
    {
        if (model == _model)
        {
            return;
        }

        ShowModel(model);
        ChangeHeight(model.StartHeight * _scaleFactor);
        ApplyOutline(); // Two models can have the same size and different outlines.
    }

    [MemberNotNull(nameof(_model), nameof(_view))]
    private void ShowModel(ICalculatorModel model)
    {
        _model = model;
        _view = model.CreateView();
        _view.Width = model.DrawingSize.Width;
        _view.Height = model.DrawingSize.Height;
        ApplySound();
        Drawing.Child = _view;
        foreach (var (other, item) in _modelItems)
        {
            item.IsChecked = other == model;
        }

        _lastModel.Write(model.Name);
    }

    private void ApplyOutline() => WindowOutline.Apply(this, _model.Outline, _model.DrawingSize);

    private double RoundToPixels(double length) => Math.Round(length * RenderScaling) / RenderScaling;

    private double FindWidth(double height) => height * _model.DrawingSize.Width / _model.DrawingSize.Height;
}
