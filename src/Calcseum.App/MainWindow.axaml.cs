using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;

namespace Calcseum.App;

/// <summary>Shows one calculator without a window around it and switches between the models.</summary>
public sealed partial class MainWindow : Window
{
    /// <summary>The factor for one step of the mouse wheel.</summary>
    private const double SizeStep = 1.1;

    private readonly LastModelFile _lastModel;
    private readonly SoundFile _sound;
    private readonly IFileChooser _fileChooser;
    private readonly Dictionary<ICalculatorModel, MenuItem> _modelItems = [];

    /// <summary>The entries of the current view in the menu; a switch removes them.</summary>
    private readonly List<MenuItem> _entryItems = [];

    private ICalculatorModel _model;
    private CalculatorView _view;

    private bool _isClosed;

    /// <summary>The choice for all models. The file is no source for it, because it can be unwritable.</summary>
    private bool _isSoundOn;

    /// <summary>
    /// The height that the user chose in relation to the start height. The height of the window is no source for it:
    /// it has whole pixels, and the screen can limit it for one model and not for the next.
    /// </summary>
    private double _scaleFactor = 1;

    public MainWindow(
        IReadOnlyList<ICalculatorModel> models,
        ICalculatorModel start,
        LastModelFile lastModel,
        SoundFile sound,
        IFileChooser fileChooser)
    {
        InitializeComponent();
        _lastModel = lastModel;
        _sound = sound;
        _fileChooser = fileChooser;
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
        Closed += (_, _) => _isClosed = true;
    }

    /// <summary>From here on, no message opens on the window: <see cref="Window.Closed"/> can come after the view has left it.</summary>
    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        _isClosed |= !e.Cancel;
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

    /// <summary>The entries of the view come directly before Sound, below the line about the engine.</summary>
    private void ShowMenuEntries()
    {
        var items = ContextMenu!.Items;
        foreach (var item in _entryItems)
        {
            items.Remove(item);
        }

        _entryItems.Clear();
        if (_view is not IMenuEntrySource source)
        {
            return;
        }

        var index = items.IndexOf(SoundItem);
        foreach (var entry in source.MenuEntries)
        {
            var item = CreateEntryItem(entry);
            items.Insert(index++, item);
            _entryItems.Add(item);
        }
    }

    /// <summary>A submenu holds the items of its entries; the other entries run when the user chooses them.</summary>
    private MenuItem CreateEntryItem(MenuEntry entry)
    {
        var item = new MenuItem { Header = entry.Header };
        switch (entry)
        {
            case SubmenuEntry submenu:
                foreach (var child in submenu.Entries)
                {
                    item.Items.Add(CreateEntryItem(child));
                }

                break;
            case FileMenuEntry file:
                item.Click += async (_, _) => await RunEntry(file);
                break;
            case CommandMenuEntry command:
                item.Click += async (_, _) => await RunEntry(command);
                break;
        }

        return item;
    }

    /// <summary>The view gets a path only if the user chose one, and the user closes the message of a refusal.</summary>
    private async Task RunEntry(FileMenuEntry entry)
    {
        _view.ReleaseHeldKeys();
        var title = entry.Header.TrimEnd('…', '.');
        var path = entry.Kind == FileMenuKind.Open
            ? await _fileChooser.ChooseFileToOpen(this, title)
            : await _fileChooser.ChooseFileToSave(this, title);
        if (path is null)
        {
            return;
        }

        await ShowReason(() => entry.Run(path));
    }

    /// <summary>A command runs without a file selection; the user closes the message of a refusal.</summary>
    private async Task RunEntry(CommandMenuEntry entry)
    {
        _view.ReleaseHeldKeys();
        await ShowReason(entry.Run);
    }

    private async Task ShowReason(Func<Task<string?>> run)
    {
        string? reason;
        try
        {
            reason = await run();
        }
        catch (Exception exception) // A defective plugin must not end the app; the user sees what went wrong.
        {
            reason = exception.Message;
        }

        // A closed or closing window shows no dialog: an entry that waited ends with a reason when the window closes,
        // perhaps inside the close. The close ends first.
        await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
        if (reason is not null && !_isClosed)
        {
            await new MessageWindow(reason).ShowDialog(this);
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
        ShowMenuEntries();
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
