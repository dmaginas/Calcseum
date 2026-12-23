---
title: 'Users see which engine runs'
type: feature
ticket: '2'
created: '2026-12-23'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'low'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-hp35-emulator/hp35-processor.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-05, REQ-06, REQ-15, INV-1, INV-4, INV-5

**Problem:** The HP-35 chooses between emulator and simulator in silence. A ROM file with a mistake or in the wrong place goes unnoticed, and nothing keeps a ROM out of the package.

**Approach:** Each model supplies one line about its engine, and the context menu shows it. The README explains the ROM file, and the package script stops if it finds one.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM and no part of its listing in the repository or the package.
- INV-4: the app shows the line as it is; it contains no name of a model and does not know ROM files. The package script names no model.
- INV-5: neither the app nor the README names a place to download ROMs.
- The texts are exactly those of the matrix.

**Never:**
- A message window, a new window, or a choice of the engine in the menu.
- A change of the look, the calculation, or the other entries of the menu.
- Another change of the emulator than the wording of the problems of a file.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-05 | HP-35 with a valid ROM file | open the menu | `Emulator: rom/hp-35.rom` | none |
| REQ-05 | Datamath | open the menu | `Simulator` | none |
| REQ-05 | Place of the line | open the menu | directly below the models, grey, cannot be chosen | none |
| REQ-05 | Model switched; HP-35 OFF, file added or removed, ON | open the menu again | the line of the engine that runs now | none |
| REQ-05 | HP-35 is OFF | open the menu | the line of the last start; the file is read at the next ON | own choice |
| REQ-06 | No file, or no folder `rom` | open the menu | `Simulator: no file rom/hp-35.rom` | none |
| REQ-06 | 767 words; empty file | open the menu | `Simulator: rom/hp-35.rom has 767 words instead of 768`; `… has 0 words instead of 768` | none |
| REQ-06 | 769 words | open the menu | `Simulator: rom/hp-35.rom has more than 768 words` | own choice |
| REQ-06 | Line 5 is no word, too large, or not in ascending order | open the menu | `Simulator: rom/hp-35.rom, line 5 is not valid` | none |
| REQ-06 | Locked file | open the menu | `Simulator: rom/hp-35.rom cannot be read` | none |
| REQ-15 | A file `*.rom`, or a folder `rom`, in the folder to be packed | package script | stops, names the file or folder, leaves no zip file | exit code is not 0 |
| REQ-15 | No ROM | package script | the package as before | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Plugins/CalculatorView.cs` -- the contract; the line belongs to the view, because the engine can change at each switch to ON
- `src/Calcseum.App/MainWindow.axaml`, `MainWindow.axaml.cs` -- the menu; `AddModelItems` inserts the models from position 0; `ContextMenu.Opened` runs already for the held keys
- `src/Calcseum.Hp35.Plugin/Hp35View.cs` -- `ApplySwitch` reads the file and chooses the engine
- `src/Calcseum.Hp35/Emulator/Hp35RomFile.cs` -- `Problem` has other texts so far
- `src/Calcseum.Datamath.Plugin/DatamathView.cs`, `tests/Calcseum.Test.Plugin/TestModel.cs` -- the other two views
- `tests/Calcseum.App.Tests/SwitchTests.cs` -- `ModelItems` finds the models by their radio mark, so a further entry does not disturb it
- `tests/Calcseum.Hp35.Plugin.Tests/EmulatorTests.cs`, `tests/Calcseum.Hp35.Tests/{Hp35RomFileTests,OwnProgram}.cs` -- files with defects and programs of our own
- `scripts/package.ps1` -- `$package` is the folder to be packed, before `Compress-Archive`
- `README.md` -- sections HP-35, Package for Windows, the status, and the table of parts

## Tasks & Acceptance

**Execution:**
- [ ] `src/Calcseum.Plugins/CalculatorView.cs` -- a line of text about the engine that runs -- REQ-05
- [ ] `src/Calcseum.Hp35/Emulator/Hp35RomFile.cs` and its tests -- the wording of the matrix -- REQ-06
- [ ] `src/Calcseum.Hp35.Plugin/`, `src/Calcseum.Datamath.Plugin/`, `tests/Calcseum.Test.Plugin/` -- supply the line -- REQ-05, REQ-06
- [ ] `src/Calcseum.App/` -- the disabled entry below the models, filled when the menu opens -- REQ-05
- [ ] `tests/` -- each row of the matrix for the menu -- proof
- [ ] `scripts/package.ps1` -- the check before the zip file is written -- REQ-15
- [ ] `README.md` -- the emulator and its state; place, name, and form of the file; read at each switch to ON; the texts in the menu; the user needs the right to use a ROM; the ignored folder `roms` for the tests -- documentation

**Acceptance Criteria:**
- INV-4: The app and the package script shall contain neither "rom/hp-35.rom" nor the name of a model, except the start model.
- INV-5: The README shall name no source of ROMs.
- REQ-05: All earlier tests shall pass; only the expected texts of `Hp35RomFile.Problem` change.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

- The entry is filled when the menu opens, so the app needs no message from the view about a change.
- `/` in the path, also on Windows, because the text is no path to be copied.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings, 0 errors
- `dotnet test Calcseum.slnx` -- expected: all pass, none skipped while `roms/hp-35-v2.rom` is there
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package without a ROM; once more with an invented `test.rom` that a temporary change brings into the package: it stops; undo the change

**Manual checks (if no CLI):**
- Unpacked package: the menu with a ROM, without one, and with a file that was cut short.
