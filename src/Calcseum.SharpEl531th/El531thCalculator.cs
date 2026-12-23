namespace Calcseum.SharpEl531th;

/// <summary>
/// The Sharp EL-531TH without a user interface: it takes key presses and reports the display.
/// The behaviour and its sources are in <c>_bmad-output/epic-sharp-el531th/el531th-behaviour.md</c>.
/// </summary>
public sealed class El531thCalculator
{
    private readonly Playback _playback = new();

    private bool _isOn = true;
    private State _state;
    private bool _isSecondFunction;
    private bool _isOverwriting;
    private NumberFormat _format = NumberFormat.Default;

    /// <summary>It lies over the equation, which stays as it is.</summary>
    private Menu? _menu;

    private Equation _equation = Equation.Empty;

    /// <summary>The number that the user is typing at the end of the equation.</summary>
    private NumberEntry? _entry;

    /// <summary>The number in the display with <see cref="State.Result"/> and <see cref="State.Recalled"/>.</summary>
    private El531thNumber _shown;

    /// <summary>Only with <see cref="State.Error"/>.</summary>
    private EquationError? _error;

    /// <summary>The memory ANS.</summary>
    private El531thNumber _answer;

    private Constant? _constant;

    private enum State
    {
        /// <summary>The user enters or edits an equation; an empty one is the cleared display.</summary>
        Entry,
        Result,
        Recalled,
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

            signs |= (_playback.HasEarlier ? DisplaySigns.MoreAbove : 0)
                | (_playback.HasLater ? DisplaySigns.MoreBelow : 0);
            return _state == State.Entry ? ShowEntry(signs) : ShowAnswer(signs);
        }
    }

    private DisplaySigns SettingSigns => DisplaySigns.Deg
        | (_isSecondFunction ? DisplaySigns.SecondFunction : 0)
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

        var isSecondFunction = _isSecondFunction;
        _isSecondFunction = key == El531thKey.SecondFunction && !isSecondFunction;
        if (isSecondFunction && HasSecondFunction(key))
        {
            PressSecondFunction(key);
        }
        else if (!PressControl(key))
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
            else
            {
                PressInEquation(key);
            }
        }
    }

    /// <summary>The other keys have no second label, so 2ndF changes nothing.</summary>
    private static bool HasSecondFunction(El531thKey key) => key is not (
        El531thKey.Digit2 or El531thKey.Digit3 or El531thKey.DecimalPoint or El531thKey.SquareRoot or El531thKey.Recall
        or El531thKey.Home or El531thKey.SetUp or El531thKey.AngularUnit or El531thKey.Reset or El531thKey.SecondFunction
        or El531thKey.Left or El531thKey.Right or El531thKey.Down);

    private void PressSecondFunction(El531thKey key)
    {
        var isEquationShown = _menu is null && _error is null;
        switch (key)
        {
            case El531thKey.OnClear: // OFF
                ClearAll();
                _isOn = false;
                break;
            case El531thKey.Mode: // CA
                ClearAll();
                break;
            case El531thKey.ChangeSign: // M-CLR
                _menu = new(MenuKind.MemoryClear);
                break;
            case El531thKey.Delete when isEquationShown: // INS
                _isOverwriting = !_isOverwriting;
                break;
            case El531thKey.Up when isEquationShown:
                Recall(_playback.ShowOldest());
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
                ClearAll();
                return true;
            case El531thKey.Reset:
                Reset();
                return true;
            case El531thKey.Mode:
                _menu = new(MenuKind.Mode);
                return true;
            case El531thKey.SetUp when _error is null:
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
            case (MenuKind.Mode, 0): // The statistics, item 1, come in a later story.
                ClearAll();
                break;
            case (MenuKind.MemoryClear, 0):
                _menu = new(MenuKind.ConfirmMemory);
                break;
            case (MenuKind.MemoryClear, 1):
                _menu = new(MenuKind.ConfirmReset);
                break;
            case (MenuKind.ConfirmMemory, _):
                ClearAll();
                break;
            case (MenuKind.ConfirmReset, _):
                Reset();
                break;
        }
    }

    private void PressInEquation(El531thKey key)
    {
        switch (key)
        {
            case <= El531thKey.Digit9:
                EnterNumberPart(entry => entry.AppendDigit((int)key), new(SymbolKind.Digit, (int)key));
                break;
            case El531thKey.DecimalPoint:
                EnterNumberPart(entry => entry.AppendPoint(), new(SymbolKind.Point));
                break;
            case El531thKey.Exponent:
                EnterNumberPart(entry => entry.StartExponent(), new(SymbolKind.Exponent));
                break;
            case El531thKey.ChangeSign:
                EnterNumberPart(entry => entry.ChangeSign(), new(SymbolKind.Sign));
                break;
            case El531thKey.Add:
                EnterSymbol(SymbolKind.Add);
                break;
            case El531thKey.Subtract:
                EnterSymbol(SymbolKind.Subtract);
                break;
            case El531thKey.Multiply:
                EnterSymbol(SymbolKind.Multiply);
                break;
            case El531thKey.Divide:
                EnterSymbol(SymbolKind.Divide);
                break;
            case El531thKey.OpenParenthesis:
                EnterSymbol(SymbolKind.Open);
                break;
            case El531thKey.CloseParenthesis:
                EnterSymbol(SymbolKind.Close);
                break;
            case El531thKey.Equals when _state == State.Entry:
                Calculate();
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
    private void EnterNumberPart(Func<NumberEntry, NumberEntry?> change, Symbol symbol)
    {
        StartTyping(isOperation: false);
        var (equation, entry) = (_equation, _entry);
        if (entry is not null || (equation.IsCursorAtEnd && equation.BeforeCursor is not { IsPartOfNumber: true }))
        {
            _entry = change(entry ?? new NumberEntry());
        }
        else
        {
            _equation = equation.Enter(symbol, _isOverwriting);
        }

        CheckLength(equation, entry);
    }

    private void EnterSymbol(SymbolKind kind)
    {
        var symbol = new Symbol(kind);
        StartTyping(symbol.IsOperation);
        var (equation, entry) = (_equation, _entry);
        CloseEntry();
        _equation = _equation.Enter(symbol, _isOverwriting);
        CheckLength(equation, entry);
    }

    /// <summary>
    /// A result starts a new equation, a recalled one goes on at its end. An operation at the beginning continues with
    /// the last result.
    /// </summary>
    private void StartTyping(bool isOperation)
    {
        if (_state != State.Entry)
        {
            Edit(_state == State.Result ? Equation.Empty : _equation.MoveToEnd());
        }

        if (isOperation && _equation.IsEmpty && _entry is null)
        {
            _equation = Equation.Empty.Append([new(SymbolKind.Answer)]);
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

    private void Calculate()
    {
        CloseEntry();
        if (_equation.IsEmpty)
        {
            return;
        }

        var completed = _constant is not null && _equation.IsOnlyANumber ? _constant.Complete(_equation) : _equation;
        if (completed.Length + 1 > Equation.MaxLength) // With its =.
        {
            ShowError(new(4, _equation.Symbols.Count));
            return;
        }

        _equation = completed;

        if (_equation.ContainsAnswer)
        {
            _playback.Clear();
        }

        var evaluation = Evaluator.Evaluate(_equation.Symbols, _answer);
        if (evaluation.Error is { } error)
        {
            ShowError(error);
            return;
        }

        _state = State.Result;
        _shown = _answer = evaluation.Value;
        _constant = evaluation.LastOperation ?? _constant;
        if (!_equation.ContainsAnswer)
        {
            _playback.Store(_equation, _answer);
        }
    }

    private void ShowError(EquationError error)
    {
        _state = State.Error;
        _error = error;
        _constant = null;
    }

    private void Recall((Equation Equation, El531thNumber Answer)? stored)
    {
        if (stored is var (equation, answer))
        {
            _state = State.Recalled;
            _equation = equation;
            _entry = null;
            _shown = answer;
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
    }

    /// <summary>CA, MODE 0, HOME, OFF, and M-CLR 0: everything but the settings.</summary>
    private void ClearAll()
    {
        _menu = null;
        ClearEquation();
        _answer = default;
        _playback.Clear();
    }

    /// <summary>RESET and M-CLR 1.</summary>
    private void Reset()
    {
        ClearAll();
        _format = NumberFormat.Default;
        _isOverwriting = false;
    }

    /// <summary>The part with the cursor is visible; at the end of the equation, the cursor has a place of its own.</summary>
    private El531thDisplay ShowEntry(DisplaySigns signs)
    {
        var column = _equation.CursorColumn;
        var start = Math.Max(column + _equation.CursorWidth - El531thDisplay.EquationPlaces, 0);
        var number = _entry?.Text ?? new NumberEntry().Text;
        var isCleared = _equation.IsEmpty && _entry is null;
        return new(
            CutLine(_equation.Text, start, ref signs), isCleared ? null : column - start,
            _isOverwriting ? CursorForm.Overwrite : CursorForm.Insert, number.Number, number.Exponent, signs);
    }

    private El531thDisplay ShowAnswer(DisplaySigns signs)
    {
        var number = _format.Format(_shown);
        return new(
            CutLine(_equation.Text + "=", 0, ref signs), null, CursorForm.Insert, number.Number, number.Exponent, signs);
    }

    private static string CutLine(string text, int start, ref DisplaySigns signs)
    {
        var end = Math.Min(start + El531thDisplay.EquationPlaces, text.Length);
        signs |= (start > 0 ? DisplaySigns.MoreLeft : 0) | (end < text.Length ? DisplaySigns.MoreRight : 0);
        return text[start..end];
    }
}
