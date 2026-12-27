---
id: 2
type: story
title: "Users find their programs again in the HP 48GX"
parent: epic-hp-48gx
covers: [REQ-10, REQ-11, REQ-12, REQ-13, REQ-14]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-processor.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [1]
refined: true
hitl: true
risk: high
---

# Users find their programs again in the HP 48GX

## Description

The HP 48GX runs at its original speed, shows the time of the computer, goes off and on, and has its memory again after the app was closed. A person closes and opens the app, and compares the clock.

## Requirements

Sections with a number are those of hp48gx-hardware.md.

- **REQ-10 — Speed:** The emulator shall execute 7,083,000 quarter cycles a second while the display is on, and 7,868,000 while it is off.
- **REQ-10 — Slow read:** WHEN the program reads the address 00138, the emulator shall add 5 quarter cycles.
- **REQ-11 — Clock at the start:** WHEN the HP 48GX appears, the emulator shall set its clock to the local date and time of the computer, as section 6.1 describes.
- **REQ-11 — First start:** WHEN the user answers NO at the first start, the clock shall keep the time of the computer.
- **REQ-11 — Busy program:** WHILE the program calculates, the emulator shall wait with the setting of the clock until the program sleeps.
- **REQ-11 — Real time:** WHILE the HP 48GX is shown, its clock shall differ from the clock of the computer by at most 1 second in an hour.
- **REQ-11 — Missed time:** WHEN the computer wakes up or the app stood still, the emulator shall add the missed time to its clock.
- **REQ-11 — Alarm:** WHEN an alarm is due, the HP 48GX shall report it within 1 second, also while it is off.
- **REQ-11 — Passed alarm:** WHEN the HP 48GX appears and an alarm passed since the last time, the program shall report it.
- **REQ-12 — Off:** WHEN the program switches the calculator off, the display shall be dark, without annunciators.
- **REQ-12 — On:** WHEN the user presses ON while the calculator is off, the HP 48GX shall show its stack again.
- **REQ-12 — Other keys:** WHILE the calculator is off, all other keys shall do nothing.
- **REQ-13 — Keep:** WHEN the HP 48GX leaves the window or the window closes, the plugin shall write the state of the calculator into a file.
- **REQ-13 — Crash:** WHILE the HP 48GX is shown, the plugin shall write this file at least once a minute if the state changed.
- **REQ-13 — Return:** WHEN the HP 48GX appears with a usable file, it shall go on in the kept state, without the question `Try To Recover Memory?`.
- **REQ-13 — Interrupted write:** IF the app ends while it writes the file, THEN the file of the time before shall stay usable.
- **REQ-13 — No write:** IF the file cannot be written, THEN the HP 48GX shall go on without a message.
- **REQ-14 — Not usable:** IF the file is damaged, has another version, or belongs to another ROM, THEN the HP 48GX shall start with empty memory.
- **REQ-14 — Kept aside:** IF a file is not usable, THEN the plugin shall rename it before it writes a new one.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine gets the time and gives its state as data. Only the plugin reads the clock of the computer and the file.
- The file stands beside the other files of the app for the user. It contains no part of the ROM, only a value that identifies it.
- Must not change: the app, the other models, and the shared cases of story 1.
- Not in this story: a selectable speed, a menu entry that clears the memory, memory cards, the true look, sound, and the browser.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-10 | One second with DON = 1 and with DON = 0; a read of 00138 | 7,083,000 and 7,868,000 units; 5 more; TIMER2 makes 8192 steps in both | Automated test without a ROM |
| REQ-10 | Both programs of section 6 | 24 to 28 s; 105 to 129 s (117 s ± 10 %) | Test with a ROM |
| REQ-11 | Start with an empty memory at a given time, NO, then DATE and TIME | This date and time | Test with a ROM |
| REQ-11 | A kept state is opened 2 days later; also 1 year earlier | The new date and time; the stack is unchanged | Test with a ROM |
| REQ-11 | A state that was kept during a calculation | The right result, then the right time | Test with a ROM |
| REQ-11 | An alarm 10 s and 120 s after the return, with the calculator on and off | The alarm after 10 s and 120 s, ± 1 s | Test with a ROM |
| REQ-11 | An alarm that passed while the app was closed | The program reports it | Test with a ROM |
| REQ-11 | The clock of the view jumps by 1 hour, as after sleep; one hour in normal steps | The calculator is 1 hour further; at most 1 s difference | Automated test |
| REQ-12 | RS(ON), a digit, then ON; 10 minutes without a key | Dark, still dark, the old stack; dark | Test with a ROM |
| REQ-13 | State kept and restored at 20 moments, also asleep, in an interrupt, and with a controller that is half configured | Both machines go on in exactly the same way | Automated test without a ROM |
| REQ-13 | A program, a variable, the stack, and FIX 2; change of the model and back; close and open | All are there | Test with a ROM |
| REQ-13 | A folder that cannot be written; an end in the middle of writing | No message; the earlier state | Automated test without a ROM |
| REQ-14 | A file cut short, with a changed byte, empty, with another version, of another ROM | Empty memory; the old file is there under its new name | Automated test without a ROM |
| INV-1 | The written file | No part of the ROM | Automated test and review |

Verify: Store `« 2 * »` in a variable and close the app. Open it again: the variable is there and doubles a number, and TIME shows the time of the computer.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 5.3, 6, 6.1, and 12
- cycles — _bmad-output/epic-hp-48gx/hp48gx-processor.md, section Cycles
- behaviour — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, section 3

## Notes

- Risk: high, because an error here loses the programs of the user.
- Check beyond the criteria: the user works with the HP 48GX for a day, with several restarts and one sleep of the computer, and finds everything again.
- Decision: 2026-12-27, An HP 48GX that was off when the app closed stays off at the next start, until the user presses ON. The comment of `CreateView` in the plugin interface says "switched on and has no earlier numbers", so it needs a new wording in any case; no code of the app changes.
- Decision: 2026-12-27, An unusable file is kept under another name.
- Decision: 2026-12-27, A crash may lose up to one minute.
- Decision: 2026-12-27, With two windows, the one that closes last decides which memory stays.
- Decision: 2026-12-27, If the user sets another time in the calculator, it counts until the HP 48GX appears again.
- Decision: 2026-12-27, A change to or from summer time takes effect when the HP 48GX appears again.
- Checked on 2026-12-27 with a throwaway program and revision K: a clock that is only set makes alarms come late, by up to 72 hours. TIMER2 has to be set too; section 6.1 has the rule and the measured results.
- From story 11: the processor does not add the 5 units for 00138; the model does. The kept state also needs `WasNintActive` and `WasOnActive`.
- From the code: the engine also has state outside of the processor and the RAM: registers, timers, controllers, CRC, keys, and the parts of steps. Held and waiting keys are not kept.
- The README describes the file, its place, and how to clear the memory by deleting it. The full text comes with story 3.
- Decision: 2026-12-27, The user approved this story and the additions to hp48gx-hardware.md.
