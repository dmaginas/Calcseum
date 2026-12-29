namespace Calcseum.Ti30xPlus;

/// <summary>
/// The TI-30X Plus MathPrint after its guidebook and the readings of the device (ti30x-behaviour.md), as far as the
/// stories 1 and 2 of its epic go: the entry in MathPrint, the order of operations, the history, fractions, powers, and
/// roots, exact roots and multiples of π, and the toggle ◂▸≈. The keys of later stories do nothing. It has no clock and
/// no state outside itself (INV-3).
/// </summary>
public sealed class Ti30xCalculator
{
    /// <summary>The history holds 37 entries (D4; decision of 2026-12-29: whatever their length).</summary>
    public const int HistoryLength = 37;

    private readonly Entry _entry = new();
    private readonly List<HistoryPair> _history = [];
    private Mode _mode = Mode.Home;
    private bool _second;
    private bool _cursorFull;
    private Ti30xError _error;
    private int _marked;
    private int _resetChoice;

    /// <summary>The first pair of the history that the screen shows; clear on an empty line hides the older ones.</summary>
    private int _shownFrom;

    private Value _answer = Value.Exact(Rational.Zero);

    /// <summary>The last result as it is shown, for ◂▸≈; null before the first one and after <c>i</c>.</summary>
    private Ti30xResult? _last;

    /// <summary>The multi-tap of π e i lasts: the next press of the key changes the constant just typed.</summary>
    private bool _multiTap;

    public Ti30xCalculator() => Screen = BuildScreen();

    private enum Mode
    {
        Home,
        History,
        Error,
        ResetMenu,
        MemoryCleared,
    }

    public Ti30xScreen Screen { get; private set; }

    public void Press(Ti30xKey key)
    {
        _cursorFull = false;
        var isSecond = _second;
        _second = false;

        // Any key ends the multi-tap; the key of π e i goes on with it.
        var isTapping = _multiTap;
        _multiTap = false;
        if (key == Ti30xKey.Second && _mode != Mode.MemoryCleared)
        {
            // 2nd pressed again takes 2nd back (p. 2).
            _second = !isSecond;
        }
        else
        {
            switch (_mode)
            {
                case Mode.Home when isTapping && !isSecond && key == Ti30xKey.Right:
                    // ▶ only ends the multi-tap and keeps the constant (p. 6, D25).
                    break;
                case Mode.Home when isTapping && !isSecond && key == Ti30xKey.Pi:
                    TapConstant();
                    break;
                case Mode.Home:
                    PressAtHome(key, isSecond);
                    break;
                case Mode.History:
                    PressInHistory(key, isSecond);
                    break;
                case Mode.Error:
                    PressAtError(key, isSecond);
                    break;
                case Mode.ResetMenu:
                    PressInResetMenu(key, isSecond);
                    break;
                case Mode.MemoryCleared:
                    // The screen stays until clear (D2).
                    if (key == Ti30xKey.Clear)
                    {
                        _mode = Mode.Home;
                    }

                    break;
            }
        }

        Screen = BuildScreen();
    }

    private void PressAtHome(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            PressSecondAtHome(key);
            return;
        }

        switch (key)
        {
            case >= Ti30xKey.Digit7 and <= Ti30xKey.Digit9:
                Type($"{key - Ti30xKey.Digit7 + 7}");
                break;
            case >= Ti30xKey.Digit4 and <= Ti30xKey.Digit6:
                Type($"{key - Ti30xKey.Digit4 + 4}");
                break;
            case >= Ti30xKey.Digit1 and <= Ti30xKey.Digit3:
                Type($"{key - Ti30xKey.Digit1 + 1}");
                break;
            case Ti30xKey.Digit0:
                Type("0");
                break;
            case Ti30xKey.DecimalPoint:
                Type(Symbol.Point);
                break;
            case Ti30xKey.Negative:
                Type(Symbol.Negative);
                break;
            case Ti30xKey.Exponent:
                Type(Symbol.Exponent);
                break;
            case Ti30xKey.OpenParenthesis:
                Type(Symbol.Open);
                break;
            case Ti30xKey.CloseParenthesis:
                Type(Symbol.Close);
                break;
            case Ti30xKey.Add:
                TypeAfterAnswer(Symbol.Add);
                break;
            case Ti30xKey.Subtract:
                TypeAfterAnswer(Symbol.Subtract);
                break;
            case Ti30xKey.Multiply:
                TypeAfterAnswer(Symbol.Multiply);
                break;
            case Ti30xKey.Divide:
                TypeAfterAnswer(Symbol.Divide);
                break;
            case Ti30xKey.Square:
                TypeAfterAnswer(Symbol.Square);
                break;
            case Ti30xKey.Power:
                PutAnswerFirst();
                Refuse(_entry.InsertPower());
                break;
            case Ti30xKey.Fraction:
                Refuse(_entry.InsertFraction());
                break;
            case Ti30xKey.Pi:
                Type(Symbol.Pi);
                _multiTap = !_cursorFull;
                break;
            case Ti30xKey.Toggle:
                if (_entry.IsEmpty)
                {
                    ToggleLast();
                }
                else
                {
                    Type(Symbol.Toggle);
                }

                break;
            case Ti30xKey.Enter:
                _entry.IsInserting = false;
                Evaluate();
                break;
            case Ti30xKey.Clear:
                _entry.IsInserting = false;
                if (_entry.IsEmpty)
                {
                    // clear on an empty line clears the screen; the history stays (p. 12).
                    _shownFrom = _history.Count;
                }
                else
                {
                    _entry.Clear();
                }

                break;
            case Ti30xKey.Delete:
                _entry.Delete();
                break;
            case Ti30xKey.Left:
                _entry.IsInserting = false;
                _entry.MoveLeft();
                break;
            case Ti30xKey.Right:
                _entry.IsInserting = false;
                _entry.MoveRight();
                break;
            case Ti30xKey.Up:
                _entry.IsInserting = false;
                if (!_entry.MoveUp())
                {
                    OpenHistory();
                }

                break;
            case Ti30xKey.Down:
                _entry.IsInserting = false;
                _entry.MoveDown();
                break;
        }
    }

    private void PressSecondAtHome(Ti30xKey key)
    {
        switch (key)
        {
            case Ti30xKey.Mode:
                // 2nd [quit] on the home screen leaves it as it is (own choice).
                _entry.IsInserting = false;
                break;
            case Ti30xKey.Delete:
                _entry.IsInserting = true;
                break;
            case Ti30xKey.Left:
                _entry.IsInserting = false;
                _entry.MoveToStart();
                break;
            case Ti30xKey.Right:
                _entry.IsInserting = false;
                _entry.MoveToEnd();
                break;
            case Ti30xKey.Up:
                // 2nd ▲ goes to the history also from a denominator.
                _entry.IsInserting = false;
                OpenHistory();
                break;
            case Ti30xKey.Down:
                _entry.IsInserting = false;
                _entry.MoveDown();
                break;
            case Ti30xKey.Divide:
                TypeAfterAnswer(Symbol.Percent);
                break;
            case Ti30xKey.Power:
                Refuse(_entry.InsertRoot());
                break;
            case Ti30xKey.Fraction:
                PutAnswerFirst();
                Refuse(_entry.InsertReciprocal());
                break;
            case Ti30xKey.Square:
                Refuse(_entry.InsertSquareRoot());
                break;
            case Ti30xKey.Digit7:
                Refuse(_entry.InsertMixed());
                break;
            case Ti30xKey.Toggle:
                TypeAfterAnswer(Symbol.Convert);
                break;
            case Ti30xKey.Negative:
                Type(Symbol.Answer);
                break;
            case Ti30xKey.Digit0:
                _resetChoice = 0;
                _mode = Mode.ResetMenu;
                break;
        }
    }

    private void PressInHistory(Ti30xKey key, bool isSecond)
    {
        switch (key)
        {
            case Ti30xKey.Up:
                _marked = Math.Min(_marked + 1, (2 * _history.Count) - 1);
                return;
            case Ti30xKey.Down:
                _marked--;
                _mode = _marked < 0 ? Mode.Home : Mode.History;
                return;
            case Ti30xKey.Enter when !isSecond:
                _mode = Mode.Home;
                Paste();
                return;
            case Ti30xKey.Clear:
                _mode = Mode.Home;
                return;
            case Ti30xKey.Mode when isSecond:
                _mode = Mode.Home;
                return;
        }

        // Any other key leaves the history and works as on the home screen (own choice).
        _mode = Mode.Home;
        PressAtHome(key, isSecond);
    }

    private void PressAtError(Ti30xKey key, bool isSecond)
    {
        if (key == Ti30xKey.Clear && !isSecond)
        {
            // The device puts the cursor at the end of the entry (D9).
            _mode = Mode.Home;
            _entry.MoveToEnd();
        }
        else if (key == Ti30xKey.Mode && isSecond)
        {
            _mode = Mode.Home;
            _entry.Clear();
        }
    }

    private void PressInResetMenu(Ti30xKey key, bool isSecond)
    {
        switch (key)
        {
            case Ti30xKey.Digit1:
                _mode = Mode.Home;
                break;
            case Ti30xKey.Digit2:
                Reset();
                break;
            case Ti30xKey.Up or Ti30xKey.Down:
                _resetChoice = 1 - _resetChoice;
                break;
            case Ti30xKey.Enter when !isSecond:
                if (_resetChoice == 1)
                {
                    Reset();
                }
                else
                {
                    _mode = Mode.Home;
                }

                break;
            case Ti30xKey.Clear:
            case Ti30xKey.Mode when isSecond:
                _mode = Mode.Home;
                break;
        }
    }

    /// <summary>2nd [reset] 2 clears pending operations, the history, and <c>ans</c> (p. 11).</summary>
    private void Reset()
    {
        _entry.Clear();
        _history.Clear();
        _shownFrom = 0;
        _answer = Value.Exact(Rational.Zero);
        _last = null;
        _mode = Mode.MemoryCleared;
    }

    private void Type(string text) => Refuse(_entry.Type(text));

    /// <summary>An operator at the start of an entry puts <c>ans</c> before it (p. 8).</summary>
    private void TypeAfterAnswer(string text)
    {
        PutAnswerFirst();
        Type(text);
    }

    private void PutAnswerFirst()
    {
        if (_entry.IsEmpty)
        {
            _entry.Type(Symbol.Answer);
        }
    }

    /// <summary>A refused key makes the cursor chequered (D14).</summary>
    private void Refuse(bool isDone) => _cursorFull |= !isDone;

    private void OpenHistory()
    {
        if (_history.Count > 0)
        {
            _mode = Mode.History;
            _marked = 0;
            _shownFrom = 0;
        }
    }

    private HistoryPair MarkedPair => _history[_history.Count - 1 - (_marked / 2)];

    private bool IsEntryMarked => _marked % 2 == 1;

    /// <summary>enter in the history pastes the marked entry or result at the cursor.</summary>
    private void Paste()
    {
        var pair = MarkedPair;
        var content = IsEntryMarked ? pair.Entry : ResultAsEntry(pair.Result);
        try
        {
            Refuse(_entry.Paste(content));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>A result is pasted as it is shown (own choice): a fraction, a root, or π as in the entry.</summary>
    private static Row ResultAsEntry(Ti30xResult result) => result.Shown.Clone();

    /// <summary>
    /// The multi-tap of π e i: the key again puts the next constant in the place of the one just typed, π → e → i → π
    /// (p. 6, 20, 29, D25).
    /// </summary>
    private void TapConstant()
    {
        if (_entry.Before is not Symbol { Text: Symbol.Pi or Symbol.Euler or Symbol.Imaginary } typed)
        {
            PressAtHome(Ti30xKey.Pi, isSecond: false);
            return;
        }

        _entry.ReplaceBefore(typed.Text switch
        {
            Symbol.Pi => Symbol.Euler,
            Symbol.Euler => Symbol.Imaginary,
            _ => Symbol.Pi,
        });
        _multiTap = true;
    }

    /// <summary>
    /// ◂▸≈ on an empty line: a new line with the last result as it is shown and ◂▸, and its other form as the result,
    /// which becomes <c>ans</c> (p. 8, D18, D19). Before the first result and after <c>i</c> it does nothing (own choice).
    /// </summary>
    private void ToggleLast()
    {
        if (_last is not { CanToggle: true } last)
        {
            return;
        }

        try
        {
            var toggled = Ti30xResult.Toggle(last);
            var entry = last.Shown.Clone();
            entry.Add(new Symbol(Symbol.Toggle));
            AddToHistory(new HistoryPair(entry, toggled));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    private void AddToHistory(HistoryPair pair)
    {
        _history.Add(pair);
        if (_history.Count > HistoryLength)
        {
            _history.RemoveAt(0);
            _shownFrom = Math.Max(0, _shownFrom - 1);
        }

        _answer = pair.Result.Answer;
        _last = pair.Result.CanToggle ? pair.Result : null;
    }

    /// <summary>enter evaluates the entry; on an empty line, the last entry again (p. 18).</summary>
    private void Evaluate()
    {
        if (_entry.IsEmpty)
        {
            if (_history.Count == 0)
            {
                return;
            }

            _entry.Set(_history[^1].Entry.Clone());
        }

        try
        {
            var result = Evaluator.Evaluate(_entry.Top, _answer);
            AddToHistory(new HistoryPair(WithParentheses(_entry.Top.Clone()), result));
            _entry.Clear();
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    private void ShowError(Ti30xError error)
    {
        _error = error;
        _mode = Mode.Error;
    }

    /// <summary>
    /// After enter, a mixed number after something else stands in parentheses (p. 16); not one at the start (p. 5) or
    /// before ▸f◂▸d (p. 16). The rule is an own choice.
    /// </summary>
    private static Row WithParentheses(Row row)
    {
        for (var i = 0; i < row.Count; i++)
        {
            if (row[i] is Template template)
            {
                foreach (var field in template.Fields)
                {
                    WithParentheses(field);
                }
            }

            // A mixed number that already stands in parentheses, after a repeat or a paste, gets no further pair.
            var isEnclosed = i > 0 && i + 1 < row.Count
                && row[i - 1] is Symbol { Text: Symbol.Open } && row[i + 1] is Symbol { Text: Symbol.Close };
            if (row[i] is MixedTemplate && i > 0 && !isEnclosed)
            {
                row.Insert(i, new Symbol(Symbol.Open));
                row.Insert(i + 2, new Symbol(Symbol.Close));
                i += 2;
            }
        }

        return row;
    }

    private Ti30xScreen BuildScreen()
    {
        var picture = new Picture(Ti30xScreen.Width, Ti30xScreen.Height);
        return _mode switch
        {
            Mode.Error => Screens.Error(picture, _error, _second),
            Mode.ResetMenu => Screens.ResetMenu(picture, _resetChoice, _second),
            Mode.MemoryCleared => Screens.MemoryCleared(picture),
            _ => Screens.Home(
                picture, _history.Skip(_shownFrom).ToList(), _shownFrom > 0, _entry,
                _mode == Mode.History ? (_history.Count - 1 - _shownFrom - (_marked / 2), IsEntryMarked) : null,
                _second, _cursorFull, _multiTap),
        };
    }
}

/// <summary>An evaluated entry, with the parentheses that enter added, and its result.</summary>
internal sealed record HistoryPair(Row Entry, Ti30xResult Result);
