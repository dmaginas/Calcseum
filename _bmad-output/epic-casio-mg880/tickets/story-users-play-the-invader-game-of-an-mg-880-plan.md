---
title: 'Users play the invader game of an MG-880'
type: feature
ticket: '1'
created: '2026-12-23'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'medium'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-mg880/mg880-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13, INV-1, INV-2, INV-3, INV-4

**Problem:** The app has no model that plays. The MG-880 needs a game that runs with a clock, and a high score that outlives the app.

**Approach:** Build a game engine without a user interface from mg880-behaviour.md, and a plugin `Casio MG-880` around it with a plain drawing of all 23 keys and an LCD.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, recording, manual, ROM, or code of a remake in the repository.
- INV-2: each test case for the behaviour names its source: video A, B, or C with seconds, SL-880 manual, or "own choice".
- INV-3: the engine gets its time through `Advance` and its digits from a source that tests replace; no user interface, clock, file, or static state.
- INV-4: the app is unchanged.
- Own choices, written into mg880-behaviour.md: the time for a step stands still while the display is dark; AIM and FIRE do nothing while a score or `16-30` is shown; GAME does nothing during a game; only `GAME OVER` can set a new high score, not AC; stage 2 shows its rounds as 1 to 9 again; the score stops at 999999.

**Never:**
- Calculating (story 2), sound and melody (story 3), the true look, the switch, and further computer keys (story 4).
- A change of the HP-35, the Datamath, or the plugin interface; parts shared with them.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-05 | Start | view appears; GAME | `0.`; high score with 6 digits 2 s, `16-30` 2 s, then sight 0, three bars, first invader | none |
| REQ-06 | Steps of round 1 | no key; digits 2 9 6 2 2 9 | a new one each 1.18 s, field `296229` after 6 (video B) | none |
| REQ-06 | After the 16th | wait | empty places follow, the rest moves on | none |
| REQ-07 | AIM | 11 times | 1 to 9, `n`, 0 | none |
| REQ-07 | FIRE | field 05041, sight 0; no equal invader | 5041; unchanged, the shot counts | none |
| REQ-07 | Hit | digit; UFO | dark 0.1 s; dark 0.5 s | none |
| REQ-08 | Points | the 6 places of stage 1; the 5 of stage 2; UFO | 60 to 10; 100 to 20; 300 more | none |
| REQ-08 | Shot when a step is due | both in the same moment | the step comes first | none |
| REQ-08, REQ-09 | Replays | video B, round 1; video A, round 2 | 220, UFO after sum 30; 790, UFO after 5 7 8 | none |
| REQ-09 | No UFO | sum is a multiple of 10 after the 16th invader; sum is 0 | none comes | none |
| REQ-10 | Lost life | field full, step due | score 2 s, one bar less, empty field, sight 0; 16 less the hits still come; sum and shots stay | none |
| REQ-11 | Game over | third life; 30th shot with invaders left | `GAME OVER`, `1-000220`, until GAME or AC | none |
| REQ-12 | Round cleared | 16 hits; also with the 30th shot | round, `-`, score 2 s; next round with three lives, 16 invaders, 30 shots | none |
| REQ-12 | Order and speed | rounds 1 to 9 of both stages | 1.18 − 0.104 × (round − 1) s; stage 2 leaves the right place empty; then stage 1 | none |
| REQ-13 | High score | higher, equal, lower result; new start of the app | only a higher one replaces it; GAME shows it | none |
| REQ-13 | File | missing, damaged, negative, locked, folder read-only | 000000, or the last value in memory; the game runs | no message |
| REQ-01 | Plugin | menu; `--model "Casio MG-880"` | the MG-880, folder `plugins/casio-mg-880` | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-casio-mg880/mg880-behaviour.md` -- sections Game, Speed, Replays; Keys and switch for the places
- `src/Calcseum.Datamath/`, `src/Calcseum.Datamath.Plugin/` -- pattern for engine and plugin: project files with `PluginFolder`, `KeyPlace`, `CalculatorKey`, held computer keys, segments; do not change
- `src/Calcseum.Hp35.Plugin/Hp35View.cs` -- pattern for a clock: `TimeProvider`, timer with 60 ticks per second, at most 100 ms made up, stops when detached
- `src/Calcseum.App/LastModelFile.cs` -- pattern for a small file; the folder `Calcseum` in the local application data
- `src/Calcseum.App/Calcseum.App.csproj`, `scripts/package.ps1` -- take each `src/*.Plugin` by themselves; do not change
- `tests/Calcseum.Hp35.Plugin.Tests/WindowDriver.cs`, `TestAppBuilder.cs`, `tests/Calcseum.App.Tests/TemporaryFolder.cs` -- window tests, folders for tests

## Tasks & Acceptance

**Execution:**
- [ ] `src/Calcseum.CasioMg880/` -- keys, game with `Press`, `Advance`, `Display`, sign for the end, high score as a value -- the engine
- [ ] `tests/Calcseum.CasioMg880.Tests/` -- the matrix and both replays with their sources -- proof
- [ ] `src/Calcseum.CasioMg880.Plugin/` -- model, plain drawing, LCD with bars, `n`, and `GAME OVER`, file with the high score, `.` and `+` of the computer -- the plugin
- [ ] `tests/Calcseum.CasioMg880.Plugin.Tests/` -- 23 keys at their places, a game by click and by keyboard, the file, fresh start after a switch of the model -- proof
- [ ] `Calcseum.slnx`, `README.md`, `mg880-behaviour.md` -- new projects, the model and its state, how to play, the own choices -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- REQ-01: All earlier tests shall pass with unchanged expected values.
- REQ-13: No test shall write into the profile of the user.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

- `Display` has 8 positions, like the engines before. The lives need characters of their own for three and two bars; one bar is `-`.
- A sum of 0, when only zeros were hit, brings no UFO: the manual names 10, 20, 30.
- The file is `casio-mg-880-high-score.txt` beside `last-model.txt`. The view gets the folder and the clock through its constructor, as `Hp35View` does.
- The drawing uses 10 units per millimetre (68 × 114 mm) and the scale of the other models on the screen. The labels may use a system font until story 4.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass, at least the 1004 tests of before
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: `plugins/casio-mg-880` with its two libraries

**Manual checks (if no CLI):**
- Unpacked package: a whole game by mouse and by keyboard, the high score after a restart, switch to the other models and back
