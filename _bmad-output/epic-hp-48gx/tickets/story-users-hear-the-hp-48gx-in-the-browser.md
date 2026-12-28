---
id: 16
type: story
title: "Users hear the HP 48GX in the browser"
parent: epic-hp-48gx
covers: [REQ-21, REQ-22]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [5, 7, 8]
refined: true
hitl: true
risk: medium
---

# Users hear the HP 48GX in the browser

## Description

The tones of the original program are heard in the browser: BEEP, the error beep, and the alarms. The entry Sound of the menu turns them off and on. A person listens on a computer and a phone.

## Requirements

- **REQ-21 — Beeper:** WHEN the program switches bit 11 of OUT, the web engine shall report the change with its time in the machine.
- **REQ-21 — Tone:** WHILE the web HP 48GX is shown, the page shall play the reported changes as a square wave at the time of the machine.
- **REQ-21 — BEEP:** WHEN the program runs `440 1 BEEP`, the web HP 48GX shall play 440 Hz for 1 s, within 2 % each.
- **REQ-21 — Error beep:** WHEN an error message appears while flag −56 is clear, the web HP 48GX shall play the error beep of the ROM.
- **REQ-21 — Beep off:** WHILE flag −56 is set, the web HP 48GX shall play no error beep.
- **REQ-21 — Alarm:** WHEN an alarm of the calculator comes due while it is shown, the web HP 48GX shall play its tone.
- **REQ-21 — Delay:** The page shall start a tone at most 100 ms after the emulator has run its instructions.
- **REQ-21 — First tone:** WHEN the first tone of a visit follows a key that the user pressed, the browser shall play it completely.
- **REQ-21 — Blocked:** IF the browser allows no sound before an action of the user, THEN the web HP 48GX shall drop a tone that ended more than 1 second ago.
- **REQ-21 — Hidden or removed:** WHEN the page becomes hidden, or the ROM file is removed or replaced, the page shall end its tone.
- **REQ-21 — Kept state:** WHEN the web HP 48GX goes on in a kept state, it shall play no tone from before.
- **REQ-22 — Entry:** The menu shall offer the entry Sound with its state, with and without a ROM file.
- **REQ-22 — Mute:** WHILE the sound is off, the web HP 48GX shall play nothing and work as with sound.
- **REQ-22 — Choice:** The browser shall keep the choice, which counts for all models with sound from calcseum-models.
- **REQ-22 — No sound output:** IF the browser cannot play sound, THEN the web HP 48GX shall work silently and show no message.
- **REQ-21 — Documents:** The documents of both repositories shall name the sound of the web HP 48GX.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- The engine gives only the times of the changes of the beeper; it plays nothing. The changes are not part of the kept state.
- Tones count in the time of the machine, so its speed sets their pitch.
- Must not change: the form of the kept state, the messages between app and model, `shared/calcseum.js`, the web app, the desktop app, the shared cases, and what the MG-880 plays.
- Not in this story: a volume control, sound while the page is hidden, memory cards, and objects as files (story 10).

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-21 | An own ROM that switches bit 11 at known times | Each change with its time, as in C# | Unit test without a ROM |
| REQ-21 | `440 1 BEEP` | Changes of 440 Hz ± 2 % for 1 s ± 2 % | Unit test with a ROM |
| REQ-21 | `1 ENTER +` with flag −56 clear, then set | A beep with `Too Few Arguments`, then none | Unit test with a ROM |
| REQ-21 | Changes of a square wave, in one and in several steps; two tones with a pause | The tones of the C# tests, without a tone in the pause | Unit test |
| REQ-21 | A tone, then: page hidden; ROM removed; another ROM | Silence | Browser test without a ROM |
| REQ-21 | A state kept during a tone, then a reload | No tone from before | Browser test without a ROM |
| REQ-21 | The first key of a visit starts a tone, also with a short touch | The tone is played | Browser test without a ROM |
| REQ-22 | Sound off, then on; reload; change to the MG-880 | Nothing is played; the choice stays and counts there too | Browser test |
| REQ-22 | No Web Audio API; a refused output | No message; keys and display work | Browser test |
| MG-880 | Its sound tests | Pass with unchanged expectations | Unit and browser tests |
| REQ-21 | A person listens on a computer and a phone | `440 1 BEEP` sounds as one second of the note A, also as the first tone after loading; an error beeps; an alarm sounds | Person |

Verify: A person hears 440 1 BEEP as one second of the note A on a computer and a phone; muted or without a sound output, everything else works.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- desktop — _bmad-output/epic-hp-48gx/tickets/story-users-hear-the-hp-48gx.md
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 4.2, 12.2, and 12.5
- sound of a web model — ../calcseum-models/docs/guide.md, section Sound

## Notes

- Risk: medium, because a wrong tone does not harm the memory, but a blocked sound output must not stop the calculator.
- Decision: 2026-12-28, The user approved this story.
- Built in the repository calcseum-models; the README of Calcseum changes too.
- Decision: 2026-12-28, As on the desktop, the sound output of the MG-880 becomes a shared part, for the MG-880 and the HP 48GX. The MG-880 sounds as before.
- From the code: on the MG-880, a key makes its tone at once. On the HP 48GX, the program makes it later, often after the finger went up, and a phone can then refuse the first tone. So the output has to be opened by the key, before the tone.
- While the page is hidden, the calculator stands still (decision of 2026-12-27), so an alarm sounds only at the return.
- An iPhone that is set to silent stays silent, as for the MG-880.
