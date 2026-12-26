---
title: 'Users see where a model comes from'
type: feature
ticket: '10'
created: '2026-12-26'
status: built
baseline_revision: '1239a9a421366fb622fa8373d999d2a06005f731'
route: 'full'
route_source: 'auto'
risk: 'low'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-see-where-a-model-comes-from.md', '_bmad-output/epic-web-version/epic-web-version.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-25, REQ-30, REQ-34, REQ-38, REQ-46, REQ-47, INV-1, INV-4, INV-6, INV-7

**Problem:** The label shows only name and year, and an author only if the list names one. A user cannot see who made a model, which version runs, or from where it was loaded.

**Approach:** Each model supplies its author and version: a built-in one in `model.json`, an external one in its message `ready`. The label shows both and the address that the app itself knows. Without author or version, the build fails or the message of REQ-03 appears.

## Boundaries & Constraints

**Always:**
- INV-1: no foreign material, in both repositories.
- INV-4: `web/src` names no model except the start model.
- INV-6: static site; no new requests.
- INV-7: author and version are foreign text: shown only as text, never as HTML or as a link. The address comes from the list, never from a message.
- Author "Dimos Maginas" and version "1.0.0" for both built-in models and both examples.
- Build directly, without a subagent; all tests once at the end; one independent review. Ask before each push, in both repositories.

**Never:**
- Changes to the desktop app, its plugins, or the drawing and behaviour of the models.
- A check whether author or version is true.
- The move of the HP-35 (story 9). An upload or an entry in the shipped `models.json`.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-46 | Built-in | HP-35, TI-Datamath; site in a subfolder, with query and hash | author, version, address of the site without query and hash | none |
| REQ-46 | External | own test page; both examples | author, version, address from the list | none |
| REQ-46 | Foreign address | `ready` also contains an address | the address from the list | ignored |
| REQ-47 | External | author or version missing, blank, or no text | message of REQ-03 at once, no frame; other models work | choosing it again tries again |
| REQ-47 | Built-in | author or version missing or blank in `model.json` | build fails and names the model | build error |
| REQ-30 | Size | 360×640, 1920×1080; address of 60 characters; long author and name | whole address readable; calculator whole and not covered | long author and name are cut off with "…", version and year stay |
| REQ-34 | Author in the list | with; without; differs from the author that the model reports | menu as before; the label shows the author of the model | none |

</frozen-after-approval>

## Code Map

- `web/src/model.ts` -- `ModelInfo`, `ModelCode.ready`, `Model.author` (from the list, for the menu)
- `web/src/models.ts` -- `createModels` reads `model.json`; evaluated without a page in unit tests, so no `document` here
- `web/src/messages.ts` -- `readMessage`; `isText` refuses blank text
- `web/src/ExternalModel.svelte` -- `receive()`, `onready`, `onfail`
- `web/src/external-models.ts` -- `readEntry`, `createCode`: `url.href` is the address
- `web/src/App.svelte` -- `show()`, `lastLoad` guards against late answers
- `web/src/Showcase.svelte` -- label, `--plinth-height`; the row of the plinth is fixed today
- `web/licences.ts`, `web/licences.test.ts` -- pattern of a build plugin and its test with a small site
- `web/tests/build-sites.ts` -- lists the files of the copied site; add the new plugin file
- `web/tests/{second-model,hp-35-display}/model.json`, `web/tests/external-model/index.html` -- need author and version
- `web/models/*/look.e2e.ts` -- look for exactly one `div` in the footer: keep it so
- `../calcseum-models/shared/calcseum.js` -- `connect(content, …)` sends the whole content; `docs/guide.md` contains this file and `models/example/*` word for word (`tests/guide.test.ts`)

## Tasks & Acceptance

**Execution (Calcseum):**
- [x] `web/models/*/model.json`, `web/tests/*/model.json` -- add author and version -- REQ-46
- [x] `web/origins.ts` with test, `web/vite.config.ts`, `web/tests/build-sites.ts` -- build plugin that checks each `model.json` -- REQ-47
- [x] `web/src/{model,models,messages,external-models}.ts`, `web/src/{ExternalModel,App}.svelte`, unit tests -- carry author, version, and address to the label; refuse a `ready` without them -- REQ-46, REQ-47
- [x] `web/src/Showcase.svelte` -- three lines, plinth grows with the label -- REQ-30, REQ-46
- [x] `web/tests/{external-model/index.html,external-models.e2e.ts,models.e2e.ts}` -- rows of the matrix -- all
- [x] `README.md`, `BUILD.md` -- what the label shows; the two parts of `model.json` -- REQ-25

**Execution (`../calcseum-models`):**
- [x] `shared/calcseum.js`, `models/example/example.js`, `models/php-example/php-example.js` -- send author and version -- REQ-46
- [x] `docs/guide.md`, `CONTRIBUTING.md`, `README.md` -- required parts, table of messages, hint for the missing model, new version with each change -- REQ-38
- [x] `tests/showcase.e2e.ts` -- label of both examples and of the guide -- REQ-46

**Acceptance Criteria:**
- REQ-38: The guide shall name author and version as required parts of `ready`.
- REQ-25: The README.md of Calcseum shall say what the label shows.
- All earlier tests of both repositories shall pass.

## Implementation Notes

- Built directly, without a subagent, as the user asked.
- The label is compact enough that its three lines fit on the lowest plinth of 76 pixels. So the calculator keeps its size; it gets smaller only if the address needs a second line.
- The console gives no reason for a refused `ready`; the guide says that the message then appears at once and not after 10 seconds.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 1, low 1, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A version that is longer than the author is cut off although there is room | medium | patch | `Showcase.svelte` limited it to 50% of a label that is as wide as its texts. The limit now counts from the window; a new test covers it at both sizes. |
| No test for a long author that the model itself reports | low | patch | The old test put the long author only into the list, which the label no longer shows. The test page now reports one, and the test names the texts that are cut off. |

## Design Notes

- **Label:** the year of the device and the author of the web model must not read as one statement, so they stand on different lines:

```text
HP-35  1972
Model by Dimos Maginas  Version 1.0.0
https://emaginasion.com/products/calcseum/
```

- **While an external model loads, or if it fails,** the label shows name, year, and address; author and version follow with `ready`.
- **Messages:** `ready` gets `author` and `version`, both not empty texts. The protocol stays at `calcseum: 1`, because no model of another author exists. `update` does not change author or version. `ready` without them fails at once and not after 10 seconds.
- **Plinth:** its row becomes at least as high as today and grows with the label; the calculator gets the rest.
- **Order:** push Calcseum first, because the tests of `calcseum-models` need it. Upload `calcseum-models` first, as the story says.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass
- C# tests -- not needed, unless one reads a changed document

**Manual checks:**
- Pictures of the label at 360×640 and 1920×1080, built-in and external.
- By the user, after the upload: label of the HP-35 and of an example on a computer and on a phone.
