---
id: 12
type: story
title: "Users find their ROM file again in the browser"
parent: epic-hp-48gx
covers: [REQ-31, REQ-32]
invariants: [INV-1, INV-4, INV-5, INV-6]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: []
refined: true
hitl: true
risk: low
---

# Users find their ROM file again in the browser

## Description

The user chooses a ROM file once, and the original program runs at each later visit without a new selection. It works for the HP-35 and the HP 48GX. This story changes only the web app of Calcseum; story 15 brings `Remove ROM file` for an invalid file to both models. A person tries it with a real ROM file on a computer and a phone.

## Requirements

- **REQ-31 — File kept:** WHEN the user selects a file for a model on the server of the owner, the web app shall keep a copy in the browser.
- **REQ-31 — File back:** WHEN such a model is ready, the web app shall pass its kept file to it, also after the page was closed.
- **REQ-31 — Last file counts:** WHEN the user selects another file for the same model, the web app shall replace the kept one.
- **REQ-31 — Each model its own:** The web app shall pass a kept file only to the model for which the user selected it.
- **REQ-31 — Other authors:** WHERE a model is on the server of another operator, the web app shall keep its file only until the page is closed.
- **REQ-31 — No storage:** IF the browser refuses to store or to read the file, THEN the web app shall keep it until the page is closed, without a message.
- **REQ-32 — File deleted:** WHEN the model reports that it no longer needs the file, the web app shall delete the kept copy.
- **REQ-31 — Documents:** The README of Calcseum shall say that the file stays on the device, and how the user deletes it.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-5` (No source of ROMs), `INV-6` (Files stay local)
- Must not change: the messages between app and model, `shared/calcseum.js`, the desktop app, the form of the ROM file, and the models in calcseum-models (story 15).
- Not in this story: several files of one model, which is story 9.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-31 | Select a file, close the page, open it again | The model gets the same name and content, without a question | Browser test |
| REQ-31 | Select a second file, then reload | Only the second file comes | Browser test |
| REQ-31 | Two models, a file for one of them, then reload | The other model gets no file | Browser test |
| REQ-31 | A model on the server of another operator, then reload | It gets no file; without a reload it still gets it | Browser test |
| REQ-31 | The storage of the browser throws an error | The file works until the page is closed | Automated test |
| REQ-32 | Remove the file, then reload | The model gets no file, and the storage is empty | Browser test |
| INV-6 | Select a file, reload | No request contains the file | Browser test |

Verify: Choose the ROM file of the HP-35, close the browser, and open the site again: `2.02 ln e^x` shows `2.` without a new selection.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- earlier rules for the file — _bmad-output/epic-web-version/epic-web-version.md, REQ-48 to REQ-50

## Notes

- From the code: the web app already keeps one file for each model in its memory and passes it after each `ready` (`web/src/kept-file.ts`), and models already report with `forget` that they no longer need it. So the exchange of messages stays as it is.
- The app keeps the file and not the model, because all models on the server of the owner share one storage and could read the file of each other.
- Limits, for the documents: each browser and each device has its own copy. A private window forgets it. The browser can delete it, for example when the user clears its data; then the user selects the file again.
- Decision: 2026-12-27, The user wants this as a small story of its own, for the HP-35 and the HP 48GX.
- Decision: 2026-12-27, Files for models of other authors are not kept, so that these get no file at a later visit without a new selection.
- Decision: 2026-12-27, The web HP-35 offers `Remove ROM file` also for an invalid file. Otherwise this file would come back at each visit. This replaces REQ-50 of epic-web-version, which demands the entry only for a valid file. Moved to story 15 on 2026-12-27.
- Order of the upload: both sites; the order does not matter.
- Decision: 2026-12-27, The user split this story in two: this one keeps the file in the web app of Calcseum; story 15 brings `Remove ROM file` for an invalid file to the web HP-35 and the web HP 48GX, with the documents of calcseum-models.
