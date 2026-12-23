---
title: 'Users operate a calculator that looks like an HP-35'
type: feature
ticket: '3'
created: '2026-12-23'
status: built
baseline_revision: 'c2a319d6448952c6ccc50747ce4d80316471c333'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp35-simulator/hp35-behaviour.md', '_bmad-output/epic-hp35-simulator/hp35-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-18, REQ-19, REQ-20, INV-1, INV-2, INV-3

**Problem:** The calculator works, but the window is a plain grid of buttons. It has no switch, ignores the computer keyboard, and runs only with the .NET SDK.

**Approach:** Draw the HP-35 as vector graphics from the measurements in hp35-look.md, add the switch and the keyboard, and package the app for Windows as a zip file with one executable.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no scan of the manual, no code of an emulator, and no photo or bitmap of the original in the repository.
- INV-2: each behaviour test case names a manual page (M p.) or the ROM v4 emulator (E); our own choices (computer keyboard, package) name the section or decision.
- INV-3: the engine runs without a user interface and without global state.
- The engine stays as it is. Switch and keyboard live in the app; ON creates a new engine.
- The drawing scales with the window and keeps its proportions.
- Fonts are free, and their licence is in the repository and in the package.
- Decision 2026-12-23: the later version is drawn: no red dot, no raised point on the 5 key, "35" at the end of the name plate.
- Decision 2026-12-23: the name plate shows only "CALCSEUM" with wide letter spacing and "35", without the name of the manufacturer.
- Decision 2026-12-23: the switch is ON when the app starts.
- Decision 2026-12-23 (added by the user after the first build): only the calculator is visible, without a window around it (REQ-19, REQ-20).

**Never:**
- The HP logo, the name of the manufacturer, or a font of the original.
- An installer, other systems than Windows x64, a signature, or an upload of the package.
- Keys on the computer keyboard beyond the table in hp35-behaviour.md.
- A second model, or a common interface for models.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-12 | Layout | window opens | switch and 35 keys in the rows of the section Keys, each inside the case and without overlap | none |
| REQ-12 | Enlarged window | twice the start size | the same arrangement, twice as large; a click still hits its key | none |
| REQ-13 | Start of the app | none | switch ON, `0.` (M p. 24) | none |
| REQ-13 | Restart | `1↑5 STO`, OFF, ON, RCL, R↓ | `0.` after ON, `0.` after RCL, `0.` after R↓ | none |
| REQ-14 | Off | OFF, then 5 by click and by keyboard, then ON | dark; still dark; `0.` | ignored |
| REQ-14 | Off during an error | `1 CHS √x`, OFF | dark, no blinking | none |
| REQ-15 | Each key of the table Computer keyboard | also number pad, and lower and upper case | the same display as a click on the calculator key | none |
| REQ-15 | Shifted characters | `*` and `/` on a German keyboard | × and ÷ | none |
| REQ-15 | No assignment | Q, or Ctrl with E | display unchanged | ignored |
| REQ-15 | Key held down | the system repeats 5 | one 5, as on the original | repeats ignored |
| REQ-18 | Display digits | each of 0 to 9, `-`, `.`, blank | the segments of hp35-look.md at the right position | none |
| REQ-19 | Beside the outline | click beside the calculator, inside its bounding box | the program behind it gets the click | none |
| REQ-20 | Size | Ctrl and mouse wheel; Reset size | grows or shrinks in proportion around its centre; start size | stays between half the start size and the screen |
| REQ-20 | Wheel without Ctrl | mouse wheel | size unchanged | ignored |
| REQ-16 | Package | zip file unpacked, no .NET installed | one executable that opens the HP-35 | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-hp35-simulator/hp35-look.md` -- all measurements, colours, and digit shapes for the drawing
- `src/Calcseum.Hp35/` -- engine: `Press`, `Display` (15 characters, one per display position), `IsBlinking`; do not change
- `src/Calcseum.App/MainWindow.axaml(.cs)` -- `KeyPlaces` (grid cells) becomes positions of hp35-look.md; keep the dark phase per key and the blinking (`PressKey`, `ChangeDisplayPhase`, `RestartTimer`). `CanResize` is False
- `tests/Calcseum.App.Tests/MainWindowTests.cs` -- finds keys by `Name` = `Hp35Key` and reads `DisplayText.Text`; keep both ways to test. `KeysAreAtTheirPlaces` checks the rows by button content
- `src/Calcseum.App/Calcseum.App.csproj` -- Avalonia 12.2.2; no publish settings yet
- `.gitignore` -- has no entry for the package output
- Photos R (`reddot.jpg`) and T (`thimet.jpg`) are for this build in `C:/Users/dimos/AppData/Local/Temp/claude/s/349661384505/scratchpad/photos/`; never copy them into the repository. Put rendered images for the comparison into the folder beside it, `look/`
- Fonts: Arimo and Tinos from <https://github.com/google/fonts/tree/main/ofl>, checked on 2026-12-23: Arimo has `OFL.txt`; for Tinos check the licence before use

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.App/SevenSegmentDisplay.cs` -- control that draws the 15 characters as segments -- the display
- [x] `src/Calcseum.App/` key, switch, and case -- drawn styles and controls at the measured positions, scaled as one drawing; a pressed key moves down -- the look
- [x] `src/Calcseum.App/MainWindow.axaml(.cs)` -- switch state, new engine on ON, computer keyboard with visible key press, resizable window with a start size that fits a 1080p screen at 125 % -- operation
- [x] `src/Calcseum.App/Assets/` -- fonts with their licences -- labels
- [x] `tests/Calcseum.App.Tests/` -- matrix; keep the tests of stories 1 and 2 -- proof
- [x] `scripts/package.ps1`, `.gitignore`, `src/Calcseum.App/Calcseum.App.csproj` -- self-contained single file for win-x64, zipped with the licences of the shipped parts -- the package
- [x] `src/Calcseum.App/MainWindow.axaml(.cs)`, `WindowOutline.cs` -- window without decorations, cut to the outline of the case; drag, wheel, and context menu -- only the calculator (REQ-19, REQ-20)
- [x] `README.md` -- switch, keyboard table, package -- entry for the user

**Acceptance Criteria:**
- REQ-18: The app shall draw the case, keys, switch, and display without any bitmap file.
- REQ-16: WHEN `scripts/package.ps1` ends, the zip file shall contain exactly one executable, which starts without a `DOTNET_ROOT` and without the installed runtime being used.
- REQ-18: WHEN the implementer compares a rendered image of the window with photo R, each key centre shall be within 1 % of the drawing width of hp35-look.md.

## Implementation Notes

- `KeyPlace.All` holds the keys and their positions, `CaseDrawing`, `CalculatorKey`, `PowerSwitch`, and `SevenSegmentDisplay` draw. `KeyLabel` draws arrows, operation signs, and the root as lines, so no font has to contain them.
- The app tests draw with Skia instead of the empty headless drawing, because the segments are checked by their pixels.
- Tinos has no licence file in google/fonts. Its METADATA and the font itself say OFL 1.1, and `OFL.txt` comes from the source repository at the commit that google/fonts names.
- The native libraries are inside the executable; Windows gets them from a folder that .NET creates under `%TEMP%\.net` at the first start.
- Checked on 2026-12-23: rendered image compared with photo R side by side; the final package starts without `DOTNET_ROOT` and without dotnet in `PATH`, and loads no module of the installed runtime.
- Checked on 2026-12-23 on the real window of the package: points beside the outline belong to the program behind it; minimize, restore, and Alt+F4 work. A helper outside the repository turned the wheel by events: the size changes around the centre and the outline follows. Not checked: a real drag and a real wheel.
- Avalonia 12.2.2 does not draw the weight axis of Arimo, so a thin outline makes the panel labels as heavy as in photo R.

## Plan Change Log

- 2026-12-23, after the first build (e1f4e74): the user wants to see only the calculator, without a window. Added REQ-19 and REQ-20 with their matrix rows and one task. Everything built before stays.

## Review Triage Log

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Key press on going down and ignored repeats have no source (INV-2) | low | patch | Neither the tests nor hp35-behaviour.md name one. Now marked there as our own choice. |
| 2 | "Real hardware loses them" has no source (INV-2, REQ-13) | low | patch | The bullet named neither M nor E. Now marked as our own decision; the code follows REQ-13. |
| 3 | Name plate is 5 units too short (REQ-18) | low | patch | Height 65 in `CaseDrawing.NamePlate`, hp35-look.md gives y 2295 to 2365. |
| 4 | No record of the photo comparison and of the start of the package (REQ-16, REQ-18) | false | reject | About the plan file, no defect in the code. Both checks were done, see Verification. |
| 5 | A key that is still held after a change of the window and back counts again (REQ-15) | low | reject | True by reading: `ReleaseHeldKeys` forgets the key. Unlikely in everyday use, and the fix needs more state. |
| 6 | No test for the release of held keys when the window loses focus | low | patch | No test deactivates a window. |
| 7 | Own comparison with photo R: formula letters too heavy, sans letters slightly too thin (REQ-18) | low | patch | Side-by-side image of the labels. hp35-look.md wrongly said bold and is corrected. |
| 8 | Second review: a plain `[Theory]` uses Avalonia graphics outside its session | medium | patch | `OutlineFollowsTheCase` parses geometry; the result would depend on the order of the tests. |
| 9 | A second finger on the case throws in `BeginMoveDrag` (REQ-20) | medium | patch | `OnPointerPressed` did not check `IsPrimary`; the reviewer read the exception in the Avalonia source. |
| 10 | The size limit ignores the width of the screen (REQ-20) | low | patch | Only the working height counted; too wide on a portrait screen. |
| 11 | The start size does not fit a screen of 1080p at 150 % (REQ-20) | medium | patch | The limit was not applied when the window opened. |
| 12 | A computer key held while the menu opens stays down (REQ-15) | low | patch | Only `Deactivated` released the held keys. |
| 13 | The person's checks for REQ-19 and REQ-20 are missing in the plan | low | patch | Added to Verification. |

## Design Notes

- One fixed drawing area of 1490 × 2470 units inside a `Viewbox` gives the scaling; positions are then the numbers of hp35-look.md.
- A calculator key reacts when it goes down, not on release, like the original.
- Take characters from the text of the key event, not from the key code: `*`, `/`, and `+` lie elsewhere on each keyboard layout. Enter, Backspace, and Delete come from the key code.
- Remember held keys until their release to ignore repeats.
- Headless Skia rendering (`UseHeadlessDrawing = false`) can produce the image for the comparison; it stays outside the repository.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warnings, no errors
- `dotnet test tests/Calcseum.Hp35.Tests --no-build` and `dotnet test tests/Calcseum.App.Tests --no-build`, at the same time -- expected: all tests pass
- `powershell -File scripts/package.ps1` -- expected: a zip file whose executable starts

**Manual checks (person):**
- Window beside photo R at start size and enlarged; package on Windows without .NET or in Windows Sandbox; manual p. 1 to 19 in the packaged app; drag the case, Ctrl with a real mouse wheel, the context menu, and a click beside the outline
