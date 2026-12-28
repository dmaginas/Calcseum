---
id: 3
type: story
title: "Users tell the time on a Casio CFX-400"
parent: epic-casio-cfx400
covers: [REQ-07, REQ-08, REQ-09, REQ-10, REQ-17, REQ-18]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md]
after: [1, 2]
refined: true
hitl: false
risk: medium
---

# Users tell the time on a Casio CFX-400

## Description

The CFX-400 of stories 1 and 2 gets its time mode: it shows the time and date of the computer, the user sets them, C steps from the time through both calculator modes and back, an unused calculator returns to the time, and the state stays after a restart. The alarm and the stopwatch join the order in story 4.

## Requirements

- **REQ-09 — Time:** The CFX-400 shall show the day of the week, month and date, hours, minutes, and seconds of the computer's local time plus the kept difference.
- **REQ-09 — Days:** The CFX-400 shall write the day of the week as `SU MO TU WE TH FR SA`.
- **REQ-09 — 12/24:** WHEN the user presses A in the time mode, the CFX-400 shall switch between the 12-hour and the 24-hour system.
- **REQ-09 — AM/PM:** WHILE the 12-hour system is set, the CFX-400 shall show `AM` or `PM` in the time mode.
- **REQ-07 — To the calculator:** WHEN the user presses C in the time mode, the CFX-400 shall show `C1`, then the scientific mode with `0.`.
- **REQ-07 — To base-n:** WHEN the user presses C with a cleared display in the scientific mode, the CFX-400 shall show `C2`, then `0.` with `DEC`.
- **REQ-07 — To the time:** WHEN the user presses C with a cleared display in the base-n mode, the CFX-400 shall show the time.
- **REQ-08 — Back to the time:** WHEN no key was pressed in a calculator mode until the 6th change of the minute, the CFX-400 shall show the time.
- **REQ-08 — Cleared on the way:** WHEN the CFX-400 returns to the time by itself, it shall clear the calculation.
- **REQ-08 — Kept on the way:** WHEN the CFX-400 leaves a calculator mode, it shall keep the memory and the angle unit.
- **REQ-10 — Start setting:** WHEN the user holds B for 2 s in the time mode, the CFX-400 shall flash the seconds.
- **REQ-10 — Positions:** WHEN the user presses A in the setting, the CFX-400 shall flash the next position in the order second, hour, minute, year, month, date.
- **REQ-10 — Back:** WHEN the user presses C in the setting, the CFX-400 shall flash the position before in that order.
- **REQ-10 — Digits:** WHEN the user presses a digit key in the setting, the CFX-400 shall set the flashing position as cfx400-behaviour.md describes.
- **REQ-10 — Out of range:** IF neither the last two digits nor the last digit alone fit the range of a position, THEN the CFX-400 shall leave it unchanged.
- **REQ-10 — Seconds:** WHEN the user presses 0 while the seconds flash, the CFX-400 shall set them to 00, and with 30 to 59 seconds add a minute.
- **REQ-10 — Year:** The CFX-400 shall read the two digits of the year as 1980 to 2079.
- **REQ-10 — Date:** IF the set date does not exist, THEN the CFX-400 shall show the last day of that month.
- **REQ-10 — End setting:** WHEN the user presses B in the setting, the CFX-400 shall end the setting.
- **REQ-10 — Difference:** WHEN the user sets the time or the date, the CFX-400 shall keep the difference to the computer's time.
- **REQ-17 — Kept:** WHEN the user opens the CFX-400 again, it shall have the memory, the angle unit, the 12/24 choice, and the time difference of before.
- **REQ-17 — Opened:** WHEN the user opens the CFX-400, it shall show the time mode.
- **REQ-18 — Damaged:** IF the kept state cannot be read, THEN the CFX-400 shall start with no difference, 12 hours, DEG, and an empty memory.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the calculations of stories 1 and 2, the other models, and the app.
- Not in this story: the alarm and its mode, the hourly signal, the stopwatch and its mode, the beeps, the light, and the sound menu (story 4); the return from the alarm mode (story 4); the look true to scale and the computer keyboard (story 5); the web model (story 6).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-09 | Computer time Tue 2026-06-30 22:58:50, 24 h; then A | `TU 6-30 22:58 50`; then `10:58 50` with `PM` | Automated test, source manual and own choice |
| REQ-09 | 00:05 and 12:05 in 12 h | `12:05` with `AM`; `12:05` with `PM` | Automated test, source own choice |
| REQ-07 | C in time; C C in scientific; C C in base-n | `C1`, `0.`; `C2`, `0.` with `DEC`; the time | Automated test and plugin test, source manual and own choice |
| REQ-08 | `5 Min 2 +` at 10:00:30, no key until 10:05:59, then 10:06:00 | the calculator until 10:05:59; the time at 10:06:00; back in the calculator `0.` with `M` | Automated test, source manual and own choice |
| REQ-10 | Hold B 1.9 s; hold B 2 s | nothing; the seconds flash | Plugin test, source own choice |
| REQ-10 | In the setting, A six times; C once | second, hour, minute, year, month, date, second; date | Automated test, source manual |
| REQ-10 | Hour 10, then `2` `3`; hour 10, then `2` `5`; month 6, then `0`; date `3` `1` in June, B | `2`, then `23`; `2`, then `5`; `6` unchanged; `30` | Automated test, source own choice |
| REQ-10 | 0 at 22:58:20 and at 22:58:40 | `22:58 00`; `22:59 00` | Automated test, source manual and own choice |
| REQ-10 | Year `7` `9`; year `8` `0` | 2079; 1980 | Automated test, source own choice |
| REQ-10 | Set 5 minutes ahead, B, computer time goes on 1 h | the shown time is still 5 minutes ahead | Automated test, source own choice |
| REQ-17 | Set 5 minutes ahead, 24 h, `5 Min`, RAD; close and open the app | the time 5 minutes ahead in 24 h; in the calculator MR `5.` with `M` and RAD | Plugin test, source own choice |
| REQ-18 | Kept state missing, empty, or not readable | no difference, 12 h, DEG, no `M` | Plugin test, source own choice |
| INV-1, INV-3, INV-4 | The files of the story; the engine; the app | No scan or logo; no user interface, clock, or static state in the engine; no CFX-400 code in the app | Review |

Verify: In the app, the CFX-400 opens with the computer's time; after setting it 5 minutes ahead and a restart of the app, it is still 5 minutes ahead; a damaged state gives a fresh watch.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Modes, Time and calendar, Own choices
- manual — Casio, Module No. 463 User's Guide, pp. 2 to 4, 15: <https://raredigitalwatches.com/manuals/cfx_40.pdf>
- sibling — _bmad-output/epic-casio-cfx400/tickets/story-users-calculate-in-other-number-bases-on-a-casio-cfx-400.md and its plan

## Notes

- Story 2 added Cfx400Watch: C on a cleared display only toggles scientific/base-n (C2/C1); replace it with the mode order of p. 3 and adjust the BaseNSwitch cases in tests/cases/cfx-400.json.
- Risk: medium, because the time comes from the computer and the state is written to disk; a wrong difference or a lost state is what the user notices.
- Decision: 2026-12-28, The calculator modes return to the time at the 6th change of the minute after the last key, so after 5 to 6 minutes. The user approved it.
- Decision: 2026-12-28, The two digits of the year stand for 1980 to 2079. The user approved it.
- Decision: 2026-12-28, A new watch, and one whose kept state is damaged, starts in 12 hours. The user approved it.
- Decision: 2026-12-28, B is held for 2 s to start the setting. The user approved it.
- Decision: 2026-12-28, Until story 4, the mode order is time, scientific, base-n, and back to the time; story 4 puts the alarm and the stopwatch after base-n. The user approved it.
- Decision: 2026-12-28, The CFX-400 opens in the time mode; a calculation in progress is not kept, only the memory and the angle unit. The user approved it.
- Decision: 2026-12-28, A digit in the setting enters from the right into the two digits of the position; if the two digits are beyond the range, the digit alone is taken, and if that is beyond the range too, the position stays. The hour is typed in 24 hours and shown in the system set. Digits other than 0 do nothing while the seconds flash. The time runs on during the setting. The user approved it.
