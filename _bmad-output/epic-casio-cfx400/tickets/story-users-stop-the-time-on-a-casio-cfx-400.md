---
id: 7
type: story
title: "Users stop the time on a Casio CFX-400"
parent: epic-casio-cfx400
covers: [REQ-14, REQ-15, REQ-16]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md, _bmad-output/epic-casio-cfx400/cfx400-look.md]
after: [4]
refined: true
hitl: true
risk: low
---

# Users stop the time on a Casio CFX-400

## Description

The CFX-400 gets its fifth mode, the stopwatch with net, split, and two place times, and L lights the display in the time mode. A person looks at the light and hears the beeps.

## Requirements

- **REQ-07 — To the stopwatch:** WHEN the user presses C in the alarm mode outside the setting, the CFX-400 shall show the stopwatch.
- **REQ-07 — From the stopwatch:** WHEN the user presses C in the stopwatch mode, the CFX-400 shall show the time.
- **REQ-14 — Display:** The stopwatch mode shall show `ST`, 1/100 s in the upper row, and hours, minutes, and seconds in the lower row.
- **REQ-14 — Start:** WHEN the user presses A with a stopped stopwatch, the CFX-400 shall measure on from the time reached.
- **REQ-14 — Stop:** WHEN the user presses A with a running stopwatch, the CFX-400 shall stop it.
- **REQ-14 — Split:** WHEN the user presses L with a running stopwatch, the CFX-400 shall hold the shown time, light `SPLIT`, and measure on.
- **REQ-14 — Split release:** WHEN the user presses L while `SPLIT` is lit, the CFX-400 shall show the measured time without `SPLIT`.
- **REQ-14 — Reset:** WHEN the user presses L with a stopped stopwatch without `SPLIT`, the CFX-400 shall show `0:00 00` and `00`.
- **REQ-14 — Accuracy:** The CFX-400 shall measure to 1/100 s of the computer's clock, also when the computer's time is set meanwhile.
- **REQ-14 — Other modes:** WHILE another mode is shown, the CFX-400 shall let a running stopwatch run on.
- **REQ-14 — End of the range:** WHEN the stopwatch reaches 23:59:59.99, the CFX-400 shall stop it.
- **REQ-14 — After the end:** IF the stopwatch stands at 23:59:59.99, THEN A shall change nothing until the user resets it.
- **REQ-14 — Opened:** WHEN the user opens the CFX-400, its stopwatch shall stand at zero.
- **REQ-15 — Beeps:** WHEN the user starts or stops the stopwatch, the CFX-400 shall beep for 0.05 s.
- **REQ-16 — Light:** WHILE the user holds L in the time mode, the CFX-400 shall light its display.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the calculations, the time, the alarm, the kept state, the other models, and the app.
- Not in this story: the web model (story 6).

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-07 | C in the alarm mode; C again | `ST`; the time | Automated test, source manual |
| REQ-14 | Net: A, 10 s, A, 5 s, A, 2.34 s, A, L | `0:00 12` with `34`; then `0:00 00` with `00` | Automated test, source manual p. 6 (a) |
| REQ-14 | Split: A, 10 s, L, 5 s, L, 1 s, A, L | `0:00 10` with `SPLIT`; `0:00 15`; `0:00 16`; zero | Automated test, source manual p. 6 (b) |
| REQ-14 | Places: A, 10 s, L, 2 s, A, L, L | `0:00 10` with `SPLIT`, also after A; `0:00 12`; zero | Automated test, source manual p. 6 (c) |
| REQ-14 | Computer time set back 1 h while running for 60 s | `0:01 00` with `00` | Plugin test, source own choice |
| REQ-14 | Start, C to the time, 60 s, back to the stopwatch | `0:01 00` | Automated test, source own choice |
| REQ-14 | 24 h after the start; A; L | `23:59 59` with `99`; unchanged; zero | Automated test, source manual and own choice |
| REQ-14 | Start, close and open the app | zero | Plugin test, source own choice |
| REQ-15 | A twice; L | a beep each; none | Automated test, source manual and own choice |
| REQ-16 | L held and released in the time mode, by mouse and computer key | lit while held | Plugin test, source manual |
| INV-1, INV-3, INV-4 | The files of the story | No scan or recording; no clock in the engine; no CFX-400 code in the app | Review |

Verify: A person measures a minute beside the computer's clock, takes a split time, hears the beeps, and sees the light.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Stopwatch, Stopwatch and light
- look — _bmad-output/epic-casio-cfx400/cfx400-look.md, section Display
- manual — Casio, Module No. 463 User's Guide, pp. 3, 6: <https://raredigitalwatches.com/manuals/cfx_40.pdf>

## Notes

- The person's steps: look at the light, hear the beeps, compare a minute.
- Decision: 2026-12-29, The stopwatch starts at zero when the CFX-400 is opened. The user decided it.
- Decision: 2026-12-29, L lights the display only in the time mode, although REQ-16 says "a watch mode": in the alarm and the stopwatch mode, the manual gives L another function. The user approved it.
- Decision: 2026-12-29, A restart while `SPLIT` is lit keeps the split time shown. L at zero does nothing. The user approved it.
- Decision: 2026-12-29, The stopwatch mode has no return to the time; the manual names none. The user approved it.
