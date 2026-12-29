---
title: 'Users keep values in variables on a TI-30X Plus'
type: feature
ticket: '10'
created: '2026-12-29'
status: built
baseline_revision: 'b93c604ef138fd758b7b9e1a183658e3966f8b00'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-keep-values-in-variables-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-10, REQ-14, INV-1, INV-2, INV-3

**Problem:** The TI-30X Plus of story 2 has no memory: sto→, the x key, recall, and clear var do nothing. The stories 3, 4, and 9 need the eight variables.

**Approach:** The calculator keeps eight variables, each with the result it got. sto→ types `→`, the x key types a variable by multi-tap, enter stores the value of the entry before `→v`, and two new menus, RECALL VAR and CLEAR VAR, read and clear them.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md (`G p. 12`, `D28`, or `Own choice: …`); what no source shows goes under a new section "Own choices of story 10" there.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- The cases of the stories 1 and 2 stay unchanged, except the case "keys of later stories do nothing", which loses x and sto→.

**Never:**
- ENG and the MODE menu (story 11); iPart, fPart, and rand (story 9); variables written by statistics, the table, or the expression evaluator (stories 3, 4); keeping the variables after a restart (story 6); the italic x and the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

"Examples" and "Dn" are the table and the readings of ti30x-behaviour.md; the rows of the table Verification of the story are all binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-14 | Examples of story 10 | every row | the listed entry, result, and menu | none |
| REQ-08 | Multi-tap x | x 1–9 times; 5→x, 2 enter, x; x ▶ x x | x…d, x; `x` gives 5; `xy` gives 0 (D27); ▸ while it lasts | none |
| REQ-14 | Exact values | √8, 1/3, π stored and recalled | `1:x=2√2`, `2:y=1/3`, `3↓z=π`; pasted and evaluated exact (D28) | none |
| REQ-14 | Menu | 2÷3→x, 1E50→y, recall ▼×7, clear; recall 8 | `0.666666667`, `1E50`; `8:d=0`; home as it was; d pasted at once (D29) | clear, quit |
| REQ-10, 14 | → edges | D30, D30b rows | `ans→x` with 0; Syntax ×4; in a template sto→ types nothing | clear |
| REQ-14 | Clear var | D31 rows | `7+` kept, x = 0, ans 5; 2:No leaves | none |
| REQ-14 | Leave and use | D32 rows; reset | home with `2→x`; ◀ ▶ nothing; `4`; `2◂▸` with `2`; x = 0 after reset (p. 11) | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- `Press` (multi-tap of π e i: `_multiTap`, `TapConstant`), `PressAtHome`, `PressSecondAtHome` (Store and Variable keys do nothing now), `Mode` and `PressInResetMenu` (pattern for the two menus), `Paste` (pattern for recall), `Reset`, `AddToHistory`, `BuildScreen`
- `src/Calcseum.Ti30xPlus/Evaluator.cs` -- `Evaluate(entry, answer)`: the conversion at the end (pattern for `→v`), `Primary` (`Answer`, `Pi`), `StartsOperand`; gets the variables beside `answer`
- `src/Calcseum.Ti30xPlus/Items.cs` -- `Symbol` constants and `IsConstant`; add `→` and the eight variables
- `src/Calcseum.Ti30xPlus/Entry.cs` -- `Type`, `Before`, `ReplaceBefore`, `Paste`, `CountOperand` (what a template takes); `Row.Owner` tells a field of a template
- `src/Calcseum.Ti30xPlus/Ti30xResult.cs` -- `Answer` (what a variable keeps) and `Shown` (what the menu shows and recall pastes)
- `src/Calcseum.Ti30xPlus/Screens.cs:95` `ResetMenu`, `Fixed`, and `Layout.Row` -- menus and the dots of a shown value
- `src/Calcseum.Ti30xPlus/DotFont.cs` -- the glyph `→`, and `↑` `↓` if missing
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- `sto→`, `x`, `recall`; add a one-word label for 2nd [clear var]
- `tests/cases/ti-30x-plus.json` -- the case "REQ-08 2nd, Own choice: keys of later stories do nothing"

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Ti30xPlus/Items.cs`, `Ti30xCalculator.cs`, `Evaluator.cs`, `DotFont.cs` -- tracer bullet: `15 sto→ x enter` gives `15→x` with `15`, then `x enter` gives 15 -- fixes the variable store and the `→` symbol
- [x] `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs`, `Entry.cs` -- multi-tap of x, ans before sto→ on an empty line, sto→ ignored in a template field, the variables in implied multiplication and in what a template takes, reset clears them -- REQ-08, REQ-14
- [x] `src/Calcseum.Ti30xPlus/Evaluator.cs` -- `→v` only at the end, one variable, outside parentheses, once; else Syntax -- REQ-10
- [x] `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs`, `Screens.cs` -- menus RECALL VAR and CLEAR VAR with keys, scrolling, paste, and leaving -- REQ-14
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples of story 10 and of Verification of the story, each own choice with its source; layout tests for RECALL VAR with `2√2` and with `↑` `↓`; a click test for sto→ and recall -- proof
- [x] `_bmad-output/epic-ti30x-plus/ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- "Own choices of story 10"; state of the model -- documentation

**Acceptance Criteria:**
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- REQ-14: WHEN the user types 15 sto→ x enter, then 2nd [recall] enter x² enter, the TI-30X Plus shall show `15²` with `225`.
- INV-2: The cases of the stories 1 and 2 shall pass, except the one case named under Always.

## Implementation Notes

- `Evaluator.Evaluate` returns the result and the variable of `→v`; `FindStore` checks the place of → (one, at the end, outside open parentheses). The evaluator reads the variables through a `Func<char, Value>` beside `ans`.
- The multi-tap keeps the key that started it (`Ti30xKey? _multiTap`), and `Tap` cycles `πei` or `xyztabcd` (`Symbol.Variables`, a constant string).
- `Screens.Menu` draws RESET and CLEAR VAR; `Screens.RecallMenu` draws RECALL VAR, with `Screens.OneLine` for a shown result in one line. New glyphs: `→ ↑ ↓ = √`.
- Keys of the tests: `2nd recall` and `2nd clrvar`.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| README.md:406 still lists variables (and exact roots and π) as later | low | patch | The line stands right under the new bullet Variables; a doc correction. |
| Opening RECALL VAR or CLEAR VAR ends 2nd [insert] | low | reject | Every key that does not type ends insert mode in this engine, also 2nd [quit] and 2nd ▲ into the history; "the entry as it was" in D29, D31, D32 means its contents and cursor, which stay. |
| CLEAR VAR takes 1 and 2 also after 2nd | low | reject | Real, but the menu RESET has the same behaviour from story 1, and 2nd 1 inside the menu is unlikely; the fix adds a guard. |
| `Screens.OneLine` throws for other templates | false | reject | `Ti30xResult` builds only fractions and square roots without an index today; no stored value can reach the throw, and a loud failure there is intended. |
| Text form of RECALL VAR holds more than the dots show | low | patch | `texts` keeps the whole item while the dots cut at 15 places; the own choice "Text form" says "as it is shown". Doc correction. |
| `Entry.ReplaceBefore` comment names only π e i | low | patch | `Tap` uses it for x too; a comment correction. |

## Design Notes

- **Store:** the calculator keeps eight `Ti30xResult`s, all of 0 at the start and after reset and clear var. A variable is evaluated as its `Answer`, and the menu shows and recall pastes its `Shown` row. enter on `…→v` evaluates the part before `→`, shows that result as the result of the line, stores it into v, and sets `ans` as for every result (p. 12, 13).
- **→ in the entry:** the symbol `→` followed by one variable must be the last two items of the top row; a conversion (▸f◂▸d, ◂▸) may stand just before `→` (level 12 before 13, own choice). Anything else with `→` is Syntax (D30). sto→ in a field of a template is refused without the chequered cursor (D30b).
- **Multi-tap:** generalise the π e i multi-tap to the key that started it: the x key cycles x→y→z→t→a→b→c→d→x (D27), ▶ ends it, any other key ends it and works. The status ▸ is the same flag.
- **Variables as operands:** like `ans` and π: implied multiplication before and after them (own choice: 2x is 2·x; D27 shows xy), and the templates take them.
- **RECALL VAR (own choices where marked):** line 1 the title inverted; lines 2–4 three items `n:v=value`, the number of the chosen one inverted. The colon of the last visible item is `↓` while items follow (p. 12, D28), and the colon of the first visible item is `↑` while items lie above (own choice). The value is the `Shown` row in the normal font, with a fraction in one line as `1/3` (D28); a value too wide is cut at the right with `▸`, as a long history line (own choice). ▲ ▼ move the choice and scroll, 1–8 paste at once (D29), enter pastes the chosen one, ◀ ▶ do nothing (D32), clear and 2nd [quit] go back to the home screen as it was (D29, D32). The paste goes through `Entry.Paste`, so a fifth level or a too long entry is refused as for the history.
- **CLEAR VAR:** like the menu RESET: `CLEAR VAR`, `1:Yes`, `2:No`, ▲ ▼ enter; 1 clears and goes back, 2, clear, and quit go back; the entry stays (D31).
- Golden: `"2nd clrvar 1 15 sto→ x enter [15→x|15] 2nd recall <RECALL VAR; 1:x=15; 2:y=0; 3↓z=0> enter x² enter [15²|225]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 10 by mouse
- `git status` and the diff: no picture or page of the guidebook
