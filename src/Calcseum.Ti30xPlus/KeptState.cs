using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// All that the calculator keeps while it is off and after it is closed (Own choices of story 6: What is kept). Its start and
/// 2nd [reset] 2 take <see cref="New"/>, so that no part can be forgotten in one of them. <c>ans</c> and the result
/// for ◂▸≈ are those of the newest line of the history. <see cref="KeptStateText"/> writes and reads it.
/// </summary>
/// <param name="Variables">In the order of <see cref="Symbol.Variables"/>.</param>
/// <param name="History">The oldest line first.</param>
/// <param name="Lists">L1, L2, and L3.</param>
/// <param name="Statistics">The last statistics or regression with their title; null before the first ones.</param>
/// <param name="Functions">The texts of f(x) and g(x).</param>
/// <param name="Operation">The text of 2nd [set op].</param>
/// <param name="IsOperationNew">2nd [op] has given no result since the operation was stored, so its counter starts again.</param>
/// <param name="Expression">The text of 2nd [expr-eval].</param>
/// <param name="Random">The state of the random numbers, which a reset leaves alone.</param>
internal sealed record KeptState(
    ModeSettings Settings,
    ImmutableArray<Ti30xResult> Variables,
    ImmutableArray<HistoryPair> History,
    ImmutableArray<KeptList> Lists,
    (string Title, Statistics Values)? Statistics,
    ImmutableArray<Row> Functions,
    KeptTable Table,
    Row Operation,
    bool IsOperationNew,
    Row Expression,
    long Random)
{
    /// <summary>A reset calculator (p. 11). Each call gives rows of its own, because a row can change.</summary>
    public static KeptState New(long random) => new(
        Settings: default,
        Variables: [.. Symbol.Variables.Select(_ => Ti30xResult.Zero)],
        History: [],
        Lists: [.. Enumerable.Range(0, DataEditor.ListCount).Select(_ => new KeptList([], null))],
        Statistics: null,
        Functions: [.. Enumerable.Range(0, Ti30xPlus.Functions.Count).Select(_ => new Row())],
        Table: new TableSetup().Keep(),
        Operation: new Row(),
        IsOperationNew: false,
        Expression: new Row(),
        Random: random);
}

/// <summary>A list of the data editor.</summary>
internal sealed record KeptList(ImmutableArray<Ti30xResult> Elements, ListFormula? Formula);

/// <summary>What TABLE SETUP keeps (p. 51).</summary>
/// <param name="IsAsked"><c>x = ?</c> is set, and not Auto.</param>
internal sealed record KeptTable(Row Start, Row Step, bool IsAsked);
