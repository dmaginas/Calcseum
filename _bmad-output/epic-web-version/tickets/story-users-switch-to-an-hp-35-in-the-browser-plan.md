---
title: 'Users switch to an HP-35 in the browser'
type: feature
ticket: '2'
created: '2026-12-25'
status: built
baseline_revision: '0794d4638f8034ccaf57a4be9a874cf9934acab2'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-switch-to-an-hp-35-in-the-browser.md', '_bmad-output/epic-hp35-simulator/hp35-behaviour.md', '_bmad-output/epic-hp35-simulator/hp35-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-02, REQ-03, REQ-04, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-13, REQ-17, REQ-25, REQ-26, REQ-27, REQ-30, REQ-31, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The web version has only the Datamath. It has no second model, no memory of the last one, and no answer to a failed load.

**Approach:** Port the HP-35 simulator and its drawing from C# into `web/models/hp-35`, tested with the same case files. Complete the app around it: last model, message after a failed load, line about the engine.

## Boundaries & Constraints

**Always:**
- INV-1: no logo of the manufacturer, scan, ROM, or foreign emulator code; the name plate says `CALCSEUM 35`.
- INV-2: each shared case keeps the source that it has today.
- INV-3: the engine is plain TypeScript with `BigInt`: no Svelte, page, timer, or global state.
- INV-4: `web/src` names no model except the start model `HP-35`.
- INV-5: both engines pass the same files.
- INV-6: static files only; no request to another server.

**Never:**
- Changes to the desktop app or its engines. Of its tests, only the place of the HP-35 cases changes.
- Changes to the Datamath, except its line about the engine and the start of its browser tests.
- ROM file, emulator, or a reason in the line about the engine (story 3).
- A new library in the site, a publication.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-02 | On demand | first visit; Datamath chosen; reload | code of the HP-35 only; then the Datamath too; after the reload the Datamath only | none |
| REQ-03 | Load fails, also at the start | code of a model not reachable | `The HP-35 could not be loaded. Reload the page or choose another model.` with the name of the model; no calculator | the menu offers all models; another one appears without the message |
| REQ-03 | Late failure | a slow load fails after another choice | the other model stays, no message | none |
| REQ-04 | Switching | HP-35 with numbers, or OFF; Datamath; HP-35 | on, `0.`, stack and memory empty | the current model chosen again: numbers stay |
| REQ-06, REQ-26 | Start | last model stored; none or unknown; HP-35 missing too | this one, also if its load failed; HP-35; first by name | storage refused: HP-35, switching works, no message |
| REQ-17 | Menu open | each model | grey line `Simulator` below the models, not a button | none |
| REQ-08, REQ-31 | Windows | 360×640, 1024×600; 1920×1080 | whole, 1490:2470, no scrolling; 760 high, Datamath 715 | none |
| REQ-30 | Label | 360×640, 1920×1080 | `HP-35`, `1972`; does not cover the calculator | none |
| REQ-09 | Mouse, touch | each of the 35 keys | counts once, when it goes down, and is drawn down | right button: nothing |
| REQ-09 | Gap between keys | touch just before its middle, 360×640; mouse click there | the nearer key; nothing | none |
| REQ-09 | Switch by touch | both ends of its 44 pixels, 360×640 | the switch moves, no key is pressed | none |
| REQ-10 | Computer keyboard | each row of the table, letters also with Shift | the calculator key of the desktop app | with Ctrl, Alt, Meta: nothing |
| REQ-10 | Held key | repeated keydown; the window loses the focus | counts once; goes up | none |
| REQ-11, REQ-13 | Shared files | 265 cases, 35 keys after an error, the function values | both engines show each value, also the blinking | a wrong value fails both |
| REQ-13 | Times | any key; `1 ↑ 0 ÷`, then CLx | dark for 50 ms; `0.` blinks 200 ms on, 200 ms off, then stays | OFF while it blinks: stays dark |
| REQ-13 | Switch | numbers, STO, OFF, a key, ON | dark; dark; `0.`, RCL and R↓ show `0.` | none |
| REQ-13 | Speed | arguments of the C# speed test, in each browser | each result in less than 100 ms | none |
| REQ-27 | Built folder | `licences.txt` | also the licences of Arimo and Tinos | the build fails if one is missing |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Hp35/{Hp35Calculator,Hp35Number,Hp35Functions,Hp35DisplayFormat,NumberEntry,Hp35Key}.cs` -- the engine to port one to one; `Emulator/` stays out. C# and `BigInt` divide alike, toward zero. -0 is a sign flag, not a number
- `src/Calcseum.Hp35.Plugin/{CaseDrawing,KeyPlace,KeyLabel,CalculatorKey,SevenSegmentDisplay,PowerSwitch}.cs` -- all paths, places, and colours; the path strings are valid SVG
- `src/Calcseum.Hp35.Plugin/{Hp35View,ComputerKeyboard}.cs` -- times (50 and 200 ms), held keys, switch
- `tests/Calcseum.Hp35.Tests/{Hp35CalculatorTests,Hp35FunctionsTests,Hp35NumberTests,Keys}.cs` -- 265 rows (5 in `DisplayHasFifteenPositions`), `EveryKeyEndsTheBlinking`, and the mpmath values. `Keys` is used by the emulator tests too
- `tests/Calcseum.Hp35.Plugin.Tests/{LookTests,OperationTests,MainWindowTests}.cs` -- pattern and measures for the browser tests
- `tests/Calcseum.Datamath.Tests/{SharedCase,DatamathCalculatorTests}.cs`, its `.csproj` -- how C# reads a case file
- `web/models/datamath/` -- pattern for a model, its engine tests, `page.ts`, and `*.e2e.ts`. Its tests open `/` and expect the Datamath as start model and as the only one
- `web/src/{App,Menu,Showcase}.svelte`, `web/src/{model,models}.ts` -- `show()` has no `catch`; `chooseStartModel` knows no last model
- `src/Calcseum.App/{StartWindow,LastModelFile}.cs` -- the same rules on the desktop
- `web/licences.ts` -- takes libraries only; `web/tests/build-sites.ts` -- builds the copies for the tests
- `scripts/draw-icon.py` -- pattern for a script with `uv`
- `README.md` (two paragraphs at its end are read by scripts: keep them), `BUILD.md`

## Tasks & Acceptance

**Execution:**
- [x] `tests/cases/hp-35.json`, `tests/cases/hp-35-functions.json`, `tests/Calcseum.Hp35.Tests/` -- move the cases by script and compare them with the old ones; the C# tests read the files -- REQ-11
- [x] `web/models/hp-35/{calculator,number,number-entry,functions,display-format,key}.ts` with tests -- port of the engine -- REQ-13
- [x] `scripts/extract-glyphs.py`, `web/models/hp-35/{arimo,tinos}.glyphs.ts` with `*.glyphs.licence.txt` -- outlines and widths of the letters used -- REQ-07
- [x] `web/licences.ts` with tests -- each module `*.glyphs.ts` in the site needs its licence file beside it; a font file in the site stops the build -- REQ-27
- [x] `web/models/hp-35/` -- drawing, labels, keys, switch, display with its times, computer keyboard, `model.json`, `index.ts` (760) -- REQ-07, REQ-09, REQ-10, REQ-13
- [x] `web/src/{model,models}.ts`, `web/src/last-model.ts`, `web/src/{App,Menu,Showcase}.svelte`, `web/models/datamath/Datamath.svelte`, `web/tests/second-model/` -- last model, failed load, line about the engine -- REQ-03, REQ-06, REQ-17, REQ-26
- [x] `web/tests/`, `web/models/*/*.e2e.ts`, `web/models/datamath/page.ts` -- browser tests of the matrix; the Datamath tests store their model first; a site without the HP-35 starts with the Datamath -- all
- [x] `README.md`, `BUILD.md` -- both models, choice, last model, engine line, case files, letters -- REQ-25

**Acceptance Criteria:**
- REQ-07: The web app shall draw the parts at the places, in the sizes, and in the colours of hp35-look.md, tested by pixels as in `LookTests`.
- REQ-07: Each of the 13 characters shall light its segments at each of the 15 positions.
- INV-6: WHILE the user calculates, the page shall send no request.
- `dotnet test Calcseum.slnx` shall pass.

## Implementation Notes

- `tests/cases/hp-35.json` has 300 rows: the 265 old ones, and one for each of the 35 keys after an error (group `EveryKeyEndsTheBlinking`). `hp-35-functions.json` has 69.
- "Each character at each position" cannot be reached with the calculator alone, so `web/tests/hp-35-display` is a model only for the tests that shows the display component. It is built into a site of its own.
- The touch area of the switch is x 353.5-583.5, y 430-579 units: 44 pixels at 360 x 640 and one more at each end, because Firefox cuts the places of touches to whole pixels.
- A model whose load failed can be chosen again in the menu, which tries again.
- The shadow of the showcase begins 11 % instead of 9 % inside the drawing: beside the narrow top of the HP-35, its hard inner edge was visible.
- The static drawing is no layer of its own: a key press took 10 to 46 ms, two frames included, with a processor slowed down six times.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-25): high 0, medium 2, low 2, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| The filled shadow shows an empty grey box while a model loads | medium | patch | `Showcase.svelte` renders `.calculator` also without code, and its `::before` now has a background. Seen by everyone at each start on a slow connection. |
| The colours of the segments and labels are tested only as light or dark | low | patch | `look.e2e.ts` checks `red > 200` and `red > 150`. The colours are right today; the criterion asks for a test of them. |
| No test covers choosing a failed model again with the connection back | low | patch | The tests either keep the failure or reload. A browser may keep a failed import, so the note is unproven. |
| Own look at the pictures: the filled shadow has a hard edge beside the top of the HP-35 | medium | patch | Visible at 1000 × 900 and 360 × 640. The fill is gone, and the area lies completely behind both cases. |

## Design Notes

- **Letters as paths:** the desktop fonts have 1 MB for about 40 letters. A script writes their outlines and widths into small modules, so no font file is loaded and the labels do not jump. They stay under the OFL, so its text goes into `licences.txt`. The script is run by hand; its output is committed.
- **Case files:** `{ "group": "…", "source": "M p. 14", "keys": "CLx CHS 3", "displays": "-0. -3." }`, in the present notation: the displays belong to the last keys, `*` means blinking, `|` stands before the exponent. The 5 rows with all positions have `"display"` instead. The function values have a file of their own, with the source mpmath.
- **Diagonal gradients:** Avalonia measures them in real units. In SVG they need `userSpaceOnUse`; `objectBoundingBox` would skew them.
- **Grain:** 8000 spots from a small generator with a fixed seed; the places need not be those of .NET. If a key press gets slow, make the static drawing a layer of its own.
- **Touch:** the area of a key for touch reaches to the middle of each gap, at the outer edges as far as inside. At 360 × 640, a pixel is 4.82 units: the area of the switch is at least 213 units wide and ends above the areas of the first row (y 579). It is only for touch.
- **Line about the engine:** the component offers `getEngineLine()`; the app reads it each time the menu opens, because story 3 changes it while the model runs.
- **Last model:** `localStorage`, key `calcseum.last-model`, because the site shares its origin with other pages. Each access can throw. It is written at the choice, before the load.
- **Times** belong to the view, not to the engine. Removing the view stops its timers.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.Hp35.Tests` -- expected: all pass, no case lost
- `npm test` in `web` -- expected: types, engines, build, and browser tests pass
- `dotnet test Calcseum.slnx` -- expected: all pass, once before the commit

**Manual checks:**
- One expected display made wrong: both test runs fail; then undone.
- By the user: side by side with the desktop app; `2.02 ln e^x` on a phone; examples of hp35-behaviour.md.
