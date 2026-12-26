---
id: 10
type: story
title: "Users see where a model comes from"
parent: epic-web-version
covers: [REQ-25, REQ-30, REQ-34, REQ-38, REQ-46, REQ-47]
invariants: [INV-1, INV-4, INV-6, INV-7]
context: [_bmad-output/epic-web-version/epic-web-version.md]
after: [8]
refined: true
hitl: true
risk: low
---

# Users see where a model comes from

## Description

The label in the showcase names the author, the version, and the address of the model that is shown. Each model has to supply its author and its version; without them it does not appear. A person uploads both sites and looks at the label on a computer and on a phone.

## Requirements

- **REQ-46 — Supplied by the model:** Each model, built-in or external, shall supply the name of its author and its version.
- **REQ-46 — Author and version on the label:** WHEN a model is shown, the label shall show the author and the version that this model supplies.
- **REQ-46 — Address of an external model:** WHEN an external model is shown, the label shall show the address from which the web app loaded it.
- **REQ-46 — Address of a built-in model:** WHEN a built-in model is shown, the label shall show the address of the site.
- **REQ-46 — Real address:** The web app shall take the address from its own list and not from the external model.
- **REQ-47 — Missing for an external model:** IF an external model reports without an author or without a version, THEN the web app shall show the message of REQ-03.
- **REQ-47 — Missing for a built-in model:** IF a built-in model has no author or no version, THEN the build shall fail.
- **REQ-30 — Whole address:** The label shall show the whole address in windows from 360 × 640 CSS pixels, on several lines if needed.
- **REQ-30 — No overlap:** The label shall not cover the calculator.
- **REQ-34 — Menu:** WHERE the list names an author, the menu shall show this author, as before.
- **REQ-38 — Guide:** The guide shall describe the author and the version as required parts of the message with which a model reports.
- **REQ-25 — Documents:** The README.md of Calcseum shall say what the label shows.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-4` (Neutral app), `INV-6` (Static site), `INV-7` (Isolated foreign code)
- Must not change: the desktop app and its plugins, and the drawing and behaviour of the models.
- Accepted: in a small window the label gets higher, so the calculator gets smaller there.
- Not in this story: a check whether the author or the version is true.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-46 | HP-35 and TI-Datamath | Author, version, and address of the site on the label | Automated test in a browser |
| REQ-46 | Both examples of `calcseum-models` | Author, version, and the address from the list | Automated test in a browser |
| REQ-46 | A model that also sends an address of its own | The address from the list | Automated test |
| REQ-47 | A model without an author; without a version; with an empty text | The message; the other models work | Automated test |
| REQ-47 | A built-in model without a version | The build fails and names the model | Automated test |
| REQ-30 | 360 × 640 and 1920 × 1080, with an address of 60 characters | The whole address is readable; the calculator is whole and not covered | Automated test in a browser |
| REQ-34 | An entry with an author | The author in the menu | Existing test |
| REQ-38, REQ-25 | The documents | Both parts are described | Review |

Verify: On the real site, the label of the HP-35 and of an example names author, version, and address, on a computer and on a phone.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- messages and list — https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md, sections on the messages and the entry in the list

## Notes

- Risk: low, because only the label and one message change, and no model of another author exists yet.
- Decision: 2026-12-26, All three facts stand on the label, also on a phone, although the calculator gets smaller there.
- Decision: 2026-12-26, Author and version are required; a model without them is not shown.
- Decision: 2026-12-26, This concerns the web version only; the plugins of the desktop app stay as they are.
- Decision: 2026-12-26, The author of the four models and of both examples is "Dimos Maginas".
- Decision: 2026-12-26, All of them start with version 1.0.0.
- This story comes before story 9, so that the HP-35 moves with these facts already in place.
- Order of the upload: first `calcseum-models`, then the site. The present site ignores the new parts, but the new site refuses a model without them.
