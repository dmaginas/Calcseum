---
title: 'Users see a Casio CFX-400 true to the device'
type: feature
ticket: '5'
created: '2026-12-28'
status: built
baseline_revision: '51b892a77cf07934f8d25685ba2f7ff1bbe3e3e4'
route: 'full'
route_source: 'auto'
risk: 'low'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-look.md', '_bmad-output/epic-casio-cfx400/cfx400-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-20, REQ-21, REQ-22, REQ-23, REQ-27, INV-1, INV-4

**Problem:** The CFX-400 of stories 1 to 3 is a plain drawing, 520 × 640, with the system font and no computer keyboard; the README does not name it.

**Approach:** Redraw the plugin after cfx400-look.md: the watch head in units of 0.1 mm (x −22 to 362, y 0 to 425), the LCD with its own segments, the flat key foil with all labels, the four buttons; add the computer keyboard of the story's table; describe the model in the README and check the package.

## Boundaries & Constraints

**Always:** INV-1 (no photo, scan, or logo: "Calcseum" in place of CASIO, no JAPAN N), INV-4 (no change in `src/Calcseum.App` or `src/Calcseum.Plugins`). Every place, size, and colour comes from cfx400-look.md; what it does not give is marked "own choice" in the code comment. The engine shows nothing new: the LCD draws only what `Cfx400Display` holds.

**Never:** change the engine `src/Calcseum.CasioCfx400`, other models, or `tests/cases`; draw the bracelet; build the web model or touch calcseum-models (story 6); add the alarm, stopwatch, sound, or light (story 4).

**Decisions:**
- 2026-12-28, the user decided: in the base-n mode, the base word DEC, BIN, OCT, HEX stands at the place of DEG RAD GRA in the indicator row, in the same size; base-n shows no unit. The build adds this to cfx400-look.md as decided.
- 2026-12-28, the user decided: the bell, the hourly signal mark, and SPLIT are left to story 4; AL and ST come with the 14-segment characters. The build adds a ticket note for story 4.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-20 | Parts | the drawing | case parts, bar, panel, LCD, rim, key panel, grid, buttons at the places and in the colours of cfx400-look.md | — |
| REQ-20 | Labels | the drawing | "Calcseum", CFX-400, SCIENTIFIC CALCULATOR, C/ADJ, MODE/AC, LIGHT/F1, F2/INV, all key labels at their places; no CASIO, no JAPAN N | — |
| REQ-20 | Display | time, scientific with M K exponent, base-n, error, `C1` | lit segments only at the places of cfx400-look.md | — |
| REQ-20 | Click | a key, a button | the same display as before this story | — |
| REQ-21 | Keyboard | each key of the table, also the number pad | same display as a click | — |
| REQ-21 | Held | B held 2 s in the time mode; a repeated key | the seconds flash; a repeat counts once | — |
| REQ-21 | Other | another key, or a table key with Ctrl or Alt | nothing changes, the event is not handled | — |
| REQ-22 | Window | click beside the outline, drag, scale, minimize, close | as with the MG-880 | — |
| REQ-27 | Package | `scripts/package.ps1` | zip holds `plugins/casio-cfx-400`; the font licences are in `licenses` | script throws |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioCfx400.Plugin/CaseDrawing.cs` -- plain case; becomes the watch head, `Case` outline, `DisplayWindow` = LCD x 57–283, y 39–152.
- `src/Calcseum.CasioCfx400.Plugin/KeyPlace.cs` -- key grid and button rects; new grid of cfx400-look.md (cells 68.5 × 38), buttons B (round pusher), C, L, A (20 × 38). Labels stay the texts of behaviour "Calculator keys"; `=` gets `[` `]`.
- `src/Calcseum.CasioCfx400.Plugin/CalculatorKey.cs` -- plain key; becomes a transparent cell with an `IsHeld` property and `IsDown`, lighter while down (own choice); labels via the new label code.
- `src/Calcseum.CasioCfx400.Plugin/LiquidCrystalDisplay.cs` -- keep `Text`, the areas' roles, and `HidesSetting`; replace the font drawing with segments.
- `src/Calcseum.CasioCfx400.Plugin/Cfx400View.cs` -- `PressComputerKey`/`ReleaseComputerKey` are empty; the B hold reads `_bButton.IsPressed` → `IsDown`.
- `src/Calcseum.CasioCfx400.Plugin/Cfx400Model.cs` -- `DrawingSize`, `Outline`, `StartHeight` (now 600).
- `src/Calcseum.CasioCfx400.Plugin/Paint.cs` -- system font; becomes the embedded fonts.
- Patterns to copy, not to reference: `src/Calcseum.Hp48gx.Plugin/LabelPart.cs` (letters stretched into a measured box, signs), `Paint.cs`, `Assets/Fonts` (Arimo, Tinos italic, OFL texts) and the `AvaloniaResource` item of its csproj; `src/Calcseum.CasioMg880.Plugin/ComputerKeyboard.cs`, `Mg880View.cs` `_heldKeys`/`IdentifyKey`, `LiquidCrystalDisplay.cs` segment geometries; `tests/Calcseum.CasioMg880.Plugin.Tests/LookTests.cs` and `KeyboardTests.cs` (pixel and window tests).
- `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- existing window tests use `Content`, `Place`, `DisplayText.Text`; keep them green, adjust only coordinates.
- `scripts/package.ps1` -- already packs every `src/*.Plugin` and copies all `Assets/Fonts/*.txt`; no change expected.
- `README.md` -- status line (line 9), model paragraph (line 11), project table (~line 23), `--model` examples (~line 59), model sections (~line 131), plugin folders (~line 418).

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400.Plugin/Assets/Fonts/*` + csproj -- copy Arimo and Tinos italic with their OFL texts from the HP 48GX; add the `AvaloniaResource` item -- labels need a font that is the same on every system.
- [x] `src/Calcseum.CasioCfx400.Plugin/LabelPart.cs`, `Paint.cs` -- copy and trim the HP 48GX label code (only what is used) -- letters fill their measured boxes.
- [x] `src/Calcseum.CasioCfx400.Plugin/CaseDrawing.cs` -- draw case parts, bar with stripes, bevel, black panel with silver line, colour strips, front labels and squares, rim, key panel, grid; outline = upper part ∪ bar ∪ lower part ∪ buttons -- REQ-20.
- [x] `src/Calcseum.CasioCfx400.Plugin/KeyPlace.cs`, `CalculatorKey.cs` -- new places; labels at the offsets of the table "Labels in a key", in their colours, printed as the look lists (`+/_`, italic letters with raised exponents, `-1`, °′″ marks, ←, `[` `]`, point dot); buttons in `#C8C8C2` with edge -- REQ-20.
- [x] `src/Calcseum.CasioCfx400.Plugin/LiquidCrystalDisplay.cs` -- segment digits for the time row (16 wide, cut ends), the calculator row (8 places, distance 21.4), the upper row (date, exponent); 14-segment characters for the two day/mode characters; DEG RAD GRA, PM AM, M, K, KEY box, E, minus, point, marks; `Text` unchanged -- REQ-20.
- [x] `src/Calcseum.CasioCfx400.Plugin/ComputerKeyboard.cs`, `Cfx400View.cs` -- table of the story by `KeySymbol` (digits, `.` `,` `+ - * /` `=`, letters b c l a in both cases) and by `Key` (Enter, Back, Delete); Ctrl, Alt, Meta → null; held keys count once and set `IsHeld`; the B hold uses `IsDown`; `ReleaseHeldKeys` clears all -- REQ-21.
- [x] `src/Calcseum.CasioCfx400.Plugin/Cfx400Model.cs` -- drawing size 384 × 425 with x shifted by 22, the new outline, start height 600 (own choice, keys readable) -- REQ-22.
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/LookTests.cs`, `KeyboardTests.cs` -- tests of every matrix row; pixel colours at sample points; no text CASIO or JAPAN in any label; window rules as `LookTests` of the MG-880 -- all rows.
- [x] `_bmad-output/epic-casio-cfx400/cfx400-behaviour.md` -- section "Computer keyboard" with the table, marked as decided 2026-12-28 -- REQ-21.
- [x] `README.md` -- CFX-400 in the status line, the model paragraph, the project table, `--model "Casio CFX-400"`, a section "Casio CFX-400" (modes, setting, keyboard table, kept state file), and `plugins/casio-cfx-400` -- REQ-23.

**Acceptance Criteria:**
- REQ-20: WHEN the window opens, the CFX-400 shall show the watch head of cfx400-look.md with all labels and no logo of the manufacturer.
- REQ-21: WHEN the user presses a key of the table, the CFX-400 shall press its key or button once, however long it is held.
- REQ-27: WHEN `scripts/package.ps1` runs, the zip shall contain `plugins/casio-cfx-400`, and `--model "Casio CFX-400"` shall start it.

## Design Notes

- Coordinates: draw in the units of cfx400-look.md and shift by +22 in x into the control, so that the tables can be checked one to one; keep one `Origin` constant.
- Label code is copied from the HP 48GX, not shared: the plugins share no library for drawing, and a shared one would change two models.
- The two day/mode characters: own 14-segment layout so that SU MO TU WE TH FR SA, C, L, A, T read; the digit 1 and 2 of `C1`/`C2` use the same field.

## Verification

**Commands:**
- `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests` -- expected: all pass.
- `dotnet test tests/Calcseum.CasioCfx400.Tests` -- expected: all pass (engine unchanged).
- `powershell -File scripts/package.ps1` -- expected: "Package: …zip".

**Manual checks (if no CLI):**
- The person compares the window with photo W and types on the computer keyboard; starts the unpacked `Calcseum.exe --model "Casio CFX-400"`.

## Implementation Notes

- The cells lie between the grid lines, so the second row is 38.5 high; the centres are those of cfx400-look.md. The keys do not round their places to pixels, so that the labels stay at their measured offsets.
- Own choices beyond the look: a button takes a press also on the case beside it, up to 20 inside; its edge lies inside it, so that nothing is drawn beyond the outline. The `E` of an error is a segment character at x 68–80 over the place of the minus. The dash of the date and the minus of the exponent moved 1 to the left (226–233), so that they do not touch the next digit. +/− above the 7 is in the colour of F1. The 7 lights f as on the MG-880. The seconds have the size of W, the same as the hours.
- The window test of the outline counts only points at least 2 units from the other side, because the outline of the watch is not convex; the test project references the HP-35 plugin for it, as that of the MG-880 does.
- `scripts/package.ps1` needed no change: the zip holds `plugins/casio-cfx-400`, and `licenses` holds `Arimo-OFL.txt` and `Tinos-OFL.txt`.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 0, low 2, false 1, rejected low 1.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Second day character at x 110–127, the look measures 113–124 | low | patch | `DayCharacters` in LiquidCrystalDisplay.cs; same centre 118.5, the measured E is narrower than its cell; recorded as own choice in cfx400-look.md. |
| 2 | cfx400-behaviour.md still says "base below it" and "seconds smaller" | low | patch | Lines ~200 and ~350 contradict the decision of 2026-12-28 and `TimeDigits`; both sentences corrected. |
| 3 | REQ-27 has no automated test | false | reject | The check method of the story is the package script, which checks every `src/*.Plugin` and the font licences and ran green; `AppFindsAndStartsTheModel` covers `--model "Casio CFX-400"`. |
| 4 | Small and main key labels not fitted to the measured x ranges | low | reject | The ranges are measured on the 7, 8, 4, 5 keys for their own labels; stretching other labels to them would distort them; the fix adds fitting logic; the person compares with photo W. |
