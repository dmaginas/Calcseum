using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// TABLE SETUP (section Function table): the first x and the step of the table, or <c>x = ?</c>, with which the user types
/// each x. Unlike the pages of OPS and DISTR, it keeps its texts and its choice until a reset.
/// </summary>
internal sealed class TableSetup : SetupPages
{
    /// <summary>Its items have no label before them (p. 50).</summary>
    public static readonly ImmutableArray<string> Modes = ["Auto", "x = ?"];

    private readonly FieldRow _start = new("Start=", "0");
    private readonly FieldRow _step = new("Step=", "1");
    private readonly ChoiceRow _mode = new("", Modes);

    /// <param name="kept">What was kept before; null for the texts and the choice of a reset.</param>
    public TableSetup(KeptTable? kept = null)
    {
        Pages = [[_start, _step, _mode, new ActionRow("CALC")]];
        if (kept is not null)
        {
            (_start.Text, _step.Text, _mode.SetItem) = (kept.Start, kept.Step, kept.IsAsked ? 1 : 0);
        }
    }

    /// <summary>The texts and the choice, which stay when the calculator is closed.</summary>
    /// <param name="typed">The text that is being typed into the chosen field; null if no field is open.</param>
    public KeptTable Keep(Row? typed = null) => new(TextOf(_start, typed), TextOf(_step, typed), _mode.SetItem == 1);

    private Row TextOf(FieldRow field, Row? typed) => typed is not null && Field == field ? typed : field.Text;

    public override string Title => "TABLE SETUP";

    /// <summary>The table has its own screen, so no single result is ever shown here.</summary>
    public override string ResultName => "";

    protected override ImmutableArray<ImmutableArray<PageRow>> Pages { get; }

    /// <summary>Makes the table, after all checks in the order of the own choices.</summary>
    /// <param name="functions">The texts of f(x) and g(x), which can be wrong.</param>
    /// <param name="evaluate">Evaluates Start or Step.</param>
    /// <param name="valueOf">The value of a function, counted from 0, at an x, with the count of the terms; null if it has none there.</param>
    /// <exception cref="Ti30xException">
    /// Invalid function, Syntax, Memory limit, Expression is too long, Step size, what Start or Step throws, or Break.
    /// </exception>
    public FunctionTable CreateTable(Functions functions, Func<Row, Ti30xResult> evaluate, Func<int, Value, TermCount, Ti30xResult?> valueOf)
    {
        var columns = functions.WithText;
        if (columns.IsEmpty)
        {
            throw new Ti30xException(Ti30xError.InvalidFunction);
        }

        functions.CheckSyntax(columns);
        var isAuto = _mode.SetItem == 0;
        if (isAuto)
        {
            CheckFields([_start.Text, _step.Text]);
        }

        functions.CheckUse(columns);
        foreach (var function in columns)
        {
            // Also with x = ?, where CALC calculates no cell yet.
            Evaluator.CheckNesting(Functions.CallOf(function), functions);
        }

        if (!isAuto)
        {
            return new FunctionTable(columns, valueOf);
        }

        var start = evaluate(_start.Text).Answer;
        var step = evaluate(_step.Text).Answer;
        return step.Number.IsZero
            ? throw new Ti30xException(Ti30xError.StepSize)
            : new FunctionTable(columns, valueOf, (start, step));
    }
}
