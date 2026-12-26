---
id: 11
type: story
title: "Users give a file to a model in the browser"
parent: epic-web-version
covers: [REQ-15, REQ-25, REQ-38, REQ-48, REQ-49]
invariants: [INV-1, INV-4, INV-6, INV-7]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: [8, 10]
refined: true
hitl: false
risk: medium
---

# Users give a file to a model in the browser

## Description

An external model can offer a menu entry for a file. The web app opens the file selection and passes the file to this model. The HP-35 needs it for its ROM file in story 3; here a test model proves it.

## Requirements

- **REQ-48 — File selection:** WHEN the user chooses a menu entry that the model marks as an entry for a file, the web app shall open the file selection.
- **REQ-48 — File passed:** WHEN the user has selected a file, the web app shall pass it with the id of the entry to this model only.
- **REQ-48 — No second message:** WHEN the user chooses an entry for a file, the web app shall not send the message `choose`.
- **REQ-48 — Cancelled:** IF the user cancels the file selection, THEN the web app shall pass nothing and leave the model as it is.
- **REQ-48 — Same file again:** WHEN the user selects the same file again, the web app shall pass its present content.
- **REQ-49 — File kept:** WHEN the user returns to the model while the page stays open, the web app shall pass the last file again, with its content at the selection.
- **REQ-49 — File dropped:** WHEN the model reports that it no longer needs the file, the web app shall forget it.
- **REQ-49 — Page closed:** WHEN the page is opened or loaded again, the web app shall hold no file.
- **REQ-15 — File stays local:** The web app shall send the file to no server and store it nowhere in the browser.
- **REQ-38 — Guide for authors:** The guide shall describe the entry for a file, its messages, and the duty to tell the user if a file leaves the browser.
- **REQ-25 — Documents:** README.md of Calcseum shall say that an external model can ask for a file and what happens with it.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the messages so far and their version, so that models without an entry for a file work as before; the attributes of the sandbox.
- Not in this story: the ROM file and the emulator of the HP-35 (story 3), several files at once, and files for built-in models.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-48 | The entry for a file chosen, a text file selected | The test model shows the content and the id of the entry | Automated test in a browser |
| REQ-48 | An entry without the mark | No file selection; the model gets the choice as before | Automated test in a browser |
| REQ-48 | File selection cancelled | The model gets neither `choose` nor a file, and keeps its state | Automated test in a browser |
| REQ-48 | The file changed on the disk and selected again | The model shows the new content | Automated test in a browser |
| REQ-49 | Test model with a file, then the Datamath, then the test model | It shows the content again, without a file selection | Automated test in a browser |
| REQ-49 | The same, with the file deleted on the disk after the selection | It shows the content of the selection | Automated test in a browser |
| REQ-49 | The same, after the model dropped the file | It gets no file | Automated test in a browser |
| REQ-49 | A second external model shown after the first | It gets no file | Automated test in a browser |
| REQ-49 | Page loaded again | The model gets no file | Automated test in a browser |
| REQ-15 | Network log and storage during all steps | No request with the file; no new entry in the storage | Automated test in a browser |
| INV-7 | The frame shows a page of another origin meanwhile | This page gets no file | Automated test in a browser |
| REQ-38 | `shared/calcseum.js` and its text in the guide | Both are the same, and the example still runs | Automated test |
| REQ-38, REQ-48, REQ-49 | A test page in `calcseum-models` that uses `shared/calcseum.js` | It gets the file and the id, gets it again after a change of the model, and not after it dropped it | Automated test in a browser |
| REQ-38, REQ-25 | The documents | Entry, messages, and duty are described | Review |

Verify: In the showcase, a test model on another origin shows the content of a chosen text file, also after a change to the Datamath and back.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- messages and demands on a model — https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md, section The messages

## Notes

- Risk: medium, because models of other authors will depend on the new messages, so they are hard to change later.
- Found in story 8: a choice in the menu is no user action inside of the frame, so the model cannot open the file selection itself.
- Proposal: the app passes the file as a `File` object with `postMessage`. It copies the content into the memory at the selection. If that fails, it passes the file as it is, and the model finds that it cannot be read. The model decides whether a file is valid.
- Proposal: no filter for the type of the file, because the file selection on iOS can grey out files with an unknown ending.
- Decision: 2026-12-26, No further notice appears before a file goes to a model of another operator. The earlier agreement to its server is enough, because the user chooses the entry and the file.
- An automated test cannot really cancel the file selection, nor prove that a browser reports the same file twice. The person of story 3 tries both.
- Push Calcseum first, because the tests of `calcseum-models` on GitHub run against its branch `main`.
