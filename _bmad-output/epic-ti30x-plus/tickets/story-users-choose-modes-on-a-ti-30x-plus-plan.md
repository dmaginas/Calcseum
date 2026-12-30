---
title: 'Users choose modes on a TI-30X Plus'
type: feature
ticket: '11'
created: '2026-12-30'
status: built
baseline_revision: '74a53acb4cf270a5fad3d049a8a899abda048e22'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-choose-modes-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, INV-1, INV-2, INV-3

**Problem:** The key mode does nothing, and every decimal result has the form of NORMAL and FLOAT. The stories 5, 9, and 12 need the MODE menu.

**Approach:** The calculator keeps the angle unit, the notation, and the number of decimals. A MODE menu of two pages sets them; the status line shows them, and new decimal results and RECALL VAR follow them.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md (`G p. 18`, `D27`, or `Own choice: …`). A gap that the section Own choices of story 11 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- The cases of the stories 1, 2, and 10 stay unchanged, except "keys of later stories do nothing", which loses mode.

**Never:**
- Classic (story 12); the effect of the angle unit (story 9); complex formats and number bases (story 5); keeping the modes after a restart (story 6); the faint status signs of the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding; "Examples" is the table for story 11 in ti30x-behaviour.md.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11 | Examples | every row | the listed entry, result, status line, and menu | none |
| REQ-11 | Menu | open, move over both pages, ends of rows, enter | one chosen item, set items inverted, menu stays open | an item not built: the setting stays |
| REQ-11 | Leave | `7+`, mode ▶ enter, clear or 2nd [quit] | `7+` kept, RAD | none |
| REQ-11 | SCI, ENG | 5, 0, 2 ÷ 3, 0.00012, 999.99999999999 | as in the story | none |
| REQ-11 | FIX | whole, small, negative small, too many digits, 1E12, with SCI and ENG | as in the story | fewer decimals |
| REQ-11 | Full value | FIX 2: 1/3 toggled twice; 2 ÷ 3 in x, then FLOAT | 1/3 again; 0.666666667; old lines unchanged | none |
| REQ-11 | Reset | RADIAN, ENG, FIX 2, 2nd [reset] 2 | the defaults | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Ti30xPlus/Ti30xResult.cs` -- `FormatDecimal`, `FormatFixed`: the form of NORMAL and FLOAT, stays as it is; `Shown` is what the history draws and pastes; `IsExact` and `CanToggle` tell which results keep their form
- `src/Calcseum.Ti30xPlus/Ti30xNumber.cs` -- `RoundTo`, `RoundToPlaces` (ties away from zero), `FirstExponent`: reuse for all forms
- `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- enum `Mode` and `PressInClearVarMenu` (pattern of a menu), `PressAtHome` (no case for `Ti30xKey.Mode` yet), `Evaluate` and `ToggleLast` (make a `HistoryPair`), `Recall`, `Reset`, `BuildScreen`
- `src/Calcseum.Ti30xPlus/Evaluator.cs` -- needs no change: it returns results in NORMAL and FLOAT
- `src/Calcseum.Ti30xPlus/Screens.cs` -- `Home`, `Fixed`, and `RecallMenu` set `Deg: true`
- `src/Calcseum.Ti30xPlus/Ti30xScreen.cs` -- `Deg`; used in `DotDisplay.cs:84`, `Keys.cs:152`, `LayoutTests.cs:19`, `Ti30xWindowTests.cs:32`
- `src/Calcseum.Ti30xPlus/DotFont.cs` -- glyphs of 5 × 7; add `∠` and `θ`, and capitals that the menu lacks
- `tests/cases/ti-30x-plus.json:76` -- the case that presses mode

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Ti30xPlus/NumberFormat.cs` (new), `Ti30xResult.cs` -- the settings notation and decimals, and a decimal result in this form -- REQ-11 SCI, ENG, FIX
- [x] `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs`, `Screens.cs`, `Ti30xScreen.cs`, `DotFont.cs` -- the settings, the MODE menu with its keys and drawing, the status signs, new lines and RECALL VAR in the set form, reset -- REQ-11
- [x] `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs` -- FIX, SCI or ENG, and DEG, RAD, or GRAD in the status line, placed as on p. 5, 13, and 24 -- REQ-11 Status line
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of the number forms, also negative and at the rounding limits; a layout test of both menu pages (inverted, underlined, inside 192 dots); a click test for mode -- proof
- [x] `_bmad-output/epic-ti30x-plus/ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices; state of the model -- documentation

**Acceptance Criteria:**
- REQ-11: WHEN the user presses mode ▼ ▶ ▶ enter clear and types 350 × 560 enter, the TI-30X Plus shall show `196E3` with ENG in the status line.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- INV-2: The cases of the stories 1, 2, and 10 shall pass, except the one case named under Always.

## Implementation Notes

- `ModeMenu.cs` (new) holds the table of rows and items and the settings; `BuildScreen` adds the mode signs to every screen in one place.
- The guidebook was read (p. 4, 5, 13, 24) for the places of the status signs and the rows of the menu; no picture of it is in the repository.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A value that rounds up at the end of the range shows `1E100` | low | reject | Real, and `FormatDecimal` did it before; only from 9.5E99 on, and a guard adds complexity. The behaviour document names it. |
| RECALL VAR cuts off the exponent in SCI and ENG | medium | patch | `1:x=6.666666667▸` for 0.667 misleads, and these modes make it common. The exponent now stays behind the ▸; a layout test shows it. Patched by the main session. |
| Two rows of Examples do not check that the result stands in the next line | low | patch | The form `[entry\|result]` accepts both places; the cases now check all lines. |

## Design Notes

- **One place for the form:** `Ti30xResult` is built in NORMAL and FLOAT as today, and gets a method that returns it with `Shown` in a given `NumberFormat`; an exact result and `i` return themselves. The calculator calls it once when it adds a line to the history, so earlier lines keep their form. The variables keep the plain result: RECALL VAR draws it in the set form, and the paste takes the plain `Shown` (p. 13: menu `196E3`, paste `196000`).
- **Toggle:** `ToggleLast` copies the shown row of the last line and toggles its full `Value`, so `0.33◂▸` gives 1/3. enter on the empty line after it evaluates the shown digits, as D18 shows for `2.828427125◂▸`.
- **Menu:** a constant table of rows and items; an item without a built function has no setter, and enter does nothing. The state is the chosen row and item; the page follows from the row (0–3, 4–5). mode opens it on row 0, item 0, from the home screen and the history; in the menu itself, mode without 2nd does nothing.
- **Screen:** `Deg` is replaced by the angle unit, the notation, and whether FIX is set. All screens show them; after a reset only DEG remains (D2).
- **Text form for tests:** the set item stands in `[ ]`, `›` stands before the chosen one, and the page arrow at the end of its row:
  `<›[DEGREE] RADIAN GRADIAN; [NORMAL] SCI ENG; [FLOAT] 0 1 2 3 4 5 6 7 8 9; [REAL] a+bi r∠θ ↓>`
  Signs: `{FIX SCI DEG ▲}`, in the order of the status line.
- Golden: `"mode ▼ ▶ enter clear 4 EE 2 × 6 EE (−) 1 enter [4E2*6E⁻1|2.4E2] {SCI DEG ▲}"`; whether ▲ is lit follows the present rule.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 11 by mouse
- `git status` and the diff: no picture or page of the guidebook
