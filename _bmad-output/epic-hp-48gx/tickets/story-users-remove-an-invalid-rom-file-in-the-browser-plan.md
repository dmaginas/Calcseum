---
title: 'Users remove an invalid ROM file in the browser'
type: feature
ticket: '15'
created: '2026-12-28'
status: ready-for-dev
baseline_revision: ''
route: 'oneshot'
route_source: 'auto'
risk: 'low'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/epic-web-version.md', '_bmad-output/epic-hp-48gx/tickets/story-users-remove-an-invalid-rom-file-in-the-browser.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-31, REQ-32, INV-1, INV-4, INV-5, INV-6

**Problem:** Since story 12, the browser keeps the chosen ROM file between visits, also an invalid one. The web HP-35 and the web HP 48GX offer `Remove ROM file` only for a valid file, so an invalid one comes back at each visit, and only a valid file or clearing the site data ends this.

**Approach:** Both models offer `Remove ROM file` as soon as a file was read, valid or not. The removal itself stays as it is. The READMEs say where the file stays and how to delete it.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM in the repository or the tests; the tests use invented files. INV-4: the app gets no code for a specific model. INV-5: the documents name no place to get ROMs. INV-6: the file never leaves the device.
- The line about the engine keeps its texts: the reason for an invalid file, `Simulator` or `No program: no ROM file chosen` after the removal.
- Without a file, the menu has only `Choose ROM file…`.

**Never:**
- No change of the messages between app and model, `shared/calcseum.js`, the web app, the desktop app, the engines, or the form of the ROM file.
- No new version number of the models.
- Not here: the kept memory of the HP 48GX (story 8), several files for each model (story 9).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-32 | HP-35, invalid | Choose an invalid or unreadable file | Simulator runs; the line names the reason; both entries | – |
| REQ-32 | HP 48GX, invalid | Choose an invalid or unreadable file | Notice in the display; the line names the reason; both entries | – |
| REQ-31 | Invalid file kept | Reload the page | Same reason, both entries | – |
| REQ-32 | Invalid file removed | `Remove ROM file`, then reload | HP-35 `Simulator`, HP 48GX `No program: no ROM file chosen`; only `Choose ROM file…`, before and after the reload | – |
| REQ-32 | Valid file | Choose it, then remove it | As before | – |

</frozen-after-approval>

## Code Map

Paths beginning with `models/` are in the repository `calcseum-models`, beside this one.

- `models/hp-35/main.ts` -- `receiveFile` passes `[chooseEntry, removeEntry]` only with a `rom`; `choose` already removes any file with `forgetFile`
- `models/hp-48gx/main.ts` -- the same structure
- `models/hp-35/rom.e2e.ts` -- `a file that is not valid`: five `expectMenu(page, line, chooseText)`; `chooseInMenu`, `leaveAndReturn` to reuse
- `models/hp-48gx/rom.e2e.ts` -- `a file that is not valid`, and `a changed byte is found` (needs the original program); helpers in `page.ts`
- `web/src/kept-file.ts` -- only to read: database `calcseum`, store `files`; writes and deletes run in the background

## Tasks & Acceptance

**Execution:**
- [ ] `models/hp-35/main.ts`, `models/hp-48gx/main.ts` -- both entries after each read file; correct the comment that nothing stores the file: the model does not, Calcseum keeps a copy
- [ ] `models/hp-35/rom.e2e.ts`, `models/hp-48gx/rom.e2e.ts` -- expect both entries for invalid files; one new test for each model: invalid file, reload, reason still there, remove, reload, line without a file. Before each reload, wait until the copy is stored or gone, so that the test does not race the background write
- [ ] `models/hp-35/README.md`, `models/hp-48gx/README.md` -- the entry is there while any file is chosen; replace "stored nowhere, so choose it again" by: sent nowhere, the browser keeps a copy on the device for the next visit, also of an invalid file, `Remove ROM file` deletes it, a private window or clearing the data of the browser forgets it. For the HP 48GX, its memory still starts empty
- [ ] `README.md` (Calcseum), section ROM file in the web version -- the same rule for the entry, and that an invalid file is kept too

**Acceptance Criteria:**
- REQ-32: WHILE a file is chosen, valid or not, the web HP-35 and the web HP 48GX shall offer `Remove ROM file`.
- REQ-32: WHEN the user removes an invalid file and reloads the page, the model shall show its line without a file.
- REQ-31: The READMEs of both models shall say where the file stays, how to delete it, and what forgets it.

## Implementation Notes

- Oneshot, because the change of the code is two lines, and the rest are tests and documents.

## Plan Change Log

## Review Triage Log

## Verification

**Commands:**
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-35 models/hp-48gx tests --project=chromium` -- expected: pass
- Calcseum `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: pass; only the README changes, so no browser tests

**Manual checks (if no CLI):**
- After the push of calcseum-models, the run on GitHub is green in all three browsers.
