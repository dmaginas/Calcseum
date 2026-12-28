---
id: 17
type: story
title: "Users insert memory cards into the HP 48GX in the browser"
parent: epic-hp-48gx
covers: [REQ-23, REQ-24, REQ-25, REQ-33]
invariants: [INV-1, INV-2, INV-3, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-hp-48gx/hp48gx-hardware.md, _bmad-output/epic-hp-48gx/hp48gx-behaviour.md]
after: [6, 8, 9, 10]
refined: true
hitl: true
risk: high
---

# Users insert memory cards into the HP 48GX in the browser

## Description

The menu of the web HP 48GX puts new RAM cards and cards from files into both slots, saves them as files, and removes them, with the rules of the desktop plugin. The browser keeps the cards with the memory. A person tries it on a computer and a phone, also with a card file from the desktop app.

## Requirements

"As on the desktop" means the rules of story 6 and of hp48gx-hardware.md, sections 1.1 to 1.6, 2.4, 7, and 12.6.

- **REQ-23 — Empty slot:** WHILE a ROM runs and a slot is empty, the menu shall offer one entry for each card size of this slot, and `Card from file…`.
- **REQ-23 — Used slot:** WHILE a ROM runs and a slot holds a card, the menu shall offer only `Save card…` and `Remove card` for this slot.
- **REQ-23 — Name of the slot:** Each of these entries shall begin with the name of its slot, for example `Slot 1: New RAM card 32 KB`.
- **REQ-23 — Also while on:** WHILE the calculator is on, the menu shall offer the same entries as while it is off.
- **REQ-23 — Sizes:** The web HP 48GX shall offer the card sizes of each slot as on the desktop.
- **REQ-23 — New card:** WHEN the user inserts a new RAM card, the program shall find an empty card of this size in the slot after the next ON.
- **REQ-23 — Large cards:** WHERE a card in slot 2 is larger than 128 KB, the program shall reach its banks as on the desktop.
- **REQ-23 — Remove:** WHEN the user removes a card, the web HP 48GX shall empty the slot without a question.
- **REQ-23 — Only while off:** IF the calculator is on, THEN the web HP 48GX shall refuse to insert or remove a card with the reason of the desktop plugin.
- **REQ-24 — Card from a file:** WHEN the user inserts a card from a file, the program shall find the content of the file in the slot after the next ON.
- **REQ-24 — One time:** WHEN the user returns or loads the page again, the web HP 48GX shall not insert the card file again.
- **REQ-24 — ROM file stays:** WHEN the user selects a card file, the browser shall still keep the ROM file for the next visit.
- **REQ-24 — Wrong size:** IF the size of the file is not a size of this slot, THEN the web HP 48GX shall name the allowed sizes.
- **REQ-24 — Unreadable file:** IF the browser cannot read the file, THEN the web HP 48GX shall name this as the reason.
- **REQ-24 — Unchanged:** WHEN the web HP 48GX refuses a card or a file, it shall leave both slots as they were.
- **REQ-24 — Message:** WHEN the web HP 48GX refuses, it shall show the reason in the message of story 10.
- **REQ-24 — Change of the ROM:** WHEN the user removes or changes the ROM file while a card file is read, the web HP 48GX shall not insert this card.
- **REQ-33 — Save a card:** WHEN the user saves the card of a slot, the browser shall save its content as `card-1.bin` or `card-2.bin`, after the number of the slot.
- **REQ-33 — Same file:** For the same content of a card, the web HP 48GX shall supply the same bytes as the desktop plugin.
- **REQ-33 — Also while on:** WHILE the calculator is on, the web HP 48GX shall save a card without a wait.
- **REQ-25 — Kept without a key:** WHEN a card was inserted or removed, the kept memory shall contain the change without a further key of the user.
- **REQ-25 — Cards kept:** WHEN the user opens the web HP 48GX again, it shall have the cards of the last time with their content.
- **REQ-25 — Earlier state:** WHEN the web HP 48GX finds memory kept before this story, it shall go on with that memory and with both slots empty.
- **REQ-25 — Same form:** The web engine shall read a state with cards of the C# engine, and write it again byte for byte the same.
- **REQ-25 — State not usable:** IF the kept state is damaged, THEN the web HP 48GX shall start with an empty memory and without cards.
- **REQ-25 — One for each ROM:** The web HP 48GX shall keep the cards separately for each ROM, as the memory.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- The engine gets the bytes of a card and gives them back, or a reason. Only the page reads files and shows messages.
- Must not change: the web app of Calcseum, the messages between it and a model, the form of the kept state, the objects as files of story 10, the shared cases, and the desktop plugin.
- Not in this story: a write protection, changing a card while the calculator is on, submenus in the web app, and a workaround for errors of revision K with cards.

## Verification

Tests with a ROM read `roms/gxrom-k` of Calcseum and are reported as skipped without it. Tests build the content of cards themselves; no card file of another author is in the repository.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-23, REQ-24, REQ-25 | The cases of the desktop engine for cards: card bits, detection, bank switcher, sizes, refusals, state | The same values, bytes, and reasons in TypeScript | Automated tests, partly with a ROM |
| REQ-23 | The menu with empty slots, with a card in slot 1, and with cards in both; on and off; without a ROM | The entries of the requirements in this order; none without a ROM | Browser test |
| REQ-23 | A new 128 KB card in slot 1, ON, `1 :1:A STO`, then off and removed | `:1:A RCL` gives 1; after the removal and ON, port 1 is gone | Test with a ROM |
| REQ-23 | A new 512 KB card in slot 2, a variable in each of the ports 2 to 5 | Each variable recalls its value, also after a reload | Test with a ROM |
| REQ-23 | Insert and remove while the calculator is on | The reason in the message; both slots unchanged | Browser test |
| REQ-24 | A file of each allowed size, of 64 KB, larger than 4 MB, and an unreadable one | Accepted, or the reason in the message; both slots unchanged when refused | Automated tests |
| REQ-24 | A card file, then a reload | The card is there one time; the ROM runs without a selection | Browser test |
| REQ-33 | A card of slot 1 saved, and the file inserted into slot 2 | A download `card-1.bin` with the bytes of the card; the same content in slot 2 | Browser test |
| REQ-25 | A card inserted while off, then a reload without a key | The card is in the slot | Browser test |
| REQ-25 | A state from version 1.3.0 of the web model with a variable | The variable is there; both slots are empty | Test with a ROM |
| REQ-25 | A state with two cards from the C# engine, read and written again | The same bytes | One comparison with a throwaway program, and a kept hash with an own ROM |
| REQ-25 | Cards of 128 KB and 4 MB while the user types | The memory is stored within the 2 seconds of story 8, and the display does not stop for longer than 100 ms | Measured in a desktop browser; a person on a phone |
| INV-6 | All browser cases | No request contains a file or a card | Browser test |
| All | A person inserts, saves, and removes a card on a computer and a phone, also a card file from the desktop app | The variables and libraries of the card are there after ON | Person |

Verify: A card with a variable is there after a reload; a card saved on the desktop works in the browser and the other way round, also on a phone.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- pattern — _bmad-output/epic-hp-48gx/tickets/story-users-insert-memory-cards-into-the-hp-48gx.md, Requirements
- pattern — _bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-in-the-browser.md, the message and the change of the ROM
- hardware — _bmad-output/epic-hp-48gx/hp48gx-hardware.md, sections 1.1 to 1.6, 2.4, 7, 12.4, 12.6, and 12.7
- file for once and file to save — ../calcseum-models/docs/guide.md, sections "A file for once" and "A file for the user"

## Notes

- Risk: high, because the kept memory of the user gets the cards, and a mistake there loses programs. Check beyond the criteria: before the upload, the user opens a memory kept by version 1.3.0 with the new version and finds the programs again.
- Decision: 2026-12-28, The entries are a flat list with only what fits, see the Notes of the epic.
- Decision: 2026-12-28, Both slots show their entries also while the calculator is on, and a message refuses them. Declined: hiding them, because users would then hardly find the cards.
- Decision: 2026-12-28, Remove card asks nothing, as on the desktop.
- Decision: 2026-12-28, The file of a card is named after its slot, `card-1.bin` or `card-2.bin`.
- With both slots empty, the menu has ten more entries. The menu of the web app scrolls, so it needs no change.
- From story 8: the web engine does not follow the latch of the bank switcher and the seen card bits while the program runs, and refuses a state with a card (hp48gx-hardware.md 12.7). This story adds all three.
- With both slots full, each storing writes up to 4.3 MB, and the web model stores about half a second after each key. If the measurement misses its limits, the builder asks the user before the times of the storing change.
- An older version of the web model does not read a state with a card. It then starts with an empty memory and leaves the state as it is.
- Without storage, or if the browser has no room, the cards live only while the calculator is shown, without a message, as the memory of story 8.
- Decision: 2026-12-28, The user approved this story, with the risk high and the limit of 100 ms for the display.
- Built in calcseum-models; the documents in Calcseum that describe the web HP 48GX change too.
- It is the last story of the epic. The check of the whole epic against its Done when comes after it.
