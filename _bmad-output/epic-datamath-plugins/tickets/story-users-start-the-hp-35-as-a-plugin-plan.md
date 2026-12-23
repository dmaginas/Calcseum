---
title: 'Users start the HP-35 as a plugin'
type: feature
ticket: '1'
created: '2026-12-23'
status: built
baseline_revision: '9b8def22e5cc8f090d637e637da4e62601be0b7f'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp35-simulator/hp35-behaviour.md', '_bmad-output/epic-hp35-simulator/hp35-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-21, INV-1, INV-3, INV-4

**Problem:** The app is built around the HP-35: window, outline, keys, and keyboard know it by name. A second model has no place.

**Approach:** Split the app into a neutral host and the HP-35 plugin, joined by a small shared library. The host finds the plugins, shows one model, and switches it by context menu or `--model`.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no scan of a manual, no photo of an original, no code of an emulator in the repository.
- INV-3: the engine runs without a user interface and without global state; the project `Calcseum.Hp35` stays as it is.
- INV-4: the app contains no code for a specific model, except the name of the start model in REQ-07.
- The expected values of the existing tests stay; only names, places, and the way to open the window change.
- Decision 2026-12-23: the last model is kept in a small file in the user's profile; if it or the HP-35 is missing, the first model by name appears.
- Decision 2026-12-23: `--model` ignores case; the menu marks the current model; choosing it again changes nothing.

**Never:**
- The Datamath (stories 2 and 3), or drawing parts shared for it in advance.
- A protocol, worker processes, manifests, isolation or unloading of plugins, a search for plugins outside `plugins`.
- The test model in the package.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Two plugins | HP-35 and test model in `plugins` | the menu lists both by name | none |
| REQ-02 | Damaged file | text file named like a plugin beside the HP-35 | the HP-35 starts | file skipped |
| REQ-02 | Failing model | its constructor throws | the other models are offered | model skipped |
| REQ-03 | No model | `plugins` empty or missing, with or without `--model` | message names the folder; the app ends when it is closed | none |
| REQ-04 | Switch | `5 STO`, test model, HP-35, RCL | `0.` | none |
| REQ-04 | Current model chosen | `5`, then HP-35 in the menu | `5.` stays, HP-35 marked | none |
| REQ-05 | Name given | `--model HP-35`, `--model hp-35`; test model was last | HP-35 | none |
| REQ-06 | Unknown or missing name | `--model X`; `--model` | message lists the names; the app ends when it is closed | none |
| REQ-07 | No argument | no file; file names the test model; file names a missing model | HP-35; test model; HP-35 | unreadable or unwritable file ignored |
| REQ-07 | HP-35 missing | no file, other models present | first by name | none |
| REQ-08 | Old tests | all of epic-hp35-simulator | pass | none |
| REQ-09 | Package | zip unpacked, no .NET used | `Calcseum.exe` shows the HP-35 from `plugins` | the script fails on any other program file |
| REQ-21 | Window | drag, Ctrl and wheel, menu, click beside the outline; both models | as before, with the outline of the current model | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.App/MainWindow.axaml(.cs)` -- mixes both parts. Host: drag, wheel, size, outline, menu. HP-35: `AddKeys`, `ApplySwitch`, `PressKey`, dark phase, blinking, held keys
- `src/Calcseum.App/WindowOutline.cs`, `FindLargestHeight` -- use the static `CaseDrawing`; must take outline and drawing size of the current model
- `src/Calcseum.App/{CalculatorKey,CaseDrawing,ComputerKeyboard,KeyLabel,KeyPlace,PowerSwitch,SevenSegmentDisplay}.cs`, `Assets/Fonts` -- move to the plugin unchanged, except namespace and the `avares://` address in `KeyLabel.cs:13`
- `src/Calcseum.App/App.axaml.cs` -- creates the window; `desktop.Args` has the command line
- `tests/Calcseum.App.Tests/` -- `WindowDriver.Open` is the one place that opens the window (and `WindowTests.cs:70`). `MainWindowTests`, `OperationTests`, `LookTests` test the HP-35; `WindowTests` the host
- `scripts/package.ps1` -- copies font licences from the old place and allows only `Calcseum.exe`
- Proven in a trial on 2026-12-23 (scratchpad `spike/`): a self-contained single-file app loads a plugin with `Assembly.LoadFrom` from `AppContext.BaseDirectory/plugins`; the plugin uses Avalonia from the executable and its own fonts by `avares://`; a damaged file throws `BadImageFormatException`

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Plugins/` -- the shared library: the model (name, outline, drawing size, start height, create view) and the view with its keyboard methods -- the contract
- [x] `src/Calcseum.Hp35.Plugin/` -- the moved files, the view with the HP-35 part of `MainWindow`, and the model "HP-35" -- first plugin
- [x] `src/Calcseum.App/` -- plugin search, choice of the start model, file for the last model, message window, neutral `MainWindow` with model items in the menu -- the host
- [x] `src/Calcseum.App/Calcseum.App.csproj`, `Calcseum.slnx` -- build all `src/*.Plugin` projects without a reference to them, copy only their own libraries to `plugins` for build and publish -- INV-4, REQ-09
- [x] `tests/Calcseum.Hp35.Plugin.Tests/` -- the HP-35 tests of the app, moved -- REQ-08
- [x] `tests/Calcseum.App.Tests/` -- a test model with another outline; the matrix; a test that the app references no model -- proof
- [x] `scripts/package.ps1` -- `plugins` in the zip, new place of the licences, check: only `Calcseum.exe` and `plugins/*.dll` -- REQ-09
- [x] `README.md` -- projects, menu, `--model`, package content, only trusted plugins -- documentation

**Acceptance Criteria:**
- REQ-01: WHEN a new project `src/*.Plugin` is added, the build shall put it into `plugins` without a change to the app.
- REQ-08: The HP-35 shall look the same, pixel by pixel, in an image from before and after the change.
- REQ-21: WHEN the real window switches between two models, the click area shall follow the new outline.
- INV-4: The source of the app shall contain the text "HP-35" only as the start model.

## Implementation Notes

- Look (REQ-08): six images from before and after the change (start, digits, negative exponent, held keys, OFF, wide window) are byte-identical when fully repainted.
- Real window (REQ-21): after a switch by the context menu, the click area follows the new outline. Not checked there: drag, and Ctrl with the wheel.
- Package, run unpacked: no argument, last model, `--model hp-35`, `--model X`, `--model` alone, no folder `plugins`, damaged file. The process ended after closing in each case.
- The window rounds its size to whole pixels; before that, its centre moved by about one pixel with each switch.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 2, low 4, false 0, maybe-false 0, and one finding about this plan only.

| Finding | Verdict | Route and evidence |
|---|---|---|
| A plugin that fails after its constructor takes the app down | low | rejected: the user accepted on 2026-12-23 that a crashing plugin can do this; the frozen matrix covers damaged files and constructors, and all plugins are ours |
| The scale factor is lost when the other model reaches the screen limit | medium | patch: `ChangeHeight` stores the clamped height, also during a switch |
| No test that the message window closes | low | patch: one test; the end of the process was checked in the package |
| The drag is not tested with the second model | low | rejected: the drag code does not know the model, and a window without a screen cannot be dragged; manual check |
| No automated test of the outline after a switch | low | rejected: needs a real window; checked there, see Implementation Notes |
| No record of the image comparison | plan only | rejected as a code finding; recorded in Implementation Notes |
| Old libraries in the build output reach the package | medium | patch: the script clears the build output of the plugins first |

## Design Notes

- One library per model with its look (`*.Plugin.dll`), beside it the engine library. The host loads only `*.Plugin.dll`, so an engine is never taken for a damaged plugin. With two models of the same name, the first file by name counts.
- `Assembly.LoadFrom` and no load context of its own: all plugins are ours, share one Avalonia, and are never unloaded.
- The window keeps the keyboard events and passes them to the view, as today; the view stops its timer when it leaves the window.
- Our own choice: a switch keeps the centre and the scale factor, so a calculator enlarged by 20 % is followed by one enlarged by 20 %.
- The file for the last model is `Calcseum/last-model.txt` in the local application data. Tests use a folder of their own.
- `dotnet run --project src/Calcseum.App` must keep working without a build of the whole solution.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass, at least the 352 engine and 92 app tests of before
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: zip with `Calcseum.exe`, `plugins`, `licenses`

**Manual checks (if no CLI):**
- Unpacked package: start, `--model hp-35`, `--model X`, renamed folder `plugins`, click beside the outline, drag, scale
