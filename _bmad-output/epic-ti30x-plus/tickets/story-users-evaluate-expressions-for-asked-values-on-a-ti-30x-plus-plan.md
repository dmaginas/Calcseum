---
title: 'Users evaluate expressions for asked values on a TI-30X Plus'
type: feature
ticket: '23'
created: '2026-12-31'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'low'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-evaluate-expressions-for-asked-values-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-33, INV-1, INV-2, INV-3

**Problem:** 2nd [expr-eval] does nothing.

**Approach:** 2nd [expr-eval] opens the page `Expr=`, which works as the page `op=`. enter on it asks for the variables of the expression in the order x, y, z, t, a, b, c, d, stores each confirmed value, and then evaluates the expression on the home screen as enter does.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 23 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- Only a confirmed value is stored; a value is evaluated when it is confirmed.
- The cases of the earlier stories pass unchanged.

**Never:**
- Complex numbers and the second half of the example of p. 55 (5), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-33 | Example of p. 54 and 55 | every row of Examples | the listed screen | none |
| REQ-33 | Variable inside a template | `Expr=` with x in a numerator and under a root | x asked once | none |
| REQ-33 | Constant beside a variable | `Expr=2c` with the constant c, and `2c` with the variable c | only the variable is asked | none |
| REQ-33 | Function | `Expr=f(2)+y` with f(x) = x² | only y asked; f keeps its own x | none |
| REQ-33 | Exact value kept | x = √8 confirmed, then RECALL VAR | `1:x=2√2` | none |
| REQ-33 | Value too long | a value of 300 symbols, then one more key | the chequered cursor | none |
| REQ-33 | Error in the value | `x=1÷0` | Division by 0; clear gives `x=1/0` again | the question stays |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- `Opened` gets `Expression`; `TypesClassic` and `PutAnswerFirst` treat it as `Opened.Operation`; `Press` routes it to `PressOnTextPage` (enter, ▼, ▲, clear); `PressAtHome` takes 2nd + `Ti30xKey.Table` (2nd [expr-eval]) beside 2nd [set op]; `PressInHistory` hands other keys to `PressAtHome`, so the marked pair must be read before the history closes (`MarkedPair`, `IsEntryMarked`, `ForPaste` as in `Paste`); `OpenOperation`, `StoreOperation`, `_operation` as the pattern; `EvaluateEditLine` evaluates a value and returns the target of →; `Evaluate(Row entry, Row line, int? count)` puts the entry back after an error; `Store`, `_variables`, `Symbol.Variables`; `PressAtError` with clear; `CloseEditor`; `Reset`; `BuildScreen`
- `Items.cs` -- `Symbol.IsVariable` (a physical constant has `ConstantMark` and is no variable), `Symbol.IsConversion`, `Row`, `Template.Fields`
- `ScreensOfTable.cs` -- `Operation` and `TextPage`: the page with its hint; `Function` draws ↑ with `PageArrowLeft` and `PageUpTop`
- `Ti30xError.cs` -- no new message
- `tests/cases/ti-30x-plus.json` -- shared cases with their source; `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- names of the keys, `[expr-eval]` new; `SharedCaseTests.cs` counts the examples; `StoredOperationTests.cs`, `FunctionTablePageTests.cs`, and `PageDots.cs` as the pattern for page and measures; `tests/Calcseum.Ti30xPlus.Plugin.Tests/Ti30xWindowTests.cs` for the click test

## Tasks & Acceptance

**Execution:**
- [ ] `Ti30xCalculator.cs`, `ScreensOfTable.cs` -- tracer bullet: the page `Expr=` with its hint, 2 x + z, the questions of x and z, and the result of p. 55 -- REQ-33
- [ ] the same files -- entry and marked history taken, the kept expression, ▲ back, 2nd [quit], errors in a value and in the expression, → and conversions, i until story 5 -- REQ-33
- [ ] the same files -- CLASSIC, the menus on the page and in a question, the keys that do nothing elsewhere, reset -- REQ-33
- [ ] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Verification, and the matrix with its source; layout tests with the measures; a click test of the example of p. 54 -- proof
- [ ] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-33: WHEN the user follows the first half of the example of p. 54 and 55, the TI-30X Plus shall show `2x+z` with 1+6√3 over 2.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass unchanged.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

- **Page:** `Opened.Expression` with `_expression` (the kept text) and `_asked`, the index of the variable asked, null while the page is shown. The page and the questions use `_editLine` and `PressOnTextPage`, as `op=` does; the page opens with the cursor at the end (own choice of story 23, unlike `op=`).
- **Taking the entry:** when 2nd [expr-eval] opens, the home entry moves into `_expression` and the home line is empty, but a copy waits: 2nd [quit] on the page or on a question puts it back. A marked pair comes as `Paste` takes it.
- **Variables:** collect them once on enter, from the whole row and all fields of its templates, in the order of `Symbol.Variables`. No variable: evaluate at once.
- **Question:** `_editLine` gets the stored value in its shown exact form, `Ti30xResult.Shown`, cursor at the end. Confirming evaluates it with `EvaluateEditLine`; a target of →, a conversion, or i gives Syntax before anything is stored. An error keeps the question: clear after it goes back there, as `_isStatError` does for its screens.
- **Expression:** enter on an empty page does nothing. A → in the expression gives Syntax before any question; a conversion at its end works.
- **Result:** close the page, then call `Evaluate(entry, WithParentheses(line))` on the home entry, so that history, `ans`, and an error with the entry on the home line work as for enter.
- **Screen:** a question shows `x=` with the value, ↑ at the top of the first line and ↓ at the bottom; share `TextPage` and pass the name and the arrows.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the example of p. 54 by mouse
- `git status` and the diff: no picture or page of the guidebook
