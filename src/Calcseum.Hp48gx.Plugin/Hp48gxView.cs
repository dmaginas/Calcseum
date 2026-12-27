using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// The HP 48GX: passes the keys to the emulator and shows its picture. It gives the emulator the time of the computer and
/// keeps its state in a file, and plays the tones of its beeper. Without a valid ROM file, nothing runs, and the display
/// says so. Its menu entries load an object from a file onto the stack and save the object of level 1 into a file, and
/// put cards into the two slots and take them out.
/// </summary>
public sealed class Hp48gxView : CalculatorView, IMenuEntrySource, ISoundSource
{
    /// <summary>The emulator gets its time about 60 times per second.</summary>
    private static readonly TimeSpan TickTime = TimeSpan.FromSeconds(1.0 / 60);

    /// <summary>If the app stood still, the emulator makes up only this much. The rest only moves its clock.</summary>
    private static readonly TimeSpan LongestStep = TimeSpan.FromMilliseconds(100);

    /// <summary>If the clock of the computer goes back by less than this, the emulator waits for it.</summary>
    private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(1);

    /// <summary>A crash of the app loses at most this much.</summary>
    private static readonly TimeSpan TimeBetweenWrites = TimeSpan.FromMinutes(1);

    /// <summary>
    /// When the view leaves the window, a started text parse runs on in these steps until the program waits for a key
    /// again. The limit is only a safeguard against a parse that never ends: it then goes on when the view comes back.
    /// </summary>
    private static readonly TimeSpan CancelStep = TimeSpan.FromMilliseconds(10);

    private static readonly TimeSpan LongestCancel = TimeSpan.FromSeconds(5);

    private readonly string _romPath;
    private readonly StateFile _stateFile;
    private readonly TimeProvider _clock;
    private readonly Action<Tone> _play;

    private readonly LiquidCrystalDisplay _display = new() { Name = "Display" };

    private readonly Dictionary<Hp48gxKey, CalculatorKey> _keys = [];

    /// <summary>The keys that are down on the computer keyboard, also those without a calculator key.</summary>
    private readonly Dictionary<Enum, Hp48gxKey?> _heldKeys = [];

    /// <summary>The keys that are down for the emulator.</summary>
    private readonly HashSet<Hp48gxKey> _downKeys = [];

    private readonly DispatcherTimer _timer = new() { Interval = TickTime };

    private Hp48gxEmulator? _emulator;

    private BeeperTones _tones = new();
    private bool _isSoundOn = true;

    /// <summary>The time of the computer up to which the emulator has got its time.</summary>
    private DateTimeOffset _lastTime;

    private long _lastWrite;
    private string _engineLine = "";

    /// <summary>Why nothing runs, while there is no emulator.</summary>
    private string _romProblem = "";

    /// <summary>The load or save that waits for the program, and the entry that waits for its end.</summary>
    private (Hp48gxTransfer Transfer, TaskCompletionSource<Hp48gxTransfer> End)? _transfer;

    /// <summary>The ROM file is in the folder <c>rom</c> beside this library, because the user can rename the folder of the plugin.</summary>
    /// <param name="play">Plays a tone instead of the one before. It must return at once.</param>
    public Hp48gxView(Action<Tone> play)
        : this(Path.Combine(Path.GetDirectoryName(typeof(Hp48gxView).Assembly.Location) ?? "", "rom"), StateFile.DefaultFolder, TimeProvider.System, play)
    {
    }

    public Hp48gxView(string romFolder, string stateFolder, TimeProvider clock, Action<Tone> play)
    {
        _romPath = Path.Combine(romFolder, "hp-48gx.rom");
        _stateFile = new StateFile(stateFolder);
        _clock = clock;
        _play = play;
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            AddKey(place);
        }

        _timer.Tick += (_, _) => Advance();
        MenuEntries =
        [
            new FileMenuEntry("Load object…", FileMenuKind.Open, LoadObject),
            new FileMenuEntry("Save object…", FileMenuKind.Save, SaveObject),
            CreateSlotMenu(1),
            CreateSlotMenu(2),
        ];
    }

    public override string EngineLine => _engineLine;

    public IReadOnlyList<MenuEntry> MenuEntries { get; }

    /// <summary>Off, the beeper is silent, and the program runs the same: the changes are taken and dropped.</summary>
    public bool IsSoundOn
    {
        get => _isSoundOn;
        set
        {
            if (value != _isSoundOn)
            {
                _isSoundOn = value;
                if (!value)
                {
                    _play(Tone.Silence);
                }
            }
        }
    }

    /// <summary>Reads the files only now, so that a ROM counts that was added while the app runs, and the state of the view before.</summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (_emulator is null)
        {
            ReadRom();
        }

        if (_emulator is not null)
        {
            _emulator.SetClock(_clock.GetLocalNow().DateTime);
            _lastTime = _clock.GetUtcNow();
            _lastWrite = _clock.GetTimestamp();
            _timer.Start();
        }
    }

    /// <summary>This also happens when the window closes.</summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
        ReleaseHeldKeys();

        CancelTransfer();
        KeepState();

        // Another model, or the app closes. What the program did meanwhile is not heard later.
        _play(Tone.Silence);
        _emulator?.TakeBeeperChanges();
        _tones = new BeeperTones();
    }

    public override void PressComputerKey(KeyEventArgs e)
    {
        var key = ComputerKeyboard.Find(e);

        // The system repeats a key that is held down. It counts once.
        if (_heldKeys.TryAdd(IdentifyKey(e), key) && key is { } pressed)
        {
            _keys[pressed].IsHeld = true;
        }

        e.Handled |= key is not null;
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
        if (_heldKeys.Remove(IdentifyKey(e), out var key) && key is { } released)
        {
            _keys[released].IsHeld = _heldKeys.ContainsValue(released);
        }
    }

    public override void ReleaseHeldKeys()
    {
        _heldKeys.Clear();
        foreach (var key in _keys.Values)
        {
            key.IsHeld = false;
        }

        // Those that the mouse or a finger still holds.
        foreach (var key in _downKeys)
        {
            _emulator?.Release(key);
        }

        _downKeys.Clear();
    }

    /// <summary>The place of the key stays the same when Shift changes meanwhile. Virtual keyboards have no places.</summary>
    private static Enum IdentifyKey(KeyEventArgs e) =>
        e.PhysicalKey != PhysicalKey.None ? e.PhysicalKey : e.Key;

    private void AddKey(KeyPlace place)
    {
        var key = new CalculatorKey(place);
        key.Click += (_, _) =>
        {
            if (!key.IsDown)
            {
                // A screen reader clicks a key that never goes down.
                PressKey(place.Key);
                ReleaseKey(place.Key);
            }
        };
        key.PropertyChanged += (_, e) =>
        {
            // This also happens when the key loses the pointer. If something else still holds the key, it stays down.
            if (e.Property == Button.IsPressedProperty || e.Property == CalculatorKey.IsHeldProperty)
            {
                if (key.IsDown)
                {
                    PressKey(place.Key);
                }
                else
                {
                    ReleaseKey(place.Key);
                }
            }
        };
        _keys.Add(place.Key, key);
        Children.Add(key);
    }

    private void ReadRom()
    {
        var file = Hp48gxRomFile.Read(_romPath);
        if (!file.IsValid)
        {
            _engineLine = $"No program: {file.Problem}";
            _romProblem = file.Problem;
            return;
        }

        _engineLine = $"Emulator: {Hp48gxRomFile.Name}, revision {file.Rom.Revision}";
        _emulator = ReadState(file.Rom) ?? new Hp48gxEmulator(file.Rom);
        _display.Picture = _emulator.ReadPicture();
    }

    private Hp48gxEmulator? ReadState(Hp48gxRom rom)
    {
        if (_stateFile.Read() is not { } state)
        {
            return null;
        }

        var emulator = Hp48gxEmulator.Restore(rom, state);
        if (emulator is null)
        {
            _stateFile.MarkAsUnusable();
        }

        return emulator;
    }

    private void KeepState()
    {
        if (_emulator is not null)
        {
            _stateFile.Write(_emulator.Save());
            _lastWrite = _clock.GetTimestamp();
        }
    }

    private void Advance()
    {
        if (_emulator is null)
        {
            return;
        }

        PassTime(_emulator);
        PlayTones(_emulator);
        FinishTransfer();
        _display.Picture = _emulator.ReadPicture();
        if (_clock.GetElapsedTime(_lastWrite) >= TimeBetweenWrites)
        {
            KeepState();
        }
    }

    /// <summary>
    /// The time is a difference of the time of day, because the other clock stands still on some systems while the
    /// computer sleeps. It is UTC, so a change to or from summer time makes no jump.
    /// </summary>
    private void PassTime(Hp48gxEmulator emulator)
    {
        var now = _clock.GetUtcNow();
        var elapsed = now - _lastTime;
        if (elapsed < TimeSpan.Zero && elapsed > -LongestWait)
        {
            return;
        }

        _lastTime = now;
        var step = elapsed < TimeSpan.Zero ? TimeSpan.Zero : elapsed < LongestStep ? elapsed : LongestStep;
        if (elapsed != step)
        {
            emulator.AddTime(elapsed - step);
        }

        emulator.Advance(step);
    }

    /// <summary>The tone starts in the same step as the instructions that made it, so it comes one step late at most.</summary>
    private void PlayTones(Hp48gxEmulator emulator)
    {
        if (_tones.Next(emulator.TakeBeeperChanges(), emulator.Time) is { } tone && _isSoundOn)
        {
            _play(tone);
        }
    }

    /// <summary>Reads the file and puts its object on level 1 as soon as the program waits for a key.</summary>
    private async Task<string?> LoadObject(string path)
    {
        if (_emulator is null)
        {
            return NoProgram();
        }

        var (bytes, problem) = ObjectFiles.Read(path);
        if (bytes is null)
        {
            return problem;
        }

        return (await WaitFor(_emulator.LoadObject(bytes))).Reason;
    }

    /// <summary>Writes the object of level 1 as soon as the program waits for a key. A refusal writes no file.</summary>
    private async Task<string?> SaveObject(string path)
    {
        if (_emulator is null)
        {
            return NoProgram();
        }

        var transfer = await WaitFor(_emulator.SaveObject());
        return transfer.File is { } file ? ObjectFiles.Write(path, file) : transfer.Reason;
    }

    private string NoProgram() => $"The HP 48GX has no program, so it cannot load or save objects: {_romProblem}";

    private string NoProgramForCards() => $"The HP 48GX has no program, so it takes no cards: {_romProblem}";

    /// <summary>The entries of a slot: a new card of each size, a card from a file, saving the card, and removing it.</summary>
    private SubmenuEntry CreateSlotMenu(int slot) => new(
        $"Slot {slot}",
        [
            .. Hp48gxEmulator.CardSizes(slot).Select(size =>
                new CommandMenuEntry($"New RAM card {CardFiles.FormatSize(size)}", () => Task.FromResult(InsertNewCard(slot, size)))),
            new FileMenuEntry("Card from file…", FileMenuKind.Open, path => Task.FromResult(InsertCardFile(slot, path))),
            new FileMenuEntry("Save card…", FileMenuKind.Save, path => Task.FromResult(SaveCard(slot, path))),
            new CommandMenuEntry("Remove card", () => Task.FromResult(RemoveCard(slot))),
        ]);

    /// <summary>The emulator refuses while the calculator is on, and if the slot holds a card.</summary>
    private string? InsertNewCard(int slot, int size) =>
        _emulator is null ? NoProgramForCards() : _emulator.InsertCard(slot, null, size);

    private string? InsertCardFile(int slot, string path)
    {
        if (_emulator is null)
        {
            return NoProgramForCards();
        }

        var (bytes, problem) = CardFiles.Read(path, _emulator, slot);
        return bytes is null ? problem : _emulator.InsertCard(slot, bytes, bytes.Length);
    }

    /// <summary>The card as bytes with the lower nibble first. An empty slot writes no file.</summary>
    private string? SaveCard(int slot, string path)
    {
        if (_emulator is null)
        {
            return NoProgramForCards();
        }

        return _emulator.ReadCard(slot) is { } card
            ? ObjectFiles.Write(path, card)
            : $"Slot {slot} holds no card, so there is nothing to save.";
    }

    private string? RemoveCard(int slot) => _emulator is null ? NoProgramForCards() : _emulator.RemoveCard(slot);

    /// <summary>The emulator works on the transfer in its steps; <see cref="Advance"/> sees its end.</summary>
    private Task<Hp48gxTransfer> WaitFor(Hp48gxTransfer transfer)
    {
        if (transfer.IsDone)
        {
            return Task.FromResult(transfer);
        }

        var end = new TaskCompletionSource<Hp48gxTransfer>(TaskCreationOptions.RunContinuationsAsynchronously);
        _transfer = (transfer, end);
        return end.Task;
    }

    /// <summary>
    /// A transfer that has not changed the memory ends with a reason. A started text parse has already changed it, so the
    /// emulator runs on until the parse is finished and the stack is as before; only then can the state be kept.
    /// </summary>
    private void CancelTransfer()
    {
        if (_emulator is null || _transfer is null)
        {
            return;
        }

        _emulator.CancelTransfer();
        for (var time = TimeSpan.Zero; _transfer is { Transfer.IsDone: false } && time < LongestCancel; time += CancelStep)
        {
            _emulator.Advance(CancelStep);
        }

        FinishTransfer();
    }

    private void FinishTransfer()
    {
        if (_transfer is var (transfer, end) && transfer.IsDone)
        {
            _transfer = null;
            end.SetResult(transfer);
        }
    }

    private void PressKey(Hp48gxKey key)
    {
        if (_downKeys.Add(key))
        {
            _emulator?.Press(key);
        }
    }

    private void ReleaseKey(Hp48gxKey key)
    {
        if (_downKeys.Remove(key))
        {
            _emulator?.Release(key);
        }
    }
}
