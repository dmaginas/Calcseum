---
id: 9
type: story
title: "Users give several files to a web model and save one from it"
parent: epic-hp-48gx
covers: [REQ-27, REQ-28]
invariants: [INV-1, INV-4, INV-6]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users give several files to a web model and save one from it

## Description

A web model can ask for a file that it gets only once, beside the file that the web app keeps for it. It can also supply a file, which the browser saves as a download. The HP 48GX needs both for story 10; this story checks them with a test model.

## Requirements

- **REQ-27 — File for once:** WHEN the user selects a file with a menu entry for once, the web app shall pass this file to the model one time.
- **REQ-27 — Not again:** The web app shall not pass a file for once again, neither at a return to the model nor at a later visit.
- **REQ-27 — Not stored:** The web app shall not store a file for once.
- **REQ-27 — Kept file stays:** WHEN the user selects a file for once, the web app shall leave the kept file of the model unchanged.
- **REQ-27 — Forget:** WHEN a model reports that it no longer needs its file, the web app shall delete only the kept file.
- **REQ-27 — Present models:** The web app shall treat the menu entries of the present models as before.
- **REQ-27 — Present copies:** The web app shall pass a file that an earlier version of it has stored.
- **REQ-28 — Download:** WHEN a model answers a menu choice with a file, the web app shall start its download with the name and content from the model.
- **REQ-28 — Only after a choice:** IF a model sends a file without a menu choice of the user, THEN the web app shall ignore it.
- **REQ-28 — One for each choice:** The web app shall start at most one download for each menu choice.
- **REQ-28 — Faulty file:** IF the message holds no file or no file name, THEN the web app shall ignore it without a message to the user.
- **REQ-28 — Never opened:** The web app shall hand the file over as data to save, so that the browser does not show it as a page of Calcseum.
- **REQ-27, REQ-28 — Guide:** The guide for authors shall describe the entry for once and the message with a file, each with an example.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-6` (Files stay local); also `INV-7` (Isolated foreign code) of epic-web-version
- The frame of a model still gets no permission for downloads; only the web app starts them.
- Must not change: the meaning of the present messages, the form of the stored files, the desktop app, and the present web models.
- Not in this story: the menu entries of the HP 48GX (story 10), several kept files for one model, a selection of several files at once, and a choice of the folder, which the browser decides.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-27 | A test model with a kept file; then a file for once | The model gets the second file with the id of its entry | Browser test |
| REQ-27 | Then another model and back; then a reload | Only the kept file comes | Browser test |
| REQ-27 | The model reports `forget` after a file for once, then a reload | The kept file is gone, and no file comes | Browser test |
| REQ-27 | The storage of the browser after a file for once | It holds only the kept file | Browser test |
| REQ-27 | A file stored in the present form | The model gets it | Automated test |
| REQ-28 | A menu choice, answered with a file | A download with the same name and bytes | Browser test |
| REQ-28 | A file without a choice; two files after one choice; no file; an empty name | No download; one download; none; none | Browser test |
| REQ-28 | An HTML file from the model | It is saved, and the page of Calcseum stays | Browser test |
| INV-6 | All cases above | No request contains a file | Browser test |
| Present models | The tests for files of the web app and of the HP-35 and the HP 48GX | Pass with unchanged expectations | Browser tests |
| Guide | The files and messages in the guide | They are those of the repository | Automated test |

Verify: A test model on another origin keeps its first file after a second one for once and a reload, and a file from it is saved; the HP-35 works as before.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- present rules for files — _bmad-output/epic-web-version/epic-web-version.md, REQ-48, REQ-49, and INV-7
- kept file — _bmad-output/epic-hp-48gx/tickets/story-users-find-their-rom-file-again-in-the-browser.md
- messages — ../calcseum-models/docs/guide.md, sections on the messages and "A file of the user"

## Notes

- Risk: medium, because an error could lose the kept ROM file of a user or let a foreign model save files without a question.
- Decision: 2026-12-28, The user approved this story.
- Decision: 2026-12-28, The web app still keeps one file for each model. Beside it, there are entries whose file comes only once. This changes REQ-27: no model needs several kept files, because an object must not be loaded again at each visit, and the cards are in the kept memory.
- Decision: 2026-12-28, A download starts only as the answer to a menu choice, so that a model of another author cannot save files on its own.
- Decision: 2026-12-28, Models of other authors can use both, as they can use a kept file today.
- The app is in Calcseum; the guide and `shared/calcseum.js` are in calcseum-models.
- Order of the upload: the web app before a model that uses the new messages. An older web app does not know them.
