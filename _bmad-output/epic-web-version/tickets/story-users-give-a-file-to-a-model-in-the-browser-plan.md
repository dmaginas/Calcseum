---
title: 'Users give a file to a model in the browser'
type: feature
ticket: '11'
created: '2026-12-26'
status: built
baseline_revision: '31d79ebaba85460d449af8058be67b9197bfc67c' # calcseum-models: 6280eec6be3723b3ae1851989ac9fe156717d870
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-give-a-file-to-a-model-in-the-browser.md', '_bmad-output/epic-web-version/epic-web-version.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-15, REQ-25, REQ-38, REQ-48, REQ-49, INV-1, INV-4, INV-6, INV-7

**Problem:** An external model cannot open a file selection from the menu, because the choice there is no user action inside of its frame. So the HP-35 cannot get its ROM file (story 3).

**Approach:** A model marks a menu entry as one for a file. The web app opens the file selection, keeps the file in memory, and passes it to this model with a new message. `calcseum-models` gets the side of the model and the guide for it.

## Boundaries & Constraints

**Always:**
- INV-1: no foreign material. INV-4: no code for a specific model in `web/src`. INV-6: the file goes to no server. INV-7: only the frame of this model gets it, and only on the origin of the list.
- The messages so far and their version stay; models without the new entry work as before. The attributes of the sandbox stay.
- The app stores the file nowhere in the browser; it holds it in memory until the page is closed or loaded again.
- Decision (user, 2026-12-26): no further notice before a file goes to a model of another operator.
- Ask before each push, in both repositories. Calcseum is pushed first.

**Never:**
- The ROM file and the emulator of the HP-35 (story 3); any change to the HP-35.
- Several files at once, files for built-in models, a filter for the type, or a check of the content by the app.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-48 | File | entry for a file chosen, text file selected | file selection opens; model shows content and id; no `choose` | none |
| REQ-48 | Without the mark | other entry chosen | no file selection; `choose` as before | none |
| REQ-48 | Cancelled | file selection closed without a file | no message; model and an earlier file stay | none |
| REQ-48 | Same file | changed on the disk, selected again | new content | none |
| REQ-48 | Not readable into memory | copy fails | the file is passed as it is; the model finds that it cannot be read | no message of the app |
| REQ-49 | Return | file, then Datamath, then the model | content again, no file selection | none |
| REQ-49 | Deleted | the same, file deleted on the disk after the selection | content of the selection | none |
| REQ-49 | Dropped | the same, after the model dropped it | no file | none |
| REQ-49 | Second model | another external model on the same server | no file | none |
| REQ-49 | Reload | page loaded again | no file | none |
| REQ-15 | Traces | all steps | no request with the file; no new entry in the storage | none |
| INV-7 | Foreign page | frame shows another origin when the file is selected | this page gets no file | none |
| REQ-38 | Model side | page with `shared/calcseum.js` in the showcase | file and id; again after a change of the model; not after it dropped it | none |

</frozen-after-approval>

## Code Map

- `web/src/ExternalModel.svelte` -- all of the exchange: `chooseMenuEntry`, `post` (target origin protects INV-7), `receive`, `isAsking`; the place for the file selection
- `web/src/messages.ts` -- `readMessage`, `readMenu`; knows only `ready` and `update` so far; tests in `messages.test.ts`
- `web/src/model.ts` -- `MenuEntry`
- `web/src/external-models.ts` -- `readEntry` runs once for each model and visit, `createCode` at each load: what is kept belongs into the closure of `readEntry`
- `web/src/{App,Menu}.svelte` -- no change needed: the click on the entry reaches `chooseMenuEntry` without a pause, so the browser allows the file selection
- `web/tests/external-model/index.html`, `web/tests/external-models.e2e.ts` -- test page with variants by query, helpers `openExternal`, `choose`, `entry`, `findCode`; many tests expect its menu, so put the new entries behind a query such as `?file`
- `README.md` -- section External models; no C# test reads it
- `../calcseum-models/shared/calcseum.js` -- `connect` returns the function for `update`; `example.js` uses it, `docs/guide.md` holds a copy of the file, `tests/guide.test.ts` compares both and lists all messages
- `../calcseum-models/tests/servers.ts` -- builds `models/*/test-*/index.html` for the tests only, never into `dist`
- `../calcseum-models/tests/showcase.e2e.ts` -- `open` with a list of one model
- PHP for the tests: `~/.config/herd/bin/php85/php.exe`

## Tasks & Acceptance

**Execution (Calcseum):**
- [x] `web/src/{model,messages}.ts`, `web/src/messages.test.ts` -- mark of the entry, message `forget` -- REQ-48, REQ-49
- [x] `web/src/{ExternalModel.svelte,external-models.ts}` -- file selection, copy, pass, keep, forget -- REQ-48, REQ-49, REQ-15
- [x] `web/tests/external-model/index.html`, `web/tests/external-models.e2e.ts` -- each row of the matrix except the last -- all
- [x] `README.md` -- a model can ask for a file, and what happens with it -- REQ-25

**Execution (`../calcseum-models`):**
- [x] `shared/calcseum.js` -- `file` in the entry, action `receiveFile`, `forgetFile` -- REQ-38
- [x] `docs/guide.md`, `tests/guide.test.ts` -- copy of the file, both messages, a section with a short example, the duty in "What the page has to do" and in the rules for the admission -- REQ-38
- [x] `models/example/test-file/index.html`, `tests/showcase.e2e.ts` -- test page and last row of the matrix; the guide test must skip this folder -- REQ-38

**Acceptance Criteria:**
- REQ-38: The guide shall describe the entry, `file`, `forget`, that the file comes again after each `ready`, that the model decides whether it is valid, and the duty to tell the user if a file leaves the browser.
- REQ-25: README.md shall say that a model can ask for a file, that Calcseum itself sends it to no server and forgets it with the page, and that the model of another author can send it on.
- All earlier tests of both repositories shall pass without a changed expectation, except the list of messages in the guide test.

## Implementation Notes

- Built by a subagent. The kept file is in a file of its own, `web/src/kept-file.ts`, which the plan did not name.
- `forget` has its own check beside `readMessage`, so that it cannot empty the menu.
- For story 3: the HP-35 should not send `forget` because a ROM file is invalid, but only when the user removes the file.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 0, low 3, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A late `forget` for an old file also drops a newer one | low | patch | True, because `forget` names no file, as the approved plan says. It needs a slow check of the first file while the user selects a second one. The guide now tells authors to send it only when the user removes the file. |
| The same file can arrive twice if the page in the frame loads itself again during the copying | low | rejected | True, but harmless: the model gets the same content twice. It needs a slow copy and a reload at the same time, and the fix needs further state. |
| Overlapping steps and `kept-file.ts` have no test of their own | low | patch | True; without `kept === holder.kept`, all tests would still pass. Unit tests and two browser tests with a delayed copy follow. |

## Design Notes

| Direction | What | Content |
|---|---|---|
| Model to app | entry in `menu` | `{ id, text, file: true }`; only exactly `true` counts |
| App to model | `file` | `id`, `file`: a `File` object |
| Model to app | `forget` | none; the app forgets the file of this model. Ignored before `ready` |

- **File selection:** a hidden `<input type="file">` in `ExternalModel.svelte`. Its value is emptied before each opening, else the same file causes no `change`. A `change` without a file counts as cancelled.
- **Kept file:** one for each model, the last one, with the id of its entry. Keep the promise of the copy, not the copy: then a change of the model during the copying and two quick selections need no further state. After the wait, pass the file only if it is still the kept one.
- **Copy:** `new File([await file.arrayBuffer()], file.name, { type, lastModified })`; if this fails, the file itself.
- **Again at `ready`:** the app passes the kept file after each `ready` that answers a `start`, so also if the page in the frame loads itself again. `start` is repeated, so a model can answer twice; only the first answer counts (`isAsking`).
- **`shared/calcseum.js`:** `connect` still returns the function for `update`, now with a method `forgetFile`, so that existing copies of `connect(…)` calls keep working.
- **Versions** of the models stay, because no model changes.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass, once at the end
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass, once at the end
- No `dotnet test`: only `web` and documents change that no C# test reads.

**Manual checks:**
- None here. The person of story 3 tries a really cancelled file selection and the same file twice.
