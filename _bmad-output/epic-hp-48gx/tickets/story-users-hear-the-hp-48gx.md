---
id: 5
type: story
title: "Users hear the HP 48GX"
parent: epic-hp-48gx
covers: [REQ-21, REQ-22]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [2]
refined: true
hitl: true
risk: medium
---

# Users hear the HP 48GX

## Description

The tones that the original program makes with its beeper are heard on the desktop: BEEP, the error beep, and the alarms. The entry Sound of the menu turns them off and on. A person listens to the tones at the end.

## Requirements

- **REQ-21 — Beeper:** WHEN the program switches bit 11 of OUT, the engine shall report the change with its time in the machine.
- **REQ-21 — Tone:** WHILE the HP 48GX is shown, the plugin shall play the reported changes as a square wave at the time of the machine.
- **REQ-21 — BEEP:** WHEN the program runs `440 1 BEEP`, the HP 48GX shall play 440 Hz for 1 s, within 2 % each.
- **REQ-21 — Error beep:** WHEN an error message appears while flag −56 is clear, the HP 48GX shall play the error beep of the ROM.
- **REQ-21 — Beep off:** WHILE flag −56 is set, the HP 48GX shall play no error beep.
- **REQ-21 — Alarm:** WHEN an alarm of the calculator comes due while it is shown, the HP 48GX shall play its tone.
- **REQ-21 — Delay:** The plugin shall start a tone at most 100 ms after the emulator has run its instructions.
- **REQ-21 — Leaving:** WHEN the HP 48GX leaves the window, the plugin shall stop its tone.
- **REQ-22 — Entry:** The menu shall offer the entry Sound while the HP 48GX is shown.
- **REQ-22 — Mute:** WHILE the sound is off, the HP 48GX shall play nothing and work as with sound.
- **REQ-22 — No sound output:** IF the computer cannot play sound, THEN the HP 48GX shall work silently and show no message.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- The engine gives only the times of the changes of the beeper; it plays nothing and opens no sound device.
- Tones count in the time of the machine, so the speed of story 2 sets their pitch.
- Must not change: the kept state of story 2, the shared cases of story 1, the sound of the MG-880.
- Not in this story: the browser (story 8), a volume control, and the sound of other models.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-21 | An own ROM that switches bit 11 at known times | The engine reports each change with its time | Automated test without a ROM |
| REQ-21 | `440 1 BEEP` with the ROM | Changes of 440 Hz ± 2 % for 1 s ± 2 % | Test with a ROM |
| REQ-21 | `1 ENTER +` with flag −56 clear, then set | A beep with the message `Too Few Arguments`, then none | Test with a ROM |
| REQ-21 | Reported changes of a square wave | Samples of the same frequency and length | Automated test of the plugin |
| REQ-22 | Sound off; no sound output | No sample is played; keys and display work | Automated test of the plugin |
| REQ-21 | A person listens | `440 1 BEEP` sounds as one second of the note A; an error beeps; an alarm sounds | Person |

Verify: A person hears 440 1 BEEP as one second of the note A; muted or without a sound output, everything else works.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, section 4.2 (bit 11 of OUT)
- behaviour — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, case C42 and flag −56
- commands — HP 48G Series Advanced User's Reference, entry BEEP — <https://literature.hpcalc.org/community/hp48g-aur-en.pdf>
- pattern — _bmad-output/epic-casio-mg880/epic-casio-mg880.md, the sound of the MG-880

## Notes

- Risk: medium, because a wrong tone does not harm the memory, but a blocked sound device must not stop the calculator.
- The tolerance of 2 % is an own choice; no source gives the accuracy of the original.
- How the ROM makes a tone (the timing of bit 11) is measured on revision K and written into the hardware document while the story is built.
- Decision: 2026-12-27, the sound output of the MG-880 becomes a shared library for the MG-880, the HP 48GX, and later the CFX-400.
