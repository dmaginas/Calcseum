---
title: 'Users see an HP 48GX true to the device'
type: feature
ticket: '3'
created: '2026-12-27'
status: built
baseline_revision: '2ba77077f4824d0dba0b1e3fd0dbecb0f10f86bf'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-look.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md', '_bmad-output/epic-hp-48gx/hp48gx-hardware.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-15, REQ-16, REQ-17, REQ-30, INV-1, INV-4, INV-5

**Problem:** The HP 48GX runs its original program, but in a plain drawing with other proportions, and the computer keyboard does nothing.

**Approach:** Draw it from the measurements in hp48gx-look.md, and add the computer keyboard of hp48gx-behaviour.md, section 6. The package takes the plugin without a change.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, photo, logo, or ROM in the repository; fonts only with their licence.
- INV-4: the app contains no code for the HP 48GX.
- INV-5: the README names no place to download a ROM, and says that the user needs the right to use the file.
- Places, sizes, and colours come from hp48gx-look.md. If the comparison with the scan shows an error there, correct the document first.
- "Calcseum" in place of the logo; 48GX and 128K RAM as text; nothing in place of the small picture.
- Each test names its source: a section of a document, or "own choice".
- Tests with a ROM read `roms/gxrom-k`; without it, they are reported as skipped.

**Never:**
- A change of the app, `Calcseum.Plugins`, the engine, the Saturn library, the other models, or the file with the kept memory.
- Drawing or keyboard code shared between plugins.
- Not here: contrast with ON and + or −, back, card slots; files (story 4), sound (5), cards (6), web (7).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-15 | Arrangement | The model appears | Case, front, display, and 49 keys at the places, sizes, and colours of the document | – |
| REQ-15 | Labels | Front, on the keys, beside the keys | Each label of the document in its box and colour; no name of the manufacturer | – |
| REQ-15 | Click | Each of the 49 keys; beside a round corner | The key goes down; nothing, and the case can be dragged there | – |
| REQ-15 | Pressed key | Held by mouse, touch, or computer key | Drawn 3 lower and darker until nothing holds it | – |
| REQ-15 | Sharp pixels | Own pictures in the start size, scaling 1 | Each pixel is exactly 2 × 2, without mixed colours at its edges | – |
| REQ-15 | Other size | Window made larger and smaller | Pixels in the right proportion, no lines between them | – |
| REQ-15 | Annunciators | Each alone; all | One sign at its place; they do not touch | – |
| REQ-08 | No ROM | No valid file | Both lines of the notice fit into the display | – |
| REQ-16 | Each line of section 6 | Letters in both cases; digits also on the number pad | The matching key goes down and up | – |
| REQ-16 | Held | The system repeats the key; Shift goes up before it | Pressed once; goes up with its computer key | Repeats ignored |
| REQ-16 | Two holders | Mouse and computer key, or two computer keys, on one key | Up only when the last one lets go | – |
| REQ-16 | Other keys | Unknown key, Tab; Ctrl+C, Alt+A, Windows key with a letter | Nothing | Not marked as handled |
| REQ-16 | Lost keyboard | The window loses the focus; the menu opens | All keys up | – |
| REQ-16 | Only typed, with the ROM | `4.7 Enter 2.1 W`; `' Home Home O P T I O N Enter` | `25.7872779682`; `'OPTION'` on level 1 | – |
| REQ-16 | ON-C, with the ROM | Esc held, C pressed, both released | Empty stack; variables unchanged | – |
| REQ-17 | Only the calculator | Beside the outline, drag, scale, reset, minimize, close; another model and back | As with the HP-35 | – |
| REQ-30 | Package | Unpacked zip file | `plugins/hp-48gx`, no ROM; `--model "HP 48GX"` starts it | – |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Hp48gx.Plugin/`
  - `CaseDrawing.cs` -- `DrawingWidth`, `DrawingHeight`, `Case`; becomes 808 × 1797
  - `Hp48gxModel.cs` -- `StartHeight` becomes 775; the comment about the plain drawing
  - `KeyPlace.cs` -- the order of `All` must stay; its label texts name the keys for tests and screen readers
  - `CalculatorKey.cs` -- keep `Name`, `Content`, `ClickMode.Press`, `Focusable = false`
  - `LiquidCrystalDisplay.cs` -- keep `Picture`, `KeepIfEqual`, `CreatePixels` (one shape for all pixels), `Notice`; new measures and signs
  - `Hp48gxView.cs` -- `_downKeys`, `AddKey`, `PressKey`, `ReleaseKey`, `ReleaseHeldKeys`, two empty keyboard methods; ROM, time, and state stay as they are
- Patterns, neither referenced nor changed:
  - `src/Calcseum.SharpEl531th.Plugin/` -- `CalculatorKey.cs` (`IsHeld`, `IsDown`, `ICustomHitTest`, `UseLayoutRounding = false`), `LabelPart.cs` (outline of a text stretched to its box; drawn lines, arrows, roots), `KeyLabels.cs`, `FrontLabels.cs`, project file (`AvaloniaResource`)
  - `src/Calcseum.CasioMg880.Plugin/` -- `ComputerKeyboard.cs`, `Mg880View.cs` (`_heldKeys`, `IdentifyKey`)
  - `src/Calcseum.Hp35.Plugin/Assets/Fonts/` -- the four files to copy
  - `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- `Pixels.cs`, `LookTests.cs` (labels found in pixels, outline, scale, menu, fonts), `KeyboardTests.cs`
- `src/Calcseum.App/MainWindow.axaml.cs:36-52,105-130` -- rounds the window to whole pixels; releases the keys when the menu opens or the focus goes; passes all keys on
- `tests/Calcseum.Hp48gx.Plugin.Tests/` -- `LookTests.cs` describes the old drawing in units of the window; `MemoryTests.cs:286` shows how a test runs the original program in the window
- `scripts/package.ps1` -- takes each plugin and all `Assets/Fonts/*.txt`; no change
- The straightened scan is in the scratchpad of the session, never in the repository

## Tasks & Acceptance

**Execution:**
- [x] `_bmad-output/epic-hp-48gx/hp48gx-look.md` -- how the pixels become whole (Design Notes) -- "exactly 2 × 2" does not hold by itself
- [x] `src/Calcseum.Hp48gx.Plugin/CalculatorKey.cs` -- `IsHeld`, `IsDown` -- first, because both agents need them
- [x] `src/Calcseum.Hp48gx.Plugin/` (`Assets/Fonts/`, project file, `Hp48gxModel`, `CaseDrawing`, `KeyPlace`, `CalculatorKey`, `Paint`, label files) -- case, keys, all labels -- agent A
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/LookTests.cs` -- arrangement, labels, clicks, pressed key, window, fonts -- agent A
- [x] `src/Calcseum.Hp48gx.Plugin/` (`LiquidCrystalDisplay`, `ComputerKeyboard`, `Hp48gxView`) -- display and keyboard -- agent B, at the same time
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/` (`DisplayTests.cs`, `KeyboardTests.cs`) -- the rows about pixels, signs, notice, and REQ-16 -- agent B
- [x] `README.md` -- operation, computer keys, ROM file, kept memory; still missing: sound, files, cards; `plugins/hp-48gx` in the section about the package; fonts and licence -- agent B

**Acceptance Criteria:**
- REQ-15: WHEN a rendered image lies beside the straightened scan, each edge of a key shall be within 7 units of it.
- REQ-16: WHEN Space, Enter, Home, or an arrow key is pressed, the HP 48GX shall press only its key, and no focus shall move.
- INV-1: The plugin shall contain no bitmap, and each font shall have its licence beside it.
- INV-4: `src` outside of `Calcseum.Hp48gx.Plugin` shall have no change.

## Implementation Notes

- 2026-12-27, before the agents: hp48gx-look.md is corrected, `CalculatorKey` has `IsHeld` and `IsDown`, and `TestedModel` takes a start height.
- Two agents work in one folder at the same time. Each changes only the files of its tasks and commits nothing. If the project of the other one does not compile for a moment, wait and try again; do not repair it.
- Each builds and tests with an output of its own inside of the repository, because the tests look for `roms` upwards from there: `dotnet test tests/Calcseum.Hp48gx.Plugin.Tests --artifacts-path artifacts/agent-a` (or `-b`; Git ignores `artifacts`), and deletes this folder at the end. The code comes first; then each runs only its own test classes, once, and repeats only what failed. The commands of Verification run once at the end, not in the agents.
- Agent A owns `CalculatorKey.cs`, `KeyPlace.cs`, `CaseDrawing.cs`, `Paint.cs`, `Hp48gxModel.cs`, the project file, the fonts, the label files, `LookTests.cs`, `WindowDriver.cs`, and hp48gx-look.md. `Paint.Solid` and `Paint.DrawText` keep their signatures, because the display uses them. `IsHeld` and `IsDown` stay. A removes the tests of the display from `LookTests.cs`.
- Agent B owns `LiquidCrystalDisplay.cs`, `ComputerKeyboard.cs`, `Hp48gxView.cs`, `DisplayTests.cs`, `KeyboardTests.cs`, `ProgramTests.cs`, `MemoryTests.cs`, and `README.md`. `LiquidCrystalDisplay.Area` becomes x 87 to 725, y 175 to 532; A draws all around it. An error in hp48gx-look.md goes into the report of B.
- Helpers for tests that both could need stay in the files of the one who writes them.
- Agent A corrected hp48gx-look.md after the comparison with the scan: the light fields were about 20 units too low, the front ends at x 772 and y 1727 with a groove around it, and some colours. The shift and α labels moved from `KeyPlace` to `FrontLabels.cs`.
- The largest difference between an edge of a key and the scan is 2.5 units. The labels are within about 1.6 units, except the tail of the Q and the letters inside the roots (up to 3).
- The notice in the display uses Arimo now, not the font of the system.
- The headless screen limits a window to a height of 1280, so the tests of places cannot use 1797 with scaling 1 (Design Notes). The tests of the display use half the height with render scaling 2.
- The unpacked package has five plugins and no ROM, and starts the HP 48GX with the notice.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: medium 0, low 4, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| A key held by the mouse stays drawn as pressed when the menu opens or the focus goes | low | rejected: the emulator releases the key at once, and the drawing follows when the mouse button goes up. The other models do the same, and a fix needs more state |
| Some expected y ranges in `LookTests` are not in hp48gx-look.md | low | patch: measured in the scan, then document, drawing, and tests made equal |
| The upper shadow does not fade out, as the document says | low | patch: the scan shows it dark over its 7 units, so the document was wrong |
| +, ▶, and ' differ from their boxes by up to 1.5 units | low | patch: measured again; code or document corrected |

## Design Notes

**Sharp pixels:** the window has whole pixels, so 808 × 1797 becomes 348 × 775. The scale is then 0.4307, a pixel is 1.997 wide instead of 2, and 131 of them are off by 0.43: blurred. The display therefore looks at its real scale on the screen. If a pixel is within 1 % of a whole number of screen pixels, it draws with this number and begins at a whole screen pixel; otherwise it draws as measured. The app stays unchanged. The display must draw again when the window changes its size or its screen. With a Windows scaling of 125 %, a pixel has 2.5 screen pixels and stays a little soft.

**Held keys:** a key of the calculator is down while `IsDown` (mouse, touch, or computer key). The view presses and releases for the emulator only when `IsDown` changes, so two holders cannot release each other's key. The click of a screen reader still presses and releases at once.

**Computer keys:** Enter, Backspace, Delete, Esc, Home, Page Up, Page Down, and the arrows by `Key`; all others by `KeySymbol`, because the place depends on the keyboard layout. With Num Lock off, the number pad sends Home and arrows, and they count as such.

**Labels:** ∠ and ↵ are in neither font and are drawn, as are arrows, roots, and the signs of the operations. Avalonia ignores the weight axis of Arimo for shapes, so bold labels get an outline; the slant is a transformation.

**Repeated code:** `LabelPart` and the held keys repeat about 130 lines of other plugins. They stay repeated: sharing would change the contract and finished models.

**Tests of places:** `TestedModel` gets a start height that the test chooses. With 1797, a unit of the drawing is a pixel; the sharp pixels are tested with 775.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test tests/Calcseum.Hp48gx.Plugin.Tests` and `dotnet test tests/Calcseum.Hp48gx.Tests`, once at the end -- expected: all pass, none skipped here
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test reads `README.md`
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the zip file with all five plugins and no ROM

**Manual checks:**
- Rendered image beside the scan, also in the start size: same proportions, arrangement, and colours; small labels are readable.
- By the user, in the package with the own ROM file: compare the look, drag and scale, type `4.7 Enter 2.1 W`, and hold Esc with C.
