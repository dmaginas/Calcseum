namespace Calcseum.SharpEl531th;

/// <summary>
/// The Sharp EL-531TH without a user interface: it takes key presses and reports the display.
/// The behaviour and its sources are in <c>_bmad-output/epic-sharp-el531th/el531th-behaviour.md</c>.
/// </summary>
public sealed class El531thCalculator
{
    private readonly Playback _playback = new();
    private readonly Memories _memories = new();
    private readonly RandomNumbers _random;

    private bool _isOn = true;
    private State _state;
    private KeyPrefix _prefix;
    private bool _isOverwriting;
    private NumberFormat _format = NumberFormat.Default;
    private AngularUnit _unit;

    /// <summary>
    /// Null with decimal numbers. The values in the display are whole then and inside the range; those in the memories
    /// need not be.
    /// </summary>
    private NumberBase? _base;

    /// <summary>Null in the normal mode.</summary>
    private Statistics? _statistics;

    /// <summary><c>Stat 0</c> and the like stand in the cleared display from the choice of the mode to the next entry.</summary>
    private bool _isModeNamed;

    /// <summary>It lies over the equation, which stays as it is.</summary>
    private Menu? _menu;

    private Equation _equation = Equation.Empty;

    /// <summary>The number that the user is typing at the end of the equation.</summary>
    private NumberEntry? _entry;

    /// <summary>The display in all states but <see cref="State.Entry"/> and <see cref="State.Error"/>.</summary>
    private Calculation _shown = new(Equation.Empty, default, default);

    /// <summary>Only with <see cref="State.Error"/>.</summary>
    private EquationError? _error;

    private Constant? _constant;

    /// <param name="nextRandomNumber">
    /// The source of RANDOM: it gives a random integer from 0 to below its argument.
    /// </param>
    public El531thCalculator(Func<int, int> nextRandomNumber)
    {
        ArgumentNullException.ThrowIfNull(nextRandomNumber);
        _random = new(nextRandomNumber);
    }

    private static Symbol Answer => new(SymbolKind.Memory, Memory: Memory.Answer);

    private enum State
    {
        /// <summary>The user enters or edits an equation; an empty one is the cleared display.</summary>
        Entry,
        Result,
        Recalled,

        /// <summary>RCL shows a memory or a statistics value. The equation is this value, so a calculation goes on with it.</summary>
        Memory,

        /// <summary>DATA has stored a data set, and the display shows the number of sets.</summary>
        DataStored,

        /// <summary>CD has deleted a data set.</summary>
        DataDeleted,

        /// <summary>The selected item of the data is in the display.</summary>
        DataItem,

        /// <summary>RANDOM shows a number.</summary>
        Random,
        Error,
    }

    public El531thDisplay Display
    {
        get
        {
            if (!_isOn)
            {
                return new("", null, CursorForm.Insert, "", "", DisplaySigns.None);
            }

            var signs = SettingSigns;
            if (_menu is { } menu)
            {
                signs |= (menu.HasEarlierScreen ? DisplaySigns.MoreAbove : 0)
                    | (menu.HasLaterScreen ? DisplaySigns.MoreBelow : 0);
                return new(menu.Items, menu.SelectedColumn, CursorForm.Overwrite, menu.DigitLine, "", signs);
            }

            if (_error is { } error)
            {
                return new($"Error {error.Number}", null, CursorForm.Insert, "", "", signs);
            }

            var (hasMoreAbove, hasMoreBelow) = _state == State.DataItem && _statistics is not null
                ? (_statistics.HasEarlierItem, _statistics.HasLaterItem)
                : (_playback.HasEarlier, _playback.HasLater);
            signs |= (hasMoreAbove ? DisplaySigns.MoreAbove : 0) | (hasMoreBelow ? DisplaySigns.MoreBelow : 0);
            return _state == State.Entry ? ShowEntry(signs) : ShowAnswer(signs);
        }
    }

    /// <summary>False in a menu, after an error, and while RANDOM shows a number: then most keys do nothing.</summary>
    private bool IsEquationShown => _menu is null && _state is not (State.Error or State.Random);

    /// <summary>A result, a recalled equation, or a memory: then ab/c, d/c, and ↔DEG change the form of the value.</summary>
    private bool IsAnswerShown => _menu is null && _state is State.Result or State.Recalled or State.Memory;

    /// <summary>After DATA, after CD, and at an item, there is no equation to edit and no result to convert.</summary>
    private bool IsDataShown => _state is State.DataStored or State.DataDeleted or State.DataItem;

    private CalculatorMode Mode => new(_base, _statistics?.Mode);

    private bool IsCleared => _state == State.Entry && _equation.IsEmpty && _entry is null;

    private AngularUnit NextUnit => _unit == AngularUnit.Grad ? AngularUnit.Deg : _unit + 1;

    private DisplaySigns SettingSigns => DisplaySigns.None
        | (_memories[Memory.M].Number.IsZero ? 0 : DisplaySigns.Memory)
        | (_base?.Sign ?? DisplaySigns.None)
        | (_statistics is null ? 0 : DisplaySigns.Statistics)
        | _unit switch
        {
            AngularUnit.Rad => DisplaySigns.Rad,
            AngularUnit.Grad => DisplaySigns.Grad,
            _ => DisplaySigns.Deg,
        }
        | _prefix switch
        {
            KeyPrefix.SecondFunction => DisplaySigns.SecondFunction,
            KeyPrefix.Hyperbolic => DisplaySigns.Hyperbolic,
            KeyPrefix.ArcHyperbolic => DisplaySigns.SecondFunction | DisplaySigns.Hyperbolic,
            KeyPrefix.Alpha or KeyPrefix.Store or KeyPrefix.Recall => DisplaySigns.Alpha,
            _ => DisplaySigns.None,
        }
        | _format.Notation switch
        {
            Notation.Fix => DisplaySigns.Fix,
            Notation.Sci => DisplaySigns.Sci,
            Notation.Eng => DisplaySigns.Eng,
            _ => DisplaySigns.None,
        };

    public void Press(El531thKey key)
    {
        if (!Enum.IsDefined(key))
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, null);
        }

        if (!_isOn)
        {
            _isOn = key == El531thKey.OnClear;
            return;
        }

        _isModeNamed &= IsCleared;
        var prefix = _prefix;
        _prefix = key == El531thKey.SecondFunction && prefix != KeyPrefix.SecondFunction
            ? KeyPrefix.SecondFunction
            : KeyPrefix.None;
        if (_menu is null && !KeyMeaning.HasMeaning(Mode, prefix, key))
        {
            return;
        }

        if (prefix == KeyPrefix.SecondFunction && KeyMeaning.HasSecondFunction(key))
        {
            PressSecondFunction(key);
        }
        else if (!PressAfterPrefix(prefix, key) && !PressControl(key))
        {
            if (_menu is { } menu)
            {
                PressInMenu(menu, key);
            }
            else if (_error is { } error)
            {
                if (key is El531thKey.Left or El531thKey.Right)
                {
                    Edit(_equation.MoveTo(error.Place));
                }
            }
            else if (_state == State.Random)
            {
                if (key == El531thKey.Equals) // ENT
                {
                    ShowRandomNumber();
                }
            }
            else
            {
                PressInEquation(key);
            }
        }
    }

    /// <summary>
    /// Completes hyp, ALPHA, STO, or RCL, which wait only while an equation is shown. False if the key cancels them and
    /// works as usual.
    /// </summary>
    private bool PressAfterPrefix(KeyPrefix prefix, El531thKey key)
    {
        switch (prefix)
        {
            case KeyPrefix.Hyperbolic or KeyPrefix.ArcHyperbolic when KeyMeaning.FindSymbol(Mode, prefix, key) is { } function:
                EnterSymbol(new(function));
                return true;
            case KeyPrefix.Alpha when KeyMeaning.FindStoredValue(Mode, prefix, key) is { } symbol:
                EnterSymbol(symbol);
                return true;
            case KeyPrefix.Store when KeyMeaning.FindMemory(Mode, prefix, key) is { } memory:
                Calculate(new(EndingKind.Store, Memory: memory));
                return true;
            case KeyPrefix.Recall when KeyMeaning.FindStoredValue(Mode, prefix, key) is { } symbol:
                RecallValue(symbol);
                return true;
            case KeyPrefix.Hyperbolic when key == El531thKey.Hyperbolic: // Pressed twice, like 2ndF.
            case KeyPrefix.Alpha when key == El531thKey.Alpha || KeyMeaning.HasUnusedAlphaLabel(Mode, key):
                return true;
            default:
                return false;
        }
    }

    private void PressSecondFunction(El531thKey key)
    {
        if (IsEquationShown && KeyMeaning.FindSymbol(Mode, KeyPrefix.SecondFunction, key) is { } symbol)
        {
            EnterSymbol(new(symbol));
            return;
        }

        if (IsEquationShown && KeyMeaning.FindBaseConversion(key) is { } conversion)
        {
            ConvertBase(conversion);
            return;
        }

        if (IsEquationShown && KeyMeaning.FindEstimate(key) is { } estimate)
        {
            Calculate(estimate);
            return;
        }

        switch (key)
        {
            case El531thKey.OnClear: // OFF
                ReturnToNormalMode();
                _isOn = false;
                break;
            case El531thKey.Mode: // CA
                ClearAll();
                break;
            case El531thKey.ChangeSign: // M-CLR
                _menu = new(MenuKind.MemoryClear);
                break;
            case El531thKey.Delete when IsEquationShown: // INS
                _isOverwriting = !_isOverwriting;
                break;
            case El531thKey.Up when IsEquationShown && _statistics is not null:
                ShowItem(_statistics.SelectFirst());
                break;
            case El531thKey.Up when IsEquationShown:
                Recall(_playback.ShowOldest());
                break;
            case El531thKey.Hyperbolic when IsEquationShown:
                _prefix = KeyPrefix.ArcHyperbolic;
                break;
            case El531thKey.Digit1 when IsEquationShown:
                Calculate(new(EndingKind.Percent));
                break;
            case El531thKey.Digit8 when IsEquationShown:
                Calculate(new(EndingKind.ToPolar));
                break;
            case El531thKey.Digit9 when IsEquationShown:
                Calculate(new(EndingKind.ToRectangular));
                break;
            case El531thKey.MemoryAdd when _statistics is not null: // CD
                DeleteData(_statistics);
                break;
            case El531thKey.MemoryAdd when IsEquationShown: // M−
                Calculate(new(EndingKind.MemorySubtract));
                break;
            case El531thKey.Pi when IsEquationShown: // DRG▶
                Calculate(new(EndingKind.ConvertAngle, Unit: NextUnit));
                break;
            case El531thKey.Exponent when _state == State.Result && _menu is null && _shown.Other is not null: // ←,→
                ShowResult(_shown.Exchange());
                break;
            case El531thKey.Digit0 when _state == State.Result && _menu is null: // MDF
                ShowResult(_shown with { Value = _format.Modify(_shown.Value) });
                break;
            case El531thKey.Digit7 when IsEquationShown:
                _menu = new(MenuKind.Random);
                break;
            case El531thKey.Fraction when IsAnswerShown: // d/c
                ShowForm(_shown.Value.ExchangeImproperFraction());
                break;
            case El531thKey.Sexagesimal when IsAnswerShown: // ↔DEG
                ExchangeTime();
                break;
            case El531thKey.Sexagesimal when IsEquationShown && !IsDataShown:
                Calculate(new(EndingKind.ConvertTime));
                break;
        }
    }

    /// <summary>The keys that work in each state. False for all others.</summary>
    private bool PressControl(El531thKey key)
    {
        switch (key)
        {
            case El531thKey.OnClear when _menu is not null:
                _menu = null;
                return true;
            case El531thKey.OnClear:
                ClearEquation();
                return true;
            case El531thKey.Home:
                ReturnToNormalMode();
                return true;
            case El531thKey.Reset:
                Reset();
                return true;
            case El531thKey.Mode:
                _menu = new(MenuKind.Mode);
                return true;
            case El531thKey.SetUp when _state is not (State.Error or State.Random):
                _menu = new(MenuKind.SetUp);
                return true;
            default:
                return false;
        }
    }

    private void PressInMenu(Menu menu, El531thKey key)
    {
        switch (key)
        {
            case <= El531thKey.Digit9 when menu.HasItem((int)key) && menu.NeedsConfirmation:
                _menu = menu with { Selected = (int)key };
                break;
            case <= El531thKey.Digit9 when menu.HasItem((int)key):
                Choose(menu.Kind, (int)key);
                break;
            case El531thKey.Equals when menu.SelectedColumn is not null: // ENT
                Choose(menu.Kind, menu.Selected);
                break;
            case El531thKey.Left:
                _menu = menu.Move(-1);
                break;
            case El531thKey.Right:
                _menu = menu.Move(1);
                break;
            case El531thKey.Up:
                _menu = menu.ShowEarlierScreen();
                break;
            case El531thKey.Down:
                _menu = menu.ShowLaterScreen();
                break;
        }
    }

    private void Choose(MenuKind menu, int item)
    {
        _menu = null;
        switch (menu, item)
        {
            case (MenuKind.SetUp, 0):
                _menu = new(MenuKind.Notation);
                break;
            case (MenuKind.SetUp, 1):
                _menu = new(MenuKind.Tab);
                break;
            case (MenuKind.Notation, _):
                _format = _format with { Notation = (Notation)item };
                break;
            case (MenuKind.Tab, _):
                _format = _format with { Tab = item };
                break;
            case (MenuKind.Mode, 0):
                ReturnToNormalMode();
                break;
            case (MenuKind.Mode, 1):
                _menu = new(MenuKind.Statistics);
                break;
            case (MenuKind.Statistics, _):
                ClearAll();
                _statistics = new((StatisticsMode)item);
                _isModeNamed = true;
                break;
            case (MenuKind.MemoryClear, 0):
                _menu = new(MenuKind.ConfirmMemory);
                break;
            case (MenuKind.MemoryClear, 1):
                _menu = new(MenuKind.ConfirmReset);
                break;
            case (MenuKind.ConfirmMemory, _):
                ClearAll();
                _memories[Memory.M] = default;
                break;
            case (MenuKind.ConfirmReset, _):
                Reset();
                break;
            case (MenuKind.Random, _):
                _random.Choose(item);
                _playback.Clear();
                ShowRandomNumber();
                break;
        }
    }

    private void PressInEquation(El531thKey key)
    {
        if (KeyMeaning.FindSymbol(Mode, KeyPrefix.None, key) is { } symbol)
        {
            EnterSymbol(new(symbol));
            return;
        }

        if (KeyMeaning.FindDigit(_base, key) is { } digit)
        {
            EnterNumberPart(entry => entry.AppendDigit(digit), new(SymbolKind.Digit, digit));
            return;
        }

        switch (key)
        {
            case El531thKey.DecimalPoint:
                EnterNumberPart(entry => entry.AppendPoint(), new(SymbolKind.Point), splitsFraction: true);
                break;
            case El531thKey.Exponent:
                EnterNumberPart(entry => entry.StartExponent(), new(SymbolKind.Exponent), splitsFraction: true);
                break;
            case El531thKey.ChangeSign when _base is not null: // NEG
                Negate(_base);
                break;
            case El531thKey.ChangeSign:
                EnterNumberPart(entry => entry.ChangeSign(), new(SymbolKind.Sign));
                break;
            case El531thKey.Fraction when IsAnswerShown:
                ShowForm(_shown.Value.ExchangeFraction());
                break;
            case El531thKey.Fraction:
                EnterFractionSign();
                break;
            case El531thKey.Sexagesimal:
                EnterSexagesimalSign();
                break;
            case El531thKey.Hyperbolic:
                _prefix = KeyPrefix.Hyperbolic;
                break;
            case El531thKey.Alpha:
                _prefix = KeyPrefix.Alpha;
                break;
            case El531thKey.Store:
                _prefix = KeyPrefix.Store;
                break;
            case El531thKey.Recall:
                _prefix = KeyPrefix.Recall;
                break;
            case El531thKey.MemoryAdd when _statistics is not null: // DATA
                EnterData(_statistics);
                break;
            case El531thKey.MemoryAdd:
                Calculate(new(EndingKind.MemoryAdd));
                break;
            case El531thKey.AngularUnit:
                _unit = NextUnit;
                break;
            case El531thKey.Equals when _state == State.Entry:
                Calculate(new(EndingKind.Equals));
                break;
            case El531thKey.Delete or El531thKey.Left or El531thKey.Right when IsDataShown:
                break;
            case El531thKey.Delete:
                Delete();
                break;
            case El531thKey.Left when _state != State.Entry:
                Edit(_equation.MoveToEnd());
                break;
            case El531thKey.Right when _state != State.Entry:
                Edit(_equation.MoveTo(0));
                break;
            case El531thKey.Left:
                CloseEntry();
                _equation = _equation.MoveTo(_equation.Cursor - 1);
                break;
            case El531thKey.Right:
                _equation = _equation.MoveTo(_equation.Cursor + 1);
                break;
            case El531thKey.Up when _statistics is not null:
                ShowItem(_statistics.SelectPrevious());
                break;
            case El531thKey.Down when _statistics is not null:
                ShowItem(_statistics.SelectNext());
                break;
            case El531thKey.Up:
                Recall(_playback.ShowEarlier());
                break;
            case El531thKey.Down:
                Recall(_playback.ShowLater());
                break;
        }
    }

    /// <summary>
    /// At the end of the equation, a number is typed in the lower line. Inside the equation, or if it ends with a
    /// number, the symbol goes into it.
    /// </summary>
    /// <param name="splitsFraction">
    /// Only whole numbers stay together as a fraction in the lower line, so the parts before the last one go into the
    /// equation.
    /// </param>
    private void EnterNumberPart(Func<NumberEntry, NumberEntry?> change, Symbol symbol, bool splitsFraction = false)
    {
        StartTyping(needsValueBefore: false);
        var (equation, entry) = (_equation, _entry);
        if (entry is not null || (equation.IsCursorAtEnd && equation.BeforeCursor is not { IsPartOfNumber: true }))
        {
            var number = entry ?? new NumberEntry();
            if (splitsFraction && number.SplitFraction() is var (before, last))
            {
                _equation = equation.Append(before.Symbols);
                number = last;
            }

            _entry = change(number);
        }
        else
        {
            _equation = equation.Enter(symbol, _isOverwriting);
        }

        CheckLength(equation, entry);
    }

    /// <summary>NEG changes the sign of the number in the lower line at once. Without one, it goes into the equation.</summary>
    private void Negate(NumberBase numberBase)
    {
        if (_entry is { } entry)
        {
            _entry = entry with { Mantissa = numberBase.Negate(entry.Mantissa) };
            CheckLength(_equation, entry);
        }
        else
        {
            EnterSymbol(new(SymbolKind.Negate));
        }
    }

    /// <summary>
    /// ab/c continues the number in the lower line, or enters <c>r</c> behind a value in the equation. Elsewhere it has no
    /// effect.
    /// </summary>
    private void EnterFractionSign()
    {
        var (equation, entry) = (_equation, _entry);
        if (equation.BeforeCursor is not { Kind: SymbolKind.Fraction } && entry?.AppendFractionSign() is { } fraction)
        {
            _entry = fraction;
        }
        else
        {
            CloseEntry();
            if (!_equation.TakesFractionSign)
            {
                (_equation, _entry) = (equation, entry);
                return;
            }

            _equation = _equation.Enter(new(SymbolKind.Fraction), _isOverwriting);
        }

        CheckLength(equation, entry);
    }

    /// <summary>D°M'S continues the number in the lower line, or enters ° behind a digit in the equation.</summary>
    private void EnterSexagesimalSign()
    {
        if (_entry is null && _state is State.Entry or State.Recalled)
        {
            var equation = _state == State.Recalled ? _equation.MoveToEnd() : _equation;
            if (equation.BeforeCursor is { Kind: SymbolKind.Digit })
            {
                EnterSymbol(new(SymbolKind.Sexagesimal));
            }
        }
        else if (_entry is { } entry)
        {
            _entry = entry.AppendSexagesimalSign();
            CheckLength(_equation, entry);
        }
    }

    private void EnterSymbol(Symbol symbol)
    {
        StartTyping(symbol.NeedsValueBefore);
        var (equation, entry) = (_equation, _entry);
        CloseEntry();
        _equation = _equation.Enter(symbol, _isOverwriting);
        CheckLength(equation, entry);
    }

    /// <summary>
    /// A result starts a new equation, a recalled one goes on at its end. What needs a value before it continues with the
    /// memory from RCL, or else with the last result.
    /// </summary>
    private void StartTyping(bool needsValueBefore)
    {
        if (_state != State.Entry)
        {
            var goesOn = _state == State.Recalled || (_state == State.Memory && needsValueBefore);
            Edit(goesOn ? _equation.MoveToEnd() : Equation.Empty);
        }

        if (needsValueBefore && IsCleared)
        {
            _equation = Equation.Empty.Append([Answer]);
        }
    }

    /// <summary>Error 4: the character that is one too many is not entered.</summary>
    private void CheckLength(Equation equation, NumberEntry? entry)
    {
        if (_equation.Length + (_entry?.Symbols.Count() ?? 0) > Equation.MaxLength)
        {
            (_equation, _entry) = (equation, entry);
            CloseEntry();
            ShowError(new(4, _equation.Symbols.Count));
        }
    }

    private void Delete()
    {
        if (_state != State.Entry)
        {
            Edit(_equation.MoveToEnd());
        }

        if (_entry is not null)
        {
            _entry = _entry.DeleteLast();
        }
        else
        {
            _equation = _equation.Delete();
        }
    }

    /// <summary>
    /// Ends the equation. Without an entry, = has no effect, and the other endings take the last result, the memory from
    /// RCL, or 0.
    /// </summary>
    private void Calculate(Ending ending)
    {
        if (IsCleared && ending.TakesZero)
        {
            _equation = Equation.Empty.Append([new(SymbolKind.Digit)]);
        }
        else if (ending.Kind != EndingKind.Equals)
        {
            StartTyping(needsValueBefore: true);
        }

        CloseEntry();
        if (_equation.IsEmpty)
        {
            return;
        }

        if (ending.Kind != EndingKind.Data)
        {
            _statistics?.EndSelection();
        }

        var completed = _equation;
        if (_equation.IsOnlyAFunctionBeforeArgument)
        {
            completed = _equation.Append([Answer]);
        }
        else if (ending.Kind == EndingKind.Equals && _constant is not null && _equation.IsOnlyANumber)
        {
            completed = _constant.Complete(_equation);
        }

        if (completed.Length + ending.Length > Equation.MaxLength)
        {
            ShowError(new(4, _equation.Symbols.Count));
            return;
        }

        _equation = completed;

        var isStored = _statistics is null && ending.KeepsStoredEquations && !_equation.ContainsMemory;
        if (!isStored)
        {
            _playback.Clear();
        }

        var evaluation = Evaluator.Evaluate(_equation.Symbols, ending, _memories, _unit, _base, _statistics);
        if ((evaluation.Error ?? Store(ending, evaluation)) is { } error)
        {
            ShowError(error);
            return;
        }

        if (ending.Kind == EndingKind.Data)
        {
            ShowStoredData();
            return;
        }

        if (ending.Kind == EndingKind.ConvertBase)
        {
            ShowConversion(_equation.Text, evaluation.Value, ending);
            return;
        }

        _constant = ending.Kind == EndingKind.ConvertTime ? _constant : evaluation.LastOperation ?? _constant;
        ShowResult(new(_equation, ending, evaluation.Value, evaluation.Other));
        if (isStored)
        {
            _playback.Store(_shown);
        }

        if (ending.Kind == EndingKind.ConvertTime)
        {
            ExchangeTime();
        }
    }

    /// <summary>
    /// ▶BIN and the others convert the value in the display, or calculate the equation first. With a cleared display they
    /// only change the base.
    /// </summary>
    private void ConvertBase(Ending conversion)
    {
        _playback.Clear();
        if (IsCleared)
        {
            _base = conversion.Base;
        }
        else if (_state == State.Entry)
        {
            Calculate(conversion);
        }
        else
        {
            ShowConversion(_base?.Format(_shown.Value.Number) ?? _format.Format(_shown.Value).EquationText, _shown.Value, conversion);
        }
    }

    /// <summary>Changes the base, if the value fits into the new one. The equation consists only of the new number then.</summary>
    /// <param name="text">What stands before ▶.</param>
    private void ShowConversion(string text, El531thValue value, Ending conversion)
    {
        // A value of a base is whole already, and the notation has no influence on it.
        var number = (_base is null ? _format.Modify(value) : value).Number;
        NumberEntry entry;
        try
        {
            if (conversion.Base is { } newBase)
            {
                number = newBase.Convert(number);
                entry = new(Mantissa: newBase.Format(number));
            }
            else
            {
                entry = number.Exponent < NumberBase.MaxDigits ? NumberEntry.FromNumber(number) : throw new OverflowException();
            }
        }
        catch (OverflowException)
        {
            ShowError(new(2, _equation.Symbols.Count));
            return;
        }

        _base = conversion.Base;
        _equation = Equation.Empty.Append(entry.Symbols);
        ShowResult(new(_equation, conversion, new(number), Label: text));
    }

    /// <summary>
    /// DATA enters the equation as a data set or into the selected item. Directly after DATA it repeats the last set.
    /// Without an entry it has no other effect.
    /// </summary>
    private void EnterData(Statistics statistics)
    {
        if (_state != State.DataStored)
        {
            if (!IsCleared && !IsDataShown)
            {
                Calculate(new(EndingKind.Data, DataValues: statistics.MaxValues));
            }

            return;
        }

        if (statistics.Repeat() is { } error)
        {
            Edit(Equation.Empty);
            ShowError(new((int)error, 0));
            return;
        }

        ShowStoredData();
    }

    /// <summary>CD deletes the set of the item in the display.</summary>
    private void DeleteData(Statistics statistics)
    {
        if (_menu is null && _state == State.DataItem)
        {
            statistics.DeleteSelected();
            ShowSetCount(State.DataDeleted);
        }
    }

    /// <summary>A corrected item stays in the display; after a new set, it shows their number.</summary>
    private void ShowStoredData()
    {
        if (_statistics is { Selected: not null })
        {
            ShowItem(isSelected: true);
        }
        else
        {
            ShowSetCount(State.DataStored);
        }
    }

    private void ShowSetCount(State state) => ShowData(state, "DATA SET", El531thNumber.Create(_statistics!.SetCount, 0));

    /// <param name="isSelected">False if ▲ or ▼ found no item; then nothing changes.</param>
    private void ShowItem(bool isSelected)
    {
        if (isSelected && _statistics?.Selected is { } item)
        {
            ShowData(State.DataItem, item.Name, item.Value);
        }
    }

    /// <summary>The number goes into ANS, so that an operation continues with it.</summary>
    private void ShowData(State state, string label, El531thNumber number)
    {
        Edit(Equation.Empty);
        ShowResult(new(_equation, new(EndingKind.Equals), new(number), Label: label));
        _state = state;
    }

    /// <summary>What an ending does with the result, except for ANS. The memory M can overflow; then nothing changes.</summary>
    private EquationError? Store(Ending ending, Evaluation evaluation)
    {
        switch (ending.Kind)
        {
            case EndingKind.Store:
                _memories[ending.Memory] = evaluation.Value;
                break;
            case EndingKind.MemoryAdd or EndingKind.MemorySubtract:
                try
                {
                    var m = _memories[Memory.M];
                    var value = ending.Kind == EndingKind.MemoryAdd ? evaluation.Value : -evaluation.Value;
                    _memories[Memory.M] = m.Number.IsZero ? value : (m.ToOperand() + value.ToOperand()).ToResult();
                }
                catch (OverflowException)
                {
                    return new(2, _equation.Symbols.Count);
                }

                break;
            case EndingKind.ConvertTime when !evaluation.Value.HasOtherTimeForm:
                return new(2, _equation.Symbols.Count);
            case EndingKind.Data when _statistics?.Enter(evaluation.Data!) is { } error:
                return new((int)error, _equation.Symbols.Count);
            case EndingKind.ConvertAngle:
                _unit = ending.Unit;
                break;
            case EndingKind.ToPolar or EndingKind.ToRectangular:
                _memories[Memory.X] = evaluation.Value;
                _memories[Memory.Y] = evaluation.Other!.Value;
                break;
        }

        return null;
    }

    /// <summary>↔DEG for the value in the display.</summary>
    private void ExchangeTime()
    {
        if (_shown.Value.HasOtherTimeForm)
        {
            ShowForm(_shown.Value.ExchangeTime());
        }
        else
        {
            ShowError(new(2, _equation.Symbols.Count));
        }
    }

    /// <summary>
    /// Shows the value in another form. ANS follows a result; a memory and a stored answer keep their own form.
    /// </summary>
    private void ShowForm(El531thValue value)
    {
        var shown = _shown with { Value = value };
        if (_state == State.Result)
        {
            ShowResult(shown);
        }
        else
        {
            _shown = shown;
        }
    }

    /// <summary>The value in the display is the last result, in the form that is shown.</summary>
    private void ShowResult(Calculation result)
    {
        _state = State.Result;
        _shown = result;
        _memories[Memory.Answer] = result.Value;
    }

    /// <summary>
    /// RCL: inside an equation it enters the memory or the statistics value, otherwise it shows its value at once.
    /// </summary>
    private void RecallValue(Symbol symbol)
    {
        if (!IsCleared && !IsDataShown && _state is not (State.Result or State.Memory))
        {
            EnterSymbol(symbol);
            return;
        }

        Edit(Equation.Empty.Append([symbol]));
        _statistics?.EndSelection();
        var value = _memories[symbol.Memory];
        if (symbol.Kind == SymbolKind.Statistics)
        {
            try
            {
                value = new(_statistics!.Calculate(symbol.Statistic));
            }
            catch (ArithmeticException)
            {
                ShowError(new(2, 0));
                return;
            }
        }

        if (_base is not null)
        {
            try
            {
                value = new(_base.Convert(value.Number));
            }
            catch (OverflowException)
            {
                ShowError(new(2, _equation.Symbols.Count));
                return;
            }
        }

        _state = State.Memory;
        _shown = new(_equation, new(EndingKind.Equals), value);
    }

    /// <summary>The number goes into Y, but not into ANS.</summary>
    private void ShowRandomNumber()
    {
        Edit(Equation.Empty);
        var number = new El531thValue(_random.Draw());
        _memories[Memory.Y] = number;
        _state = State.Random;
        _shown = new(_equation, default, number);
    }

    private void ShowError(EquationError error)
    {
        _state = State.Error;
        _error = error;
        _constant = null;
    }

    private void Recall(Calculation? stored)
    {
        if (stored is not null)
        {
            _state = State.Recalled;
            _equation = stored.Equation;
            _entry = null;
            _shown = stored;
        }
    }

    /// <summary>Leads from a result, a recalled equation, or an error back into the entry.</summary>
    private void Edit(Equation equation)
    {
        _state = State.Entry;
        _equation = equation;
        _entry = null;
        _error = null;
        _playback.Leave();
    }

    /// <summary>The number under entry goes to the end of the equation.</summary>
    private void CloseEntry()
    {
        if (_entry is not null)
        {
            _equation = _equation.Append(_entry.Symbols);
            _entry = null;
        }
    }

    /// <summary>ON/C.</summary>
    private void ClearEquation()
    {
        Edit(Equation.Empty);
        _constant = null;
        _isModeNamed = false;
        _statistics?.EndSelection();
    }

    /// <summary>
    /// CA, M-CLR 0, and the choice of a mode: everything but the settings and M, which only M-CLR clears. The base is not a
    /// setting. The statistics mode stays, but not its data.
    /// </summary>
    private void ClearAll()
    {
        _menu = null;
        ClearEquation();
        _memories.ClearAllButM();
        _base = null;
        _statistics?.Clear();
        _playback.Clear();
    }

    /// <summary>MODE 0, HOME, OFF, and also RESET.</summary>
    private void ReturnToNormalMode()
    {
        ClearAll();
        _statistics = null;
    }

    /// <summary>RESET and M-CLR 1.</summary>
    private void Reset()
    {
        ReturnToNormalMode();
        _memories[Memory.M] = default;
        _format = NumberFormat.Default;
        _unit = AngularUnit.Deg;
        _isOverwriting = false;
    }

    /// <summary>The part with the cursor is visible; at the end of the equation, the cursor has a place of its own.</summary>
    private El531thDisplay ShowEntry(DisplaySigns signs)
    {
        var column = _equation.CursorColumn;
        var start = Math.Max(column + _equation.CursorWidth - El531thDisplay.EquationPlaces, 0);
        var number = _base is null
            ? (_entry ?? new NumberEntry()).Text
            : new(NumberBase.ToLowerLine(_entry?.Mantissa ?? "0"), "");
        var text = _isModeNamed && IsCleared ? $"Stat {(int)_statistics!.Mode}" : _equation.Text;
        return new(
            CutLine(text, start, ref signs), IsCleared ? null : column - start,
            _isOverwriting ? CursorForm.Overwrite : CursorForm.Insert, number.Number, number.Exponent, signs);
    }

    private El531thDisplay ShowAnswer(DisplaySigns signs)
    {
        var number = _base is null
            ? _format.Format(_shown.Value)
            : new(NumberBase.ToLowerLine(_base.Format(_shown.Value.Number)), "");
        return new(
            CutLine(_state == State.Random ? _random.Name : _shown.Text, 0, ref signs), null, CursorForm.Insert, number.Number, number.Exponent, signs);
    }

    private static string CutLine(string text, int start, ref DisplaySigns signs)
    {
        var end = Math.Min(start + El531thDisplay.EquationPlaces, text.Length);
        signs |= (start > 0 ? DisplaySigns.MoreLeft : 0) | (end < text.Length ? DisplaySigns.MoreRight : 0);
        return text[start..end];
    }
}
