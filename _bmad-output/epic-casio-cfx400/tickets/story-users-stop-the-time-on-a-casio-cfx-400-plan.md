---
title: 'Users stop the time on a Casio CFX-400'
type: feature
ticket: '7'
created: '2026-12-29'
status: built
baseline_revision: '3450efe1c48579ae9ba4be9fc9f3b0f9d64e0bda'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md', '_bmad-output/epic-casio-cfx400/cfx400-look.md', '_bmad-output/epic-casio-cfx400/tickets/story-users-stop-the-time-on-a-casio-cfx-400.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-14, REQ-15, REQ-16, INV-1, INV-2, INV-3, INV-4

**Problem:** The CFX-400 has no stopwatch: C goes from the alarm mode to the time. L does nothing in the time mode.

**Approach:** The engine gets the stopwatch as its fifth mode, fed with a running time that no setting of the computer's clock changes, its beep, and the light while L is held in the time mode. The plugin passes that time, draws the stopwatch with `SPLIT`, and lights the LCD.

## Boundaries & Constraints

**Always:**
- INV-1: no recording, scan, or logo; the beep is calculated.
- INV-2: each test case names its source: "manual A p. N", "manual B p. N", or "own choice".
- INV-3: the engine has no user interface, sound device, clock, file, or static state that changes; the plugin passes both times.
- INV-4: `src/Calcseum.App`, `src/Calcseum.Plugins`, and `src/Calcseum.Sound` stay unchanged.
- Decisions 2026-12-29: the stopwatch starts at zero when the watch is opened and runs on in other modes; the beep has 2048 Hz and 0.05 s; it stops at 23:59:59.99, and A does nothing until L resets; a restart while `SPLIT` is lit keeps the split time; L at zero does nothing; no return to the time by itself; L lights only in the time mode.
- Mode order: time, scientific, base-n, alarm, stopwatch, time.
- The shown time is cut to 1/100 s, not rounded.

**Never:**
- The web model (story 6); a countdown, laps, or a kept stopwatch.
- Changes to the calculations, the time, the alarm, the kept state, or other models.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-14 | Mode order | C in the alarm mode; C again; C in the alarm setting | `ST 00`, `0:00 00`; the time; only the position moves | none |
| REQ-14 | Net time | A, 10 s, A, 5 s, A, 2.34 s, A, L | `ST 34`, `0:00 12`; then zero | none |
| REQ-14 | Split time | A, 10 s, L, 5 s, L, 1 s, A, L | `0:00 10` SPLIT, still so after 5 s; `0:00 15`; `0:00 16`; zero | none |
| REQ-14 | Two places | A, 10 s, L, 2 s, A, L, L | `0:00 10` SPLIT, also after A; `0:00 12`; zero | none |
| REQ-14 | Restart in split | the same up to the second A, then A, 3 s, L | `0:00 10` SPLIT; then `0:00 15` | none |
| REQ-14 | Computer time set | back or on 1 h while 60 s run | `0:01 00`, `00` | none |
| REQ-14 | Other mode | A, C, 60 s, back | `0:01 00` | none |
| REQ-14 | End of the range | 24 h after A; A; L | `23:59 59`, `99`; the same, no beep; zero | none |
| REQ-14 | Keys without effect | B, digits, operations; L at zero | nothing | none |
| REQ-14 | No return, reopened | 10 minutes without a key; close and open | still the stopwatch; zero | none |
| REQ-15 | Beeps | A twice; L | a beep each; none | muted: silent, same displays |
| REQ-11 | Alarm in this mode | A while the alarm sounds | only ends the alarm; no start or stop | none |
| REQ-16 | Light | L held in the time mode, by mouse and computer key; released; focus lost | lit; dark; dark | none |
| REQ-16 | Light elsewhere | L in every other mode; C while L is held; L that stops the alarm | dark | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioCfx400/Cfx400Watch.cs` -- `Mode`, `PressInAlarm` (C goes to the time), `PressInTime` (L does nothing), `Press` (alarm first, then the mode), `Release`, `SetComputerTime` (return must skip the stopwatch), `Report`, `Display`
- `src/Calcseum.CasioCfx400/Cfx400Tones.cs` -- `Signal` as the pattern for the beep
- `src/Calcseum.CasioCfx400/Cfx400Display.cs` -- optional values `Time`, `Alarm`, marks; add the stopwatch part and the light
- `src/Calcseum.CasioCfx400.Plugin/Cfx400View.cs` -- `AdvanceTime`, `Press`, `TickTime` 50 ms, `Released`; `TimeProvider.GetElapsedTime` is the running time
- `src/Calcseum.CasioCfx400.Plugin/LiquidCrystalDisplay.cs` -- `DrawClock` (reuse), `DateDigits[2..]` for 1/100 s, `TimeDigits[4..]` for seconds, `Words` (SPLIT: centre x 203, y 50, cap height 6), `PaneBrush`, `ShadeBrush`, `Text`
- `tests/Calcseum.CasioCfx400.Tests/{Keys,Cfx400WatchTests}.cs`, `tests/cases/cfx-400.json` -- notation with tones and `U`; cases that go from the alarm mode to the time get the stopwatch between
- `tests/Calcseum.CasioCfx400.Plugin.Tests/{TestedModel,SoundWindowTests,DisplayLookTests,Cfx400WindowTests}.cs` -- its clock moves local and running time together; a test needs to set only the local time

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400/` -- `Cfx400Stopwatch` (start, stop, split, release, reset, end of the range), `Cfx400Watch.SetRunningTime(TimeSpan)`, the mode, the beep, the light -- the engine
- [x] `tests/cases/cfx-400.json`, `tests/Calcseum.CasioCfx400.Tests/` -- each matrix row but the plugin ones, with source; notation below -- proof
- [x] `src/Calcseum.CasioCfx400.Plugin/` -- running time, faster timer, stopwatch, SPLIT, lit LCD -- the plugin
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- computer time set meanwhile, light by mouse, key, and lost focus, places of SPLIT and the digits, reopened, mute -- proof
- [x] `README.md`, `cfx400-behaviour.md`, `cfx400-look.md` -- stopwatch and light; the model is complete on the desktop, the web model is missing; mode order; colour of the light and the own choices below -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App`, `src/Calcseum.Plugins`, and `src/Calcseum.Sound` shall have no change.
- REQ-14: All earlier cases shall pass; only those that go from the alarm mode to the time change, by the stopwatch between.

## Implementation Notes

- Three earlier cases that never reach the alarm mode changed too, against the second acceptance criterion: `L1+.=B`, `123+=L.×`, and `HL1+.=×` press L in the time mode without letting it go, so REQ-16 now lights the display. They got `U` after the L; their expected displays are the same.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| Three cases outside alarm-to-time changed, and nothing records it | low | patch | True and a result of REQ-16: only `U` was added. Recorded above and in the summary of `SharedCase.cs`. |
| `Cfx400Model.cs` still says "For now its time mode, ..." | low | patch | The summary names no stopwatch. |
| The stopwatch does not count the sleep of the computer on Linux and macOS | medium | patch | .NET reads a clock there that stands during the sleep; on Windows it runs on. The plan sets this clock; the documents did not say it. Not tested. |
| 16 ms do not give 60 ticks a second on Windows | medium | patch | Measured with Avalonia 12.2.2: 16 ms give about 36 ticks a second, 15 ms about 56. |

## Design Notes

- The running time counts from the opening of the view. The view passes it before each key and each tick, so a key counts at its press and not at the next tick.
- While the display shows a running stopwatch without SPLIT, the timer of the view ticks about 60 times a second, else 20 times as before, so that the 1/100 s run evenly.
- The light belongs to the engine (`Release` ends it), so that the web model gets it by the shared cases. It also works in the setting of the time. Another key keeps it on as long as the time mode stays.
- The lit LCD gets a warm yellow for pane and indicator row; the segments stay dark. No source shows the colour: own choice.
- Notation: `(2.34)` lets both times run on by that many seconds, in steps of at most 5 s, so that an alarm between sounds; braces still set only the computer time. `[ST 34 0:00 12:Split]`, `<Beep>`, and `Light` as the last sign.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.CasioCfx400.Tests` and `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests` -- expected: all pass; no app tests, as the files of the plugin stay the same
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: all pass; a test there reads the README

**Manual checks (a person):**
- Measure a minute beside the computer's clock, take a split time, hear the beeps, look at the light.
