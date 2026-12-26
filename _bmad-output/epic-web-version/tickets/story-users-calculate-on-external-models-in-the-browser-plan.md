---
title: 'Users calculate on external models in the browser'
type: feature
ticket: '8'
created: '2026-12-26'
status: built
baseline_revision: '995c8109651a633ffecd993cf9b727e93eee8082'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-calculate-on-external-models-in-the-browser.md', '_bmad-output/epic-web-version/epic-web-version.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-25, REQ-32, REQ-33, REQ-34, REQ-35, REQ-36, REQ-37, REQ-38, REQ-39, REQ-41, REQ-42, REQ-45, INV-1, INV-3, INV-4, INV-6, INV-7

**Problem:** The web app shows only models that its own build contains. Models from `calcseum-models` or from the server of another author cannot appear, and `calcseum-models` is empty.

**Approach:** The web app reads `models.json` and shows an external model in a sandboxed frame, with which it exchanges a few versioned messages. `calcseum-models` gets its build, a guide, `CONTRIBUTING.md`, and two examples, tested in the real showcase.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, scan, photo, manual, logo, or foreign emulator code, in both repositories.
- INV-3: the engine of each example is free of page and global state.
- INV-4: `web/src` names no model except the start model.
- INV-6: static site; content from another server only for a model of the list.
- INV-7: frame with `sandbox="allow-scripts allow-same-origin"` and never of the own origin; the app accepts a message only from the window of this frame and its origin.
- Decision (user, 2026-12-26): HTTP is allowed only for `localhost` and `127.0.0.1`, and only while Calcseum itself runs there. Else only HTTPS.
- Decision (user, 2026-12-26): `web/public/models.json` is the list, and the build ships it. It starts without models and names `https://calcseum-models.emaginasion.com` as server of the owner. A change on the server still works at once.
- Ask before each push, in both repositories. Calcseum is pushed first, because the tests of `calcseum-models` need it.

**Never:**
- Changes to the desktop app, or to the look and behaviour of the two web models.
- The move of the HP-35 and Svelte in `calcseum-models` (story 9), ROM file (story 3), mute (story 5).
- Creation of the subdomain, an upload, a change of the visibility of a repository.
- A new library in the site of Calcseum.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-32 | List | entry added to, then removed from `models.json` of the built site | model appears, then disappears, at the next visit | none |
| REQ-33 | No list | 404; no JSON; wrong form; no answer in 5 s | built-in models | no message |
| REQ-33 | Faulty entry | name, year, address, or measure missing or wrong; HTTP; own origin; name taken, also in other case | only this entry is missing; of two equal names the first stays | no message |
| REQ-34 | Author | with; without | `by <author>` in menu and label; nothing | none |
| REQ-35 | Other operator | chosen; refused by button or Escape; chosen again; agreed; reloaded | notice names the server, the model before keeps its numbers; no request before the agreement; no second notice for this server | storage refused: valid until the reload |
| REQ-35 | Start | last model without an agreement for its server | the start model, no notice | none |
| REQ-45 | Server of the owner | chosen | no notice | none |
| REQ-36 | Size | 360×640; 1920×1080 | whole, right proportions, at most its start height | none |
| REQ-36 | Input | `12 + 3 =` by mouse, touch, keyboard; focus in page and in frame | `15`, each key once | none |
| REQ-36 | Held key | menu opens; window or frame loses the focus | goes up | none |
| REQ-36 | Menu | line and entries supplied; entry chosen; changed later | shown; reported to the model; new state shown | faulty parts are left out |
| REQ-37 | No answer | server stopped; page never reports | empty showcase, after 10 s the message of REQ-03 | other models work; choosing it again tries again |
| REQ-37 | Other choice while waiting | another model chosen | it stays, no late message | none |
| INV-7 | Foreign code | frame reads page or storage of Calcseum, or navigates the page | refused by the browser | none |
| INV-7 | Foreign message | other origin; other window; wrong version or form | ignored | none |
| REQ-39 | Slow server | each answer 200 ms late, `12 + 3 =` typed quickly | `15` | none |
| REQ-39 | Lost answer | one request fails | keys stay in order, sent again after 1 s; `15` | display marks the wait |
| REQ-39 | Forged request | wrong state or key to the PHP file | status 400 | none |
| REQ-38 | Guide | its files in an empty folder | the example calculates in the showcase | none |
| REQ-41 | Built folder | plain copy on a second origin | both examples calculate | none |

</frozen-after-approval>

## Code Map

- `web/src/App.svelte` -- `show()` counts the loads, `{#key code}` removes the view; computer keys, `releaseHeldKeys`, `engineLine`; stores the last model at the choice
- `web/src/model.ts` -- `Model`, `ModelCode`, `CalculatorView`; extend so that the app treats both kinds alike
- `web/src/models.ts` -- `createModels`, `chooseStartModel(sorted, ...names)`
- `web/src/{Menu,Showcase}.svelte`, `web/src/last-model.ts` -- entries, label, message, pattern for storage that throws
- `web/src/main.ts` -- mounts the app; the list has to be there first
- `web/tests/{server,build-sites}.ts`, `web/tests/second-model/`, `web/tests/{app,models}.e2e.ts` -- patterns; `server.ts` listens on one port and does not know `.json`
- `docs/plugin-guide.md`, `tests/Calcseum.App.Tests/{GuideExample,GuideTests}.cs` -- pattern of a guide whose files are tested
- `README.md` (paragraphs at the end are read by scripts: keep), `BUILD.md`, `CONTRIBUTING.md`
- `../calcseum-models` -- clone, base 135bb20, only `LICENSE` and `README.md`; branch `main`
- PHP 8.5 is at `~/.config/herd/bin/php85/php.exe`, not in the PATH. The real site answers also as `www.emaginasion.com`, without a redirect, and sends `X-Frame-Options: SAMEORIGIN`

## Tasks & Acceptance

**Execution (Calcseum):**
- [x] `web/src/external-models.ts` with tests, `web/public/models.json`, `web/src/main.ts` -- read and check the list -- REQ-32, REQ-33
- [x] `web/src/{messages.ts,ExternalModel.svelte,model.ts,App.svelte,Showcase.svelte}` -- frame, messages, waiting, 10 seconds -- REQ-36, REQ-37, INV-7
- [x] `web/src/{Menu,Showcase}.svelte` -- author, entries of the model -- REQ-34, REQ-36
- [x] `web/src/{Notice.svelte,agreements.ts}`, `web/src/App.svelte` -- notice, remembered servers -- REQ-35, REQ-45
- [x] `web/tests/` -- external test page that lists its messages, second port, all rows of the matrix except REQ-38, REQ-39, REQ-41 -- all
- [x] `README.md`, `BUILD.md`, `CONTRIBUTING.md` -- external models, `models.json`, link -- REQ-25

**Execution (`../calcseum-models`):**
- [x] `package.json`, `vite.config.ts`, `tsconfig.json`, `.gitignore`, `server/.htaccess` -- one page for each folder of `models`, PHP files and licence copied, output `dist` -- REQ-41
- [x] `shared/calcseum.js` -- the side of the model for all messages -- REQ-36
- [x] `models/example/` -- plain HTML and JavaScript, one menu entry (decimal comma) -- REQ-38
- [x] `models/php-example/` -- page and `engine.php` -- REQ-39
- [x] `tests/` -- engines, guide equals files, both examples in the showcase of `../Calcseum` -- REQ-38, REQ-39, REQ-41
- [x] `docs/guide.md`, `CONTRIBUTING.md`, `README.md` -- messages, server, admission, local trial, Laravel -- REQ-38, REQ-42
- [x] `.github/workflows/test.yml` -- tests for each pull request, read-only rights, no secrets -- REQ-42

**Acceptance Criteria:**
- REQ-38: The guide shall describe each message, the demands on the server, and the rules for the admission.
- REQ-42: `CONTRIBUTING.md` shall demand the MIT licence, own code and drawing, no logo, no ROM, sourced tests, and passing tests.
- REQ-25: The three documents of Calcseum shall describe external models and link to `calcseum-models`.
- INV-7: The guide shall say that all models on the subdomain share one storage.
- All earlier tests of the web version shall pass.

## Implementation Notes

- `load()` of an external model gives a `ModelCode` with a promise `ready`; the app keeps the frame hidden until then. A built-in model has none.
- `main.ts` has no top-level `await`: it would split the site into one file more, and an earlier test counts them.
- When the window loses the focus, the app looks a moment later whether the focus went into the frame, because Firefox names the frame only after `blur`. Then it sends no `release`: the click itself would be released too.
- When the menu opens, the app takes the focus away from the frame, so that the model gets no keys meanwhile.
- The label shows the author in the line of the year, because the plinth is only 76 pixels high in a small window.
- A key that the PHP server refuses with status 400 is not sent again: the page shows `Error` and starts anew.
- The guide is tried with `http-server`, `npm run dev`, and Chromium. The Laravel section and `.htaccess` on a real Apache are not tried.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 1, low 3, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A model that begins to listen after `load` misses the only `start` and fails after 10 s | medium | patch | `ExternalModel.svelte` sent `start` only at `load`; models of other authors can load their engine first. The app now repeats it every half second until `ready`. |
| Key-up events reach the external model while the menu or the notice is open | low | patch | `App.svelte` checked only `keydown`. No harm, but foreign code saw keys that were not meant for it. |
| The guide says that the display has at most 8 decimals, but an entry can have 9 | low | patch | `press()` limits only the 10 digits. The guide now speaks of results. |
| Isolation: the guide does not say that the check of the origin depends on `frame-ancestors`, nor that models can reach cookies of the main domain | low | patch | True; INV-7 itself is met. Two sentences in the guide, one in `CONTRIBUTING.md`. |

## Design Notes

- **List:** `{ "ownServers": ["https://…"], "models": [{ "name", "year", "author"?, "url", "width", "height", "startHeight" }] }`. It is read past the cache, before the start model is chosen, so that an external last model starts directly.
- **Messages:** `postMessage` with `{ calcseum: 1, type, … }`. Unknown types are ignored, so later stories can add some.

| Direction | `type` | Content |
|---|---|---|
| App to model | `start` | after each `load` of the frame; the model takes the origin of the app from it |
| App to model | `keydown`, `keyup` | `key`, `code`, `repeat`, `shiftKey`, `ctrlKey`, `altKey`, `metaKey` |
| App to model | `release` | all held keys go up |
| App to model | `choose` | `id` of the menu entry |
| Model to app | `ready` | answer to `start`; `engineLine`, `menu: [{ id, text, checked? }]` |
| Model to app | `update` | the same content, changed |

- **Both sides check:** the app compares window and origin with the entry; the model accepts only `window.parent`, and after `start` only its origin. Who may embed a model is decided by `frame-ancestors` in `.htaccess`: both hosts of the site; `X-Frame-Options` is unset.
- **Focus in the frame:** the browser gives the keys to the frame directly, so `shared/calcseum.js` listens to its own window too and releases at its `blur`. A key never arrives twice.
- **Default of forwarded keys:** the app cannot know which keys the model uses. It prevents the default of characters, Enter, Backspace, and Delete without Ctrl, Alt, or Meta; otherwise `/` opens the search of Firefox.
- **Waiting:** the frame has to be in the page to load, so it is there but hidden, without the shadow of the calculator.
- **Notice:** a modal `<dialog>` over the running model: "`<name>` comes from another server: `<host>`. If you load it, this server sees your IP address. Calcseum remembers your choice for this server." with `Load` and `Cancel`. The last model is stored only after the agreement.
- **PHP example:** no session. The page sends its state and all waiting keys in one request and waits for the answer before the next one. The server only calculates, so a repeated request is harmless.
- **Tests across the repositories:** Calcseum tests with its own test page. `calcseum-models` builds the web app of the neighbour folder `../Calcseum` (other place: `CALCSEUM`); GitHub checks both out. `PHP` names another PHP program.
- **For story 3:** a choice in the menu is no user action inside of the frame, so a model cannot open a file dialog then. The app has to open it and pass the content on with a further message.

## Verification

**Commands:**
- `npm test` in `web` -- expected: all pass
- `npm test` in `../calcseum-models` -- expected: all pass, with PHP
- `dotnet test Calcseum.slnx` -- expected: all pass, once before the commit

**Manual checks:**
- Pictures of an example, the notice, and the menu at 360×640 and 1920×1080.
- By the user: subdomain with certificate, `dist` copied there, entry in `models.json` of the real site; the example calculates on a computer and on a phone.
