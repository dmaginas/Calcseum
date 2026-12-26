---
title: 'Users calculate on an HP-35 from the repository for models'
type: feature
ticket: '9'
created: '2026-12-26'
status: built
baseline_revision: '16787772e50641f3bbd26d39c2ae58a8d765caf8' # calcseum-models: d9a3b253cde4237da521e310bbcf728b1b20a7e2
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-calculate-on-an-hp-35-from-the-repository-for-models.md', '_bmad-output/epic-web-version/epic-web-version.md', '_bmad-output/epic-hp35-simulator/hp35-behaviour.md', '_bmad-output/epic-hp35-simulator/hp35-look.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-06, REQ-11, REQ-13, REQ-25, REQ-27, REQ-40, REQ-43, REQ-44, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** The web HP-35 is still built into Calcseum, although the epic keeps all web models except the Datamath in `calcseum-models`.

**Approach:** Copy engine, drawing, and tests into one folder of `calcseum-models` and connect them through the messages of story 8. Remove them from `web` and enter the HP-35 in the shipped `models.json`. For the user only the address on the label changes.

## Boundaries & Constraints

**Always:**
- INV-1: no foreign material. INV-2: each case names its source. INV-3: the engine stays free of Svelte and of the page. INV-4: `web/src` names no model except the start model. INV-5: same behaviour as the desktop simulator. INV-6: static sites. INV-7: the model stays on its own origin, in the sandboxed frame.
- `tests/cases` in Calcseum is the original; `calcseum-models` has a copy.
- No test loads anything from the real servers.
- A subagent builds the story from this plan; all tests once at the end; one independent review. Ask before each push, in both repositories.

**Never:**
- Changes to the desktop app, its plugins, their tests, or the files in `tests/cases`.
- The ROM file (story 3), new behaviour of the HP-35, or new messages.
- An upload, or the examples in the shipped `models.json`.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-06 | First visit | nothing stored, shipped list | HP-35, no notice | none |
| REQ-06 | Last model | stored `HP-35` | the moved HP-35 | none |
| REQ-06 | Server stopped | first visit | message of REQ-03 after 10 seconds | Datamath can be chosen |
| REQ-06 | List missing | first visit | Datamath | none |
| REQ-43 | Look, operation | the browser tests of story 2, in the showcase | same drawing, size, name, year; mouse, touch, keyboard | none |
| REQ-13 | Behaviour | both case files | each listed display | none |
| REQ-44 | Cases differ | one display changed in one repository | the unit tests fail and name the file | Calcseum not found: fails with a hint |
| REQ-27 | Licences | built `calcseum-models` | MIT, Arimo, Tinos, Svelte in `licences.txt` | a missing licence stops the build |

</frozen-after-approval>

## Code Map

- `web/models/hp-35/*` -- 28 files to move; only `index.ts`, `model.json` (types of the app) and `../../../tests/cases` point outside of the folder
- `web/models/hp-35/Hp35.svelte` -- exports `pressComputerKey` and so on; `preventDefault` goes away, because `connect` does it
- `web/models/hp-35/page.ts` -- all helpers of the browser tests; here they turn to the frame
- `web/tests/hp-35-display` -- test page that shows each character at 15 positions; `look.e2e.ts` needs it
- `web/tests/{models,app,external-models}.e2e.ts`, `build-sites.ts`, `server.ts` -- expect a built-in HP-35
- `web/src/App.svelte` -- `startModel`; `web/src` needs no change
- `web/licences.ts` -- pattern for the licences of `calcseum-models`; stays here for further built-in models
- `scripts/extract-glyphs.py` -- writes into `web/models/hp-35`
- `../calcseum-models/shared/calcseum.js` -- `connect`, type `Key`; do not change
- `../calcseum-models/vite.config.ts` -- finds `models/*/index.html`, emits `licence.txt`; `tests/servers.ts` waits for that file
- `../calcseum-models/tests/servers.ts` -- builds the real app from `CALCSEUM`
- PHP for the tests: `~/.config/herd/bin/php85/php.exe`

## Tasks & Acceptance

**Execution (`../calcseum-models`):**
- [x] `package.json`, lock file, `vite.config.ts`, `tsconfig.json` -- Svelte, `svelte-check`, `pngjs` in the versions of `web`; `npm run dev` -- needed for Svelte models
- [x] `models/hp-35/` -- copy the files; new `index.html`, `main.ts`; `cases/*.json`; `README.md` with sources and letters; `extract-glyphs.py`, which reads the fonts from Calcseum -- REQ-40, REQ-13
- [x] `licences.ts` with test, `vite.config.ts`, `tests/servers.ts` -- `licences.txt` instead of `licence.txt` -- REQ-27
- [x] `tests/shared-cases.test.ts` -- compares each `models/*/cases/*.json` with Calcseum -- REQ-44, REQ-11
- [x] `models/hp-35/{page,look.e2e,operation.e2e}.ts`, `models/hp-35/test-display/`, `playwright.config.ts`, `tests/servers.ts` -- browser tests in the showcase, with the entry of the shipped list -- REQ-43, REQ-06
- [x] `README.md`, `CONTRIBUTING.md` -- the HP-35, copied cases, letters of fonts, order of the upload -- REQ-25

**Execution (Calcseum):**
- [x] `web/public/models.json` -- entry of the HP-35: 1490 × 2470, start height 760 -- REQ-06
- [x] `web/models/hp-35`, `web/tests/hp-35-display`, `scripts/extract-glyphs.py` -- remove -- REQ-40
- [x] `web/tests/*` -- see Design Notes -- REQ-06
- [x] `README.md`, `BUILD.md`, one sentence in `CLAUDE.md` -- where the web HP-35 is, order of the upload, copy of the cases -- REQ-25

**Acceptance Criteria:**
- REQ-40: A search for `hp-35` in `web` shall find only the start model, its entry in the list, and tests of them.
- REQ-25: The documents of both repositories shall name the order: first `calcseum-models`, then the site with its `models.json`.
- All tests of both repositories and `dotnet test Calcseum.slnx` shall pass.

## Implementation Notes

- Built by a subagent. The engine, the drawing, and the case files are unchanged; only comments, paths, and the types of the keys differ.
- `networkidle` does not always arrive in Firefox with a frame, so the test without requests does not wait for it.
- The browser places a frame on whole pixels, so the drawing shifts by less than one pixel, and its edges are smoothed differently. Size and position are the same.
- The longest browser test takes over a minute, so the limit per test in `calcseum-models` is 180 seconds.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 1, low 2, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| No test checks any more that the HP-35 has no earlier numbers after a change of the model | medium | patch | `web/tests/models.e2e.ts` does it only for the Datamath now. Three tests in `operation.e2e.ts` of the model cover it again. |
| The check of the zoom reads the scale inside of the frame and cannot fail | low | patch | It reads the scale of the top page again. |
| The rule about subagents in `CLAUDE.md` is not in the plan | low | patch | The user asked for it on 2026-12-26. It gets its own commit. |

## Design Notes

- **Check of the cases:** against the folder of Calcseum beside, not over the network. The tests need this folder anyway, and GitHub checks out the current `main` there.
- **Tests in `web`:** the test server replaces the address of the owner in each `models.json` by its second port. There, the existing test page stands in for the HP-35 at `/hp-35/`. So the shipped list is tested without the real server. Tests between two real models use the Datamath for what they press and read.
- **Computer keyboard:** the app now also keeps keys from the browser that the HP-35 does not use, such as `q`, as for each external model. They still do nothing.
- **Version** stays `1.0.0`, because the model itself does not change.
- **On the own computer,** the real server refuses the frame, so `npm run dev` and `npm run preview` of Calcseum show the message instead of the HP-35. BUILD.md says so and shows the way with `npm run dev` of `calcseum-models`.
- **Order:** push Calcseum first, because the tests of `calcseum-models` on GitHub read its list. Upload `calcseum-models` first.

**Findings for the build:**
- Leave the changes of both repositories uncommitted in the working tree; the commit follows after the review. Take the screenshots of the built-in HP-35 before you remove it.
- `main.ts` mounts `Hp35.svelte` and calls `connect` with author, version, and engine line. `html` and `body` need the full height, no margin, and no background, because the SVG fills its parent.
- Dev server: Vite's root is `models`, so `server.fs.allow` needs the whole repository for `shared` and `node_modules`.
- `svelte-check` replaces `tsc` only if it also finds errors in the `.js` files; try it.
- Test display: build `test-display` with a second Vite build into the copy of the site in `.test-sites`, never into `dist`.
- Browser tests in the frame: `recordKeys` has to run in the frame; `sendKey` stays in the page, so keys go through the messages and arrive a moment later. In the tests with a stopped clock, give the frame the focus first, so that keys arrive directly. "Calculates without a request" now sees two hosts.
- `web/tests/external-models.e2e.ts` replaces the whole list, so there the HP-35 is missing and the first model by name would start. Begin these tests with the Datamath as last model, set only in the top window and only if nothing is stored.
- `web/tests/app.e2e.ts` counts scripts and licences: the HP-35 loads no script of the site any more, and Arimo and Tinos are gone from `licences.txt`.
- `without-hp-35` in `build-sites.ts` is replaced by an empty list.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass
- `dotnet test Calcseum.slnx` -- expected: all pass

**Manual checks:**
- Change one display in the copy of the cases: the unit tests fail. Take it back.
- Screenshots of the HP-35 before and after, at 360×640 and 1920×1080, compared by pixels.
- By the user, after the upload: old and new version side by side, on a computer and a phone.
