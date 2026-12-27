---
title: 'Users find their ROM file again in the browser'
type: feature
ticket: '12'
created: '2026-12-27'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'medium'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/epic-web-version.md', '_bmad-output/epic-hp-48gx/tickets/story-users-find-their-rom-file-again-in-the-browser.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-31, REQ-32, INV-1, INV-4, INV-5, INV-6

**Problem:** The web app keeps the file of a model only in the memory, so after closing the tab or restarting the browser the user must choose the ROM file of the HP-35 or the HP 48GX again.

**Approach:** The web app of Calcseum keeps a copy of the last file of each model on a server of the owner in the IndexedDB of its own origin, restores it before the model is created, and deletes it on `forget`; models of other operators keep the memory-only behaviour.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM in the repository or the tests; tests use invented files. INV-4: the app stays neutral, no code for a specific model. INV-5: documents name no place to get ROMs and say the user needs the right to use the file. INV-6: the file never leaves the device; no request carries it.
- The app keeps the file, never the model (models of the owner share one origin).
- Storage errors are silent: the file then works until the page is closed.
- Decision 2026-12-27 (user): in this story, the tests `the file is sent nowhere and stored nowhere` of the HP-35 and the HP 48GX in calcseum-models check only the storage of the model's frame and the network, so that they pass with the old and the new Calcseum. Push calcseum-models first, then Calcseum.

**Never:**
- No change of the messages between app and model, `shared/calcseum.js`, the desktop app, or the form of the ROM file.
- No change in calcseum-models except these two tests; `Remove ROM file` for an invalid file is story 15.
- Not here: several files per model (story 9), kept memory of the HP 48GX (story 8).

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-31 | Kept | Own model, select a file, reload or close and open | Model gets the same name, content, entry id, without a question | – |
| REQ-31 | Last counts | Select a second file, reload | Only the second file comes | – |
| REQ-31 | Each its own | Two own models, a file for one, reload, open the other | The other gets no file | – |
| REQ-31 | Other operator | Model on a foreign (agreed) server, select, reload | No file after the reload; before it, it still comes back after another model | – |
| REQ-31 | No storage | IndexedDB missing, throws, or does not answer | File works until the page is closed; model loads | Silent |
| REQ-32 | Forgotten | Model sends `forget`, reload | No file comes; the stored copy is gone | – |
| INV-6 | Network | Select, reload | No request contains the file | – |

</frozen-after-approval>

## Code Map

- `web/src/kept-file.ts` -- `FileHolder { kept }`, `keepFile`, `copyFile`; extend here, the place of all file keeping
- `web/src/external-models.ts:46-90` -- `readEntry` makes one `holder` per model; `foreignServer` is undefined for own servers; `load` returns `createCode(...)` and is the place to restore before the component exists
- `web/src/ExternalModel.svelte` -- `selectFile` calls `keepFile`; `receive` sets `holder.kept = undefined` on `isForgetMessage`; `passFile` awaits `kept.file` after `ready`. Keep its logic, only route the forget through kept-file.ts
- `web/src/last-model.ts` -- pattern of silent storage errors (localStorage); the file needs IndexedDB because ROMs are up to 512 KB
- `web/src/kept-file.test.ts` -- Vitest in Node (no IndexedDB there): unit-test the fallback and the record with an injected or missing `indexedDB`
- `web/tests/external-models.e2e.ts:438-665` -- `a file for a model`: change `is forgotten when the page is loaded again` into the kept case; `leaves no trace` (582-599) now expects the own copy in IndexedDB but no request; add the matrix rows; the test server is an own server by default (`open`, line 30), pass `ownServers: []` for the foreign case
- `README.md:355` (what the browser stores) and `:398` (file of a model) -- describe the kept copy, its limits (each browser and device, private window, clearing site data), and that `Remove ROM file` deletes it
- calcseum-models `models/hp-35/rom.e2e.ts:183-210` and `models/hp-48gx/rom.e2e.ts:~115-147` -- `the file is sent nowhere and stored nowhere` reads `indexedDB.databases()` of the Calcseum page too; it fails as soon as Calcseum keeps the file (GitHub tests calcseum-models against Calcseum `main`). Narrow them as the decision under Always says

## Tasks & Acceptance

**Execution:**
- [ ] `web/src/kept-file.ts` -- add an optional storage key on `FileHolder` (the model URL, only for own servers); `keepFile` also stores `{ id, name, type, lastModified, blob }`; `restoreFile(holder)` once per page, with a time limit; `forgetFile(holder)` clears and deletes -- one module owns keeping
- [ ] `web/src/external-models.ts` -- give own models the key; `load` awaits `restoreFile` before `createCode`
- [ ] `web/src/ExternalModel.svelte` -- forget through `forgetFile`
- [ ] `web/src/kept-file.test.ts` -- record and fallback tests
- [ ] `web/tests/external-models.e2e.ts` -- the matrix rows as browser tests
- [ ] `README.md` -- lines 355 and 398
- [ ] calcseum-models `models/hp-35/rom.e2e.ts`, `models/hp-48gx/rom.e2e.ts` -- the storage check reads only the model's frame; the network check stays

**Acceptance Criteria:**
- REQ-31: WHEN the user chose the ROM file of the HP-35 and opens the site again after closing the browser, the emulator shall run without a new selection.
- REQ-32: WHEN the user chose `Remove ROM file`, the simulator shall run at the next visit.
- REQ-31: The README of Calcseum shall say that the file stays on the device, its limits, and how to delete it.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

IndexedDB database `calcseum`, store `files`, key = model URL (`url.href`), value `{ id, name, type, lastModified, blob }`; restore builds a `File` from it. Every IndexedDB call goes through one helper that resolves `undefined` on any error or after 2 s, so a broken storage never blocks `load` or the 10 s limit of `ExternalModel`. Writes are fire-and-forget. A file that could not be copied is not stored.

## Verification

**Commands:**
- Calcseum `web`: `npm test` (all three browsers) -- expected: pass
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/hp-35 models/hp-48gx tests --project=chromium` -- expected: pass with the new Calcseum beside it

**Manual checks (if no CLI):**
- Person, computer and phone, real ROM file: choose it, close the browser, open the site: the emulator runs; after `Remove ROM file` and a new visit, the simulator runs.
