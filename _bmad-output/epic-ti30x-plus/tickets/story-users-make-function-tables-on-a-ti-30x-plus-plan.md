---
title: 'Users make function tables on a TI-30X Plus'
type: feature
ticket: '4'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: 'f7f77e78fb42f9181ecf444baa83b4522c129830'
route: 'full'
route_source: 'auto'
risk: 'medium'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-make-function-tables-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-15, REQ-18, INV-1, INV-2, INV-3

**Problem:** The key table does nothing, and RegEQ→ can be set but stores nothing.

**Approach:** table opens a menu that leads over the pages f(x)= and g(x)= and TABLE SETUP to the table, or types f( and g(. The evaluator puts the text of a function in the place of its call. A regression writes its equation into the chosen function.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 4 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- Neither a function nor a table changes a variable, `ans`, the history, the lists, or StatVars.
- The cases of the earlier stories pass unchanged, except where they press table.

**Never:**
- The stored operation (21), constants and conversions (22), 2nd [expr-eval] (23), complex functions and number bases (5), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-18 | Examples of p. 40 and 50 to 52 | every row | the listed screen | none |
| REQ-18 | Form of a value | f(x) = x÷4 and f(x) = the fraction x/4: f(2) | 0.5 ; 1/2 | none |
| REQ-18 | Running x | sum of f(x) for x from 1 to 3 with f(x) = x² | 14 | none |
| REQ-18 | Circle | f(x) = g(x), g(x) = f(x): f(1) | no evaluation starts | Memory limit reached |
| REQ-18 | Costly function | f(x) is a sum of 10,000 terms, g(x) = f(x)+f(x): g(1) | ends within the limits of story 14 | Break |
| REQ-18 | Error in a cell | f(x) = 1÷x at 0 | Error in this cell, the others stay | none |
| REQ-18 | Unfinished entry | 12+ on the home screen, table 1, 2nd [quit] | 12+ waits | none |
| REQ-15 | Negative coefficients | LinReg with a = −2, b = −5 | the text `⁻2*x-5` | none |
| REQ-15 | Regression fails | RegEQ→ f(x), one point | f(x) of before | Statistics |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- `:153` `UsesEditLine`, `Entry`, `TypesClassic`; `:160` `Press` with 2nd [quit] and, at its end, what typing starts; `:279` `PressWithoutMenu`; `PressForEntry` (key Table is free); `PressInHistory` hands other keys to `PressAtHome`; `PressAtError`; `PressInPages`, `Perform`, `ClosePages`; `PressInRecallMenu` as the pattern of the menu; `CalculateStatistics`; `EvaluateEditLine` and `Evaluate`, the two calls of the evaluator; `TakeOver`, `OpenCell`, `ToggleCell` as the pattern of an x; `CloseEditor`; `Reset`; `BuildScreen`
- `SetupPages.cs` -- base of the pages of OPS and DISTR: rows, moving, `CheckFields`; its result page is not needed here
- `Evaluator.cs` -- `Surroundings` (`Variables`, `Terms`, `Term`, `IsCheck`); `Evaluate` finds ÷ and fraction signs in all items to choose the form; `CheckSyntax`; `Function`; `EvaluateSeries` hides x in the same way; `Spend` counts only inside a `Term`
- `Items.cs` -- `Symbol.Functions`, `IsFunction`, `IsOpen`; the templates for the equations
- `Regression.cs`, `Statistics.cs`, `StatSetup.cs:19` -- the coefficients with 13 digits (`StatValue.Number`); RegEQ→ is the last row of `_rows`
- `StatFormat.cs` `AllDigits`, `Ti30xResult.cs:216` `DigitRow` -- a number as text and as symbols
- `CellFormat.cs`, `ClassicForm.cs` -- a value in a cell and in the line below
- `Screens.cs` -- `:101` `Home` with `EntryLine` and `DrawCut`; `:152` the messages; `:234` `TabMenu`, `Items`; `:372` `Page` with `DrawChoice`, `DrawField`; `:652` `Data` with the lines of the columns
- `Ti30xError.cs` -- two new messages: Invalid function, Memory limit reached
- `tests/cases/ti-30x-plus.json:76, 448` -- press table; `:519` is the regression of p. 40
- `tests/Calcseum.Ti30xPlus.Tests/` -- `Keys.cs` (text form), `SharedCaseTests.cs` (counts of the examples), `PageDots.cs`, `DistributionPageTests.cs` (layout tests), `ClassicTests.cs` (skips pages with ↑)

## Tasks & Acceptance

**Execution:**
- [x] `Functions.cs` (new), `Items.cs`, `Evaluator.cs`, `Ti30xError.cs` with `FunctionTests.cs` (new) -- the two texts, their checks, and f( and g( in every entry -- REQ-18
- [x] `Ti30xCalculator.cs`, `Screens.cs` -- tracer bullet: the menu, the page f(x)=, and f(8) on the home screen -- REQ-18
- [x] `TableSetup.cs` (new), `FunctionTable.cs` (new), the same files -- g(x)=, TABLE SETUP, and the table with Auto, then with `x = ?` -- REQ-18
- [x] the same files -- the menu from the data editor, the pages of OPS and DISTR, and the table itself -- REQ-18
- [x] `Regression.cs`, `StatSetup.cs`, `Ti30xCalculator.cs` -- RegEQ→ stores the equation -- REQ-15
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Verification, and the matrix with its source; layout tests with the measures; a click test of p. 50 -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-18: WHEN the user follows the example of p. 51 and 52 to its end, the TI-30X Plus shall show −1 in both columns at x = 3.
- REQ-15: WHEN the user follows the example of p. 40 to its end, the TI-30X Plus shall show 9.87526, 14.81122, and 22.21432.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the change named under Always.

## Implementation Notes

- The new screens are in `ScreensOfTable.cs`, a second file of the partial class `Screens`. `Ti30xCalculator` has `_opened` (home, data editor, function, table) in place of `_isEditorOpen`.
- Nesting: without a further limit, 50 open functions in the entry and in each text ended the process with a stack overflow. `Evaluator.CheckNesting` counts the limit of 50 across the entry and the functions, which then gives Expression is too long.
- A stack overflow ends the test process, and `dotnet test` then reports only the tests before it, without a hint. Compare the total with `--list-tests`.
- → in a typed x of the table gives Syntax: the plan forbids that a table changes a variable, and a cell of the data editor would store.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `TableSetup.cs`: CALC accepts functions that open more than 50 parentheses together | low | patch, fixed | CALC checked each text alone, and `ValueOf` turned the error into Error in every cell. CALC now shows Expression is too long. |
| `FunctionTable.cs`: each cell has its own limit of work, and Break becomes Error | medium | patch, fixed | Six costly cells could take about 12 seconds, and the own choices ask for Break. All cells of one key press now share one count, and after Break the table is as before. |
| `ti30x-behaviour.md`: nothing says that a changed function calculates no list | low | patch, fixed | The behaviour follows the rule for variables of story 18; it is now written down and tested. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **f( in the evaluator:** the argument is evaluated first; then the text runs with `Variables` that give it for x and pass on all other names, as in `EvaluateSeries`. Do not paste the text into the entry: that would evaluate the argument once for each x and break its precedence.
- **Form of the result:** ÷ and the fraction signs of all functions that the entry reaches count as those of the entry itself, else f(2) of x÷4 would become a fraction.
- **Work of a function:** its text always runs inside a `Term`, so that `Spend` counts it; one that is not in a loop must not change the count of the terms.
- **Circle:** find it from the texts before anything is evaluated: f uses f, or f and g use each other. The evaluator then needs no depth limit of its own.
- **Checks in one place:** `Functions` answers for a text what is wrong with it: Syntax, also for → and a conversion, then Invalid function, then the circle. CALC and an entry with f( both ask it.
- **Where the pages live:** TABLE SETUP is a `SetupPages`, kept by the calculator, so that its texts and its choice stay; only what differs is new: ▲ on Start, and where CALC goes. The pages of the functions are none: they type in the set mode, so `TypesClassic` must not follow from `UsesEditLine` there. Keep the edit line for them, and one state for what is open, beside `_typed`.
- **A long text:** the page opens with the cursor at the start and ▸ at the end (p. 40). `EntryLine` shows no ▸; the page needs it while the text goes on at the right.
- **The table:** `FunctionTable` knows no keys. It keeps each row that was calculated, with its number k, so that rand and a changed form stay while it is open. A cell holds a result or no value; Error is only drawn.
- **Equation of a regression:** each `Regression` builds its row of symbols from its coefficients and the mode, beside `_estimateY`. A number goes in through `AllDigits`, with ⁻ for its signs.
- **Drawing:** the table shares the lines of the columns with `Data`. `Screens.cs` has over 1000 lines: put the new screens into a second file of a partial class.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the example of p. 50 by mouse
- `git status` and the diff: no picture or page of the guidebook
