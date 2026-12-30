using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The TI-30X Plus MathPrint after its guidebook and the readings of the device (ti30x-behaviour.md), as far as the
/// stories 1, 2, and 9 to 15 of its epic go: the entry in MathPrint and in Classic, the order of operations, the history,
/// fractions, powers, and roots, exact roots and multiples of π, the toggle ◂▸≈, the eight variables with sto→, RECALL VAR, and CLEAR VAR,
/// the MODE menu with the angle unit, SCI, ENG, FIX, and CLASSIC, the trigonometric and hyperbolic functions with the
/// tabs DMS and R◂▸P of the menu math, logarithms and powers of e and 10, the tabs MATH and NUM, and factorials, combinations,
/// permutations, and random numbers. The keys of later stories do nothing. It has no clock, no random source, and no state
/// outside itself (INV-3).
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
    private int _clearChoice;
    private int _randomChoice;

    private ModeSettings _settings;

    /// <summary>The chosen row of the MODE menu, over both pages, and the chosen item in it.</summary>
    private int _modeRow;
    private int _modeItem;

    private ListChoice _recallChoice;

    /// <summary>The open tab of the menu math, and the chosen item in it.</summary>
    private int _mathTab;
    private ListChoice _mathChoice;

    /// <summary>The results that the eight variables keep, in the order of <see cref="Symbol.Variables"/>.</summary>
    private readonly Ti30xResult[] _variables = new Ti30xResult[Symbol.Variables.Length];

    /// <summary>The first pair of the history that the screen shows; clear on an empty line hides the older ones.</summary>
    private int _shownFrom;

    private Value _answer = Value.Exact(Rational.Zero);

    /// <summary>The last result as it is shown, for ◂▸≈; null before the first one and after <c>i</c>.</summary>
    private Ti30xResult? _last;

    /// <summary>The key of the multi-tap that lasts, see <see cref="Cycle"/>: its next press changes what it has just typed.</summary>
    private Ti30xKey? _multiTap;

    /// <summary>The random numbers; a reset leaves them alone (own choice).</summary>
    private readonly RandomSequence _random;

    /// <param name="randomStart">
    /// The start of the random numbers, 0 or more. Without it, they are the same for each new calculator, as after 0→rand.
    /// </param>
    public Ti30xCalculator(long randomStart = 0)
    {
        _random = new RandomSequence(randomStart);
        ClearVariables();
        Screen = BuildScreen();
    }

    private enum Mode
    {
        Home,
        History,
        Error,
        ResetMenu,
        MemoryCleared,
        RecallMenu,
        ClearVarMenu,
        ModeMenu,
        MathMenu,
        RandomMenu,
    }

    public Ti30xScreen Screen { get; private set; }

    public void Press(Ti30xKey key)
    {
        _cursorFull = false;
        var isSecond = _second;
        _second = false;

        // Any key ends the multi-tap; the key that started it goes on with it.
        var tapping = _multiTap;
        _multiTap = null;
        if (key == Ti30xKey.Second && _mode != Mode.MemoryCleared)
        {
            // 2nd pressed again takes 2nd back (p. 2).
            _second = !isSecond;
        }
        else
        {
            switch (_mode)
            {
                case Mode.Home when tapping is not null && !isSecond && key == Ti30xKey.Right:
                    // ▶ only ends the multi-tap and keeps the symbol (p. 6, 12, D25, D27).
                    break;
                case Mode.Home when tapping == key && !isSecond:
                    Tap(key);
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
                case Mode.RecallMenu:
                    PressInRecallMenu(key, isSecond);
                    break;
                case Mode.ClearVarMenu:
                    PressInClearVarMenu(key, isSecond);
                    break;
                case Mode.ModeMenu:
                    PressInModeMenu(key, isSecond);
                    break;
                case Mode.MathMenu:
                    PressInMathMenu(key, isSecond);
                    break;
                case Mode.RandomMenu:
                    PressInRandomMenu(key, isSecond);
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
            case Ti30xKey.Power when _settings.IsClassic:
                TypeAfterAnswer(Symbol.Power);
                break;
            case Ti30xKey.Power:
                PutAnswerFirst();
                Refuse(_entry.InsertPower());
                break;
            case Ti30xKey.Fraction when _settings.IsClassic:
                TypeAfterAnswer(Symbol.FractionSlash);
                break;
            case Ti30xKey.Fraction:
                Refuse(_entry.InsertFraction());
                break;
            case Ti30xKey.Pi or Ti30xKey.Variable or Ti30xKey.Sine or Ti30xKey.Cosine or Ti30xKey.Tangent
                or Ti30xKey.Logarithm or Ti30xKey.PowerOfE:
                // After a result, x starts a new entry without ans (D27), and so do the others.
                Refuse(_entry.Put(Cycle(key)[0]));
                _multiTap = _cursorFull ? null : key;
                break;
            case Ti30xKey.Probability:
                // On an empty line, ans stands before !, nCr, and nPr (own choice).
                PutAnswerFirst();
                Refuse(_entry.Put(Cycle(key)[0]));
                _multiTap = _cursorFull ? null : key;
                break;
            case Ti30xKey.Math:
                // The menu opens on MATH (p. 23); insert stays on (own choice).
                (_mathTab, _mathChoice) = (0, default);
                _mode = Mode.MathMenu;
                break;
            case Ti30xKey.Store:
                // In a field of a template, sto→ types nothing (D30b); on an empty line it puts ans first (p. 13).
                if (_entry.Row.Owner is null)
                {
                    TypeAfterAnswer(Symbol.Store);
                }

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
            case Ti30xKey.Mode:
                // The menu opens on DEGREE (p. 28).
                _entry.IsInserting = false;
                (_modeRow, _modeItem) = (0, 0);
                _mode = Mode.ModeMenu;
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
            case Ti30xKey.Power when _settings.IsClassic:
                TypeAfterAnswer(Symbol.Root);
                break;
            case Ti30xKey.Power:
                Refuse(_entry.InsertRoot());
                break;
            case Ti30xKey.Fraction when _settings.IsClassic:
                TypeAfterAnswer(Symbol.Reciprocal);
                break;
            case Ti30xKey.Fraction:
                PutAnswerFirst();
                Refuse(_entry.InsertReciprocal());
                break;
            case Ti30xKey.Square when _settings.IsClassic:
                Type(Symbol.SquareRoot);
                break;
            case Ti30xKey.Square:
                Refuse(_entry.InsertSquareRoot());
                break;
            case Ti30xKey.Digit7 when _settings.IsClassic:
                Type(Symbol.MixedSpace);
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
            case Ti30xKey.DecimalPoint:
                Type(Symbol.Comma);
                break;
            case Ti30xKey.Digit0:
                _resetChoice = 0;
                _mode = Mode.ResetMenu;
                break;
            case Ti30xKey.Store:
                _entry.IsInserting = false;
                _recallChoice = default;
                _mode = Mode.RecallMenu;
                break;
            case Ti30xKey.Variable:
                _entry.IsInserting = false;
                _clearChoice = 0;
                _mode = Mode.ClearVarMenu;
                break;
            case Ti30xKey.Probability:
                // Insert stays on, as for the menu math (own choice).
                _randomChoice = 0;
                _mode = Mode.RandomMenu;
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

    /// <summary>
    /// RECALL VAR: ▲ and ▼ choose an item and scroll the three shown; enter, or the number of an item at once, pastes
    /// its value (p. 12, D29). ◀ and ▶ do nothing (D32); clear and 2nd [quit] go back to the home screen as it was (D29,
    /// D32). Other keys do nothing (own choice).
    /// </summary>
    private void PressInRecallMenu(Ti30xKey key, bool isSecond)
    {
        switch (key)
        {
            case Ti30xKey.Up:
                _recallChoice = _recallChoice.Up();
                break;
            case Ti30xKey.Down:
                _recallChoice = _recallChoice.Down(_variables.Length);
                break;
            case Ti30xKey.Enter when !isSecond:
                Recall(_recallChoice.Item);
                break;
            case Ti30xKey.Clear:
            case Ti30xKey.Mode when isSecond:
                _mode = Mode.Home;
                break;
            case var _ when !isSecond && ItemNumber(key) is { } number && number <= _variables.Length:
                Recall(number - 1);
                break;
        }
    }

    /// <summary>The number that a digit key gives in a menu, from 1 on.</summary>
    private static int? ItemNumber(Ti30xKey key) => key switch
    {
        >= Ti30xKey.Digit7 and <= Ti30xKey.Digit9 => key - Ti30xKey.Digit7 + 7,
        >= Ti30xKey.Digit4 and <= Ti30xKey.Digit6 => key - Ti30xKey.Digit4 + 4,
        >= Ti30xKey.Digit1 and <= Ti30xKey.Digit3 => key - Ti30xKey.Digit1 + 1,
        _ => null,
    };

    /// <summary>
    /// Pastes the value of a variable at the cursor of the entry as it was: an exact one as it is shown (D28), a decimal
    /// one as NORMAL and FLOAT show it, in every mode (p. 13).
    /// </summary>
    private void Recall(int variable)
    {
        _mode = Mode.Home;
        try
        {
            Refuse(_entry.Paste(ForPaste(_variables[variable].Shown)));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// CLEAR VAR, like the menu RESET: 1 sets the eight variables to 0, 2 leaves them (p. 12); both go back to the home
    /// screen with the entry, and <c>ans</c> stays (D31).
    /// </summary>
    private void PressInClearVarMenu(Ti30xKey key, bool isSecond)
    {
        switch (key)
        {
            case Ti30xKey.Digit1:
                ClearVariables();
                _mode = Mode.Home;
                break;
            case Ti30xKey.Digit2:
                _mode = Mode.Home;
                break;
            case Ti30xKey.Up or Ti30xKey.Down:
                _clearChoice = 1 - _clearChoice;
                break;
            case Ti30xKey.Enter when !isSecond:
                if (_clearChoice == 0)
                {
                    ClearVariables();
                }

                _mode = Mode.Home;
                break;
            case Ti30xKey.Clear:
            case Ti30xKey.Mode when isSecond:
                _mode = Mode.Home;
                break;
        }
    }

    /// <summary>
    /// RANDOM: ▲ and ▼ choose as in the menu RESET; enter, or the number of an item at once (p. 43), types rand or
    /// randint( at the cursor. clear and 2nd [quit] go back to the entry as it was; everything else, also after 2nd, does
    /// nothing (own choice).
    /// </summary>
    private void PressInRandomMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            if (key == Ti30xKey.Mode)
            {
                _mode = Mode.Home;
            }

            return;
        }

        switch (key)
        {
            case Ti30xKey.Digit1:
                TypeItem(0);
                break;
            case Ti30xKey.Digit2:
                TypeItem(1);
                break;
            case Ti30xKey.Up or Ti30xKey.Down:
                _randomChoice = 1 - _randomChoice;
                break;
            case Ti30xKey.Enter:
                TypeItem(_randomChoice);
                break;
            case Ti30xKey.Clear:
                _mode = Mode.Home;
                break;
        }

        void TypeItem(int item)
        {
            _mode = Mode.Home;
            Type(item == 0 ? Symbol.Random : Symbol.RandomInteger);
        }
    }

    /// <summary>
    /// MODE: the arrow keys choose an item, ▼ and ▲ the first one of the next row, also across the pages; enter sets it,
    /// and the menu stays open (p. 4, 28). An item that is not built yet leaves the settings as they are. clear and 2nd
    /// [quit] go back to the home screen with the entry; everything else, also after 2nd, does nothing (own choice).
    /// </summary>
    private void PressInModeMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            if (key == Ti30xKey.Mode)
            {
                _mode = Mode.Home;
            }

            return;
        }

        switch (key)
        {
            case Ti30xKey.Up when _modeRow > 0:
                (_modeRow, _modeItem) = (_modeRow - 1, 0);
                break;
            case Ti30xKey.Down when _modeRow < ModeMenu.Rows.Length - 1:
                (_modeRow, _modeItem) = (_modeRow + 1, 0);
                break;
            case Ti30xKey.Left when _modeItem > 0:
                _modeItem--;
                break;
            case Ti30xKey.Right when _modeItem < ModeMenu.Rows[_modeRow].Length - 1:
                _modeItem++;
                break;
            case Ti30xKey.Enter:
                var wasClassic = _settings.IsClassic;
                _settings = ModeMenu.Rows[_modeRow][_modeItem].Set?.Invoke(_settings) ?? _settings;
                if (_settings.IsClassic && !wasClassic)
                {
                    // The unfinished entry too stands in one line then, with the cursor at its end (own choice).
                    _entry.Set(ClassicForm.Of(_entry.Top));
                }

                break;
            case Ti30xKey.Clear:
                _mode = Mode.Home;
                break;
        }
    }

    /// <summary>
    /// The menu math: ▶ and ◀ change the tab, round the ends (p. 23, 26), with its first item chosen; ▲ and ▼ choose an
    /// item as in RECALL VAR; enter, or the number of an item at once, types it (p. 23, 25). clear and 2nd [quit] go back
    /// to the entry as it was; everything else, also after 2nd, does nothing (own choice).
    /// </summary>
    private void PressInMathMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            if (key == Ti30xKey.Mode)
            {
                _mode = Mode.Home;
            }

            return;
        }

        var tabs = MathMenu.Tabs.Length;
        var items = MathMenu.Tabs[_mathTab].Items;
        switch (key)
        {
            case Ti30xKey.Right:
                (_mathTab, _mathChoice) = ((_mathTab + 1) % tabs, default);
                break;
            case Ti30xKey.Left:
                (_mathTab, _mathChoice) = ((_mathTab + tabs - 1) % tabs, default);
                break;
            case Ti30xKey.Up:
                _mathChoice = _mathChoice.Up();
                break;
            case Ti30xKey.Down:
                _mathChoice = _mathChoice.Down(items.Length);
                break;
            case Ti30xKey.Enter:
                TypeItem(items[_mathChoice.Item]);
                break;
            case Ti30xKey.Clear:
                _mode = Mode.Home;
                break;
            case var _ when ItemNumber(key) is { } number && number <= items.Length:
                TypeItem(items[number - 1]);
                break;
        }
    }

    /// <summary>Types an item of the menu math at the cursor: abs, sum, and prod as templates in MATHPRINT (p. 21, 22).</summary>
    private void TypeItem(MathItem item)
    {
        _mode = Mode.Home;
        if (item.CreateTemplate is { } create && !_settings.IsClassic)
        {
            Refuse(_entry.Put(create()));
        }
        else if (item.FollowsAnswer)
        {
            TypeAfterAnswer(item.Text);
        }
        else
        {
            Type(item.Text);
        }
    }

    /// <summary>Each variable is 0 at the start, after CLEAR VAR, and after a reset (p. 6, 11, 12).</summary>
    private void ClearVariables()
    {
        for (var i = 0; i < _variables.Length; i++)
        {
            _variables[i] = Ti30xResult.Choose(Value.Exact(Rational.Zero), mayBeFraction: true, converts: false);
        }
    }

    private Value ValueOf(char variable) => _variables[Symbol.Variables.IndexOf(variable, StringComparison.Ordinal)].Answer;

    /// <summary>
    /// 2nd [reset] 2 sets the default modes and clears the variables, pending operations, the history, and <c>ans</c>
    /// (p. 11).
    /// </summary>
    private void Reset()
    {
        ClearVariables();
        _settings = default;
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

        // A result is pasted as it is shown (own choice): a fraction, a root, or π as in the entry.
        var content = IsEntryMarked ? pair.Entry : pair.Result.Shown;
        try
        {
            Refuse(_entry.Paste(ForPaste(content)));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// In CLASSIC, everything comes into the entry in one line, with parentheses where the items beside the cursor would
    /// change its value; in MATHPRINT, a line of Classic stays as it is (own choice).
    /// </summary>
    private Row ForPaste(Row content) => _settings.IsClassic ? ClassicForm.Of(content, _entry.Row, _entry.Place) : content;

    /// <summary>
    /// The steps of a multi-tap key in their order; the first one follows the last one: π, e, i (p. 6, 20, 29, D25), x to
    /// d (p. 6, 12, D27), a function with its inverse and their hyperbolic forms (p. 6, 26, 28), ln, log, and logBASE,
    /// the powers of e and 10 (p. 6, 29), and !, nCr, and nPr (p. 6, 42). logBASE and the powers are templates in MATHPRINT and functions in CLASSIC.
    /// </summary>
    private ImmutableArray<Item> Cycle(Ti30xKey key) => key switch
    {
        Ti30xKey.Pi => Symbols(Symbol.Pi, Symbol.Euler, Symbol.Imaginary),
        Ti30xKey.Variable => Symbols([.. Symbol.Variables.Select(name => $"{name}")]),
        Ti30xKey.Sine => Symbols("sin(", "sin⁻¹(", "sinh(", "sinh⁻¹("),
        Ti30xKey.Cosine => Symbols("cos(", "cos⁻¹(", "cosh(", "cosh⁻¹("),
        Ti30xKey.Tangent => Symbols("tan(", "tan⁻¹(", "tanh(", "tanh⁻¹("),
        Ti30xKey.Logarithm when _settings.IsClassic =>
            Symbols(Symbol.NaturalLogarithm, Symbol.CommonLogarithm, Symbol.LogarithmToBase),
        Ti30xKey.Logarithm =>
            [.. Symbols(Symbol.NaturalLogarithm, Symbol.CommonLogarithm), new LogarithmTemplate(new Row(), new Row())],
        Ti30xKey.PowerOfE when _settings.IsClassic => Symbols(Symbol.PowerOfE, Symbol.PowerOfTen),
        Ti30xKey.PowerOfE => [new ExponentialTemplate(isTen: false, new Row()), new ExponentialTemplate(isTen: true, new Row())],
        Ti30xKey.Probability => Symbols(Symbol.Factorial, Symbol.Combinations, Symbol.Permutations),
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    private static ImmutableArray<Item> Symbols(params string[] texts) => [.. texts.Select(text => new Symbol(text))];

    /// <summary>
    /// The multi-tap: the key again puts the next step of its cycle in the place of the one just typed. A template that is
    /// refused leaves it there and ends the multi-tap (own choice).
    /// </summary>
    private void Tap(Ti30xKey key)
    {
        var cycle = Cycle(key);
        var typed = _entry.JustTyped?.ToText();
        for (var i = 0; i < cycle.Length; i++)
        {
            if (cycle[i].ToText() == typed)
            {
                Refuse(_entry.ReplaceJustTyped(cycle[(i + 1) % cycle.Length]));
                _multiTap = _cursorFull ? null : key;
                return;
            }
        }

        PressAtHome(key, isSecond: false);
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
            var entry = InSetFormat(last.Shown);
            entry.Add(new Symbol(Symbol.Toggle));
            AddToHistory(entry, toggled);
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// Only here a result takes the form of the modes, so that earlier lines keep theirs (p. 18). <c>ans</c> and the
    /// variables keep the full value (p. 4).
    /// </summary>
    private void AddToHistory(Row entry, Ti30xResult result)
    {
        result = result.In(_settings.Format);
        result = result with { Shown = InSetFormat(result.Shown) };
        _history.Add(new HistoryPair(entry, result, _settings.IsClassic));
        if (_history.Count > HistoryLength)
        {
            _history.RemoveAt(0);
            _shownFrom = Math.Max(0, _shownFrom - 1);
        }

        _answer = result.Answer;
        _last = result.CanToggle ? result : null;
    }

    /// <summary>A copy of the row, in one line if CLASSIC is set.</summary>
    private Row InSetFormat(Row row) => _settings.IsClassic ? ClassicForm.Of(row) : row.Clone();

    /// <summary>enter evaluates the entry; on an empty line, the last entry again (p. 18).</summary>
    private void Evaluate()
    {
        if (_entry.IsEmpty)
        {
            if (_history.Count == 0)
            {
                return;
            }

            _entry.Set(InSetFormat(_history[^1].Entry));
        }

        try
        {
            var (result, store) = Evaluator.Evaluate(
                _entry.Top, _answer, ValueOf, _settings.Angle, _random, isAnswerMixed: _last is { IsMixed: true });

            // →v stores the result into v, and the line shows it as its result (p. 12); →rand starts the random numbers
            // there (p. 43), or gives Domain before anything has changed.
            if (store is { Text: Symbol.Random })
            {
                _random.Restart(NumberFunctions.Natural(result.Answer));
            }
            else if (store is { } variable)
            {
                _variables[Symbol.Variables.IndexOf(variable.Text, StringComparison.Ordinal)] = result;
            }

            AddToHistory(WithParentheses(_entry.Top.Clone()), result);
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

            // A mixed number that already stands in parentheses, after a repeat or a paste, gets no further pair, nor
            // does one that is a whole argument of a function, also if enter closes it (own choice).
            var startsArgument = i > 0 && row[i - 1] is Symbol { Text: Symbol.Comma } or Symbol { IsFunction: true };
            var isEnclosed = i + 1 == row.Count
                ? startsArgument
                : (startsArgument || (i > 0 && row[i - 1] is Symbol { Text: Symbol.Open }))
                    && row[i + 1] is Symbol { Text: Symbol.Close or Symbol.Comma };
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
        var screen = _mode switch
        {
            Mode.Error => Screens.Error(picture, _error, _second),
            Mode.ResetMenu => Screens.ResetMenu(picture, _resetChoice, _second),
            Mode.MemoryCleared => Screens.MemoryCleared(picture),
            Mode.RecallMenu => Screens.RecallMenu(
                picture, _variables.Select(result => result.In(_settings.Format)).ToList(), _recallChoice, _second),
            Mode.ClearVarMenu => Screens.Menu(picture, "CLEAR VAR", ["1:Yes", "2:No"], _clearChoice, _second),
            Mode.RandomMenu => Screens.Menu(
                picture, "RANDOM", [$"1:{Symbol.Random}", $"2:{Symbol.RandomInteger}"], _randomChoice, _second),
            Mode.MathMenu => Screens.MathMenu(picture, _mathTab, _mathChoice, _second),
            Mode.ModeMenu => Screens.Mode(picture, _settings, _modeRow, _modeItem, _second),
            _ => Screens.Home(
                picture, _history.Skip(_shownFrom).ToList(), _shownFrom > 0, _entry,
                _mode == Mode.History ? (_history.Count - 1 - _shownFrom - (_marked / 2), IsEntryMarked) : null,
                _second, _cursorFull, _multiTap is not null, _settings.IsClassic),
        };

        // Every screen shows the modes (p. 2, 24).
        return screen with
        {
            Angle = _settings.Angle,
            Notation = _settings.Format.Notation,
            Fix = _settings.Format.Decimals is not null,
        };
    }
}

/// <summary>An evaluated entry, with the parentheses that enter added, and its result, both in the form they were shown in.</summary>
/// <param name="IsClassic">CLASSIC was set, so the line keeps 16 rows.</param>
internal sealed record HistoryPair(Row Entry, Ti30xResult Result, bool IsClassic);
