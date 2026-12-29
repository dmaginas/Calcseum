---
title: 'Users wake to the alarm of a Casio CFX-400'
type: feature
ticket: '4'
created: '2026-12-29'
status: built
baseline_revision: 'e620cb1b153bf49aaf2f192e5e17a5a0f6d83173'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md', '_bmad-output/epic-casio-cfx400/cfx400-look.md', '_bmad-output/epic-casio-cfx400/tickets/story-users-wake-to-the-alarm-of-a-casio-cfx-400.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, REQ-12, REQ-13, REQ-15, REQ-19, REQ-26, INV-1, INV-2, INV-3, INV-4

**Problem:** The CFX-400 has no alarm mode and no sound: C goes from base-n to the time, and the watch cannot wake anyone.

**Approach:** The engine `Cfx400Watch` gets the alarm mode with its setting, the on and off states, and the marks, and reports tones as the engine of the MG-880 does. The plugin plays them, offers `Sound` in the menu, draws the alarm mode and the marks, and keeps the alarm in the state file.

## Boundaries & Constraints

**Always:**
- INV-1: no recording, scan, or logo; each tone is calculated.
- INV-2: each test case names its source: "manual A p. N", "manual B p. N", or "own choice".
- INV-3: the engine has no user interface, sound device, clock, file, or static state that changes; time comes only through `SetComputerTime`.
- INV-4: `src/Calcseum.App`, `src/Calcseum.Plugins`, and `src/Calcseum.Sound` stay unchanged.
- Decisions 2026-12-29: 2048 Hz; signal one beep of 0.1 s; alarm 4 beeps a second for 20 s; the press that stops the alarm does nothing else; new watch with alarm 0:00, both off; setting does not turn it on; the hour is typed in 24 hours; L does nothing in the setting; the alarm mode and its setting return at the 3rd change of the minute; minimized counts as shown.
- Mode order until story 7: time, scientific, base-n, alarm, time.
- Muted or without a device, the watch behaves the same: a press during the unheard alarm only ends it.
- No automated test opens a sound device or writes into the profile of the user.

**Never:**
- The stopwatch, its beeps, SPLIT, and the light (story 7); the web model (story 6); a volume control.
- Changes to the calculations, the time mode, or other models.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11 | Mode order | C on cleared base-n; C again | alarm mode; the time | none |
| REQ-11 | Display | 10:58, alarm 6:45, 12 h; alarm 18:45, 24 h | `AL 10:58`, `6:45` AM; `18:45` without a half | none |
| REQ-11 | Setting | new watch: B, `7`, A, `3` `0`, C, B | hour flashes, `7:00`, minute, `7:03`, `7:30`, hour, ends | digit out of range: unchanged |
| REQ-11, REQ-12 | States | L four times from both on | no mark; bars; bell; both; in every mode, also with `C1` | none |
| REQ-11 | Alarm | on, time runs into its minute, each mode and setting | alarm for 20 s; again the next day | off: silence |
| REQ-11 | Stop | `5` in the scientific mode, twice; B held 2 s in the time mode | first only silence, then `5.`; no setting | none |
| REQ-12 | Signal | 9:59:59 to 10:00:00; with an alarm at 10:00 | one beep; only the alarm | off: silence |
| REQ-13 | Jump | set by keys, asleep, or time set back, past or onto the minute | silence | none |
| REQ-13 | Closed, other model | while the alarm sounds | silence at once; minimizing changes nothing | none |
| REQ-15 | Demonstration | A held 25 s, released; A in the setting | alarm sound all the time, then silence; only the position moves | another key also ends it |
| REQ-11 | Return | last key 10:00:30, also in the setting | alarm mode until 10:02:59, the time at 10:03:00, set value kept | none |
| REQ-11 | Kept | alarm 7:30, alarm only, reopen; file of story 3 | the same; its values, alarm 0:00, both off | alarm value of a wrong kind or range: damaged |
| REQ-19 | Mute | off during the alarm; on within the 20 s | silent; the rest is heard; same displays | none |
| REQ-26 | No device | fails at the start or during a tone | everything else works | no message |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioCfx400/Cfx400Watch.cs` -- `Mode`, `Press` (BaseN + C on `IsCleared` goes to the time), `SetComputerTime` (return, `ReturnMinutes`), `Fit` (digit rule, reuse), `ShowTime`, `Kept`
- `src/Calcseum.CasioCfx400/Cfx400Display.cs` -- record with optional `Time`; add the alarm part and the two marks as optional values
- `src/Calcseum.CasioCfx400/Cfx400KeptState.cs` -- `ToText`, `FromText`; new values optional when missing
- `src/Calcseum.CasioMg880/Mg880Simulator.cs` -- pattern: `event Action<Tone>? ToneChanged`, reference to `Calcseum.Sound`
- `src/Calcseum.Sound/Tone.cs` -- `Tone`, `TonePart` (volume 0 is a gap), `Steady`, `Silence`; do not change
- `src/Calcseum.CasioMg880.Plugin/Mg880View.cs`, `Mg880Model.cs`, `CalculatorKey.cs` -- pattern: `ISoundSource`, `play` delegate, silence on detach, `SoundOutput(SystemSoundDevice.Open)`, event `Released`
- `src/Calcseum.CasioCfx400.Plugin/Cfx400View.cs` -- `Press`, `AdvanceTime` (50 ms), `ShowState` (flashing reads only `Time.Setting`)
- `src/Calcseum.CasioCfx400.Plugin/LiquidCrystalDisplay.cs` -- `DrawDay` reads AL; `DateDigits`, `TimeDigits`, colon code in `DrawTime`; `Text` for tests
- `tests/Calcseum.CasioCfx400.Tests/{Keys,SharedCase,Cfx400WatchTests}.cs`, `tests/cases/cfx-400.json` -- notation; cases of the group `Modes` that go from base-n to the time get the alarm mode between
- `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- `TestedModel` gets the played tones; `ViewOffersNoMenuEntriesAndNoSound` changes
- `tests/Calcseum.CasioMg880.Plugin.Tests/SoundWindowTests.cs` -- pattern for mute, detach, minimize, missing device; check `OnlyThisModelHasTheEntryForTheSound`

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400/` -- alarm mode, setting, states, marks, return, `Release(Cfx400Key)`, `ToneChanged`, `CurrentTone`, kept values -- the engine
- [x] `tests/cases/cfx-400.json`, `tests/Calcseum.CasioCfx400.Tests/` -- each matrix row but the plugin ones, with source; notation for tones and release; old state texts -- proof
- [x] `src/Calcseum.CasioCfx400.Plugin/` -- plays tones, `ISoundSource`, `Released`, alarm mode with its colon at the dash, bell and bars, flashing -- the plugin
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- demonstration by mouse and computer key, lost focus, mute, close, other model, minimize, missing device, restart, places of the marks -- proof
- [x] `README.md`, `cfx400-behaviour.md` -- alarm mode, sound, the project list; mode order; own choices below -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App`, `src/Calcseum.Plugins`, and `src/Calcseum.Sound` shall have no change.
- REQ-11: All earlier cases shall pass; only those that go from base-n to the time change, by the alarm mode between.

## Implementation Notes

- An alarm that runs its full 20 s reports no silence: its tone ends by itself, and an end by the clock could cut the last beep while the device opens. A jump of the time out of the 20 s reports silence.
- The signal does not break off a demonstration; an alarm that falls into it starts anew and goes on after A goes up. Another key ends the demonstration and acts as usual.
- 16 cases of the group `Modes` changed, all by the alarm mode between base-n and the time. `AppFindsAndStartsTheModel` runs with the sound off, so that no alarm of the user can open a device.
- `cfx400-look.md` got the places of the bell, the bars, and the small colon.
- The plugin folder now holds `Calcseum.Sound.dll`, so `tests/Calcseum.App.Tests` belongs to the verification too.
- A person still has to listen to the sounds.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 1, low 1, false 0, maybe-false 0.

| # | Lens | Finding | Verdict | Route | Evidence |
|---|------|---------|---------|-------|----------|
| 1 | quick | `BuildPutsEachPluginIntoItsOwnFolder` does not expect `casio-cfx-400/Calcseum.Sound.dll` | medium | patch | True: the test compares the full list, and the engine now references `Calcseum.Sound`; the plan ran no app tests. Entry added, app tests run. |
| 2 | quick | `RestOfTheAlarmIsHeardWhenTheSoundComesBack` writes the sound setting that all tests share | low | patch | True: a failure while the sound is off would leave `sound.txt` off for later tests. The test now has its own file. |

## Design Notes

- Running and jumping: a step of the computer time of more than 0 and at most 5 s is running; a longer or a negative one is a jump. So a short stall of the app loses no alarm. A change by the keys is never running.
- The alarm sounds while the computer time lies within 20 s after its start; the tone has 80 beeps of 0.125 s with equal gaps. `CurrentTone` gives the rest of it, for the menu. The demonstration starts anew each 20 s while A is held.
- The key that stops the alarm counts as a key for the return.
- State file: `"alarm": minutes of the day, "isAlarmOn": true, "isSignalOn": false`; each may be missing.
- Notation: `[AL 10:58 6:45:AM Hour Alarm Signal]`, the marks as last signs in every mode; `<Alarm>`, `<Signal>`, `<End>`, `<>`: the tones reported since the last such check; `U` releases the last key.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.CasioCfx400.Tests`, `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests`, and `dotnet test tests/Calcseum.App.Tests` -- expected: all pass

**Manual checks (a person):**
- Set the alarm one minute ahead: 20 s of sound; the signal at the full hour; the demonstration; mute.
