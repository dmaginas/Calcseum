---
id: 15
type: story
title: "Users remove an invalid ROM file in the browser"
parent: epic-hp-48gx
covers: [REQ-31, REQ-32]
invariants: [INV-1, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: [12]
refined: true
hitl: false
risk: low
---

# Users remove an invalid ROM file in the browser

## Description

Since story 12, the web app keeps the chosen ROM file between visits, also an invalid one. The web HP-35 and the web HP 48GX therefore offer `Remove ROM file` whenever a file is chosen, so that an invalid file does not come back at each visit. The documents of calcseum-models say that the file stays on the device and how to delete it.

## Requirements

- **REQ-32 — Invalid file, HP-35:** WHILE a file is chosen, valid or not, the web HP-35 shall offer the menu entry `Remove ROM file`.
- **REQ-32 — Invalid file, HP 48GX:** WHILE a file is chosen, valid or not, the web HP 48GX shall offer the menu entry `Remove ROM file`.
- **REQ-32 — Removed:** WHEN the user chooses `Remove ROM file`, the model shall report that it no longer needs the file, and show its line without a file: `Simulator` for the HP-35, `No program: no ROM file chosen` for the HP 48GX.
- **REQ-31 — Documents:** The READMEs of the HP-35 and the HP 48GX in calcseum-models shall say that the browser keeps the file on the device between visits, that `Remove ROM file` deletes it, and that a private window or clearing the data of the browser forgets it.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- Must not change: the messages between app and model, `shared/calcseum.js`, the web app of Calcseum, the desktop app, the engines, and the form of the ROM file.
- Not in this story: keeping the file, which is story 12; the look and the computer keyboard of the HP 48GX, which is story 14.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-32 | HP-35 with an invalid file | The menu has `Choose ROM file…` and `Remove ROM file`; the line names the reason | Browser test |
| REQ-32 | HP-35 with an invalid file, then `Remove ROM file` | The line shows `Simulator`, also after a reload | Browser test |
| REQ-32 | HP 48GX with an invalid file | The menu has `Choose ROM file…` and `Remove ROM file`; the line names the reason | Browser test |
| REQ-32 | HP 48GX with an invalid file, then `Remove ROM file` | The line shows `No program: no ROM file chosen`, also after a reload | Browser test |
| REQ-32 | Either model with a valid file, then `Remove ROM file` | As before: the model forgets the file | Browser test |
| REQ-31 | READMEs of both models | They say where the file stays and how to delete it | Unit test of the guide or review |

Verify: Choose an invalid file for the HP-35, reload the page, choose `Remove ROM file`, and reload again: the line shows `Simulator`.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- story 12 — _bmad-output/epic-hp-48gx/tickets/story-users-find-their-rom-file-again-in-the-browser.md
- earlier rule for the entry — _bmad-output/epic-web-version/epic-web-version.md, REQ-50

## Notes

- Decision: 2026-12-27, The user split story 12 in two; this story takes `Remove ROM file` for an invalid file and the documents of calcseum-models.
- Decision: 2026-12-27, The user wants the HP 48GX in this story too; story 12 named only the HP-35, because the web HP 48GX did not exist yet.
- Decision: 2026-12-27, This story comes after story 12, because the checks after a reload and the documents need the kept file. The menu entry itself would work without it.
- This replaces REQ-50 of epic-web-version, which demands the entry only for a valid file.
- Built in the repository calcseum-models. Order of the upload: either site first.
- From story 12: the READMEs of the HP-35 and the HP 48GX in calcseum-models still say the ROM file is stored nowhere, and README.md of Calcseum (ROM file in the web version) does not say that an invalid file is kept too and comes back at each visit; update them here.
