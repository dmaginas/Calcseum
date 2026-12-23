---
title: 'Users hear the sounds and the melody of an MG-880'
type: feature
ticket: '3'
created: '2026-12-23'
status: built
baseline_revision: '935047451632d81785e754d7d4ca5a9764088eaa'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-mg880/mg880-behaviour.md', '_bmad-output/epic-casio-mg880/tickets/story-users-hear-the-sounds-and-the-melody-of-an-mg-880.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-14, REQ-15, REQ-16, REQ-17, REQ-18, REQ-19, INV-1, INV-2, INV-3, INV-4

**Problem:** The MG-880 is silent and has no switch, so its melody mode cannot be reached. The app has no sound and no way to turn one off.

**Approach:** The engine gets the switch, the melody mode, and the song, and reports tones. The plugin calculates and plays them. The app offers `Sound` in the menu for each model that has sound, and keeps the choice.

## Boundaries & Constraints

**Always:**
- INV-1: no recording; each tone is calculated.
- INV-2: each test case names its source from mg880-behaviour.md, or "own choice".
- INV-3: the engine has no sound device, clock, or static state. It reports tones; time passes only in `Advance`.
- INV-4: the app names no model and knows no tones.
- Pitches, lengths, and own choices come from the sections Sound and Melody mode.
- Decision (user, 2026-12-23): sound works not only on Windows but also on Linux and macOS.
- No automated test opens a sound device or writes into the profile of the user.

**Never:**
- The look true to scale and further computer keys (story 4); a volume control; other songs.
- A change of the HP-35 or the Datamath. A change of calculator or game except the two corrections.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-14 | Tones of the game | each event in the table of the section Sound; 30th shot | its pitch and length; `GAME OVER` as after the last life | none |
| REQ-14 | Last shot of a round or game | FIRE | tone of the shot, dark, then score with its tone | none |
| REQ-14 | No tone | AIM; a key without effect in the game; calculating in CAL | silence | none |
| REQ-14 | Correction: miss | no equal invader | dark 0.1 s, step waits; 0.5 s after a UFO not shortened | none |
| REQ-15 | Note | each of the 11 keys, held | its note at 100 %, 10 % less each 0.11 s down to 30 %, until the key goes up | none |
| REQ-15 | Two note keys | second down, second up | only the second sounds; then silence | none |
| REQ-15 | Other keys | each but MELODY, no song | blip, ends a held note; the key calculates | with `E`: only the blip; AC also ends `E` |
| REQ-15 | Scale | 1 to 8 | the notes; `12345678.` | none |
| REQ-16 | Song | MELODY | 64 beats of 0.273 s, repeated; three bars at the right end; calculation and constant cleared, memory kept | with `E`: nothing |
| REQ-16 | Stop | MELODY, AC, switch; a note key | silence, `0.`; its note and digit | none |
| REQ-16 | Other keys in the song | each | nothing, no blip | none |
| REQ-17 | Menu | MG-880; HP-35, Datamath | `Sound` with check mark; no entry | none |
| REQ-17 | Sound off, then on | a tone; the song | ends at once; silent, then heard from the current beat; display as with sound | none |
| REQ-17 | Setting | other model; new start | kept | file missing, damaged: on; not writable: no message |
| REQ-18 | No device | fails at the start or during a tone | everything else works | silence, no message; next tone tries again; the same if the sound library of the system is missing |
| REQ-19 | OFF | `5` M+, OFF, a key, on, MR | dark, no reaction; `0.`; high score kept | ends `E` |
| REQ-19 | melody and CAL | `2+`, switch, `3=`, both directions | `5.` | `E` stays |
| REQ-19 | Switch in a game | melody or OFF | game ends without a new high score; `0.` or dark | none |
| REQ-19 | Correction: memory | `5` M+ GAME, switch, MR | no M from GAME on; `0.` | none |
| REQ-14, REQ-16 | End of tones | AC in CAL, switch, other model, app closed | silence at once; minimizing changes nothing | none |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioMg880/Mg880Simulator.cs` -- joins calculator and game; place for switch position, `Release`, tones. `ClearCalculation(); // The memory stays.` is the correction of the memory
- `src/Calcseum.CasioMg880/Mg880Game.cs` -- `Fire`, `Hit`, `LoseLife`, `EndGame`, `Show`, `Advance`; a miss sets no dark time yet. The score phases begin behind `IsDark`, so their tone starts when the dark time ends
- `src/Calcseum.CasioMg880/Mg880Calculator.cs` -- `ClearCalculation`, AC, `IsError`; reuse, no change expected
- `src/Calcseum.CasioMg880.Plugin/Mg880View.cs` -- `PressKey`, `AdvanceTime` (60 ticks per second, at most 0.1 s), attach and detach; test constructor with folder, clock, digits
- `src/Calcseum.CasioMg880.Plugin/CalculatorKey.cs` -- `IsPressed` (mouse) and `IsHeld` (computer); there is no event for going up yet
- `src/Calcseum.CasioMg880.Plugin/KeyPlace.cs` -- the first two places of row 0 are free for the switch; `LiquidCrystalDisplay` already draws `≡`
- `src/Calcseum.Datamath.Plugin/PowerSwitch.cs` -- pattern for a switch; do not reference
- `src/Calcseum.Plugins/CalculatorView.cs` -- plugin interface
- `src/Calcseum.App/MainWindow.axaml(.cs)`, `StartWindow.cs`, `App.axaml.cs`, `LastModelFile.cs` -- menu, start, pattern for the file
- `tests/*/WindowDriver.cs`, `tests/Calcseum.Datamath.Plugin.Tests/DatamathWindowTests.cs`, `tests/Calcseum.App.Tests/{StartTests,SwitchTests}.cs` -- create `MainWindow` or call `StartWindow.Create`
- `tests/Calcseum.CasioMg880.Plugin.Tests/TestedModel.cs` -- `Wait` presses %, which blips in the melody mode
- `tests/Calcseum.CasioMg880.Tests/Mg880CalculatorTests.cs` -- `GameEndsTheCalculationAndAllClearLeadsBack` expects M during a game; changes with the correction

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioMg880/`, `tests/Calcseum.CasioMg880.Tests/` -- both corrections, tones of the game, with tests -- game sound
- [x] `src/Calcseum.CasioMg880.Plugin/`, its tests -- tone generator, output, view plays the reported tones -- first sound through all layers
- [x] `src/Calcseum.CasioMg880/`, its tests -- switch, melody mode, song -- the engine is complete
- [x] `src/Calcseum.CasioMg880.Plugin/`, its tests -- plain switch with three click areas, keys that go up, by mouse and computer -- melody mode for the user
- [x] `src/Calcseum.Plugins/`, `src/Calcseum.App/`, `tests/Calcseum.App.Tests/`, window drivers -- optional interface for sound, menu entry, file with the setting -- mute
- [x] `README.md`, `mg880-behaviour.md` -- switch, melody mode, sound; "the memory stays" at GAME is wrong now; own choices that the build shows to be missing -- documentation

**Acceptance Criteria:**
- INV-4: The app shall contain neither the name MG-880 nor a tone.
- REQ-17: The projects of the HP-35 and the Datamath in `src` shall have no change.
- REQ-14: All earlier tests shall pass; expected values change only for the two corrections.

## Implementation Notes

- The device closes after 30 s of silence and not after "some seconds": opening it takes about 0.2 s on Windows, and in a game the pauses between two tones are often longer than 5 s.
- Switching to the melody mode opens the device with a silent tone, so the first note is not late.
- 40 ms of samples are buffered. With 30 ms or less, the recording of the Windows output had gaps.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): medium 2, low 3, false 0, maybe-false 0.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | A short note is lost while the sound device opens | medium | patch | True: `Play(Tone.Silence)` replaces the tone in the generator before the device takes a sample, and only the switch to melody opens the device early. After 30 s of silence, a tap shorter than about 0.2 s is not heard; REQ-15 demands each note. |
| 2 | No test that "sound off" ends a tone of the game or a held note, and that "sound on" does not bring it back | low | patch | True: only the song is tested. The code is correct (`IsSoundOn` plays silence, then `SongTone`), but the matrix row names "a tone". |
| 3 | Tests without a source; own choices of the output are missing from mg880-behaviour.md | low | patch | True: INV-2 allows a source or "own choice", and the file has no entry for the output. |
| 4 | On Linux, a busy ALSA device blocks the open call | medium | patch | True by the documentation of ALSA: the mode 0 waits for the device. Then `_isRunning` stays true and no later tone tries again, against REQ-18. Not reproduced. |
| 5 | The plan does not log the 30 s as a deviation; a comment still says "some seconds" | low | patch for the comment, rest rejected | The Implementation Notes record the 30 s with the reason. The comment of `PlayTones` is out of date. |

## Design Notes

- **Tone:** a list of parts, each with start and end frequency, volume, and length; the last part can be open. This one form covers the sweep of the UFO, the four tones with gaps, and the fading notes. The engine reports a new tone or silence; a new tone replaces the old one.
- **Song:** the engine reports each note when its beat comes. The last step of a note stays open until the next report, so a late tick leaves no gap. For "sound on", the engine gives the rest of the current note.
- **Output:** one small device interface with three implementations, chosen by the operating system: `winmm` (`waveOut`) on Windows, ALSA (`libasound.so.2`) on Linux, AudioToolbox (`AudioQueue`) on macOS. All three belong to the system or its usual installation, so there is no new library and no new licence. They only take finished samples; generator, thread, and error handling are shared. Close the device after some seconds of silence, because an open stream can keep the computer from sleeping. Tests record tones or let the device fail.
- **Limits:** only Windows is packaged (decision of epic-hp35-simulator); this story adds no other package. Linux is checked in a container if Docker runs, with an ALSA device that writes into a file. macOS cannot be checked here; the README says so.
- **Generator:** a square wave without audible aliasing; ramps of 1 to 2 ms against clicks; the phase continues within a sweep.
- **Mute:** views with sound implement a small optional interface in `Calcseum.Plugins`; the app sets it and shows `Sound` only for them. The others stay unchanged.
- **AC in the melody mode:** the running tone ends, and AC blips like the other keys; it is silent only when it stops the song.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package, no new library

**Manual checks (if no CLI):**
- The implementer writes generated tones to a WAV file outside the repository and measures pitch, length, and jumps; then measures the time from key to sound in the package.
- Linux container, if Docker runs: the ALSA output writes the expected samples into a file. Otherwise report Linux as unchecked.
- The user listens in the package: a round, the scale, the song, sound off and on. It sounds like video A, without clicks or a disturbing delay.
