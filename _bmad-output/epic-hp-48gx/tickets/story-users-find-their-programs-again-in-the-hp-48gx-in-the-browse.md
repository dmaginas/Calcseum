---
id: 8
type: story
title: "Users find their programs again in the HP 48GX in the browser"
parent: epic-hp-48gx
covers: [REQ-13, REQ-14]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [2, 7, 12]
refined: true
hitl: true
risk: high
---

# Users find their programs again in the HP 48GX in the browser

## Description

The browser keeps the memory of the web HP 48GX on the device, one for each ROM, so that programs, variables, and the stack are there at the next visit. A person checks it on a computer and a phone.

## Requirements

- **REQ-13 — Keep after work:** WHEN the program sleeps again after a key, the web HP 48GX shall store its state in the browser within 2 seconds.
- **REQ-13 — Keep without a key:** WHILE the web HP 48GX is shown, it shall store a changed state at least once a minute.
- **REQ-13 — Keep when hidden:** WHEN the page becomes hidden, the web HP 48GX shall store its state.
- **REQ-13 — Keep before a change:** WHEN the user removes the ROM file or chooses another file, the web HP 48GX shall store its state first.
- **REQ-13 — Return:** WHEN a ROM file with a usable state arrives, the web HP 48GX shall go on in this state, without the question `Try To Recover Memory?`.
- **REQ-13 — Clock:** WHEN the web HP 48GX goes on in a kept state, its clock shall get the date and time of the device.
- **REQ-13 — Off:** WHEN the kept state is that of a calculator that is off, the display shall stay dark until the user presses ON.
- **REQ-13 — One for each ROM:** The web HP 48GX shall keep a separate state for each ROM, whatever the name of its file.
- **REQ-13 — ROM removed:** WHEN the user chooses `Remove ROM file` or an invalid file, the web HP 48GX shall keep the stored states.
- **REQ-13 — Interrupted write:** IF the page ends while the state is stored, THEN the state before it shall stay usable.
- **REQ-13 — No storage:** IF the browser refuses the storage or does not answer within 2 seconds, THEN the web HP 48GX shall run without a message.
- **REQ-13 — Not read:** IF the stored state could not be read in time, THEN the web HP 48GX shall store nothing for this ROM until its file arrives again.
- **REQ-14 — Not usable:** IF the state is damaged or has an unknown version, THEN the web HP 48GX shall start with empty memory.
- **REQ-14 — Damaged:** WHEN the web HP 48GX stores a state, it shall replace a damaged one.
- **REQ-14 — Unknown version:** IF the stored state has an unknown version, THEN the web HP 48GX shall leave it unchanged.
- **REQ-13 — Documents:** The READMEs of both repositories shall say where the memory stays, what deletes it, and that `Remove ROM file` keeps it.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine gives its state as data and takes it back. Only the page of the model reaches the storage of the browser.
- The state contains no part of the ROM, only a value that identifies it.
- Must not change: the messages between app and model, `shared/calcseum.js`, the web app, the desktop app, the shared cases, and the other models.
- Not in this story: sound (story 16), memory cards and objects as files (story 10), an entry that clears the memory, and an exchange of the memory between desktop and browser.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-13 | State kept and restored at 20 moments, also asleep, in an interrupt, and with a half-configured controller | Both machines go on in exactly the same way | Unit test without a ROM |
| REQ-13 | A program, a variable, the stack, and FIX 2; reload; change of the model and back | All are there, without the question | Browser test with a ROM |
| REQ-13 | `Remove ROM file`, then the same file under another name | The memory is there | Browser test |
| REQ-13 | A second ROM of our own, then the first one again | Empty memory; then the memory of the first ROM | Browser test without a ROM |
| REQ-13 | A program that never sleeps; a hidden page | A state is stored within a minute; at once | Browser test without a ROM |
| REQ-13 | A key, then at once `Remove ROM file` or the same file again; then the file | The effect of the key is there | Browser test without a ROM |
| REQ-13 | The storage answers the read only after 3 seconds, or with an error | Empty memory; the stored state is unchanged afterwards | Browser test without a ROM |
| REQ-13 | ON-A-F and NO, then reload | The memory is empty | Browser test with a ROM |
| REQ-13 | A kept state is opened 2 days later | The new date and time; the stack is unchanged | Unit test with a ROM |
| REQ-13 | Switched off, reload, a digit, ON | Dark, still dark, the old stack | Browser test with a ROM |
| REQ-13 | A write that is cut off | The state before it | Browser test without a ROM |
| REQ-13 | Storage refused; storage without an answer | No message; keys and display work | Browser test without a ROM |
| REQ-14 | A state cut short, with a changed byte | Empty memory; the next state replaces it | Unit test and browser test |
| REQ-14 | A state with an unknown version | Empty memory; the stored state stays | Unit test and browser test |
| INV-1, INV-6 | The stored state; the network log | No part of the ROM; no upload | Automated test |
| REQ-13 | A person on a computer and on a phone | A program is there after the browser was closed and opened again | Person |

Verify: Store `« 2 * »` in a variable and close the browser. Open the site again: the variable is there and doubles a number, and TIME shows the time of the device.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- desktop — _bmad-output/epic-hp-48gx/tickets/story-users-find-their-programs-again-in-the-hp-48gx.md
- kept state — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 12.3 and 12.4
- ROM file kept by the web app — _bmad-output/epic-hp-48gx/tickets/story-users-find-their-rom-file-again-in-the-browser.md

## Notes

- Risk: high, because an error here loses the programs of the user.
- Decision: 2026-12-28, The user approved this story.
- Check beyond the criteria: the user works with the web HP 48GX for a day, with several visits on one device, and finds everything again.
- Built in the repository calcseum-models; the README of Calcseum changes too.
- Decision: 2026-12-28, Each ROM has a memory of its own, and `Remove ROM file` keeps it. The memory is cleared as on the device with ON-A-F, or with the data of the browser.
- Decision: 2026-12-28, The browser stores the state 2 seconds after the work ends, more often than the desktop, because it cannot finish a write reliably when the page goes away.
- Decision: 2026-12-28, A damaged state is replaced and not kept aside as on the desktop, because the user could not reach it in the browser.
- Decision: 2026-12-28, With two open pages, the one that stores last decides which memory stays.
- Decision: 2026-12-28, A state with an unknown version can come only from a newer site. It stays, and the calculator then keeps nothing.
- Leaving the model removes its page without a message. What was not stored by then can be lost, so tests wait for the stored state before they leave or reload.
- The state has the form of version 2 in hp48gx-hardware.md 12.4, with both card slots empty, so that story 10 needs no conversion.
- The tests without a ROM need a new program of our own that sleeps and keeps a value in RAM; the present one does neither.
- The browser test `the file is sent nowhere and stored nowhere` changes: it allows only the kept state and still demands no request.
- Documents that become wrong: in Calcseum the README, sections of the web version; in calcseum-models the README, the README of the HP 48GX, and, if the state is not in `localStorage`, the rule for names in `CONTRIBUTING.md` and `docs/guide.md`. The README of the HP 48GX also names the keys for ON-A-F.
- The memory lies in the storage of the server of the model, on the device (decision of 2026-12-26 in the epic). The browser can delete it.
