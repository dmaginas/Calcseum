---
title: 'Users tell the time on a Casio CFX-400'
type: feature
ticket: '3'
created: '2026-12-28'
status: built
baseline_revision: 'fb02010ac84cf2c44081d15084e24234546b2fa3'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-07, REQ-08, REQ-09, REQ-10, REQ-17, REQ-18, INV-1, INV-2, INV-3, INV-4

**Problem:** The CFX-400 of stories 1 and 2 is only a calculator: it has no time, no calendar, no mode order, no return to the time, and forgets its memory when the app closes.

**Approach:** The engine's `Cfx400Watch` gets the time mode with the setting, the mode order time → scientific → base-n → time, and the return to the time; it receives the computer's local time from outside and offers its kept state as text. The plugin feeds it the time, measures the hold of B, flashes the position, and keeps the state in a file.

## Boundaries & Constraints

**Always:**
- INV-1: no scan, picture, text of a manual, or logo in the repository.
- INV-2: each test case names its source: "manual A p. N", "manual B p. N", or "own choice".
- INV-3: the engine has no user interface, no clock, no file, no sound, and no static state that changes; the plugin passes the computer's local time and tells it when B was held 2 s.
- INV-4: `src/Calcseum.App` and `src/Calcseum.Plugins` stay unchanged.
- Decisions 2026-12-28: return at the 6th change of the minute after the last key; the year digits stand for 1980 to 2079; a new or damaged state starts in 12 h, no difference, DEG, empty memory; B is held 2 s; mode order time, scientific, base-n, time; the watch opens in the time mode and keeps only the memory, the angle unit, the 12/24 choice, and the difference; a digit enters from the right into the two digits of the position, else the digit alone, else nothing; the hour is typed in 24 h and shown in the system set; digits other than 0 do nothing while the seconds flash; the time runs on during the setting.
- Decision 2026-12-28: while the year flashes, the lower row shows its four digits (`2026`) in place of hours and minutes, and the seconds are dark; the upper row stays.
- Behaviour document: days `SU MO TU WE TH FR SA`; 0 on the seconds sets 00, from 30 s on one minute more; a date that does not exist after the setting becomes the last day of the month.

**Never:**
- The alarm, the hourly signal, the stopwatch, their modes, the beeps, the light, the sound menu (story 4); the look true to scale and the computer keyboard (story 5); the web model (story 6).
- Changes to the calculations of stories 1 and 2 other than the mode order, to other models, or to the app.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-09 | Time, 12/24 | Tue 2026-06-30 22:58:50, 24 h; then A | `TU 6-30 22:58 50`; `TU 6-30 10:58 50` PM | none |
| REQ-09 | Midnight, noon | 00:05 and 12:05 in 12 h | `12:05` AM; `12:05` PM | none |
| REQ-07 | Mode order | C in time; C C in scientific; C C in base-n | `C1`, `0.`; `C2`, `0.` DEC; the time | none |
| REQ-08 | Return | `5` Min `2+` at 10:00:30, no key until 10:05:59, then 10:06:00; then C | calculator until 10:05:59; time at 10:06:00; `C1`, then `0.` with M | none |
| REQ-10 | Hold B | hold 1.9 s; hold 2 s (plugin) | nothing; seconds flash | none |
| REQ-10 | Positions | A six times; C once | second, hour, minute, year, month, date, second; date | none |
| REQ-10 | Digits | hour 10, `2` `3`; hour 10, `2` `5`; month 6, `0`; date `3` `1` in June, B | `2`, `23`; `2`, `5`; `6`; `31`, then `30` | out of range: unchanged |
| REQ-10 | Seconds | 0 at 22:58:20; 0 at 22:58:40; `5` on the seconds | `22:58 00`; `22:59 00`; nothing | none |
| REQ-10 | Year | `7` `9`; `8` `0` | lower row `2079`; `1980` | none |
| REQ-10 | Difference | set 5 min ahead, B; computer time +1 h | still 5 min ahead | none |
| REQ-17 | Restart | 5 min ahead, 24 h, `5` Min, RAD; new view, same folder | time 5 min ahead in 24 h; C, MR: `5.` M RAD | none |
| REQ-18 | Damaged | file missing, empty, not JSON, bad memory | 12 h, no difference, DEG, no M | start fresh, no message |

</frozen-after-approval>

## Code Map

- `src/Calcseum.CasioCfx400/Cfx400Watch.cs` -- the mode switch of story 2 (`SwitchMode`, C on `IsCleared`); becomes the mode order with the time mode
- `src/Calcseum.CasioCfx400/Cfx400Calculator.cs` -- `_memory` (line 46), `_unit` (47), `IsCleared`; needs a constructor or internal access for the kept memory and unit; entering always presses C on it
- `src/Calcseum.CasioCfx400/Cfx400BaseNCalculator.cs` -- `IsCleared`; new each time it is entered, unchanged
- `src/Calcseum.CasioCfx400/Cfx400Number.cs` -- internal `Create(mantissa, exponent)`, `Mantissa`, `Exponent`; memory as text for the kept state
- `src/Calcseum.CasioCfx400/Cfx400Display.cs` -- add the time part; keep the calculator fields as they are
- `src/Calcseum.CasioCfx400.Plugin/Cfx400View.cs` -- timer runs only for the mode name; becomes always on while attached (50 ms), passes `TimeProvider.GetLocalNow()`, measures the hold, writes the state
- `src/Calcseum.CasioCfx400.Plugin/CalculatorKey.cs` -- `ClickMode.Press`; `IsPressed` tells whether B is still down
- `src/Calcseum.CasioCfx400.Plugin/LiquidCrystalDisplay.cs` -- draws the calculator; add the time, AM/PM, and the flashing position; `Text` for tests
- `src/Calcseum.CasioCfx400.Plugin/Cfx400Model.cs` -- `CreateView` passes the folder `LocalApplicationData/Calcseum`
- `src/Calcseum.CasioMg880.Plugin/HighScoreFile.cs`, `src/Calcseum.Hp48gx.Plugin/StateFile.cs` -- pattern for the folder and an atomic write (temp file, move); copy, do not reference
- `tests/Calcseum.CasioMg880.Plugin.Tests/TestedModel.cs` -- pattern for a temp folder per test
- `tests/Calcseum.CasioCfx400.Tests/Keys.cs`, `SharedCase.cs`, `tests/cases/cfx-400.json` (BaseNSwitch, lines 223–239) -- case notation; cases with C on a cleared base-n display change
- `tests/Calcseum.CasioCfx400.Plugin.Tests/` (`TestedModel.cs`, `WindowDriver.cs`, `Cfx400WindowTests.cs`) -- the manual clock gets a local time; `Open()` now shows the time

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.CasioCfx400/` -- `Cfx400Watch(DateTime computerTime, Cfx400KeptState? kept)`, `SetComputerTime(DateTime)`, `Hold(Cfx400Key)`, `Kept`; time mode with 12/24, setting, mode order, return; `Cfx400KeptState` with `ToText()` and `FromText(string)` (null when damaged); `Cfx400Display.Time` -- the engine
- [x] `tests/cases/cfx-400.json`, `Keys.cs`, `SharedCase.cs`, new engine tests -- each matrix row but the plugin ones, with source; BaseNSwitch cases that now reach the time move to a group `Modes` with a start time; `FromText` on damaged texts -- proof
- [x] `src/Calcseum.CasioCfx400.Plugin/` -- view always ticking, hold of B after 2 s, flashing at 1 Hz, state file `casio-cfx-400-state.json` written after a key when `Kept` changed, LCD draws the time -- the plugin
- [x] `tests/Calcseum.CasioCfx400.Plugin.Tests/` -- start shows the time; hold 1.9 s and 2 s; restart with the same folder; damaged files; the calculator tests open the scientific mode first -- proof
- [x] `_bmad-output/epic-casio-cfx400/cfx400-behaviour.md` -- replace the story-1 and story-2 notes on reaching the modes; add the own choices of the build below -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change.
- REQ-07: All earlier cases of the CFX-400 shall pass, except the cases that now reach the time by the mode order (decided 2026-12-28 after the review).
- REQ-17: WHEN writing the file fails, the CFX-400 shall go on without a message.

## Implementation Notes

- Engine: `Cfx400Watch(DateTime, Cfx400KeptState?)` replaces the parameterless constructor; `Cfx400Display.Time` is a `Cfx400Time` (day, date, clock, seconds, AM/PM, flashing `Cfx400TimePart`), and in the time mode the calculator fields are empty. `Cfx400KeptState` is a record with `New`, `ToText()`, and `FromText()`; the calculator got an internal constructor and `Memory`/`Unit` for it.
- Cases: the 13 BaseNSwitch cases and the one BaseNError case (`CA÷1÷0=[E:HEX]C[0.:HEX]C[C1]`) that now reach the time moved to the group `Modes`, rewritten with a start time; the 4 BaseNSwitch cases that stay in the calculator are unchanged. New groups: Modes, Return, Time, Setting. `=` leaves no cleared scientific display, so the Modes cases use `A=` (a `)` that does nothing) to end `C1` and keep it cleared.
- Plugin: `Cfx400View(folder, clock)`; the timer runs whenever the view is attached; `StateFile` (`casio-cfx-400-state.json`) writes through a temporary file and ignores failures. The test clock gives a local time in UTC, and each `TestedModel` has its own folder below the test output (`states/<guid>/Calcseum`).
- Own choices beyond the Design Notes, written into cfx400-behaviour.md: month and date without leading zeros (`7-4`); a typed date the month lacks is kept through a later month or year (31 May, month 6: `6-31`, counts as 30 June); the flash shows the position in the first half of each second counted from the last key; values beside the four in the JSON are ignored.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 3, low 3, false 1, maybe-false 0.

| # | Lens | Finding | Verdict | Route | Evidence |
|---|------|---------|---------|-------|----------|
| 1 | quick | case `H0` at 22:58:20 names manual A p. 4, the value 00 is an own choice | medium | patch | cfx400-behaviour.md: the manual does not say to what value; source changed to "own choice" (INV-2). |
| 2 | quick | year cases name manual A p. 4, the year display and 1980–2079 are decisions | low | patch | The year case changed to "own choice"; the positions case keeps p. 4, its subject is the order of the manual. |
| 3 | quick | Return case at the limit names manual A p. 2 | medium | patch | The manual says 5 or 6 minutes; the limit is the decision of 2026-12-28; source changed to "own choice". |
| 4 | quick | BaseNError case `CA÷1÷0=…C[C1]` moved to Modes, but the criterion allows only BaseNSwitch cases | low | intent_gap (user) | The case reaches the time by the decided mode order; only the wording of the criterion was too narrow. The user approved the new wording on 2026-12-28. |
| 5 | quick | state file written without a flush to disk before the move | medium | patch | Hp48gx StateFile flushes with `Flush(flushToDisk: true)`; a crash could leave a partial file and lose the state. |
| 6 | quick | two window tests read the user's real state file | low | patch | ViewOffersNoMenuEntriesAndNoSound moves to TestedModel; AppFindsAndStartsTheModel needs the real model, only reads; comment corrected. |
| 7 | quick | a difference over 36 600 days makes the whole file damaged | low | reject | Only reachable with a computer clock after 2079 set back to 1980; the difference does not drift while time runs. A guard would add complexity for a case nobody meets. |

## Design Notes

Own choices of the build (the ticket does not settle them):
- The hold counts only for a B pressed in the time mode outside the setting, with no key since; a B that ends the setting and is held starts nothing.
- The return counts minutes of the shown time from the minute of the last key; if the time goes back, it counts from the new minute. The setting has no return.
- Setting the seconds also sets the parts of a second to 0. Each digit changes the difference at once. The typed date stays as typed (`31` in June) until B or until the date changes by itself; the difference uses the last day of the month.
- 24 h shows the hour without a leading zero: `0:05`.
- The kept state is JSON: `{"difference": ticks, "is24Hour": true, "unit": "Rad", "memory": "5E0"}`; a memory with more than 12 digits or beyond the range, or a difference over 36 600 days, is damaged.

Case notation: a case whose steps begin with `{2026-06-30 22:58:50}` starts in the time mode at that computer time; `{22:59:40}` later sets a new time on the same date; `H` is B pressed and held 2 s. Any other case starts in the scientific mode, cleared, as after C and the end of `C1`. Time display: digits, then after a colon `AM`/`PM` and the flashing position: `{2026-06-30 22:58:50}[TU 6-30 10:58 50:PM]H[TU 6-30 10:58 50:PM Second]`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.CasioCfx400.Tests` and `dotnet test tests/Calcseum.CasioCfx400.Plugin.Tests` -- expected: all pass; no other tests, as only this model changes

**Manual checks (if no CLI):**
- In the app, the CFX-400 opens with the computer's time; set 5 minutes ahead, restart: still 5 minutes ahead; a damaged file gives a fresh watch.
