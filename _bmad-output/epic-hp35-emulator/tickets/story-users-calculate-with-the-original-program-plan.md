---
title: 'Users calculate with the original program'
type: feature
ticket: '1'
created: '2026-12-23'
status: built
baseline_revision: 'a306cb00317f8d0bd61eb00bb5e74476cea9fe6f'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp35-emulator/hp35-processor.md', '_bmad-output/epic-hp35-simulator/hp35-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, INV-1, INV-2, INV-3, INV-4

**Problem:** The HP-35 calculates with modern mathematics, so its last digits, its speed, and its bugs differ from the original.

**Approach:** Build the processor from hp35-processor.md. If `rom/hp-35.rom` in the folder of the plugin is valid, the HP-35 runs this program; otherwise the simulator works as before.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no part of its listing, no scan, and no code of an emulator in the repository, also not in tests, comments, or test names.
- INV-2: each test case for the behaviour of the emulator names its source from hp35-processor.md or hp35-behaviour.md, or "own choice".
- INV-3: the emulator runs without a user interface, without a clock of its own, and without global state; the caller tells it how much time passes.
- INV-4: the app and `Calcseum.Plugins` stay unchanged.
- Keys pressed during a calculation wait in their order and are not lost.
- Tests with a ROM read `roms/hp-35-v2.rom`; if the file is missing, they are reported as skipped, never as passed.
- If the original program and a document disagree, report it; do not bend the processor to one example. For ROM v2, the values below and the manual count; the rows with source E in hp35-behaviour.md were observed with v4 and can differ.

**Never:**
- Download a ROM, or read the source code of another emulator.
- The menu line, the README text on the ROM file, and the check in the package script (story 2).
- A message window for a missing or invalid ROM.
- A shared processor for other models, a choice of the speed, or other ROM formats.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Each instruction, operation, and field | small programs of our own | registers, pointer, status bits, carry, and address as documented | none |
| REQ-01 | Carry | an operation with a carry, then "go to"; another instruction between them | no jump; jump | none |
| REQ-02 | Valid file, switch to ON | also when the file came while the switch was OFF | the emulator runs from address 0 | none |
| REQ-03 | No file, no folder `rom` | switch to ON | the simulator runs | none |
| REQ-04 | Invalid file | 767 or 769 words, a word above 1777, a digit 8, no colon, empty, locked | the simulator runs | no message window |
| REQ-07 | Time | one second, in one piece or in 60 | 3571 instructions, no loss by rounding | none |
| REQ-07 | The app stood still for a minute | next step in time | at most 0.1 s is made up | none |
| REQ-08 | Key held for 2 s | with a ROM | counts once | none |
| REQ-09 | Key pressed and released at once; `12` `↑` `3` `+` without a pause | with a ROM | `15.` | none |
| REQ-10 | Display | A and B with digits, mask 9, point 2, signs 9 | the 15 positions; dark when the program switches it off | none |
| REQ-11 | OFF and ON | with a ROM | dark; then `0.` and an empty stack | none |
| REQ-12 | Examples and known deviations | ROM v2 | the column Manual, for example `17↑1.05 x^y` `2.292018319` | print simplifications as documented |
| REQ-13 | `2.02 ln e^x`; `2↑9 x^y` | ROM v2 | `.7030975114` `2.`; `80.99999995` (E v2) | none |
| REQ-14 | All earlier tests of the HP-35 | no ROM | they pass unchanged | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-hp35-emulator/hp35-processor.md` -- instructions, fields, key codes, display, time; the only source for the processor
- `_bmad-output/epic-hp35-simulator/hp35-behaviour.md` -- examples, known deviations, print simplifications
- `src/Calcseum.Hp35/Hp35Calculator.cs`, `Hp35Key.cs` -- the simulator and the 35 keys; reuse the keys, do not change the simulator
- `src/Calcseum.Hp35.Plugin/Hp35View.cs` -- `ApplySwitch` creates the engine; `PressKey`, `ChangeDisplayPhase`, and the two times (50 ms dark, 200 ms blinking) belong to the simulator only
- `src/Calcseum.Hp35.Plugin/CalculatorKey.cs` -- `IsDown` covers mouse and computer keyboard; reports the press only, not the release
- `src/Calcseum.Hp35.Plugin/SevenSegmentDisplay.cs` -- takes a text of 15 positions; do not change
- `tests/Calcseum.Hp35.Tests/Keys.cs` -- keys as text and the reading of the display; reuse for the tests with a ROM
- `tests/Calcseum.Hp35.Plugin.Tests/WindowDriver.cs` -- window tests
- `.gitignore` -- `/roms/` and `*.rom` are ignored already

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Hp35/Emulator/` -- the processor with single steps -- REQ-01
- [x] `src/Calcseum.Hp35/Emulator/` -- the ROM file: reads 768 words or says what is wrong and where -- REQ-04; story 2 shows the reason
- [x] `src/Calcseum.Hp35/Emulator/` -- the emulator: time, waiting keys, and the display text of 15 positions -- REQ-07 to REQ-11
- [x] `tests/Calcseum.Hp35.Tests/` -- tests for all of this with programs of our own -- proof without a ROM
- [x] `src/Calcseum.Hp35.Plugin/` -- the view chooses the engine at each switch to ON, passes press and release, and gives time to the emulator -- REQ-02, REQ-03, REQ-08, REQ-14
- [x] `tests/Calcseum.Hp35.Plugin.Tests/` -- choice of the engine, invalid files, file added while OFF, timer stops with the view -- proof
- [x] `tests/Calcseum.Hp35.Tests/` -- tests with a ROM: examples, deviations, bugs of v2, held and quick keys -- REQ-12, REQ-13; skipped without a file
- [x] `_bmad-output/epic-hp35-emulator/hp35-processor.md` -- the open codes 010, 101, 110, and rules that the ROM shows to be missing -- facts found with the ROM

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- REQ-03: WHEN the package without a ROM starts, the HP-35 shall work as before.
- REQ-12: The tests with a ROM shall have run with `roms/hp-35-v2.rom`, not been skipped.

## Implementation Notes

- ROM v2 settled the fields: 010 is X, 101 is MS, 110 is XS. The start value of the Design Notes had MS and XS the other way round.
- A rule was missing in hp35-processor.md: the pointer counts from 0 down to 15, not to 13. With 13, logarithms and powers are wrong.
- Difference from the Design Notes: the emulator does not show dark moments shorter than 10 instructions. While a key is held, the original program switches the display off for 3 instructions about every 15 ms; at 60 pictures per second, about every tenth one was dark.
- The next key goes down only after the program asked S0 and it was not set. Asking alone is not enough, because S0 stays set after the key went up until the program resets it.
- The limit of 0.1 s is in the view; the emulator makes up all the time that it gets.
- The tests with a ROM ran with `roms/hp-35-v2.rom` on 2026-12-23: all passed, none skipped.
- Unpacked package, operated by the implementer: `17↑1.05 x^y` shows `2.292018319` with `plugins/hp-35/rom/hp-35.rom` and `2.292018318` without it.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 0, low 4, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| No test with a ROM shows the empty stack and memory at the start | low | patch: test `StackAndMemoryAreEmptyAtTheStart` |
| No automated test uses the real folder of the ROM file | low | rejected: a test would need more public surface or disturb the others; checked in the unpacked package, and story 2 shows the engine in the menu |
| Facts on ROM v2 come only from our own processor | low | patch: compared with E v2, all five agree; source corrected, tests added; the dark moments are marked as our own measurement |
| The plan does not record that the tests with a ROM ran | low | patch: recorded in Implementation Notes |

## Design Notes

- The folder of the ROM is `rom` beside the library of the plugin, taken from the place of the loaded library, because the user may rename the folder of the plugin. Tests can give another folder.
- A press is held until the program has fetched the key code with "Go to the address that is the key code". The next waiting key goes down only after the program has asked S0 while no key was down. So the emulator needs no knowledge of addresses in the ROM.
- The view gives time to the emulator about 60 times per second and shows the display as it is then. The dark moments and the blinking come from the program.
- Start value for the open field codes, to be confirmed by the ROM: 010 is X, 101 is XS, 110 is MS. Keep them in one place, so that a correction is one line.

- Observed in E v2 on 2026-12-23, source for tests with the ROM; the display after each step:
  - problem 6 (M p. 32): `.7071067814` `-.8660254041` `-.6123724361` `.7071067814` `.4999999995` `.3535533903` `.5000000001` `.1767766952` `-.4355957409` `115.8232079` `6949.392474`
  - problem 7a: `.577350269` `.866025404` `4.33012702` `2.5`; problem 7b: `36.86989764` `.5999999997` `5.000000003`
  - all other rows of the known deviations: the column Manual

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings, 0 errors
- `dotnet test Calcseum.slnx` -- expected: all pass; tests with a ROM pass, or are skipped if no file is there
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package is created and contains no ROM
- `git status --ignored --short roms` -- expected: ROM files stay ignored

**Manual checks (if no CLI):**
- Package with a ROM: the display shows `0.`, a sine takes about half a second, division by zero blinks.
