---
id: 4
type: story
title: "Users wake to the alarm of a Casio CFX-400"
parent: epic-casio-cfx400
covers: [REQ-11, REQ-12, REQ-13, REQ-15, REQ-19, REQ-26]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md, _bmad-output/epic-casio-cfx400/cfx400-look.md]
after: [3]
refined: true
hitl: true
risk: medium
---

# Users wake to the alarm of a Casio CFX-400

## Description

The CFX-400 gets its alarm mode after base-n: the user sets a daily alarm, turns the alarm and the hourly signal on and off, and hears both while the watch is shown. The menu entry of the app mutes the watch. A person listens to the sounds.

## Requirements

- **REQ-07 — To the alarm:** WHEN the user presses C with a cleared display in the base-n mode, the CFX-400 shall show the alarm mode.
- **REQ-07 — From the alarm:** WHEN the user presses C in the alarm mode outside the setting, the CFX-400 shall show the time.
- **REQ-11 — Display:** The alarm mode shall show `AL`, the current time in the upper row, and the alarm time in the lower row.
- **REQ-11 — 12/24:** The CFX-400 shall show both times of the alarm mode in the system set, with `AM` or `PM` of the alarm time in 12 hours.
- **REQ-11 — Start setting:** WHEN the user presses B in the alarm mode, the CFX-400 shall flash the hour of the alarm.
- **REQ-11 — Positions:** WHEN the user presses A or C in the alarm setting, the CFX-400 shall flash the other position, hour or minute.
- **REQ-11 — Digits:** WHEN the user presses a digit key in the alarm setting, the CFX-400 shall set the flashing position by the digit rule of the time setting.
- **REQ-11 — End setting:** WHEN the user presses B in the alarm setting, the CFX-400 shall end the setting.
- **REQ-11 — On and off:** WHEN the user presses L in the alarm mode, the CFX-400 shall go to the next state of cfx400-behaviour.md.
- **REQ-11 — Marks:** The CFX-400 shall show the bars while the alarm is on, in every mode.
- **REQ-12 — Marks:** The CFX-400 shall show the bell while the hourly signal is on, in every mode.
- **REQ-11 — Alarm:** WHEN the shown time runs into the alarm minute with the alarm on, the CFX-400 shall sound the alarm for 20 s, in every mode.
- **REQ-11 — Stop:** WHEN the user presses a button or a key while the alarm sounds, the CFX-400 shall only end the alarm.
- **REQ-12 — Signal:** WHEN the shown time runs into a full hour with the signal on, the CFX-400 shall sound one beep of 0.1 s.
- **REQ-12 — Alarm first:** IF the alarm and the signal fall on the same moment, THEN the CFX-400 shall sound only the alarm.
- **REQ-13 — Missed:** IF the shown time jumps past an alarm or a full hour, THEN the CFX-400 shall sound neither.
- **REQ-13 — Not shown:** WHEN the CFX-400 is closed or another model is chosen, it shall end its sound at once.
- **REQ-15 — Demonstration:** WHILE the user holds A in the alarm mode outside the setting, the CFX-400 shall sound the alarm.
- **REQ-08 — Back to the time:** WHEN no key was pressed in the alarm mode until the 3rd change of the minute, the CFX-400 shall show the time.
- **REQ-17 — Kept:** WHEN the user opens the CFX-400 again, it shall have the alarm time and the on or off state of alarm and signal of before.
- **REQ-17 — Older state:** IF the kept state has no alarm values, THEN the CFX-400 shall take those of a new watch and keep the rest.
- **REQ-19 — Mute:** WHILE `Sound` is off in the menu, the CFX-400 shall be silent and show the same displays.
- **REQ-26 — No sound output:** IF the computer cannot play sound, THEN the CFX-400 shall work silently, without a message.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the calculations, the time mode and its setting, the other models, the app, and the sound library.
- Not in this story: the stopwatch, its beeps, and the light (story 7); the web model (story 6).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-07 | C in a cleared base-n mode; C again | `AL`; the time | Automated test, source manual |
| REQ-11 | Alarm 6:45, time 10:58, 12 h; 24 h with alarm 18:45 | `AL 10:58`, `6:45`, `AM`; `18:45` without PM | Automated test, source manual and own choice |
| REQ-11 | B, `7`, A, `3` `0`, B on a new watch | hour flashes, `7:00`, minute flashes, `7:03`, `7:30`, nothing flashes | Automated test, source manual and own choice |
| REQ-11, REQ-12 | L four times from both on | no mark; bars; bell; both | Automated test, source manual |
| REQ-11 | Alarm 6:45 on; time runs from 6:44:59 to 6:45:00, in each mode | Alarm until 6:45:20, then silence; again the next day | Automated test, source manual |
| REQ-11 | `5` in the scientific mode while the alarm sounds; `5` again | silence, display unchanged; `5.` | Automated test, source manual and own choice |
| REQ-12 | Signal on, 9:59:59 to 10:00:00; the same with an alarm at 10:00 | one beep; only the alarm | Automated test, source manual and own choice |
| REQ-13 | Time set or computer asleep from 6:44 to 6:46 | silence | Automated test, source own choice |
| REQ-13 | Close the model or choose another while the alarm sounds | silence at once | Plugin test, source own choice |
| REQ-15 | Hold A for 3 s, release | alarm for 3 s, then silence; 12/24 unchanged | Plugin test, source manual |
| REQ-08 | Last key at 10:00:30 in the alarm mode, also in its setting | the time at 10:03:00 | Automated test, source manual and own choice |
| REQ-17 | Alarm 7:30, alarm only; close and open the app | `7:30` and the bars | Plugin test, source own choice |
| REQ-17 | State file of story 3 | its memory, unit, 12/24, difference; alarm 0:00, both off | Plugin test, source own choice |
| REQ-19 | `Sound` off during the alarm; on again within the 20 s | silent; heard again | Plugin test, source own choice |
| REQ-26 | A sound device that fails | same displays, no message | Plugin test, source own choice |
| INV-1, INV-3, INV-4 | The files of the story | No scan or recording; the engine reports tones only; no CFX-400 code in the app | Review |

Verify: A person sets the alarm one minute ahead and hears it for 20 s, hears the signal at the full hour, and hears nothing when muted.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Daily alarm and hourly signal, Alarm and sounds
- look — _bmad-output/epic-casio-cfx400/cfx400-look.md, section Display
- manual — Casio, Module No. 463 User's Guide, pp. 2, 3, 5: <https://raredigitalwatches.com/manuals/cfx_40.pdf>
- pattern — _bmad-output/epic-casio-mg880/tickets/story-users-hear-the-sounds-and-the-melody-of-an-mg-880.md

## Notes

- The person's steps: listen to the alarm, the signal, and the demonstration; mute them.
- Risk: medium, because a missed or a wrong alarm is what the user notices.
- Decision: 2026-12-29, Stopwatch and light move to story 7. The user decided it.
- Decision: 2026-12-29, The press that stops the alarm does nothing else. The user decided it.
- Decision: 2026-12-29, All sounds have 2048 Hz; the signal is one beep of 0.1 s; the alarm beeps 4 times a second for 20 s. The user decided it.
- Decision: 2026-12-29, A new watch has the alarm at 0:00 (`12:00 AM`), with alarm and signal off; setting the alarm does not turn it on. The user approved it.
- Decision: 2026-12-29, The hour of the alarm is typed in 24 hours, as in the time setting. In the setting, L does nothing. The user approved it.
- Decision: 2026-12-29, Without a key, the alarm setting also returns to the time after 2 to 3 minutes; the set value stays. The user approved it.
- Decision: 2026-12-29, A minimized watch counts as shown. The user approved it.
