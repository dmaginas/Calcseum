---
id: 8
type: story
title: "Users calculate on external models in the browser"
parent: epic-web-version
covers: [REQ-25, REQ-32, REQ-33, REQ-34, REQ-35, REQ-36, REQ-37, REQ-38, REQ-39, REQ-41, REQ-42, REQ-45]
invariants: [INV-1, INV-3, INV-4, INV-6, INV-7]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: [2]
refined: true
hitl: true
risk: high
---

# Users calculate on external models in the browser

## Description

The web app shows models that come from another server, in a sandboxed frame inside the showcase. The owner enters them in `models.json`. The repository `calcseum-models` gets its build, a guide, conditions for pull requests, and two examples. A person sets up the subdomain and checks the result on a computer and on a phone.

## Requirements

- **REQ-32 — List of external models:** WHEN the site is opened, the web app shall read the external models from the file `models.json` beside the built site.
- **REQ-32 — No new build:** WHEN the owner changes `models.json` on the server, the next visit shall offer the changed list.
- **REQ-33 — List missing:** IF `models.json` is missing or unreadable, THEN the web app shall offer the built-in models without a message.
- **REQ-33 — Invalid entry:** IF an entry is invalid, has no HTTPS address, or points to the own origin, THEN the web app shall leave out only this entry.
- **REQ-33 — Name taken:** IF an entry has the name of another model, THEN the web app shall leave out this entry.
- **REQ-34 — Author named:** WHERE an entry names an author, the menu and the label shall show this author.
- **REQ-35 — Notice before loading:** WHEN the user first chooses a model on a server of another operator, the web app shall name this server and ask for agreement.
- **REQ-35 — Nothing loaded:** WHILE the user has not agreed, the web app shall send no request to this server.
- **REQ-35 — Refused:** IF the user refuses, THEN the web app shall show the model shown before.
- **REQ-45 — No notice for the owner's server:** WHEN the user chooses a model on the server of the owner, the web app shall load it without a notice.
- **REQ-36 — Size:** The web app shall scale an external model by the same rules as a built-in model.
- **REQ-36 — Keyboard:** WHEN the user presses a computer key, the external model shall receive it, whether the page or the frame has the focus.
- **REQ-36 — Held keys:** WHEN the menu opens or the window loses the focus, the external model shall release its held keys.
- **REQ-36 — Line about the engine:** WHEN the menu opens, the web app shall show the line that the external model supplies.
- **REQ-36 — Menu entries:** WHERE an external model supplies menu entries, the menu shall show them and report the choice to the model.
- **REQ-37 — No answer:** IF an external model does not report within 10 seconds that it is ready, THEN the web app shall show the message of REQ-03.
- **REQ-41 — Upload of the models:** The build of `calcseum-models` shall create a folder that works after a plain copy to a server of another origin.
- **REQ-38 — Guide for authors:** The guide shall describe each message, the demands on the server, the rules for the admission, and a complete example.
- **REQ-39 — PHP example:** The PHP example shall calculate with the four basic operations, with its engine on the server.
- **REQ-39 — Late answers:** WHILE the server answers late, the PHP example shall lose no key press and keep their order.
- **REQ-42 — Contributions:** `CONTRIBUTING.md` in `calcseum-models` shall state the conditions for a pull request.
- **REQ-25 — Documents:** README.md, BUILD.md, and CONTRIBUTING.md of Calcseum shall describe external models and link to `calcseum-models`.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-3` (Engine without UI), `INV-4` (Neutral app), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the desktop app, and the look and behaviour of the two web models.
- Not in this story: the move of the HP-35 (story 9), and the menu entries for ROM file and mute themselves (stories 3 and 5).
- Not part: pull requests in the repository Calcseum; they stay turned off.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-32 | An entry added to and removed from `models.json` of the built site | The model appears and disappears without a new build | Automated test on the built site |
| REQ-33 | No file; no JSON; an entry without a name, with HTTP, with the own origin, with a name that is taken | Only the faulty entries are missing; no message | Automated test |
| REQ-34 | An entry with and one without an author | The author in menu and label; nothing | Automated test |
| REQ-35 | A model of another operator chosen; refused; chosen again; agreed; reloaded | No request before the agreement; after it no second notice | Automated test with the network log |
| REQ-45 | A model on the server of the owner | It appears without a notice | Automated test |
| REQ-36 | Windows of 360 × 640 and 1920 × 1080 | Whole calculator, right proportions, not above its start height | Automated test in a browser |
| REQ-36 | `12 + 3 =` by mouse, touch, and keyboard, with the focus in the page and in the frame | `15`; each key counts once | Automated test in a browser |
| REQ-36 | A key held while the menu opens, and while the window loses the focus | It goes up | Automated test |
| REQ-36 | An example with a menu entry | The entry is shown, and the model reacts to its choice | Automated test |
| REQ-37 | Server stopped; a page that never reports | The message after at most 10 seconds; the other models work | Automated test |
| REQ-37 | The user chooses another model during the wait | No late message | Automated test |
| INV-7 | Code in the frame reads the page and the storage of Calcseum | The browser refuses it | Automated test in a browser |
| INV-7 | A message from another origin or another window | The web app ignores it | Automated test |
| REQ-39 | Each answer delayed by 200 ms, `12 + 3 =` typed quickly | `15` | Automated test |
| REQ-38 | The files of the guide in an empty folder | The example runs in the showcase | Automated test that reads the files from the guide |
| REQ-41 | The built folder on a second local server | Both ways of calculating work | Automated test |
| REQ-41 | The built folder on `calcseum-models.emaginasion.com` | The example appears in the showcase of the real site | By a person |
| REQ-42, REQ-25 | The documents | Conditions, links, and steps are there | Review |

Verify: On a computer and on a phone, the example on the subdomain appears after an entry in `models.json` alone, and calculates.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- guide for the desktop app, as a pattern — docs/plugin-guide.md
- repository for models — https://github.com/dmaginas/calcseum-models

## Notes

- Risk: high, because code of others runs beside the site, and all later models depend on the messages. Extra check: the independent review looks at the isolation separately.
- Step for a person: create the subdomain `calcseum-models.emaginasion.com` with a certificate. The main site demands HTTPS for all subdomains (`includeSubDomains`).
- Found on 2026-12-26: emaginasion.com sends `X-Frame-Options: SAMEORIGIN`. The subdomain must not inherit it, or the frame stays empty. It should allow the frame through `Content-Security-Policy: frame-ancestors`.
- Proposal: `sandbox="allow-scripts allow-same-origin"`. The second one keeps the storage for a high score, and is safe only because the frame has another origin.
- All models on the subdomain share one origin, so one can read the storage of another. The review of a pull request has to consider this.
- Proposal: `postMessage` with a version number, and the origin and the window checked on both sides.
- Proposal: an entry has name, year, author, url, width, height, and startHeight. The site has a setting for the origins of the owner.
- Proposal: the conditions for a pull request are the MIT licence, own code and drawing, no logo, no ROM, sourced tests, and tests that pass.
- Proposal: GitHub runs the tests of `calcseum-models` for each pull request.
- Proposal: the PHP example has one endpoint without a session: state and key in, new state and display out. It runs locally with `php -S`; the guide has a section for Laravel.
- The PHP example is a fictional calculator, so it needs no source for the behaviour of a real device.
- Decision: 2026-12-26, 10 seconds is the set time of REQ-37.
- Decision: 2026-12-26, The browser remembers the agreement for each server.
