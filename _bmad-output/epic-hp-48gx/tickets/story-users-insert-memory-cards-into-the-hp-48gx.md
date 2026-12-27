---
id: 6
type: story
title: "Users insert memory cards into the HP 48GX"
parent: epic-hp-48gx
covers: [REQ-23, REQ-24, REQ-25, REQ-33]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [4]
refined: true
hitl: true
risk: high
---

# Users insert memory cards into the HP 48GX

## Description

On the desktop, the menu puts a new RAM card or a card from a file into slot 1 or slot 2 of the HP 48GX, saves the content of a card into a file, and removes a card. Slot 2 also takes the large cards up to 4 MB. The cards and their content are kept like the memory. At the end, a person checks a card file of their own that holds libraries.

## Requirements

- **REQ-23 — Entries:** WHILE the HP 48GX is shown, the menu shall offer for each slot New RAM card, Card from file, Save card, and Remove card.
- **REQ-23 — Sizes of slot 1:** The entry New RAM card of slot 1 shall offer the sizes 32 KB and 128 KB.
- **REQ-23 — Sizes of slot 2:** The entry New RAM card of slot 2 shall offer the sizes 32 KB, 128 KB, 512 KB, 1 MB, 2 MB, and 4 MB.
- **REQ-23 — New card:** WHEN the user inserts a new RAM card, the program shall find an empty card of this size in the slot after the next ON.
- **REQ-23 — Large cards:** WHERE a card in slot 2 is larger than 128 KB, the program shall reach each of its banks of 128 KB.
- **REQ-23 — Writable:** The HP 48GX shall report each inserted card as writable.
- **REQ-23 — Remove:** WHEN the user removes a card, the program shall find the slot empty after the next ON.
- **REQ-23 — Only while off:** IF the calculator is on, THEN the HP 48GX shall refuse to insert or remove a card and name the reason.
- **REQ-23 — Slot in use:** IF the slot already holds a card, THEN the HP 48GX shall refuse to insert another and name the reason.
- **REQ-24 — Card from a file:** WHEN the user inserts a card from a file, the program shall find the content of the file in the slot after the next ON.
- **REQ-24 — Format:** The HP 48GX shall read a card file as bytes with the lower nibble first, as the ROM file.
- **REQ-24 — Wrong size:** IF the size of the file is not a size of this slot, THEN the HP 48GX shall name the allowed sizes and change nothing.
- **REQ-24 — Unreadable file:** IF the file cannot be read, THEN the HP 48GX shall name the reason and change nothing.
- **REQ-33 — Save a card:** WHEN the user saves the card of a slot, the HP 48GX shall write its content in the format of REQ-24.
- **REQ-33 — Empty slot:** IF the slot holds no card, THEN the HP 48GX shall name the reason and write nothing.
- **REQ-25 — Cards kept:** WHEN the user opens the HP 48GX again, it shall have the cards of the last time with their content.
- **REQ-25 — Earlier state:** WHEN the HP 48GX finds memory kept before this story, it shall go on with that memory and without cards.
- **REQ-25 — State not usable:** IF the kept state is damaged, THEN the HP 48GX shall start without cards, as REQ-14 demands.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The app only learns to show entries without a file selection and in a submenu; it knows nothing about cards.
- Must not change: the objects as files of story 4, the sound of story 5, the shared cases of story 1.
- Not in this story: the browser (story 10), a write protection, and changing a card while the calculator is on.

## Verification

Tests with a ROM read `roms/gxrom-k` and are reported as skipped without it.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-23 | An own ROM reads the card bits and the configuration of both slots, for each size | The values of hardware.md 2 and 7 for each size and for an empty slot | Automated test without a ROM |
| REQ-23 | With the ROM: a new 128 KB card in slot 1, ON, `1 :1:A STO` | `:1:A RCL` gives 1; port 1 has about 128 KB free | Test with a ROM |
| REQ-23 | With the ROM: a new 512 KB card in slot 2, objects stored in port 2 until a second bank is used | Each object recalls its value | Test with a ROM |
| REQ-23 | An entry while the calculator is on; inserting into a used slot | A reason; nothing changes | Automated test of the plugin |
| REQ-24 | Files of each allowed size, of a wrong size, and an unreadable one | Accepted, or refused with the reason; nothing changes when refused | Automated test of the plugin |
| REQ-33 | Save a card, insert the file into the other slot | The same content; an empty slot gives a reason | Automated test |
| REQ-25 | Cards in both slots, close and open the view; a state kept before this story | The cards and their content are there; the earlier state runs without cards | Automated test |
| REQ-24 | A person inserts a card file of their own with libraries | The libraries are listed and attached after ON | Person |

Verify: A variable on a card in each slot is there after a restart; a card file of the user shows its libraries; a file of the wrong size is refused.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 1.1 to 1.6 (ports and bank switcher), 2.4 (card detection), 7 (values without and with cards), 11 (open: bank n or n+1)
- behaviour — _bmad-output/epic-hp-48gx/hp48gx-behaviour.md, free memory without cards and `Invalid Card Data`
- manual — HP 48G Series User's Guide, chapter on memory cards (ports, PVARS, libraries) — <https://literature.hpcalc.org/community/hp48g-ug-en.pdf>
- pattern — _bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-as-files.md, the menu entries

## Notes

- Risk: high, because the kept state gets a new format, and a mistake there loses the memory of the user. Check beyond the criteria: a state file of story 2 still opens with its variables after the update.
- Decision: 2026-12-27, sizes, no write protection, only while off, and saving a card: see the epic Notes.
- Open question: hardware.md 11 asks whether reading 7F040+2n latches bank n or n+1. The build settles it on revision K with a card of 512 KB and writes the answer into the hardware document.
- Decision: 2026-12-27, the entries of a slot form one submenu, for example `Slot 1` with `New RAM card 32 KB`, `New RAM card 128 KB`, `Card from file…`, `Save card…`, `Remove card`.
- Decision: 2026-12-27, Remove card asks nothing; the content is gone unless it was saved, as on the original.
- Decision: 2026-12-27, the kept state grows by the size of the cards, up to 4.1 MB, and is still written each minute.
- Revision K never shipped in a GX (epic Notes), so a known card error of the program is not an error of the emulator.
- The person needs a card file of their own; the repository holds none (INV-1).
