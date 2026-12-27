---
title: 'Users find their programs again in the HP 48GX'
type: feature
ticket: '2'
created: '2026-12-27'
status: built
baseline_revision: '6d4b673ce58c72a8fbcf858c0a929c4993d1455b'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/hp48gx-hardware.md', '_bmad-output/epic-hp-48gx/hp48gx-processor.md', '_bmad-output/epic-hp-48gx/hp48gx-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6

**Problem:** The HP 48GX forgets everything when it closes, its clock starts in 1991, and with the display off it runs too slowly.

**Approach:** The engine gets the exact speed, a clock that the caller sets, and its state as bytes. The plugin keeps these bytes in a file and gives the time of the computer. Section numbers below are those of hp48gx-hardware.md.

## Boundaries & Constraints

**Always:**
- INV-1: the state file holds no part of the ROM, only its SHA-256.
- INV-2: each test names its source; an own choice goes into section 12 first.
- INV-3: the engine reads no clock and no file. Only the plugin does.
- INV-4: the app does not change. In `Calcseum.Plugins`, only the comment of `CreateView` changes.
- INV-5: the documents name no place to download a ROM.
- INV-6: the state stays in the folder of the app for the user.
- A file that was there and could not be used is never overwritten.
- Tests with a ROM read `roms/gxrom-k`; without it, they are reported as skipped.

**Never:**
- No change of the other models, the Saturn library, and the shared cases.
- Not here: true look, computer keyboard (story 3), files (4), sound (5), cards (6), web (7, 8), a selectable speed, a menu entry that clears the memory.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-10 | Speed | One second with DON = 1, with DON = 0, and with a change in between | 7,083,000 and 7,868,000 quarter cycles; TIMER2 makes 8192 steps in each | – |
| REQ-10 | Slow read | Data read of 00138; of 00139 | 5 quarter cycles more; none | – |
| REQ-10 | Run time | Both programs of section 6 | 24 to 28 s; 105 to 129 s | – |
| REQ-11 | First start | Given time, empty memory, NO, DATE and TIME | This date and time | – |
| REQ-11 | Return | Kept state opened 2 days later; 1 year earlier | New date and time; stack unchanged; on stays on, off stays off | – |
| REQ-11 | Busy | State kept during a calculation | Right result, then right time | The setting waits for sleep |
| REQ-11 | Alarm | 10 s and 120 s after the return, on and off | Reported after 10 s and 120 s, ± 1 s | – |
| REQ-11 | Passed alarm | Due while the app was closed | Reported | – |
| REQ-11 | Real time | One hour in normal steps; a jump of 1 hour | At most 1 s difference; 1 hour further | Clock of the computer set back: the calculator follows |
| REQ-12 | Off and on | RS(ON), a digit, ON; 10 minutes without a key | Dark, still dark, the old stack; dark | – |
| REQ-13 | Exact state | Kept at 20 moments: awake, asleep, in an interrupt, controller half configured | Original and copy go on in the same way | – |
| REQ-13 | Lifecycle | Program, variable, stack, FIX 2; other model and back; close and open | All there, without the question | – |
| REQ-13 | Crash | Shown for one minute, then no orderly end | The file is at most one minute old | – |
| REQ-13 | Cannot write | Folder not writable; end in the middle of writing | No message; the earlier file stays usable | Next try after a minute |
| REQ-14 | Not usable | Cut short, changed byte, empty, other version, other ROM, locked | Empty memory; the old file has a new name before a new one is written | Renaming fails: nothing is written |
| REQ-09 | No ROM | State file there, ROM missing | The state file stays untouched | – |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Hp48gx/Hp48gxMachine.cs` -- `UnitsPerSecond`, `Time`, `Wait`, `UnitsToNextStep`, `_partOfStep`: the one time that has to change. `Read` is data only, so 00138 belongs there
- `src/Calcseum.Hp48gx/KeyQueue.cs` -- counts its 30 and 70 ms in machine time; not kept
- `src/Calcseum.Hp48gx/Hp48gxEmulator.cs` -- `Advance`, `_targetTime`, `_remainder`
- State outside of the processor: `HardwareRegisters` (`_nibbles`, `_crc`, `_clock`), `HardwareTimer` (`Value`, `_control`, `_isWakeServed`), `MemoryController` (`_mask`, `_base`, `_hasSize`, `IsConfigured`), `MemoryMap._ram`; `_pages` follows from the controllers
- `src/Calcseum.Saturn/SaturnProcessor.cs` -- all state has public setters, also `WasNintActive` and `WasOnActive`; no change needed
- `src/Calcseum.Hp48gx/Checksum.cs` -- the CRC for 80065
- `src/Calcseum.Hp48gx.Plugin/Hp48gxView.cs` -- `OnAttachedToVisualTree`, `OnDetachedFromVisualTree` (also when the window closes), `Advance`, `LongestStep`
- `src/Calcseum.CasioMg880.Plugin/HighScoreFile.cs` -- pattern: `DefaultFolder`, no exception from file errors
- `tests/Calcseum.Hp48gx.Tests/` -- `OwnRom.cs`, `Machines.cs` (`Run` uses `UnitsPerSecond`), `OriginalProgram.cs`, `DisplayReader.cs`
- `tests/Calcseum.Hp48gx.Plugin.Tests/TestedModel.cs`, `ProgramTests.cs` -- clocks override only `GetTimestamp`; `StandstillIsNotMadeUp` stays valid
- `docs/plugin-guide.md:420`, `src/Calcseum.Plugins/ICalculatorModel.cs:24`, `README.md:53` -- "no earlier numbers"

## Tasks & Acceptance

**Execution:**
- [x] `_bmad-output/epic-hp-48gx/hp48gx-hardware.md` -- 6.1: the measured results on 80069; 12: own choices of Design Notes, new row for the speed -- INV-2
- [x] `src/Calcseum.Hp48gx/` -- speed, slow read, clock, state, with the interface of Design Notes -- agent A
- [x] `tests/Calcseum.Hp48gx.Tests/` -- engine rows without a ROM -- agent A
- [x] `tests/Calcseum.Hp48gx.Tests/KeptProgramTests.cs` -- engine rows with a ROM -- agent B, from the documents
- [x] `src/Calcseum.Hp48gx.Plugin/StateFile.cs`, `Hp48gxView.cs` -- file, clock, minute, return -- agent C
- [x] `tests/Calcseum.Hp48gx.Plugin.Tests/` -- file and lifecycle rows, with an own ROM that counts in RAM; the row Lifecycle also with the ROM, through clicks. No test touches the real folder of the user -- agent C
- [x] `src/Calcseum.Plugins/ICalculatorModel.cs`, `docs/plugin-guide.md`, `README.md` -- a model may keep its memory; the file, its place, how to clear it, renamed files -- agent C

**Acceptance Criteria:**
- REQ-13: WHEN the HP 48GX leaves the window or the window closes, the plugin shall write the file before another view can read it.
- REQ-13: The state shall contain no held or waiting key.
- REQ-11: WHILE the clock waits for sleep, a further jump of the time shall be added and not lost.
- INV-1: A test shall find no 64 successive nibbles of the ROM in a state with empty RAM, apart from runs of one value.

## Implementation Notes

- 2026-12-27, before the agents: the four new methods of `Hp48gxEmulator` are there as stubs that throw `NotImplementedException`. Agent A replaces them and changes no signature.
- Three agents work in one folder at the same time. Each changes only the files of its tasks, commits nothing, and builds and tests with an output of its own inside of the repository, because the tests look for `roms` upwards from there: `dotnet test <project> --artifacts-path artifacts/agent-a` (or `-b`, `-c`; Git ignores `artifacts`). Each deletes this folder of its own at the end.
- `hp48gx-hardware.md` belongs to agent A. If B or C finds something for it, it goes into the report. In `tests/Calcseum.Hp48gx.Tests`, B owns only `KeptProgramTests.cs` and may add members to `OriginalProgram.cs`; the rest belongs to A.
- B and C write their code first and run it as soon as the methods of A work. If the project of A does not compile for a moment, wait and try again; do not repair it. The full checks of Verification run once at the end, not in the agents.
- Agent B found with the ROM that ON was lost after a return with the calculator off. K goes back to sleep without RTI after each event of TIMER2 while it is off, so ON gets no interrupt of its own, and the key queue waited for it for ever. The queue has three rules for ON now (hp48gx-hardware.md, 12.1).
- For the same reason, the clock is also set while an interrupt is in service, if the calculator is off (asleep, OUT = 0, INTOFF). Otherwise only the first change after switching off took effect, and an alarm did not come after the second return. This is an exception from Design Notes, recorded in 12.3.
- The state also keeps a clock change that waits, and the first key after a return waits 70 ms if a key was down when the state was taken.
- The full test run found one failure from story 1: a test of the TI-Datamath lists all models of the app, and the HP 48GX was missing in it. Only this expectation is changed.

## Plan Change Log

## Review Triage Log

Pass 1, 2026-12-27, lens quick: medium 2, low 4, false 0, maybe-false 0.

| Finding | Verdict | Route and evidence |
|---|---|---|
| The key queue can block all later keys if the processor wakes in the one step in which ON is up | medium | patch: confirmed in the code; ON is up, so its interrupt never comes, and after RTI the limit of 500 ms moves on for ever. ON is now pressed again in any case, with a test |
| The wait of 70 ms after a return misses a key that went down during an interrupt | low | patch: the wait comes always now |
| Own choices of the view are missing in section 12 | low | patch: new section 12.5, named by the tests |
| The file names are missing in section 12 | low | patch: also in 12.5 |
| 6.1 contradicts 12.3 | low | patch: 6.1 names the exception; story 7 will be built from it |
| README: a file that could not be read is renamed too, and the way back is not complete | medium | patch: both added, because a user could take an intact memory for lost |

## Design Notes

**Interface**

```csharp
// Hp48gxEmulator; the constructor still starts with empty memory
public static Hp48gxEmulator? Restore(Hp48gxRom rom, ReadOnlySpan<byte> state);  // null: not usable
public byte[] Save();
public void SetClock(DateTime localTime);
public void AddTime(TimeSpan missed);   // can be negative
```

**Time:** machine time counts in 1/55,729,044,000 s (7,083 × 7,868 × 1000), so a quarter cycle is exactly 7,868 units with DON = 1 and 7,083 with DON = 0. DON counts as it is before the instruction. A `long` lasts five years.

**Setting the clock:** both methods only note the change. It happens when the processor sleeps, no interrupt is in service, RUN of TIMER2 is 1, and the CRC at 80065 fits a time at 80058 that is not 0. Then, as in 6.1: TIMER2 = 16, 80058 = new time + 16, new CRC. Emulated time that passes while waiting counts. A later `SetClock` replaces what waits; `AddTime` adds to it.

**Automatic switch-off (own choice):** 80069 moves by the same amount, if it is not 0. Measured on 2026-12-27 with K: without this, a calculator that was on goes dark in less than 0.5 s after a jump of 1 hour or 2 days, and after a jump back by one year it does not switch off after 10 minutes, until a key sets 80069 anew. With it, it stays on, and the 10 minutes go on where they were. It also counts after sleep of the computer.

**Elapsed time in the view:** the difference of `GetUtcNow`, because the other clock stands still on some systems while the computer sleeps. Up to 100 ms are emulated, the rest goes to `AddTime`. A step back of less than 1 s is waited for, a larger one goes to `AddTime`. At each appearance: `SetClock(GetLocalNow())`.

**State:** a mark, version 1, SHA-256 of the ROM, the content, SHA-256 of all before. About 131 KB. `Restore` checks length and hash first. `Time` starts at 0 again; the part of the next TIMER2 step is kept.

**File:** `%LOCALAPPDATA%\Calcseum\hp-48gx-state.bin`. Write to `hp-48gx-state.tmp`, flush to the disk, then move over the old one. Written each minute without a comparison, because the timers always change the state. An unusable or unreadable file becomes `hp-48gx-state.unusable-1.bin`, with the first free number, so no earlier one is lost.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warning
- `dotnet test Calcseum.slnx`, once at the end, because `src/Calcseum.Plugins` changes -- expected: all pass, none of the HP 48GX skipped here
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass, because a test reads `README.md`

**Manual checks (if no CLI):**
- Store `« 2 * »` in a variable and close the app. Open it again: the variable is there and doubles a number, and TIME shows the time of the computer.
