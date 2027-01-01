using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The TI-30X Plus MathPrint after its guidebook and the readings of the device (ti30x-behaviour.md), as far as the
/// stories 1 to 6 and 9 to 24 of its epic go: the entry in MathPrint and in Classic, the order of operations, the history,
/// fractions, powers, and roots, exact roots and multiples of π, the toggle ◂▸≈, the eight variables with sto→, RECALL VAR, and CLEAR VAR,
/// the MODE menu with the angle unit, SCI, ENG, FIX, and CLASSIC, the trigonometric and hyperbolic functions with the
/// tabs DMS and R◂▸P of the menu math, logarithms and powers of e and 10, the tabs MATH and NUM, and factorials, combinations,
/// permutations, random numbers, the data editor with its three lists, their formulas, and their sorts, sequences, and sums, the statistics of one or two of them, nine regressions, the distributions, the functions f(x) and g(x) with their table, the stored operation, 20 physical constants, the conversions of units, the evaluation of an expression for asked values, complex numbers, the number bases with the operators of LOGIC, and off and on with the kept state. It has no clock, no random source, and no state outside itself (INV-3).
/// </summary>
public sealed class Ti30xCalculator
{
    /// <summary>The history holds 37 entries (D4; decision of 2026-12-29: whatever their length).</summary>
    public const int HistoryLength = 37;

    private readonly Entry _homeEntry = new();

    /// <summary>The edit line of the data editor; the entry of the home screen waits meanwhile (own choice).</summary>
    private readonly Entry _editLine = new();
    private readonly List<HistoryPair> _history = [];
    private Mode _mode = Mode.Home;
    private bool _second;
    private bool _cursorFull;

    /// <summary>Off: only on works (Own choices of story 6).</summary>
    private bool _isOff;
    private Ti30xError _error;
    private int _marked;
    private int _resetChoice;
    private int _clearChoice;
    private int _randomChoice;
    private ListChoice _complexChoice;

    private ModeSettings _settings;

    /// <summary>The chosen row of the MODE menu, over both pages, and the chosen item in it.</summary>
    private int _modeRow;
    private int _modeItem;

    private ListChoice _recallChoice;

    /// <summary>The open tab of the menu math, and the chosen item in it.</summary>
    private int _mathTab;
    private ListChoice _mathChoice;

    /// <summary>The open tab of the menu of the number bases, and the chosen item in it.</summary>
    private int _baseTab;
    private ListChoice _baseChoice;

    /// <summary>The open tab of the menu of the constants, and the chosen item in it.</summary>
    private int _constantTab;
    private ListChoice _constantChoice;

    /// <summary>The chosen item of CONVERSIONS, whose page is open in <see cref="Mode.Conversions"/>, and the chosen conversion of this page.</summary>
    private ListChoice _pageChoice;
    private ConversionChoice _conversionChoice;

    /// <summary>The results that the eight variables keep, in the order of <see cref="Symbol.Variables"/>.</summary>
    private readonly Ti30xResult[] _variables = new Ti30xResult[Symbol.Variables.Length];

    private readonly DataEditor _data;

    /// <summary>What is open in place of the home screen: menus and errors go back to it, and keys type into the edit line.</summary>
    private Opened _opened;

    /// <summary>What is being typed in the edit line, which may be empty.</summary>
    private Typed _typed;

    /// <summary>The value that enter opened in the edit line, as text; null for a new one.</summary>
    private string? _openedText;

    /// <summary>The open tab of the menu of the data editor, and the chosen item in it.</summary>
    private int _dataTab;
    private ListChoice _dataChoice;

    /// <summary>
    /// The open pages: those of OPS over the data editor, or those of DISTR and TABLE SETUP over the home screen; null without
    /// any. What closes the editor closes them too.
    /// </summary>
    private SetupPages? _pages;

    /// <summary>The chosen item of the menu FUNCTION TABLE.</summary>
    private ListChoice _tableChoice;

    /// <summary>The texts of f(x) and g(x), and the one whose page is open, counted from 0.</summary>
    private readonly Functions _functions = new();
    private int _function;

    /// <summary>TABLE SETUP, which keeps what was set (p. 51).</summary>
    private TableSetup _tableSetup = new();

    /// <summary>The table while it is open.</summary>
    private FunctionTable? _table;

    /// <summary>The text of 2nd [set op], as it was typed; empty without one.</summary>
    private Row _operation = new();

    /// <summary>The operation was stored after 2nd [op] gave its last result, so that the counter starts again (own choice).</summary>
    private bool _isOperationNew;

    /// <summary>The text of 2nd [expr-eval] that enter confirmed last; empty without one (own choice of story 23).</summary>
    private Row _expression = new();

    /// <summary>The variables that <see cref="_expression"/> asks for, in the order of <see cref="Symbol.Variables"/>.</summary>
    private string _askedNames = "";

    /// <summary>The variable of <see cref="_askedNames"/> that is asked for, counted from 0; null while the page <c>Expr=</c> is shown.</summary>
    private int? _asked;

    /// <summary>The value as the question offered it, which enter keeps unchanged.</summary>
    private string? _offeredText;

    /// <summary>The entry of the home screen that 2nd [expr-eval] took; 2nd [quit] gives it back (own choice of story 23).</summary>
    private Row? _takenEntry;

    /// <summary>The chosen item of the menu NAMES.</summary>
    private ListChoice _nameChoice;

    /// <summary>The open tab of the menu of the statistics, and the chosen item in it.</summary>
    private int _statTab;
    private ListChoice _statChoice;

    private StatSetup _statSetup = new(hasTwoVariables: false);

    /// <summary>The last statistics with their title, which StatVars shows and the names in an entry stand for; null before the first ones.</summary>
    private (string Title, Statistics Values)? _statistics;

    /// <summary>The chosen value in StatVars.</summary>
    private ListChoice _statValue;

    /// <summary>The error comes from the statistics and not from the entry, which stays as it was (own choice Errors).</summary>
    private bool _isStatError;

    /// <summary>The first pair of the history that the screen shows; clear on an empty line hides the older ones.</summary>
    private int _shownFrom;

    private Value _answer = Value.Exact(Rational.Zero);

    /// <summary><c>ans</c> as the last result showed it, for the line of 2nd [op].</summary>
    private Row _shownAnswer = Ti30xResult.DigitRow("0");

    /// <summary>The last result as it is shown, for ◂▸≈; null before the first one and after <c>i</c>.</summary>
    private Ti30xResult? _last;

    /// <summary>The key of the multi-tap that lasts, see <see cref="Cycle"/>: its next press changes what it has just typed.</summary>
    private Ti30xKey? _multiTap;

    /// <summary>The random numbers; a reset leaves them alone (own choice).</summary>
    private readonly RandomSequence _random;

    /// <param name="randomStart">
    /// The start of the random numbers, 0 or more. Without it, they are the same for each new calculator, as after 0→rand.
    /// </param>
    /// <param name="keptText">
    /// An earlier <see cref="KeptText"/>: the calculator starts as after 2nd [off] and on. Without one, and with a damaged one, it
    /// starts as after a reset.
    /// </param>
    public Ti30xCalculator(long randomStart = 0, string? keptText = null)
    {
        var kept = KeptStateText.Read(keptText) ?? KeptState.New(randomStart);
        _random = new RandomSequence(kept.Random);
        _data = new DataEditor(CalculateList);
        Load(kept);
        Screen = BuildScreen();
    }

    private enum Mode
    {
        /// <summary>No menu and no error: the home screen, or what is open in its place.</summary>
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

        /// <summary>The menu of 2nd [complex] (p. 60).</summary>
        ComplexMenu,

        /// <summary>The menu of 2nd [base n] (p. 52).</summary>
        BaseMenu,
        DataMenu,
        NamesMenu,
        StatMenu,
        StatSetup,
        StatVars,
        TableMenu,
        ConstantsMenu,
        ConversionsMenu,

        /// <summary>A page of CONVERSIONS.</summary>
        Conversions,

        /// <summary>Operation set! until the next key (p. 65).</summary>
        OperationSet,
    }

    private enum Opened
    {
        /// <summary>The home screen, also below the pages of DISTR and TABLE SETUP.</summary>
        Home,
        Editor,

        /// <summary>The page of f(x) or g(x).</summary>
        Function,
        Table,

        /// <summary>The page of the stored operation.</summary>
        Operation,

        /// <summary>The page <c>Expr=</c> and its questions (p. 54).</summary>
        Expression,
    }

    private enum Typed
    {
        /// <summary>
        /// Nothing: a cell of the data editor or of the table is highlighted, the open page has no opened field, or the home screen is shown.
        /// </summary>
        Nothing,

        /// <summary>The highlighted cell of the data editor, or an x of the table.</summary>
        Cell,

        /// <summary>The formula of the highlighted column.</summary>
        Formula,

        /// <summary>The chosen field of a page; until then, the page keeps its text.</summary>
        Field,

        /// <summary>The text of f(x), g(x), or the stored operation, as long as its page is open.</summary>
        Text,
    }

    /// <summary>The edit line is in use: the data editor, a page, or the table is open. The entry of the home screen waits then.</summary>
    private bool UsesEditLine => _opened != Opened.Home || _pages is not null;

    /// <summary>The entry that keys type into: that of the home screen, or the edit line of the data editor and of the pages.</summary>
    private Entry Entry => UsesEditLine ? _editLine : _homeEntry;

    /// <summary>
    /// Keys type the symbols of Classic: CLASSIC is set, or they type into the edit line (own choice), but not on the page of a
    /// function (p. 50), of the stored operation, or of the expression evaluation.
    /// </summary>
    private bool TypesClassic => _settings.IsClassic || (UsesEditLine && _opened is not (Opened.Function or Opened.Operation or Opened.Expression));

    public Ti30xScreen Screen { get; private set; }

    /// <summary>
    /// What the calculator keeps after it is closed, as text. Of what is open, only the text of f(x), g(x), or a field of TABLE SETUP
    /// counts, as 2nd [off] leaves it.
    /// </summary>
    public string KeptText => KeptStateText.Write(new KeptState(
        _settings, [.. _variables], [.. _history],
        [.. _data.Lists.Select((list, i) => new KeptList([.. list], _data.FormulaOf(i)))],
        _statistics,
        [.. Enumerable.Range(0, Functions.Count).Select(i => _opened == Opened.Function && i == _function ? _editLine.Top : _functions[i])],
        _tableSetup.Keep(_pages == _tableSetup && _typed == Typed.Field ? _editLine.Top : null),
        _operation, _isOperationNew, _expression, _random.State));

    /// <summary>
    /// The calculator goes off by itself: whoever has a clock calls this three minutes after the last key (p. 1). on brings back the
    /// same screen; only 2nd and the multi-tap have ended.
    /// </summary>
    public void SwitchOff()
    {
        (_second, _multiTap, _cursorFull) = (false, null, false);
        _isOff = true;
        Screen = BuildScreen();
    }

    public void Press(Ti30xKey key)
    {
        if (_isOff)
        {
            if (key == Ti30xKey.On)
            {
                _isOff = false;
                Screen = BuildScreen();
            }

            return;
        }

        _cursorFull = false;
        var isSecond = _second;
        _second = false;

        // Any key ends the multi-tap; the key that started it goes on with it.
        var tapping = _multiTap;
        _multiTap = null;
        if (isSecond && key == Ti30xKey.On)
        {
            // 2nd [off] closes what is open, as 2nd [quit] does, and after on, the home screen is empty (own choice).
            CloseEditor();
            _mode = Mode.Home;
            _homeEntry.Clear();
            _shownFrom = _history.Count;
            SwitchOff();
            return;
        }

        if (_mode == Mode.OperationSet)
        {
            // Any key closes the message and works at once (p. 44, 65); enter and clear only close it (own choice).
            _mode = Mode.Home;
            if (key is Ti30xKey.Enter or Ti30xKey.Clear)
            {
                Screen = BuildScreen();
                return;
            }
        }

        if (key == Ti30xKey.Second && _mode != Mode.MemoryCleared)
        {
            // 2nd pressed again takes 2nd back (p. 2).
            _second = !isSecond;
        }
        else if (UsesEditLine && isSecond && key == Ti30xKey.Mode)
        {
            // 2nd [quit] goes to the home screen, also from a menu or an error of the data editor or a page (p. 6, 11, 46).
            CloseEditor();
            _mode = Mode.Home;
        }
        else
        {
            switch (_mode)
            {
                case Mode.Home or Mode.History when _settings.Base != NumberBase.Decimal && NeedsDecimal(key, isSecond):
                    Entry.IsInserting = false;
                    ShowError(Ti30xError.ChangeMode);
                    break;
                case Mode.Home when tapping is not null && !isSecond && key == Ti30xKey.Right:
                    // ▶ only ends the multi-tap and keeps the symbol (p. 6, 12, D25, D27).
                    break;
                case Mode.Home when tapping == key && !isSecond:
                    Tap(key);
                    break;
                case Mode.Home:
                    PressWithoutMenu(key, isSecond);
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
                case Mode.ComplexMenu:
                    PressInComplexMenu(key, isSecond);
                    break;
                case Mode.BaseMenu:
                    PressInBaseMenu(key, isSecond);
                    break;
                case Mode.DataMenu:
                    PressInDataMenu(key, isSecond);
                    break;
                case Mode.NamesMenu:
                    PressInNamesMenu(key, isSecond);
                    break;
                case Mode.StatMenu:
                    PressInStatMenu(key, isSecond);
                    break;
                case Mode.StatSetup:
                    PressInStatSetup(key, isSecond);
                    break;
                case Mode.StatVars:
                    PressInStatVars(key, isSecond);
                    break;
                case Mode.TableMenu:
                    PressInTableMenu(key, isSecond);
                    break;
                case Mode.ConstantsMenu:
                    PressInConstantsMenu(key, isSecond);
                    break;
                case Mode.ConversionsMenu:
                    PressInConversionsMenu(key, isSecond);
                    break;
                case Mode.Conversions:
                    PressInConversions(key, isSecond);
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

        if (UsesEditLine && _typed == Typed.Nothing && !_editLine.IsEmpty)
        {
            if (_pages is not null)
            {
                // What was typed takes the place of the text of the field (own choice).
                _typed = Typed.Field;
            }
            else if (_opened == Opened.Table)
            {
                _typed = Typed.Cell;
            }
            else
            {
                StartCell();
            }
        }

        Screen = BuildScreen();
    }

    /// <summary>expr-eval, table, convert, stat-reg/distr, or data, which work only in DEC (p. 62).</summary>
    private static bool NeedsDecimal(Ti30xKey key, bool isSecond) =>
        key is Ti30xKey.Table or Ti30xKey.Data || (isSecond && key == Ti30xKey.Digit8);

    /// <summary>
    /// Whatever typed something, also an item of a menu, starts to change the highlighted cell; in a list with a formula it
    /// types nothing (p. 46; own choice).
    /// </summary>
    private void StartCell()
    {
        if (_data.IsProtected)
        {
            _editLine.Clear();
            _multiTap = null;
        }
        else
        {
            _typed = Typed.Cell;
        }
    }

    private void PressWithoutMenu(Ti30xKey key, bool isSecond)
    {
        if (_pages is { } pages)
        {
            PressInPages(pages, key, isSecond);
        }
        else
        {
            switch (_opened, _typed)
            {
                case (Opened.Home, _):
                    PressAtHome(key, isSecond);
                    break;
                case (Opened.Function or Opened.Operation or Opened.Expression, _):
                    PressOnTextPage(key, isSecond);
                    break;
                case (Opened.Table, _) when _table is { } table:
                    PressInTable(table, key, isSecond);
                    break;
                case (_, Typed.Formula):
                    PressInFormula(key, isSecond);
                    break;
                case (_, Typed.Cell):
                    PressInEditLine(key, isSecond);
                    break;
                default:
                    PressOnCell(key, isSecond);
                    break;
            }
        }
    }

    /// <summary>What only the home screen does; the other keys work as in the edit line of the data editor.</summary>
    private void PressAtHome(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Toggle, false):
                if (Entry.IsEmpty)
                {
                    ToggleLast();
                }
                else
                {
                    Type(Symbol.Toggle);
                }

                break;
            case (Ti30xKey.Mode, false):
                OpenModeMenu();
                break;
            case (Ti30xKey.Enter, false):
                Entry.IsInserting = false;
                Evaluate();
                break;
            case (Ti30xKey.Clear, false):
                Entry.IsInserting = false;
                if (Entry.IsEmpty)
                {
                    // clear on an empty line clears the screen; the history stays (p. 12).
                    _shownFrom = _history.Count;
                }
                else
                {
                    Entry.Clear();
                }

                break;
            case (Ti30xKey.Up, false):
                Entry.IsInserting = false;
                if (!Entry.MoveUp())
                {
                    OpenHistory();
                }

                break;
            case (Ti30xKey.Down, false):
                Entry.IsInserting = false;
                Entry.MoveDown();
                break;
            case (Ti30xKey.Data, false):
                OpenEditor();
                break;
            case (Ti30xKey.Mode, true):
                // 2nd [quit] on the home screen leaves it as it is (own choice).
                Entry.IsInserting = false;
                break;
            case (Ti30xKey.Multiply, true):
                OpenOperation();
                break;
            case (Ti30xKey.CloseParenthesis, true):
                ApplyOperation();
                break;
            case (Ti30xKey.Table, true):
                OpenExpression(marked: null);
                break;
            case (Ti30xKey.Up, true):
                // 2nd ▲ goes to the history also from a denominator.
                Entry.IsInserting = false;
                OpenHistory();
                break;
            case (Ti30xKey.Down, true):
                Entry.IsInserting = false;
                Entry.MoveDown();
                break;
            default:
                PressForEntry(key, isSecond);
                break;
        }
    }

    /// <summary>The keys that type, that move the cursor within a line, or that open a menu to type from.</summary>
    private void PressForEntry(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            PressSecondForEntry(key);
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
            case Ti30xKey.Power when TypesClassic:
                TypeAfterAnswer(Symbol.Power);
                break;
            case Ti30xKey.Power:
                PutAnswerFirst();
                Refuse(Entry.InsertPower());
                break;
            case Ti30xKey.Fraction when TypesClassic:
                TypeAfterAnswer(Symbol.FractionSlash);
                break;
            case Ti30xKey.Fraction:
                Refuse(Entry.InsertFraction());
                break;
            case Ti30xKey.Pi or Ti30xKey.Variable or Ti30xKey.Sine or Ti30xKey.Cosine or Ti30xKey.Tangent
                or Ti30xKey.Logarithm or Ti30xKey.PowerOfE:
                // After a result, x starts a new entry without ans (D27), and so do the others.
                Refuse(Entry.Put(Cycle(key)[0]));
                _multiTap = _cursorFull ? null : key;
                break;
            case Ti30xKey.Probability:
                // On an empty line, ans stands before !, nCr, and nPr (own choice).
                PutAnswerFirst();
                Refuse(Entry.Put(Cycle(key)[0]));
                _multiTap = _cursorFull ? null : key;
                break;
            case Ti30xKey.Math:
                // The menu opens on MATH (p. 23); insert stays on (own choice).
                (_mathTab, _mathChoice) = (0, default);
                _mode = Mode.MathMenu;
                break;
            case Ti30xKey.Table:
                OpenTableMenu();
                break;
            case Ti30xKey.Store:
                // In a field of a template, sto→ types nothing (D30b); on an empty line it puts ans first (p. 13).
                if (Entry.Row.Owner is null)
                {
                    TypeAfterAnswer(Symbol.Store);
                }

                break;
            case Ti30xKey.Delete:
                Entry.Delete();
                break;
            case Ti30xKey.Left:
                Entry.IsInserting = false;
                Entry.MoveLeft();
                break;
            case Ti30xKey.Right:
                Entry.IsInserting = false;
                Entry.MoveRight();
                break;
        }
    }

    private void PressSecondForEntry(Ti30xKey key)
    {
        switch (key)
        {
            case Ti30xKey.Delete:
                Entry.IsInserting = true;
                break;
            case Ti30xKey.Left:
                Entry.IsInserting = false;
                Entry.MoveToStart();
                break;
            case Ti30xKey.Right:
                Entry.IsInserting = false;
                Entry.MoveToEnd();
                break;
            case Ti30xKey.Divide:
                TypeAfterAnswer(Symbol.Percent);
                break;
            case Ti30xKey.Power when TypesClassic:
                TypeAfterAnswer(Symbol.Root);
                break;
            case Ti30xKey.Power:
                Refuse(Entry.InsertRoot());
                break;
            case Ti30xKey.Fraction when TypesClassic:
                TypeAfterAnswer(Symbol.Reciprocal);
                break;
            case Ti30xKey.Fraction:
                PutAnswerFirst();
                Refuse(Entry.InsertReciprocal());
                break;
            case Ti30xKey.Square when TypesClassic:
                Type(Symbol.SquareRoot);
                break;
            case Ti30xKey.Square:
                Refuse(Entry.InsertSquareRoot());
                break;
            case Ti30xKey.Digit7 when TypesClassic:
                Type(Symbol.MixedSpace);
                break;
            case Ti30xKey.Digit7:
                Refuse(Entry.InsertMixed());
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
                Entry.IsInserting = false;
                _recallChoice = default;
                _mode = Mode.RecallMenu;
                break;
            case Ti30xKey.Variable:
                Entry.IsInserting = false;
                _clearChoice = 0;
                _mode = Mode.ClearVarMenu;
                break;
            case Ti30xKey.Probability:
                // Insert stays on, as for the menu math (own choice).
                _randomChoice = 0;
                _mode = Mode.RandomMenu;
                break;
            case Ti30xKey.Pi:
                // It opens where the menu math opens, and insert stays on (Own choices of story 5: Menu).
                _complexChoice = default;
                _mode = Mode.ComplexMenu;
                break;
            case Ti30xKey.Data:
                OpenStatMenu();
                break;
            case Ti30xKey.OpenParenthesis:
                // The menu opens on NAMES (p. 55); insert stays on, as for the menu math (own choice).
                (_constantTab, _constantChoice) = (0, default);
                _mode = Mode.ConstantsMenu;
                break;
            case Ti30xKey.Digit8:
                _pageChoice = default;
                _mode = Mode.ConversionsMenu;
                break;
            case Ti30xKey.Digit9:
                // It opens on CONVR (p. 52) where the menu math opens, and insert stays on (Own choices of story 24: Menu).
                (_baseTab, _baseChoice) = (0, default);
                _mode = Mode.BaseMenu;
                break;
            case var _ when ItemNumber(key) is >= 1 and <= 6 and var number:
                // A to F stand above 1 to 6 (D1).
                Type(Symbol.OfDigit((char)('A' + number - 1)).Text);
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
            case Ti30xKey.Table when isSecond:
                // The marked entry or result goes into Expr= (p. 54), as enter pastes it (own choice of story 23).
                var content = IsEntryMarked ? MarkedPair.Entry : MarkedPair.Result.Shown;
                _mode = Mode.Home;
                OpenExpression(content);
                return;
        }

        // Any other key leaves the history and works as on the home screen (own choice).
        _mode = Mode.Home;
        PressAtHome(key, isSecond);
    }

    private void PressAtError(Ti30xKey key, bool isSecond)
    {
        if (_isStatError)
        {
            if (isSecond ? key == Ti30xKey.Mode : key == Ti30xKey.Clear)
            {
                _mode = Mode.Home;
            }
        }
        else if (key == Ti30xKey.Clear && !isSecond)
        {
            // The device puts the cursor at the end of the entry (D9).
            _mode = Mode.Home;
            Entry.MoveToEnd();
        }
        else if (key == Ti30xKey.Mode && isSecond)
        {
            _mode = Mode.Home;
            Entry.Clear();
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
    /// one as NORMAL and FLOAT show it, in every mode (p. 13). In HEX, BIN, and OCT, a value that cannot be shown there is
    /// typed as the name of its variable, because its digits would be read in this base (Own choices of story 24).
    /// </summary>
    private void Recall(int variable)
    {
        _mode = Mode.Home;
        var value = _variables[variable];
        var inBase = InSetBase(value);
        if (inBase is null && _settings.Base != NumberBase.Decimal)
        {
            Type($"{Symbol.Variables[variable]}");
            return;
        }

        try
        {
            Refuse(Entry.Paste(ForPaste((inBase ?? value.In(_settings.Complex, _settings.Angle)).Shown)));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>A whole value within the range of the set base, with its sign; null for any other value and in DEC.</summary>
    private Ti30xResult? InSetBase(Ti30xResult variable) =>
        _settings.Base != NumberBase.Decimal && variable.Answer is { IsComplex: false, Form: null } value
        && value.Number.IsWhole && NumberBases.Holds(_settings.Base, value.Number.Numerator)
            ? Ti30xResult.InBase(value, _settings.Base)
            : null;

    /// <summary>
    /// CLEAR VAR, like the menu RESET: 1 sets the eight variables to 0, 2 leaves them (p. 12); both go back to the
    /// entry, and <c>ans</c> stays (D31).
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
    /// COMPLEX works as RANDOM, with its eight items three at a time as in RECALL VAR: enter, or the number of an item at
    /// once, types it at the cursor (Own choices of story 5: Menu).
    /// </summary>
    private void PressInComplexMenu(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond)
        {
            return;
        }

        switch (key)
        {
            case Ti30xKey.Up:
                _complexChoice = _complexChoice.Up();
                break;
            case Ti30xKey.Down:
                _complexChoice = _complexChoice.Down(ComplexMenu.Items.Length);
                break;
            case Ti30xKey.Enter:
                TypeItem(ComplexMenu.Items[_complexChoice.Item]);
                break;
            case var _ when ItemNumber(key) is { } number && number <= ComplexMenu.Items.Length:
                TypeItem(ComplexMenu.Items[number - 1]);
                break;
        }
    }

    /// <summary>
    /// MODE: the arrow keys choose an item, ▼ and ▲ the first one of the next row, also across the pages; enter sets it,
    /// and the menu stays open (p. 4, 28). clear and 2nd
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
                _settings = ModeMenu.Rows[_modeRow][_modeItem].Set(_settings);
                if (_settings.IsClassic && !wasClassic)
                {
                    // The unfinished entry too stands in one line then, with the cursor at its end (own choice).
                    Entry.Set(ClassicForm.Of(Entry.Top));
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

        if (key == Ti30xKey.Clear)
        {
            _mode = Mode.Home;
        }
        else if (ChooseInTabs(key, MathMenu.Titles, ref _mathTab, ref _mathChoice) is { } item)
        {
            TypeItem(MathMenu.Tabs[_mathTab].Items[item]);
        }
    }

    /// <summary>The menu of the number bases works as the menu math (Own choices of story 24: Menu).</summary>
    private void PressInBaseMenu(Ti30xKey key, bool isSecond)
    {
        if (!LeavesMenu(key, isSecond) && !isSecond && ChooseInTabs(key, BaseMenu.Titles, ref _baseTab, ref _baseChoice) is { } item)
        {
            TypeItem(BaseMenu.Tabs[_baseTab].Items[item]);
        }
    }

    /// <summary>
    /// The menu of the constants works as the menu math; both tabs type the sign of the chosen constant (p. 55; own choice).
    /// Where there is no room for it, Expression is too long is shown (p. 63).
    /// </summary>
    private void PressInConstantsMenu(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond
            || ChooseInTabs(key, Constants.Tabs, ref _constantTab, ref _constantChoice) is not { } item)
        {
            return;
        }

        _mode = Mode.Home;
        if (!Entry.Type(Symbol.OfConstant(Constants.All[item])))
        {
            ShowError(Ti30xError.ExpressionTooLong);
        }
    }

    /// <summary>
    /// CONVERSIONS works as RECALL VAR: enter, or the number of an item at once, opens its page (p. 56, 58, 59). Everything
    /// else, also after 2nd, does nothing (own choice).
    /// </summary>
    private void PressInConversionsMenu(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond)
        {
            return;
        }

        switch (key)
        {
            case Ti30xKey.Up:
                _pageChoice = _pageChoice.Up();
                break;
            case Ti30xKey.Down:
                _pageChoice = _pageChoice.Down(UnitConversions.Pages.Length);
                break;
            case Ti30xKey.Enter:
                Open(_pageChoice.Item);
                break;
            case var _ when ItemNumber(key) is { } number && number <= UnitConversions.Pages.Length:
                Open(number - 1);
                break;
        }

        void Open(int page)
        {
            _pageChoice = _pageChoice.MoveTo(page);
            _conversionChoice = default;
            _mode = Mode.Conversions;
        }
    }

    /// <summary>
    /// A page of CONVERSIONS: the arrow keys choose, and enter types the conversion at the cursor (p. 58, 59), on an empty
    /// line behind <c>ans</c>. ▲ in the first row goes back to CONVERSIONS; everything else does nothing (own choice).
    /// </summary>
    private void PressInConversions(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond)
        {
            return;
        }

        var page = UnitConversions.Pages[_pageChoice.Item];
        switch (key)
        {
            case Ti30xKey.Up when _conversionChoice.Row == 0:
                _mode = Mode.ConversionsMenu;
                break;
            case Ti30xKey.Up:
                _conversionChoice = _conversionChoice.Up();
                break;
            case Ti30xKey.Down:
                _conversionChoice = _conversionChoice.Down(page.Pairs.Length);
                break;
            case Ti30xKey.Left:
                _conversionChoice = _conversionChoice.Left();
                break;
            case Ti30xKey.Right:
                _conversionChoice = _conversionChoice.Right();
                break;
            case Ti30xKey.Enter:
                _mode = Mode.Home;
                TypeAfterAnswer(page[_conversionChoice.Row, _conversionChoice.Column].Text);
                break;
        }
    }

    /// <summary>▶, ◀, ▲, and ▼ in a menu with tabs.</summary>
    /// <param name="goesRound">▲ on the first item goes to the last one, and ▼ back, as in the menu of the statistics.</param>
    /// <returns>The item of the open tab that enter or its number takes, counted from 0; null if none.</returns>
    private static int? ChooseInTabs(
        Ti30xKey key, ImmutableArray<MenuTab> tabs, ref int tab, ref ListChoice choice, bool goesRound = false)
    {
        var count = tabs[tab].Labels.Length;
        switch (key)
        {
            case Ti30xKey.Right:
                (tab, choice) = ((tab + 1) % tabs.Length, default);
                return null;
            case Ti30xKey.Left:
                (tab, choice) = ((tab + tabs.Length - 1) % tabs.Length, default);
                return null;
            case Ti30xKey.Up:
                choice = goesRound ? choice.UpRound(count) : choice.Up();
                return null;
            case Ti30xKey.Down:
                choice = goesRound ? choice.DownRound(count) : choice.Down(count);
                return null;
            case Ti30xKey.Enter:
                return choice.Item;
            default:
                return ItemNumber(key) is { } number && number <= count ? number - 1 : null;
        }
    }

    /// <summary>
    /// A highlighted cell of the data editor (p. 46): the arrow keys highlight another one, 2nd ▲ and 2nd ▼ the start and
    /// the end of the list; enter opens the value in the edit line, delete removes the element, ◂▸≈ changes its form, and
    /// sto→ opens the formula of the list. A key that types starts a new entry in the edit line.
    /// </summary>
    private void PressOnCell(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Up, false):
                _data.MoveUp();
                break;
            case (Ti30xKey.Down, false):
                _data.MoveDown();
                break;
            case (Ti30xKey.Left, false):
                _data.MoveLeft();
                break;
            case (Ti30xKey.Right, false):
                _data.MoveRight();
                break;
            case (Ti30xKey.Up, true):
                _data.MoveToStart();
                break;
            case (Ti30xKey.Down, true):
                _data.MoveToEnd();
                break;
            case (Ti30xKey.Enter, false):
                OpenCell();
                break;
            case (Ti30xKey.Delete, false):
                _data.Delete();
                break;
            case (Ti30xKey.Toggle, false):
                ToggleCell();
                break;
            case (Ti30xKey.Store, false):
                OpenFormula();
                break;
            case (Ti30xKey.Left or Ti30xKey.Right or Ti30xKey.Delete, true):
                // There is no entry yet to move in or to insert into (own choice).
                break;
            default:
                PressInEditor(key, isSecond);
                break;
        }
    }

    /// <summary>
    /// The edit line while a cell is being changed: ▼, ▲, and enter take the value over (p. 46), and so do 2nd ▲ and 2nd ▼;
    /// clear clears the line and, on an empty one, ends the editing (own choice). The other keys work as in an entry.
    /// </summary>
    private void PressInEditLine(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Enter or Ti30xKey.Down, false):
                TakeOver(_data.MoveDown);
                break;
            case (Ti30xKey.Up, false):
                TakeOver(_data.MoveUp);
                break;
            case (Ti30xKey.Up, true):
                TakeOver(_data.MoveToStart);
                break;
            case (Ti30xKey.Down, true):
                TakeOver(_data.MoveToEnd);
                break;
            case (Ti30xKey.Clear, false):
                if (_editLine.IsEmpty)
                {
                    EndEditing();
                }
                else
                {
                    _editLine.Clear();
                }

                break;
            case (Ti30xKey.Toggle, false):
                Type(Symbol.Toggle);
                break;
            default:
                PressInEditor(key, isSecond);
                break;
        }
    }

    /// <summary>
    /// The edit line while a formula is typed: enter calculates the list (p. 47); clear clears the line and, on an empty one,
    /// goes back to the cell; ▲ and ▼ do nothing (own choice). data opens the menu NAMES (p. 46, 47). The other keys work as
    /// for a cell.
    /// </summary>
    private void PressInFormula(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Enter, false):
                TakeOverFormula();
                break;
            case (Ti30xKey.Up or Ti30xKey.Down, _):
                break;
            case (Ti30xKey.Data, false):
                _nameChoice = default;
                _mode = Mode.NamesMenu;
                break;
            default:
                PressInEditLine(key, isSecond);
                break;
        }
    }

    /// <summary>What a highlighted cell and the edit line have in common.</summary>
    private void PressInEditor(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Data, false):
                // The menu opens on CLR (p. 35).
                (_dataTab, _dataChoice) = (DataMenu.ClearTab, default);
                _mode = Mode.DataMenu;
                break;
            case (Ti30xKey.Mode, false):
                // The MODE menu goes to the home screen (p. 4).
                CloseEditor();
                OpenModeMenu();
                break;
            default:
                PressForEntry(key, isSecond);
                break;
        }
    }

    /// <summary>
    /// The menu CLR, FORMULA, OPS works as the menu math (p. 35, 37, 47). An item of CLR clears its list and drops the edit
    /// line; Add/Edit Frmla opens the formula of the highlighted column, and the items below it delete one formula or all of
    /// them (p. 46). An item of OPS drops the edit line too and opens its page (own choice).
    /// </summary>
    private void PressInDataMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            return;
        }

        if (key == Ti30xKey.Clear)
        {
            _mode = Mode.Home;
        }
        else if (ChooseInTabs(key, DataMenu.Tabs, ref _dataTab, ref _dataChoice) is { } item)
        {
            switch (_dataTab)
            {
                case DataMenu.ClearTab:
                    EndEditing();
                    if (item < DataEditor.ListCount)
                    {
                        _data.Clear(item);
                    }
                    else
                    {
                        _data.ClearAll();
                    }

                    _mode = Mode.Home;
                    break;
                case DataMenu.FormulaTab:
                    if (item == 0)
                    {
                        OpenFormula();
                    }
                    else if (item <= DataEditor.ListCount)
                    {
                        _data.ClearFormula(item - 1);
                    }
                    else
                    {
                        _data.ClearFormulas();
                    }

                    _mode = Mode.Home;
                    break;
                case DataMenu.OperationsTab:
                    EndEditing();
                    _pages = new ListOperation((ListOperationKind)item);
                    _mode = Mode.Home;
                    break;
            }
        }
    }

    /// <summary>
    /// A page of OPS or of DISTR: ◀ and ▶ choose an item, ▲ and ▼ a row; enter sets the item, and on the last line it
    /// calculates or stores (p. 41, 47, 48). clear goes back to the highlighted cell or to the home screen, after it has emptied
    /// a field. Everything else does nothing outside of a field (own choice). In TABLE SETUP, table opens its menu everywhere, and
    /// ▲ on the first row goes back to g(x).
    /// </summary>
    private void PressInPages(SetupPages pages, Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Clear, false) when pages.Field is { } field && (_typed == Typed.Field ? _editLine.Top : field.Text).Count > 0:
                _editLine.Clear();
                _typed = Typed.Field;
                break;
            case (Ti30xKey.Clear, false):
                ClosePages();
                break;
            case (Ti30xKey.Table, false) when pages is TableSetup:
                OpenTableMenu();
                break;
            case (Ti30xKey.Up, false) when pages is TableSetup && pages.Row == 0:
                OpenFunction(Functions.Count - 1);
                break;
            case (Ti30xKey.Up, false):
                KeepField(pages);
                pages.MoveUp();
                break;
            case (Ti30xKey.Down, false):
                KeepField(pages);
                pages.MoveDown();
                break;
            case (Ti30xKey.Enter, false) when pages.IsOnAction:
                Perform(pages);
                break;
            case (Ti30xKey.Enter, false) when pages.IsOnItems:
                pages.Set();
                break;
            case (Ti30xKey.Enter, false):
                KeepField(pages);
                pages.MoveDown();
                break;
            case (Ti30xKey.Left, false) when pages.Field is null:
                pages.MoveLeft();
                break;
            case (Ti30xKey.Right, false) when pages.Field is null:
                pages.MoveRight();
                break;
            default:
                if (pages.Field is not null)
                {
                    PressInField(pages, key, isSecond);
                }
                else if (pages.IsBeforeFields && TypesIntoField(key, isSecond))
                {
                    // A key that types, or a menu to type from, goes on to EXPR; one without a function stays (own choice).
                    pages.MoveDown();
                    PressInField(pages, key, isSecond);
                    if (_mode == Mode.Home && _editLine.IsEmpty)
                    {
                        pages.MoveUp();
                    }
                }

                break;
        }
    }

    /// <summary>Not the keys that move, delete, or insert, nor those of the menus that type nothing.</summary>
    private static bool TypesIntoField(Ti30xKey key, bool isSecond) =>
        key is not (Ti30xKey.Left or Ti30xKey.Right or Ti30xKey.Up or Ti30xKey.Down or Ti30xKey.Delete or Ti30xKey.Clear or Ti30xKey.Enter
            or Ti30xKey.Data or Ti30xKey.Mode)
        && !(isSecond && key is Ti30xKey.Digit0 or Ti30xKey.Variable);

    /// <summary>
    /// A field of a page, which works as the edit line of a cell. Until it is opened, its text stays: ◀ puts the cursor at
    /// its end, ▶ before it, and what is typed first takes its place. mode, data, and the menu of the statistics do nothing
    /// (own choice).
    /// </summary>
    private void PressInField(SetupPages pages, Ti30xKey key, bool isSecond)
    {
        if (_typed == Typed.Nothing && key is Ti30xKey.Left or Ti30xKey.Right or Ti30xKey.Delete)
        {
            if (!isSecond && key != Ti30xKey.Delete)
            {
                _editLine.Set(pages.Field!.Text.Clone());
                _typed = Typed.Field;
                if (key == Ti30xKey.Right)
                {
                    // Here a digit goes before the text and does not replace its first character.
                    _editLine.MoveToStart();
                    _editLine.IsInserting = true;
                }
            }

            return;
        }

        switch (key, isSecond)
        {
            case (Ti30xKey.Up or Ti30xKey.Down or Ti30xKey.Data, _):
            case (Ti30xKey.Mode, false):
                break;
            case (Ti30xKey.Toggle, false):
                Type(Symbol.Toggle);
                break;
            default:
                PressForEntry(key, isSecond);
                break;
        }
    }

    /// <summary>Puts the text of an opened field back into the page, before another row is chosen.</summary>
    private void KeepField(SetupPages pages)
    {
        if (_typed == Typed.Field)
        {
            pages.Field!.Text = _editLine.Top;
            EndEditing();
        }
    }

    /// <summary>
    /// enter on the last line of a page. After an error, clear goes back to the page, and all lists stay as they were (own
    /// choice). DONE stores the shown result, if a variable is set.
    /// </summary>
    private void Perform(SetupPages pages)
    {
        try
        {
            switch (pages)
            {
                case { Result: { } result }:
                    Store(result, pages.Target);
                    ClosePages();
                    break;
                case ListOperation operation:
                    PerformOperation(operation);
                    break;
                case DistributionSetup distribution:
                    CalculateDistribution(distribution);
                    break;
                case TableSetup setup:
                    OpenTable(setup);
                    break;
            }
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>A sort and a sequence go back to the data editor; a sum is shown first.</summary>
    /// <exception cref="Ti30xException">The list cannot be sorted, filled, or summed.</exception>
    private void PerformOperation(ListOperation operation)
    {
        switch (operation.Kind)
        {
            case ListOperationKind.Sum:
                operation.ShowResult(ListOperation.Sum(_data.Lists[operation.List]));
                return;
            case ListOperationKind.Sequence:
                _data.Replace(operation.List, _ => ListOperation.Sequence(
                    operation.Fields, (field, x, terms) => EvaluateEditLine(field, terms: terms, x: x).Result));
                break;
            default:
                _data.Replace(operation.List, list => ListOperation.Sort(list, operation.Kind == ListOperationKind.SortDown));
                break;
        }

        ClosePages();
    }

    /// <summary>A single value is shown; LIST and ALL fill their list and open the data editor on L1(1) (p. 41).</summary>
    /// <exception cref="Ti30xException">The distribution cannot be calculated.</exception>
    private void CalculateDistribution(DistributionSetup distribution)
    {
        if (distribution.TargetList is { } list)
        {
            _data.Replace(list, _ => Calculate());
            ClosePages();
            OpenEditor();
        }
        else
        {
            distribution.ShowResult(Calculate()[0]);
        }

        IReadOnlyList<Ti30xResult> Calculate() => distribution.Calculate(_data.Lists, field => EvaluateEditLine(field).Result);
    }

    private void ClosePages()
    {
        if (_pages is TableSetup setup)
        {
            // It keeps its texts, also an emptied one (own choice).
            KeepField(setup);
        }

        EndEditing();
        _pages = null;
    }

    /// <summary>The menu opens on its first item, as RECALL VAR (own choice).</summary>
    private void OpenTableMenu()
    {
        Entry.IsInserting = false;
        _tableChoice = default;
        _mode = Mode.TableMenu;
    }

    /// <summary>
    /// FUNCTION TABLE works as RECALL VAR: 1 opens the page of f(x), 2 and 3 type f( and g( (p. 49, 51). On a page of OPS or
    /// DISTR and on that of the stored operation, 1 does nothing (own choice).
    /// </summary>
    private void PressInTableMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond)
        {
            if (key == Ti30xKey.Mode)
            {
                _mode = Mode.Home;
            }

            return;
        }

        const int items = 1 + Functions.Count;
        switch (key)
        {
            case Ti30xKey.Up:
                _tableChoice = _tableChoice.Up();
                break;
            case Ti30xKey.Down:
                _tableChoice = _tableChoice.Down(items);
                break;
            case Ti30xKey.Enter:
                Take(_tableChoice.Item);
                break;
            case Ti30xKey.Clear:
                _mode = Mode.Home;
                break;
            case var _ when ItemNumber(key) is { } number && number <= items:
                Take(number - 1);
                break;
        }

        void Take(int item)
        {
            if (item == 0)
            {
                if (_pages is null or TableSetup && _opened is not (Opened.Operation or Opened.Expression))
                {
                    _mode = Mode.Home;
                    OpenFunction(0);
                }

                return;
            }

            _mode = Mode.Home;

            // Where nothing can be typed, the menu only closes (own choice).
            if (_pages is { } pages ? pages.Field is not null : _table is null or { CanType: true })
            {
                Type(Symbol.OfFunction(item - 1));
            }
        }
    }

    /// <summary>Opens the page of f(x) or g(x) with the cursor at the start of its text (p. 40, 50), and leaves what was open.</summary>
    private void OpenFunction(int function)
    {
        CloseEditor();
        _homeEntry.IsInserting = false;
        (_opened, _function, _typed) = (Opened.Function, function, Typed.Text);
        _editLine.Set(_functions[function].Clone());
        _editLine.MoveToStart();
    }

    /// <summary>
    /// The page of f(x), g(x), or the stored operation, an entry in the set mode: enter and ▼ go on (p. 40, 44, 50, 51), ▲ goes back, both first inside a
    /// template; clear empties the text and stays (p. 45, 50). mode, data, and the menu of the statistics do nothing (own choice).
    /// </summary>
    private void PressOnTextPage(Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Down, false) when _editLine.MoveDown():
            case (Ti30xKey.Up, false) when _editLine.MoveUp():
                _editLine.IsInserting = false;
                break;
            case (Ti30xKey.Enter or Ti30xKey.Down, false):
                if (_opened == Opened.Expression)
                {
                    ConfirmOnExpression();
                }
                else if (_opened == Opened.Operation)
                {
                    StoreOperation();
                }
                else if (_function < Functions.Count - 1)
                {
                    OpenFunction(_function + 1);
                }
                else
                {
                    OpenTableSetup();
                }

                break;
            case (Ti30xKey.Up, false):
                if (_opened == Opened.Function && _function > 0)
                {
                    OpenFunction(_function - 1);
                }
                else if (_opened == Opened.Expression && _asked is { } asked)
                {
                    // ▲ goes back to the question before, and from the first one to the page (own choice of story 23).
                    if (asked == 0)
                    {
                        ShowExpressionPage();
                    }
                    else
                    {
                        Ask(asked - 1);
                    }
                }

                break;
            case (Ti30xKey.Clear, false):
                // A question that clear or delete changed no longer keeps its value (own choice of story 23).
                _editLine.Clear();
                _offeredText = null;
                break;
            case (Ti30xKey.Delete, false):
                _editLine.Delete();
                _offeredText = null;
                break;
            case (Ti30xKey.Toggle, false):
                Type(Symbol.Toggle);
                break;
            case (Ti30xKey.Up or Ti30xKey.Down or Ti30xKey.Data, _):
            case (Ti30xKey.Mode, false):
                break;
            default:
                PressForEntry(key, isSecond);
                break;
        }
    }

    /// <summary>Opens the page <c>op=</c> with the cursor at the start of the stored text (p. 44; own choice).</summary>
    private void OpenOperation()
    {
        _homeEntry.IsInserting = false;
        (_opened, _typed) = (Opened.Operation, Typed.Text);
        _editLine.Set(_operation.Clone());
        _editLine.MoveToStart();
    }

    /// <summary>
    /// enter on the page <c>op=</c> stores its text without a check and says so (p. 44); an empty one removes the operation
    /// without a message (own choice).
    /// </summary>
    private void StoreOperation()
    {
        _operation = _editLine.Top.Clone();
        _isOperationNew = true;
        CloseEditor();
        _mode = _operation.Count > 0 ? Mode.OperationSet : Mode.Home;
    }

    /// <summary>
    /// 2nd [op] evaluates the entry with the operation behind it, on an empty line <c>ans</c> with its full value; there
    /// the line shows the last result in the place of this <c>ans</c> (p. 44; own choice). If a line would get too long,
    /// the entry stays.
    /// </summary>
    private void ApplyOperation()
    {
        Entry.IsInserting = false;
        if (_operation.Count == 0)
        {
            ShowError(Ti30xError.OperationNotDefined);
            return;
        }

        var followsResult = Entry.IsEmpty;
        var before = followsResult ? new Row(new Symbol(Symbol.Answer)) : Entry.Top;
        var shown = followsResult ? StoredOperation.Enclose(_shownAnswer, _operation[0]) : before;

        // In one line, a power needs its base before it to find the place of its parentheses.
        var entry = InSetFormat(StoredOperation.Append(before, _operation));
        var line = InSetFormat(StoredOperation.Append(shown, _operation));
        if (Math.Max(entry.Size, line.Size) > Entry.LargestSize)
        {
            ShowError(Ti30xError.ExpressionTooLong);
            return;
        }

        var count = followsResult && !_isOperationNew && _history is [.., { Count: { } last }] ? last + 1 : 1;
        Evaluate(entry, WithParentheses(line, start: followsResult ? shown.Count : 0), count);
    }

    /// <summary>
    /// 2nd [expr-eval] opens the page <c>Expr=</c> with the marked entry or result of the history, else with the entry of the
    /// home screen, else with the expression of the last time (p. 54, 55). The entry moves there and waits for 2nd [quit];
    /// the cursor stands at the end (own choice of story 23).
    /// </summary>
    /// <param name="marked">The marked entry or result of the history; null if the history is not open.</param>
    private void OpenExpression(Row? marked)
    {
        _homeEntry.IsInserting = false;
        _takenEntry = _homeEntry.IsEmpty ? null : _homeEntry.Top.Clone();
        var text = InSetFormat(_takenEntry ?? _expression);
        _homeEntry.Clear();
        (_opened, _typed, _asked) = (Opened.Expression, Typed.Text, null);
        _editLine.Clear();
        if (marked is null)
        {
            _editLine.Set(text);
        }
        else
        {
            try
            {
                Refuse(_editLine.Paste(ForPaste(marked)));
            }
            catch (Ti30xException exception)
            {
                ShowError(exception.Error);
            }
        }

        _editLine.MoveToEnd();
    }

    /// <summary>The page <c>Expr=</c> with the confirmed expression, the cursor at its end.</summary>
    private void ShowExpressionPage()
    {
        _asked = null;
        _editLine.Set(InSetFormat(_expression));
        _editLine.MoveToEnd();
    }

    /// <summary>
    /// enter or ▼ on the page <c>Expr=</c> asks for the variables of the expression (p. 54); on a question, it stores the
    /// value and asks for the next variable, or evaluates the expression after the last one (p. 55). An error keeps the
    /// question (own choice of story 23).
    /// </summary>
    private void ConfirmOnExpression()
    {
        _editLine.IsInserting = false;
        if (_asked is not { } asked)
        {
            // An empty page does nothing; → gives Syntax before any question (own choice of story 23).
            if (_editLine.IsEmpty)
            {
                return;
            }

            _expression = _editLine.Top.Clone();
            if (_expression.Descendants().Any(item => item is Symbol { Text: Symbol.Store }))
            {
                ShowError(Ti30xError.Syntax);
                return;
            }

            // Each variable once, in the order of RECALL VAR, also those in the fields of templates.
            var used = _expression.Descendants().OfType<Symbol>().Where(symbol => symbol.IsVariable).Select(symbol => symbol.Text[0]).ToHashSet();
            _askedNames = string.Concat(Symbol.Variables.Where(used.Contains));
            if (_askedNames.Length == 0)
            {
                EvaluateExpression();
            }
            else
            {
                Ask(0);
            }

            return;
        }

        try
        {
            StoreAsked(_askedNames[asked]);
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
            return;
        }

        if (asked + 1 < _askedNames.Length)
        {
            Ask(asked + 1);
        }
        else
        {
            EvaluateExpression();
        }
    }

    /// <summary>The question of a variable, with its stored value in its exact form and the cursor at its end (p. 54; own choice of story 23).</summary>
    private void Ask(int index)
    {
        _asked = index;
        var value = _variables[Symbol.Variables.IndexOf(_askedNames[index], StringComparison.Ordinal)];
        _editLine.Set(InSetFormat(value.Shown));
        _editLine.MoveToEnd();
        _editLine.IsInserting = false;
        _offeredText = _editLine.Top.ToText();
    }

    /// <summary>
    /// Evaluates the value of the question with the values stored now, and stores it as sto→ does. An offered value that was
    /// not changed, and that neither clear nor delete touched, stays as it is, with all of its digits (own choice of story 23).
    /// </summary>
    /// <exception cref="Ti30xException">Syntax for an empty value, →, or a conversion; or the error of the value.</exception>
    private void StoreAsked(char variable)
    {
        var value = _editLine.Top;
        if (value.Count > 0 && value.ToText() == _offeredText)
        {
            return;
        }

        if (value.Count == 0 || value.Descendants().Any(item => item is Symbol { Text: Symbol.Store } or Symbol { IsConversion: true }))
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }

        // A value may be complex (Own choices of story 5: Pages of the home screen).
        var (result, _) = Evaluator.Evaluate(
            value, _answer, ValueOf, _settings.Angle, _random, isAnswerMixed: _last is { IsMixed: true },
            statistics: _statistics?.Values, functions: _functions, complex: _settings.Complex);
        Store(result, new Symbol($"{variable}"));
    }

    /// <summary>
    /// Closes the page and evaluates the expression on the home screen as enter does (p. 55): the line goes into the history
    /// and sets <c>ans</c>, and after an error the expression stands in the entry line. The taken entry is gone then.
    /// </summary>
    private void EvaluateExpression()
    {
        var entry = InSetFormat(_expression);
        _takenEntry = null;
        CloseEditor();
        Evaluate(entry, WithParentheses(entry.Clone()));
    }

    /// <summary>TABLE SETUP opens on Start, with what was set before (p. 50, 51).</summary>
    private void OpenTableSetup()
    {
        CloseEditor();
        _tableSetup.MoveToStart();
        _pages = _tableSetup;
    }

    /// <summary>enter on CALC (p. 50); after an error, clear goes back to TABLE SETUP.</summary>
    /// <exception cref="Ti30xException">The functions, Start, or Step cannot be evaluated.</exception>
    private void OpenTable(TableSetup setup)
    {
        var table = setup.CreateTable(_functions, field => EvaluateEditLine(field).Result, ValueOf);
        CloseEditor();
        (_opened, _table) = (Opened.Table, table);
    }

    /// <summary>The value of f or g at an x of the table, as f(x) in an entry; null if it has none there (own choice).</summary>
    /// <exception cref="Ti30xException">Break or Expression is too long, which are no matter of a single cell (own choice).</exception>
    private Ti30xResult? ValueOf(int function, Value x, TermCount terms)
    {
        try
        {
            return EvaluateEditLine(Functions.CallOf(function), terms: terms, x: x).Result;
        }
        catch (Ti30xException exception) when (exception.Error is not (Ti30xError.Break or Ti30xError.ExpressionTooLong))
        {
            return null;
        }
    }

    /// <summary>
    /// The table: the arrow keys highlight another cell, ◂▸≈ changes the form of its value (p. 49), and clear goes back to
    /// TABLE SETUP (p. 50). Only an x of <c>x = ?</c> can be typed, opened with enter, or deleted; everything else does
    /// nothing (own choice).
    /// </summary>
    private void PressInTable(FunctionTable table, Ti30xKey key, bool isSecond)
    {
        if (_typed == Typed.Cell)
        {
            PressInTypedX(table, key, isSecond);
            return;
        }

        switch (key, isSecond)
        {
            case (Ti30xKey.Up, false):
                ShowErrorOf(table.MoveUp);
                break;
            case (Ti30xKey.Down, false):
                ShowErrorOf(table.MoveDown);
                break;
            case (Ti30xKey.Left, false):
                table.MoveLeft();
                break;
            case (Ti30xKey.Right, false):
                table.MoveRight();
                break;
            case (Ti30xKey.Clear, false):
                OpenTableSetup();
                break;
            case (Ti30xKey.Toggle, false):
                ShowErrorOf(table.Toggle);
                break;
            case (Ti30xKey.Table, false):
                OpenTableMenu();
                break;
            case (Ti30xKey.Enter, false) when table.CanType:
                OpenValue(table.Value);
                break;
            case (Ti30xKey.Delete, false) when table.CanType:
                table.Delete();
                break;
            case (Ti30xKey.Up or Ti30xKey.Down or Ti30xKey.Left or Ti30xKey.Right or Ti30xKey.Delete, true):
            case (Ti30xKey.Data, _):
            case (Ti30xKey.Mode, false):
                break;
            default:
                if (table.CanType)
                {
                    PressForEntry(key, isSecond);
                }

                break;
        }
    }

    /// <summary>Shows the error of an action in the table, which has then changed nothing.</summary>
    private void ShowErrorOf(Action action)
    {
        try
        {
            action();
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// An x while it is typed: ▼, ▲, and enter take it over, and behind the third one the highlight stays (p. 51). clear
    /// empties the line and, on an empty one, goes back to TABLE SETUP (own choice).
    /// </summary>
    private void PressInTypedX(FunctionTable table, Ti30xKey key, bool isSecond)
    {
        switch (key, isSecond)
        {
            case (Ti30xKey.Enter or Ti30xKey.Down, false):
                TakeOverX(table, table.MoveDown);
                break;
            case (Ti30xKey.Up, false):
                TakeOverX(table, table.MoveUp);
                break;
            case (Ti30xKey.Clear, false) when _editLine.IsEmpty:
                OpenTableSetup();
                break;
            case (Ti30xKey.Clear, false):
                _editLine.Clear();
                break;
            case (Ti30xKey.Toggle, false):
                Type(Symbol.Toggle);
                break;
            case (Ti30xKey.Up or Ti30xKey.Down or Ti30xKey.Data, _):
            case (Ti30xKey.Mode, false):
                break;
            default:
                PressForEntry(key, isSecond);
                break;
        }
    }

    /// <summary>
    /// Calculates the row of the typed x. An empty line, or an opened x that was not changed, leaves the row as it was. A
    /// table stores nothing, so → gives Syntax; after an error, the line and the row stay (own choice).
    /// </summary>
    private void TakeOverX(FunctionTable table, Action move)
    {
        _editLine.IsInserting = false;
        try
        {
            if (!_editLine.IsEmpty && _editLine.Top.ToText() != _openedText)
            {
                var (x, store) = EvaluateEditLine(_editLine.Top);
                table.Put(store is null ? x : throw new Ti30xException(Ti30xError.Syntax));
            }
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
            return;
        }

        EndEditing();
        move();
    }

    /// <summary>
    /// NAMES: ▲ and ▼ choose, enter or the number of an item types the name of its list into the formula (p. 46, 47); clear
    /// goes back to the formula. Everything else does nothing (own choice).
    /// </summary>
    private void PressInNamesMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond || key is Ti30xKey.Left or Ti30xKey.Right)
        {
            return;
        }

        var tab = 0;
        if (key == Ti30xKey.Clear)
        {
            _mode = Mode.Home;
        }
        else if (ChooseInTabs(key, DataMenu.Names, ref tab, ref _nameChoice) is { } list)
        {
            _mode = Mode.Home;
            Type(Symbol.OfList(list));
        }
    }

    /// <summary>
    /// The menu STAT-REG, DISTR works as the menu math, but goes round at its ends (p. 40; own choice). StatVars shows the
    /// last values, every other item of STAT-REG its setup screen, and an item of DISTR its pages.
    /// </summary>
    private void PressInStatMenu(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond
            || ChooseInTabs(key, StatMenu.Tabs, ref _statTab, ref _statChoice, goesRound: true) is not { } item)
        {
            return;
        }

        if (_statTab != StatMenu.StatisticsTab)
        {
            _pages = new DistributionSetup((DistributionKind)item);
            _mode = Mode.Home;
            return;
        }

        switch (item)
        {
            case StatMenu.Values when _statistics is null:
                ShowStatError(Ti30xError.NothingCalculated);
                break;
            case StatMenu.Values:
                OpenStatVars();
                break;
            case StatMenu.OneVariable or StatMenu.TwoVariables:
                _statSetup = new StatSetup(hasTwoVariables: item == StatMenu.TwoVariables);
                _mode = Mode.StatSetup;
                break;
            case >= StatMenu.FirstRegression:
                _statSetup = new StatSetup(Regression.All[item - StatMenu.FirstRegression]);
                _mode = Mode.StatSetup;
                break;
        }
    }

    /// <summary>
    /// The setup screen: ◀ and ▶ choose an item, ▲ and ▼ a row, enter sets the item, and on CALC it calculates (p. 35 to
    /// 40). Everything else does nothing (own choice).
    /// </summary>
    private void PressInStatSetup(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond) || isSecond)
        {
            return;
        }

        switch (key)
        {
            case Ti30xKey.Left:
                _statSetup.MoveLeft();
                break;
            case Ti30xKey.Right:
                _statSetup.MoveRight();
                break;
            case Ti30xKey.Up:
                _statSetup.MoveUp();
                break;
            case Ti30xKey.Down:
                _statSetup.MoveDown();
                break;
            case Ti30xKey.Enter when _statSetup.IsOnCalc:
                CalculateStatistics();
                break;
            case Ti30xKey.Enter:
                _statSetup.Set();
                break;
        }
    }

    /// <summary>
    /// The values, and the equation for the function of RegEQ→, in the form of the set mode (own choice). If the lists cannot
    /// be calculated, the values and the function of before stay.
    /// </summary>
    private void CalculateStatistics()
    {
        try
        {
            var values = _statSetup.Calculate(_data.Lists);
            _statistics = (_statSetup.ResultTitle, values);
            if (_statSetup.Target is { } function)
            {
                _functions[function] = InSetFormat(_statSetup.Write(values));
            }

            OpenStatVars();
        }
        catch (Ti30xException exception)
        {
            ShowStatError(exception.Error);
        }
    }

    /// <summary>
    /// StatVars: ▲ and ▼ go through the values and round their ends (p. 36); enter, or the number of a value at once, types
    /// its name (p. 35); data opens the editor (p. 37), 2nd [stat-reg/distr] the menu. Everything else does nothing (own
    /// choice).
    /// </summary>
    private void PressInStatVars(Ti30xKey key, bool isSecond)
    {
        if (LeavesMenu(key, isSecond))
        {
            return;
        }

        var values = _statistics!.Value.Values.Values;
        switch (key, isSecond)
        {
            case (Ti30xKey.Data, true):
                OpenStatMenu();
                break;
            case (Ti30xKey.Data, false):
                _mode = Mode.Home;
                OpenEditor();
                break;
            case (Ti30xKey.Up, false):
                _statValue = _statValue.UpRound(values.Length);
                break;
            case (Ti30xKey.Down, false):
                _statValue = _statValue.DownRound(values.Length);
                break;
            case (Ti30xKey.Enter, false):
                TypeName(_statValue.Item);
                break;
            case (_, false) when ItemNumber(key) is { } number && number <= values.Length:
                TypeName(number - 1);
                break;
        }

        void TypeName(int item)
        {
            _mode = Mode.Home;
            Type(Symbol.OfStatistics(values[item].Name));
        }
    }

    /// <summary>
    /// clear and 2nd [quit] go from the screens of the statistics, the menu of the constants, and the conversions back to the entry as it was (own
    /// choice).
    /// </summary>
    private bool LeavesMenu(Ti30xKey key, bool isSecond)
    {
        if (isSecond ? key != Ti30xKey.Mode : key != Ti30xKey.Clear)
        {
            return false;
        }

        _mode = Mode.Home;
        return true;
    }

    /// <summary>
    /// The menu opens on STAT-REG (p. 35). It leaves the data editor, as mode does; insert stays on at home, as for the menu
    /// math (own choice).
    /// </summary>
    private void OpenStatMenu()
    {
        CloseEditor();
        (_statTab, _statChoice) = (StatMenu.StatisticsTab, default);
        _mode = Mode.StatMenu;
    }

    private void OpenStatVars()
    {
        _statValue = default;
        _mode = Mode.StatVars;
    }

    private void ShowStatError(Ti30xError error)
    {
        ShowError(error);
        _isStatError = true;
    }

    /// <summary>data opens the editor on L1(1) (p. 37), and ends insert on the home screen (own choice).</summary>
    private void OpenEditor()
    {
        _homeEntry.IsInserting = false;
        _data.MoveToFirstCell();
        _opened = Opened.Editor;
    }

    /// <summary>
    /// enter on an element opens its value at the end of the edit line: an exact one in one line, a decimal one as NORMAL
    /// and FLOAT show it, as RECALL VAR pastes it (own choice). On the dashes it does nothing.
    /// </summary>
    private void OpenCell() => OpenValue(_data.Value);

    /// <summary>The same for an x of the table; an empty cell stays closed.</summary>
    private void OpenValue(Ti30xResult? value)
    {
        if (value is not null)
        {
            _editLine.Set(ClassicForm.Of(value.Shown));
            _openedText = _editLine.Top.ToText();
            _typed = Typed.Cell;
        }
    }

    /// <summary>
    /// Opens the formula of the highlighted column with the cursor at its end, or an empty line (p. 47); an unfinished entry
    /// of a cell is dropped (own choice).
    /// </summary>
    private void OpenFormula()
    {
        EndEditing();
        if (_data.Formula is { } formula)
        {
            _editLine.Set(formula.Entry.Clone());
        }

        _typed = Typed.Formula;
    }

    /// <summary>
    /// Gives the highlighted column the typed formula; an empty line deletes the one that is there. After an error, the list
    /// and its formula stay, and so does the edit line (own choice).
    /// </summary>
    private void TakeOverFormula()
    {
        _editLine.IsInserting = false;
        try
        {
            if (_editLine.IsEmpty)
            {
                _data.ClearFormula(_data.List);
            }
            else
            {
                _data.SetFormula(new ListFormula(_editLine.Top));
            }

            EndEditing();
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// The values of a formula, of which the last one goes into the variable behind → (p. 46). An error comes before anything
    /// is stored; only the random numbers that were given are not taken back (own choice).
    /// </summary>
    /// <exception cref="Ti30xException">The formula cannot be calculated.</exception>
    private IReadOnlyList<Ti30xResult> CalculateList(ListFormula formula)
    {
        var (values, target) = formula.Calculate(_data.Lists, (elements, terms) => EvaluateEditLine(formula.Entry, elements, terms));
        if (values.Count > 0)
        {
            Store(values[^1], target);
        }

        return values;
    }

    /// <summary>Evaluates the entry of a cell, a formula for one row, or a field of a page.</summary>
    /// <param name="x">The value of x for an element of a sequence, which hides the stored one; nothing is stored.</param>
    /// <exception cref="Ti30xException">The entry cannot be evaluated.</exception>
    private (Ti30xResult Result, Symbol? Store) EvaluateEditLine(Row entry, Func<int, Value>? elements = null, TermCount? terms = null, Value? x = null)
    {
        var evaluated = Evaluator.Evaluate(
            entry, _answer, name => name == Symbol.RunningVariable[0] && x is { } running ? running : ValueOf(name), _settings.Angle, _random, isAnswerMixed: _last is { IsMixed: true }, isCell: true,
            elements: elements, terms: terms, functions: _functions, complex: _settings.Complex);

        // Cells, formulas, fields, and the table take only real numbers (Own choices of story 5: Input must be Real).
        return evaluated.Result.Value.IsComplex ? throw new Ti30xException(Ti30xError.InputMustBeReal) : evaluated;
    }

    /// <summary>◂▸≈ on a cell changes its form, which it keeps (p. 8, 46).</summary>
    private void ToggleCell()
    {
        if (_data.Value is not { } value)
        {
            return;
        }

        try
        {
            _data.Put(Ti30xResult.Toggle(value));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// Puts the value of the edit line into the highlighted cell, ends the editing, and highlights another cell. An empty line, or an opened value
    /// that was not changed, leaves the cell as it was (own choice). <c>ans</c>, the history, and the last result stay.
    /// If the entry cannot be evaluated, its error is shown, and the list and the edit line stay. In a list with a formula,
    /// only →v behind an opened value has an effect (p. 49; own choice).
    /// </summary>
    private void TakeOver(Action move)
    {
        _editLine.IsInserting = false;
        try
        {
            if (_data.Value is { } value && StoreBehindOpenedValue() is { } target)
            {
                // The line shows 10 digits of the value, but all of them are stored; the cell keeps it.
                Store(value, target);
            }
            else if (!_data.IsProtected && !_editLine.IsEmpty && _editLine.Top.ToText() != _openedText)
            {
                var (result, store) = EvaluateEditLine(_editLine.Top);
                Store(result, store);
                _data.Put(result);
            }
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
            return;
        }

        EndEditing();
        move();
    }

    /// <returns>The variable or rand behind →, if nothing else was added to a value that enter opened; else null.</returns>
    private Symbol? StoreBehindOpenedValue() =>
        _openedText is not null
        && _editLine.Top.Items is [.., Symbol { Text: Symbol.Store }, Symbol target] && (target.IsVariable || target.Text == Symbol.Random)
        && _editLine.Top.ToText() == $"{_openedText}{Symbol.Store}{target.Text}"
            ? target
            : null;

    /// <summary>Drops the edit line; its cell is highlighted again.</summary>
    private void EndEditing()
    {
        _editLine.Clear();
        _openedText = null;
        _typed = Typed.Nothing;
    }

    /// <summary>
    /// Goes to the home screen from the data editor, a page, or the table. An entry of a cell that is not finished is dropped,
    /// and the lists stay (own choice; p. 46); a function and TABLE SETUP keep their texts.
    /// </summary>
    private void CloseEditor()
    {
        if (_opened == Opened.Function)
        {
            _functions[_function] = _editLine.Top;
        }
        else if (_opened == Opened.Expression && _takenEntry is { } taken)
        {
            // The page gives the entry back (own choice of story 23).
            _homeEntry.Set(taken);
        }

        (_takenEntry, _asked, _offeredText) = (null, null, null);
        ClosePages();
        (_opened, _table) = (Opened.Home, null);
    }

    /// <summary>The menu opens on DEGREE (p. 28).</summary>
    private void OpenModeMenu()
    {
        Entry.IsInserting = false;
        (_modeRow, _modeItem) = (0, 0);
        _mode = Mode.ModeMenu;
    }

    /// <summary>Types an item of the menu math, COMPLEX, or the number bases at the cursor: abs, sum, and prod as templates in MATHPRINT (p. 21, 22).</summary>
    private void TypeItem(MathItem item)
    {
        _mode = Mode.Home;
        if (item.CreateTemplate is { } create && !TypesClassic)
        {
            Refuse(Entry.Put(create()));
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
            _variables[i] = Ti30xResult.Zero;
        }
    }

    private Value ValueOf(char variable) => _variables[Symbol.Variables.IndexOf(variable, StringComparison.Ordinal)].Answer;

    /// <summary>
    /// 2nd [reset] 2 sets the default modes and clears the variables, the lists with their formulas, the statistics, the functions with TABLE SETUP, the stored operation, pending operations, the history, and <c>ans</c>
    /// (p. 11).
    /// </summary>
    private void Reset()
    {
        CloseEditor();
        _homeEntry.Clear();
        Load(KeptState.New(_random.State));
        _mode = Mode.MemoryCleared;
    }

    /// <summary>
    /// Takes over a kept state, or that of a reset; only the start passes on the random numbers. The earlier lines are hidden, as
    /// after 2nd [off]. <c>ans</c> and the result for ◂▸≈ follow from the newest line, which has set them.
    /// </summary>
    private void Load(KeptState kept)
    {
        _settings = kept.Settings;
        kept.Variables.CopyTo(_variables);
        _history.Clear();
        _history.AddRange(kept.History);
        _shownFrom = _history.Count;
        _last = _history.Count > 0 ? _history[^1].Result : null;
        _answer = _last?.Answer ?? Value.Exact(Rational.Zero);
        _shownAnswer = _last?.Shown ?? Ti30xResult.DigitRow("0");
        _data.Restore(kept.Lists);
        _statistics = kept.Statistics;
        for (var i = 0; i < Functions.Count; i++)
        {
            _functions[i] = kept.Functions[i];
        }

        _tableSetup = new TableSetup(kept.Table);
        (_operation, _isOperationNew, _expression) = (kept.Operation, kept.IsOperationNew, kept.Expression);
    }

    private void Type(string text) => Refuse(Entry.Type(text));

    /// <summary>An operator at the start of an entry puts <c>ans</c> before it (p. 8).</summary>
    private void TypeAfterAnswer(string text)
    {
        PutAnswerFirst();
        Type(text);
    }

    /// <summary>Not on the page of the stored operation, whose text comes behind something (p. 44, 45), nor on that of the expression evaluation (own choice of story 23).</summary>
    private void PutAnswerFirst()
    {
        if (Entry.IsEmpty && _opened is not (Opened.Operation or Opened.Expression))
        {
            Entry.Type(Symbol.Answer);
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
            Refuse(Entry.Paste(ForPaste(content)));
        }
        catch (Ti30xException exception)
        {
            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// In CLASSIC and in the edit line of the data editor, everything comes into the entry in one line, with parentheses where the items beside the cursor would
    /// change its value; in MATHPRINT, a line of Classic stays as it is (own choice).
    /// </summary>
    private Row ForPaste(Row content) => TypesClassic ? ClassicForm.Of(content, Entry.Row, Entry.Place) : content;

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
        Ti30xKey.Logarithm when TypesClassic =>
            Symbols(Symbol.NaturalLogarithm, Symbol.CommonLogarithm, Symbol.LogarithmToBase),
        Ti30xKey.Logarithm =>
            [.. Symbols(Symbol.NaturalLogarithm, Symbol.CommonLogarithm), new LogarithmTemplate(new Row(), new Row())],
        Ti30xKey.PowerOfE when TypesClassic => Symbols(Symbol.PowerOfE, Symbol.PowerOfTen),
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
        var typed = Entry.JustTyped?.ToText();
        for (var i = 0; i < cycle.Length; i++)
        {
            if (cycle[i].ToText() == typed)
            {
                Refuse(Entry.ReplaceJustTyped(cycle[(i + 1) % cycle.Length]));
                _multiTap = _cursorFull ? null : key;
                return;
            }
        }

        PressForEntry(key, isSecond: false);
    }

    /// <summary>
    /// ◂▸≈ on an empty line: a new line with the last result as it is shown and ◂▸, and its other form as the result,
    /// which becomes <c>ans</c> (p. 8, D18, D19). Before the first result it does nothing (own choice). In HEX, BIN, and OCT, a result with a sign is
    /// shown again, and any other one in this base (own choices of story 24).
    /// </summary>
    private void ToggleLast()
    {
        if (_last is not { } last)
        {
            return;
        }

        try
        {
            var toggled = _settings.Base == NumberBase.Decimal
                ? Ti30xResult.Toggle(last)
                : last.Base is null ? Ti30xResult.InBase(last.Value, _settings.Base) : last;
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
    /// <param name="count">The counter of 2nd [op]; null for every other line.</param>
    private void AddToHistory(Row entry, Ti30xResult result, int? count = null)
    {
        result = result.In(_settings.Format);
        result = result with { Shown = InSetFormat(result.Shown) };
        _history.Add(new HistoryPair(entry, result, _settings.IsClassic, count));
        if (_history.Count > HistoryLength)
        {
            _history.RemoveAt(0);
            _shownFrom = Math.Max(0, _shownFrom - 1);
        }

        _answer = result.Answer;
        _last = result;
        _shownAnswer = result.Shown;
    }

    /// <summary>A copy of the row, in one line if CLASSIC is set.</summary>
    private Row InSetFormat(Row row) => _settings.IsClassic ? ClassicForm.Of(row) : row.Clone();

    /// <summary>enter evaluates the entry; on an empty line, the last entry again (p. 18).</summary>
    private void Evaluate()
    {
        if (Entry.IsEmpty)
        {
            if (_history.Count == 0)
            {
                return;
            }

            Entry.Set(InSetFormat(_history[^1].Entry));
        }

        Evaluate(Entry.Top, WithParentheses(Entry.Top.Clone()));
    }

    /// <summary>
    /// Evaluates an entry of the home screen and adds it to the history. After an error it stands in the entry line (D9),
    /// but one that is too long does not take the place of what was typed (own choice of story 21).
    /// </summary>
    /// <param name="line">The entry as the history shows it.</param>
    /// <param name="count">The counter of 2nd [op], if this key evaluates.</param>
    private void Evaluate(Row entry, Row line, int? count = null)
    {
        try
        {
            var (result, store) = Evaluator.Evaluate(
                entry, _answer, ValueOf, _settings.Angle, _random, isAnswerMixed: _last is { IsMixed: true },
                statistics: _statistics?.Values, functions: _functions, complex: _settings.Complex, @base: _settings.Base);

            Store(result, store);
            AddToHistory(line, result, count);

            // Only a result of 2nd [op] starts the count; after an error, a new operation is still new.
            _isOperationNew &= count is null;
            Entry.Clear();
        }
        catch (Ti30xException exception)
        {
            if (exception.Error != Ti30xError.ExpressionTooLong)
            {
                Entry.Set(entry);
            }

            ShowError(exception.Error);
        }
    }

    /// <summary>
    /// →v stores the result into v, and the line shows it as its result (p. 12); →rand starts the random numbers there
    /// (p. 43), or gives Domain before anything has changed. A variable keeps a complex value too (p. 11, 59),
    /// but not the base in which the line shows it.
    /// </summary>
    /// <param name="target">What stands behind →; null without it.</param>
    /// <exception cref="Ti30xException">Domain, or Invalid data type for a complex start (own choice of story 5).</exception>
    private void Store(Ti30xResult result, Symbol? target)
    {
        if (target is { Text: Symbol.Random })
        {
            _random.Restart(NumberFunctions.Natural(ComplexNumbers.RealOnly(result.Answer)));
        }
        else if (target is { } variable)
        {
            _variables[Symbol.Variables.IndexOf(variable.Text, StringComparison.Ordinal)] = result.WithoutBase();
        }
    }

    private void ShowError(Ti30xError error)
    {
        _error = error;
        _isStatError = false;
        _mode = Mode.Error;
    }

    /// <summary>
    /// After enter, a mixed number after something else stands in parentheses (p. 16); not one at the start (p. 5) or
    /// before ▸f◂▸d (p. 16). The rule is an own choice.
    /// </summary>
    /// <param name="start">The items before this place, the last result before a stored operation, stay as they are.</param>
    private static Row WithParentheses(Row row, int start = 0)
    {
        for (var i = start; i < row.Count; i++)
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
        if (_isOff)
        {
            return Screens.Off(picture);
        }

        var screen = _mode switch
        {
            Mode.Error => Screens.Error(picture, _error, _second),
            Mode.ResetMenu => Screens.ResetMenu(picture, _resetChoice, _second),
            Mode.MemoryCleared => Screens.MemoryCleared(picture),
            Mode.RecallMenu => Screens.RecallMenu(
                picture, _variables.Select(result => InSetBase(result) ?? result.In(_settings.Complex, _settings.Angle).In(_settings.Format)).ToList(), _recallChoice, _second),
            Mode.ClearVarMenu => Screens.Menu(picture, "CLEAR VAR", ["1:Yes", "2:No"], _clearChoice, _second),
            Mode.RandomMenu => Screens.Menu(
                picture, "RANDOM", [$"1:{Symbol.Random}", $"2:{Symbol.RandomInteger}"], _randomChoice, _second),
            Mode.ComplexMenu => Screens.ComplexMenu(picture, _complexChoice, _second),
            Mode.MathMenu => Screens.TabMenu(picture, MathMenu.Titles, _mathTab, _mathChoice, _second),
            Mode.BaseMenu => Screens.TabMenu(picture, BaseMenu.Titles, _baseTab, _baseChoice, _second, namesChoice: true),
            Mode.ModeMenu => Screens.Mode(picture, _settings, _modeRow, _modeItem, _second),
            Mode.TableMenu => Screens.TableMenu(picture, _tableChoice, _second),
            Mode.ConstantsMenu => Screens.ConstantsMenu(picture, _constantTab, _constantChoice, _second),
            Mode.ConversionsMenu => Screens.ConversionsMenu(picture, _pageChoice, _second),
            Mode.Conversions => Screens.Conversions(picture, UnitConversions.Pages[_pageChoice.Item], _conversionChoice, _second),
            Mode.DataMenu => Screens.TabMenu(picture, DataMenu.Tabs, _dataTab, _dataChoice, _second, namesChoice: true),
            Mode.NamesMenu => Screens.TabMenu(picture, DataMenu.Names, 0, _nameChoice, _second, namesChoice: true),
            Mode.StatMenu => Screens.TabMenu(picture, StatMenu.Tabs, _statTab, _statChoice, _second, namesChoice: true),
            Mode.StatSetup => Screens.Setup(picture, _statSetup, _second),
            Mode.StatVars when _statistics is var (title, values) =>
                Screens.StatVars(picture, title, values, _settings.Format, _statValue, _second),
            _ when _pages is { } pages => Screens.Page(
                picture, pages, _settings.Format, _typed == Typed.Field ? _editLine : null, _second, _cursorFull, _multiTap is not null),
            _ when _opened == Opened.Function => Screens.Function(
                picture, _function, _editLine, _second, _cursorFull, _multiTap is not null, _settings.IsClassic),
            Mode.OperationSet => Screens.OperationSet(picture, _second),
            _ when _opened == Opened.Operation => Screens.Operation(
                picture, _editLine, _second, _cursorFull, _multiTap is not null, _settings.IsClassic),
            _ when _opened == Opened.Expression => Screens.Expression(
                picture, _asked is { } asked ? _askedNames[asked] : null, _editLine, _second, _cursorFull, _multiTap is not null, _settings.IsClassic),
            _ when _table is { } table => Screens.Table(
                picture, table, _settings.Format, _typed == Typed.Nothing ? null : _editLine, _second, _cursorFull, _multiTap is not null),
            _ when _opened == Opened.Editor => Screens.Data(
                picture, _data, _settings.Format, _typed == Typed.Nothing ? null : _editLine, _typed == Typed.Formula, _second, _cursorFull, _multiTap is not null),
            _ => Screens.Home(
                picture, _history.Skip(_shownFrom).ToList(), _shownFrom > 0, Entry,
                _mode == Mode.History ? (_history.Count - 1 - _shownFrom - (_marked / 2), IsEntryMarked) : null,
                _second, _cursorFull, _multiTap is not null, _settings.IsClassic),
        };

        // Every screen shows the modes (p. 2, 24).
        return screen with
        {
            Angle = _settings.Angle,
            Notation = _settings.Format.Notation,
            Fix = _settings.Format.Decimals is not null,
            Base = _settings.Base,
        };
    }
}

/// <summary>An evaluated entry, with the parentheses that enter added, and its result, both in the form they were shown in.</summary>
/// <param name="IsClassic">CLASSIC was set, so the line keeps 16 rows.</param>
/// <param name="Count">The counter if 2nd [op] made the line (p. 44); null for all other lines.</param>
internal sealed record HistoryPair(Row Entry, Ti30xResult Result, bool IsClassic, int? Count = null);
