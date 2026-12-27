---
title: 'Users hear the HP 48GX'
type: feature
ticket: '5'
created: '2026-12-27'
status: built
baseline_revision: '6c4bd602f6fb7a6a455098cf81666b6d5fa071a3'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-21, REQ-22, INV-1, INV-2, INV-3, INV-4

**Problem:** The HP 48GX is silent: BEEP, the error beep, and the alarms are not heard, and the menu has no entry Sound for it.

**Approach:** The sound code of the MG-880 moves into a shared library `Calcseum.Sound`. The engine reports each change of bit 11 of OUT with its machine time; the plugin turns the changes into tones of the shared library each tick and implements `ISoundSource`.

## Boundaries & Constraints

**Always:**
- All requirement clauses of the story file apply as written; this plan does not repeat them.
- INV-1: no ROM, no code of another emulator; the beeper timing is measured on our own emulator with `roms/gxrom-k`.
- INV-2: each test names its source: hardware.md 4.2, the AUR entry BEEP, behaviour.md C42 and flag −56, or "own choice". The measurement of how K makes a tone goes first into hp48gx-hardware.md 4.2, marked K (decided by the user on 2026-12-27: M already stands for the Mastracci source there).
- INV-3: the engine gives only changes and times; it references no sound library and opens no device.
- INV-4: the app does not change; the HP 48GX uses the existing `ISoundSource` and Sound entry.
- The MG-880 sounds as before; only namespaces and the project of its sound code change.
- Tests with a ROM read `roms/gxrom-k` and are skipped without it.

**Never:**
- The browser (story 8), a volume control, the sound of other models.
- A change of the kept state format of story 2 or of the shared cases.
- Tuning the cycle times to make 440 Hz come out: if the measured tone is off by more than 2 %, stop and report.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-21 | Own ROM | sets and clears bit 11 with `OUT=C` at known cycle counts; `OUT=CS` between | one change each with its time; `OUT=CS` and a write of the same level report nothing | — |
| REQ-21 | BEEP | `440 1 BEEP` with K | changes for 1 s ± 2 %, half periods of 440 Hz ± 2 % | — |
| REQ-21 | Error beep | `1 ENTER +` with −56 clear, then `-56 SF` and again | changes with `Too Few Arguments`; then none | — |
| REQ-21 | Tones | a list of changes of a square wave, also one that stops and one that is still running at the end of a tick | parts of the same frequency and length; an open last part while it runs; silence after it stops | — |
| REQ-21 | Leaving | view leaves the window during a tone | `Tone.Silence` is played | — |
| REQ-22 | Mute | sound off, then a BEEP | nothing played; keys and display work; on again plays the next change | — |
| REQ-22 | No output | the device fails to open | the calculator works, no message | `SoundOutput` swallows the error, as now |
| INV-3 | Many changes | nobody drains the queue | the queue keeps only the newest changes | oldest dropped |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioMg880.Plugin/Sound/*` -- `SoundOutput`, `ToneGenerator`, `ISoundDevice`, `SystemSoundDevice`, Windows/Linux/Mac devices; move as they are
- `src/Calcseum.CasioMg880/Tone.cs` -- `Tone` and `TonePart`; the engine of the MG-880 makes them, so they move too
- `src/Calcseum.CasioMg880.Plugin/Mg880Model.cs`, `Mg880View.cs` -- pattern: the model owns one `SoundOutput(SystemSoundDevice.Open)`, the view gets `Action<Tone> play`, mutes with `Tone.Silence`, plays silence on detach
- `src/Calcseum.CasioMg880.Plugin/Calcseum.CasioMg880.Plugin.csproj` -- `AllowUnsafeBlocks` moves to the new library
- `src/Calcseum.App/Calcseum.App.csproj` -- copies every `*.dll` of a plugin's output into its folder, so `Calcseum.Sound.dll` lands in both folders without change
- `tests/Calcseum.CasioMg880.Plugin.Tests/SoundOutputTests.cs`, `ToneGeneratorTests.cs` -- move; `SoundWindowTests.cs` stays, pattern for the view tests
- `src/Calcseum.Saturn/SaturnProcessor.Instructions.cs` -- `OUT=CS` and `OUT=C` call `bus.SetOutput(Out)`
- `src/Calcseum.Hp48gx/Hp48gxMachine.cs` -- `SetOutput` (empty now), `Time` in `UnitsPerSecond`, `Load` of the state
- `src/Calcseum.Hp48gx/Hp48gxEmulator.cs` -- `Advance`, `Restore`
- `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs` -- `TickTime` 1/60 s, `Advance`, `PassTime` (`LongestStep` 100 ms), `OnDetachedFromVisualTree`, constructors; `Hp48gxModel.cs` -- `CreateView`
- `tests/Calcseum.Hp48gx.Tests/OriginalProgram.cs` (`Press("440 SPC 1 SPC α α B E E P ENTER")` style, skip without ROM), `OwnRom.cs` -- own ROMs
- `tests/Calcseum.Hp48gx.Plugin.Tests/TestedModel.cs`, `WindowDriver.cs` -- view tests
- `README.md` line 11 ("sound … still missing") and the HP 48GX section; `docs/plugin-guide.md` if it names the MG-880 sound folder

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Sound/` -- new project; `git mv` the seven sound files and `Tone.cs`; namespace `Calcseum.Sound`; `AllowUnsafeBlocks`; no Avalonia -- agent A
- [x] `src/Calcseum.CasioMg880*`, `tests/Calcseum.CasioMg880*` -- the engine references `Calcseum.Sound`; fix the usings; nothing else -- agent A
- [x] `tests/Calcseum.Sound.Tests/` -- new project; `git mv` `SoundOutputTests.cs` and `ToneGeneratorTests.cs`; `Calcseum.slnx` gets both projects -- agent A
- [x] `src/Calcseum.Hp48gx/` -- beeper changes in `Hp48gxMachine.SetOutput`, the queue, and the API of Design Notes -- agent B
- [x] `tests/Calcseum.Hp48gx.Tests/BeeperTests.cs` -- the own-ROM row, the queue cap, a restored state reports no change; with K: BEEP and the error beep rows -- agent B
- [x] `_bmad-output/epic-hp-48gx/hp48gx-hardware.md` 4.2 -- M: on K, half periods and length of `440 1 BEEP` and of the error beep, and that −56 skips it -- agent B
- [x] `src/Calcseum.Hp48gx.Plugin/BeeperTones.cs` -- turns changes into a `Tone` per tick (Design Notes); pure -- agent C
- [x] `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs`, `Hp48gxModel.cs`, csproj -- references `Calcseum.Sound`; `ISoundSource`; `Action<Tone> play` in the test constructor; drain in `Advance`; silence on detach and on mute -- agent C
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/BeeperTonesTests.cs`, `SoundTests.cs` -- the Tones, Leaving, Mute, No output rows, with a fake `play` and an emulator of an own ROM -- agent C
- [x] `README.md`, `docs/plugin-guide.md` -- the HP 48GX beeps; sound no longer missing; the shared library in the project table -- agent C

**Acceptance Criteria:**
- REQ-21: WHEN the view drains changes, it shall call `play` in the same `Advance`, so a tone starts within one tick (17 ms) plus the device buffer (40 ms).
- REQ-22: WHILE `IsSoundOn` is false, the view shall still drain the queue and call `play` with nothing but `Tone.Silence`.
- The MG-880: all its engine and plugin tests pass without a change other than usings.

## Implementation Notes

- One agent built A, B, and C one after the other; no parallel agents.
- `SystemSoundDevice` is public, not internal: both plugin models call `SystemSoundDevice.Open`, so internal does not compile.
- `BeeperTones.Next` returns `Tone?`: null means "nothing new to play" (no tone, or the open tone goes on), `Tone.Silence` ends an open tone. This replaces the check in the view that the Design Notes describe.
- Own choices beyond the Design Notes, in hp48gx-hardware.md 12.5: a level longer than 50 ms, or longer than twice the half period before it, is a pause without volume. Without this rule, the pause between two BEEPs would be heard as a low buzz.
- Measurement on K (hardware.md 4.2): `440 1 BEEP` gives half periods of 1.1400 ms (438.6 Hz, −0.3 %) for 997.5 ms; the error beep is 1410 Hz for 73.4 ms; with flag −56 set, `BEEP` is silent too. It is marked K, the document's letter for our own observation, because M names Mastracci there.
- The view drops the changes and resets `BeeperTones` when it leaves the window, so that a transfer that runs on is not heard later.
- `tests/Calcseum.App.Tests/StartTests.cs` lists `Calcseum.Sound.dll` in both plugin folders.

## Plan Change Log

## Review Triage Log

| # | Finding | Verdict | Evidence | Route |
|---|---|---|---|---|
| 1 | hardware.md 4.2 marks the measurement K, not M; the legend gives K as rough times of a probe machine | low | The user decided K on 2026-12-27 (INV-2); the legend did not cover exact times of our emulator | patch: one sentence in "What K means" |
| 2 | `BeeperTones.AddInterval`: a drop of more than 2× counts as a pause | false | Between two BEEPs the ROM always leaves the level low for the RPL code between them, a real gap; the rule is what keeps that gap silent instead of a low buzz. Without a gap the silent part is one half period | rejected |
| 3 | `BeeperTones.Next`: a closed tone cuts the closed tone before it | low | A closed tone starts and ends in one step, so it overlaps the next only after a catch-up step of up to 100 ms, by at most the step; the fix needs a new rule | rejected: rare, fix adds complexity |
| 4 | Both plugin folders ship `Calcseum.Sound.dll`; `LoadFrom` shares the first copy | low | Both copies come from the same build and are identical; harm needs a plugin folder from another build | rejected: hypothetical, fix adds a load context |
| 5 | `ToneGeneratorTests.cs` starts with a blank line | low | Line 1 was empty after the removed `using` | patch: line deleted |
| 6 | Task checkboxes unticked | — | About the plan file, no defect in the code | rejected; ticked anyway |
| 7 | `SystemSoundDevice` public and `Tone?` not in the Plan Change Log | — | Recorded in Implementation Notes; no defect in the code | rejected |

The two patches were applied directly, without the implementer, because each is one line in a document or a blank line.

## Design Notes

**Parts.** A, B, and C run at the same time; C codes against the names below and builds once A and B are done.

**Shared library (A).** `Calcseum.Sound` holds `Tone`, `TonePart`, `ToneGenerator`, `SoundOutput`, `ISoundDevice`, `SystemSoundDevice` (stays internal; add `InternalsVisibleTo` for `Calcseum.Sound.Tests` if a test needs it), and the three devices. `Tone.Fading` moves too; its comment says "a note", not "the MG-880". The MG-880 engine references the library only for `Tone` and `TonePart`; INV-3 holds because it never creates a `SoundOutput`. Own test project, because CLAUDE.md runs "a library's own tests and those of the models that use it", and `git mv` of two files is little work.

**Engine (B).**

```csharp
public readonly record struct Hp48gxBeeperChange(TimeSpan Time, bool IsOn);
// Hp48gxEmulator:
public TimeSpan Time { get; }                         // machine time now, same base as Change.Time
public IReadOnlyList<Hp48gxBeeperChange> TakeBeeperChanges(); // drains the queue
```

`SetOutput` compares bit 11 (`0x800`) with the last level and enqueues `machine.Time` (start of the instruction) converted from units to a `TimeSpan`. The last level starts from `Processor.Out` after a reset or `Load`, so a restore reports nothing. The queue keeps at most 65 536 changes (own choice) and drops the oldest. It is not part of the kept state.

**Plugin (C).** `BeeperTones` keeps the level, the time of the last change, and the last half period. `Tone Next(IReadOnlyList<Hp48gxBeeperChange> changes, TimeSpan now)`: each interval between two changes is a half period; runs of half periods within 1 % form one `TonePart(f, f, 1, length)` with `f = 1 / (2 × half period)`. If the last change is younger than two half periods at `now`, the last part is open (`Length` null) and keeps playing until the next tick replaces it; otherwise the tone ends and the generator falls silent. No changes and no open tone → nothing is played. A single change without a second one (DC) is silence. The view calls `Next` after `PassTime` each `Advance`, and `play` when the result differs from silence or ends an open tone. `Hp48gxModel` owns one `SoundOutput(SystemSoundDevice.Open)`, as the MG-880 model does; `Hp48gxView()` passes its `Play`. While the emulator catches up with `AddTime`, no changes come, so nothing is heard.

**Alarm.** No own test: an alarm uses the same beeper routine; the person checks it.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test tests/Calcseum.Sound.Tests`, `tests/Calcseum.CasioMg880.Tests`, `tests/Calcseum.CasioMg880.Plugin.Tests`, `tests/Calcseum.Hp48gx.Tests`, `tests/Calcseum.Hp48gx.Plugin.Tests`, `tests/Calcseum.App.Tests` (a library moves into plugin folders) -- once at the end; expected: all pass, none of the HP 48GX skipped here
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- because a test reads `README.md`

**Manual checks:**
- `440 1 BEEP` sounds as one second of A; `1 ENTER +` beeps, with `-56 SF` it does not; an alarm sounds; Sound off silences the HP 48GX; the MG-880 sounds as before.
