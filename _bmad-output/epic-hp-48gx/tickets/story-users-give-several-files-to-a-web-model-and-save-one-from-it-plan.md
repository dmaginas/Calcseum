---
title: 'Users give several files to a web model and save one from it'
type: feature
ticket: '9'
created: '2026-12-28'
status: built
baseline_revision: 'bcc7404083606ee15428a3163db3b6da33424434'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-hp-48gx/tickets/story-users-give-several-files-to-a-web-model-and-save-one-from-it.md', '_bmad-output/epic-web-version/epic-web-version.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-27, REQ-28, INV-1, INV-4, INV-6, INV-7 of epic-web-version

**Problem:** The web app keeps the last file that the user selects for a model. An object file for the HP 48GX would so replace its ROM file and come again at each visit. A model also cannot give the user a file, because its frame may not start downloads.

**Approach:** A menu entry can ask for a file for once: the web app passes it one time and keeps nothing. A new message lets a model answer a menu choice with a file, which the web app saves as a download.

## Boundaries & Constraints

**Always:**
- INV-4: no code for a certain model. INV-6: no request contains a file. INV-7: the sandbox of the frame stays as it is.
- A download starts only as the answer to a choice of a menu entry that opens no file selection, at most one for each choice, and at most 5 seconds after it.
- The version of the messages stays 1. A model that uses nothing new works as before, and a copy that is stored now is still passed.

**Never:**
- No change of the form or the place of the stored copy, the meaning of the present messages, the desktop app, or the present models.
- Not here: entries of the HP 48GX (story 10), several kept files, several files in one selection, a message of the app about a download.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-27 | File for once | Entry with `file: 'once'` | `file` with its id, one time; no `choose` | A file that cannot be read is passed as it is |
| REQ-27 | Back, or later visit | A kept file, then one for once | Only the kept file comes; the storage holds only it | – |
| REQ-27 | Forget | `forget` after a file for once | The kept file is deleted | – |
| REQ-27 | Other marks | `file: true`; `file: 'yes'` | Kept as before; no file entry as before | – |
| REQ-28 | Download | `save` with a file after a choice | One download with its name and bytes | – |
| REQ-28 | Not wanted | Without a choice, a second one, or later than 5 s | Nothing | Ignored |
| REQ-28 | Faulty | No `File`, or a blank name | Nothing; the choice still counts | Ignored |
| REQ-28 | HTML file | Type `text/html` | Saved, and the page of Calcseum stays | – |

</frozen-after-approval>

## Code Map

Paths beginning with `models/`, `shared/`, `docs/`, or `tests/` are in the repository `calcseum-models`, beside this one.

- `web/src/messages.ts` -- `readMenu` accepts only `file: true`; `isForgetMessage` is the pattern for a message without a menu
- `web/src/model.ts` -- `MenuEntry.file`
- `web/src/ExternalModel.svelte` -- `chooseMenuEntry`, `selectFile`, `passFile`, `receive`; `isAsking` while the page in the frame loads
- `web/src/kept-file.ts` -- do not change
- `web/tests/external-model/index.html` -- the test model, its entries behind `?file`; `web/tests/external-models.e2e.ts` -- section `a file for a model`, with helpers for the selection and the storage; `web/src/messages.test.ts`
- `shared/calcseum.js` -- `MenuEntry`, `send`, `forgetFile`; `docs/guide.md` holds a copy of this file, the table of the messages, and the section "A file of the user"; `tests/guide.test.ts` compares them

## Tasks & Acceptance

**Execution:**
- [x] `web/src/model.ts`, `messages.ts` -- the mark `'once'`, and reading the message `save`; unit tests
- [x] `web/src/ExternalModel.svelte` -- pass a file for once without the holder; save the file of an answer; the limit of a choice
- [x] `web/tests/external-model/index.html`, `external-models.e2e.ts` -- entries for once and for saving, and the browser cases of the matrix; the present cases keep their expectations
- [x] `shared/calcseum.js` -- the mark in the types, and `saveFile(file)` beside `forgetFile`
- [x] `docs/guide.md`, `tests/guide.test.ts` -- the copy, the message, and both uses with an example, also that an older Calcseum treats an entry for once as a choice and ignores `save`

**Acceptance Criteria:**
- REQ-27: WHEN the page in the frame is loading while the user selects a file for once, the web app shall pass it one time after the answer of the page.
- REQ-28: WHEN the user has left the model, the web app shall start no download for it.
- REQ-28: The browser shall show no page and no window for a download.

## Implementation Notes

- Two repositories: the baseline of calcseum-models is `2e264d23b80311abd923db1b08b84a4fedc32377`; the frontmatter holds the one of Calcseum.
- The browser tests of calcseum-models need PHP, which is not in the `PATH`: set `PHP=C:/Users/dimos/.config/herd/bin/php85/php.exe` for the command.
- While building, run only the affected tests, browser tests only in Chromium. The full Verification runs once at the end, beside the review, and not by the implementer. Nobody commits before that.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `ExternalModel.svelte`, `passFilesForOnce`: a file for once is lost if the page in the frame navigates by itself and has not fired `load` yet | low | rejected | Real, because `isAsking` is set only at `load`, and the browser reports no start of a navigation. It needs a model that loads its page again by itself while the user selects a file; no model of calcseum-models does this. The user can select the file again, and a fix would need a new signal. |
| `README.md`, "External models": says that Calcseum keeps each file, and does not name the download | low | patch | Real, the text was wrong for an entry for once. Two points added. |

## Design Notes

- **`file: 'once'` and not a second mark.** An older web app takes only `file: true` for a file entry. It would keep a file with a second mark beside it, and so replace the ROM file. It treats `'once'` as a plain choice, which does no harm.
- **`{ type: 'save', file }`.** The `File` has the name and the content. The app makes a new one of the type `application/octet-stream` and clicks a link with `download`, so the browser saves an HTML file and does not open it with the rights of Calcseum. It releases the address of the link some time later, because a browser can read it after the click.
- **5 seconds.** Most choices, such as `Sound`, get no file as an answer. Without a limit, a foreign model could use such a choice much later. Browsers also let the permission of a click end after some seconds. A model has its file at hand, so it answers in time.

## Verification

**Commands:**
- Calcseum `web`: `npm test` -- expected: pass in all three browsers
- calcseum-models: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- --project=chromium` -- expected: pass; `shared/calcseum.js` is in all models

**Manual checks (if no CLI):**
- After the push, the run of calcseum-models on GitHub is green in all three browsers.
