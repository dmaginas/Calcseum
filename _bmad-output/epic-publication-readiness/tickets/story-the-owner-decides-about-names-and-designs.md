---
id: 1
type: story
title: "The owner decides about names and designs"
parent: epic-publication-readiness
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-23]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/forge-calculator-models/forge-calculator-models.md]
after: []
refined: true
hitl: true
risk: high
---

# The owner decides about names and designs

## Description

A report lists what registers and other sources say about the names, logos, and cases of the four models and about the name Calcseum. The owner decides each finding, and the app, the package, and the README follow. The owner also makes the searches that a register does not allow to a program.

## Requirements

- **REQ-01 — Manufacturers searched:** The report shall list the trademarks and designs found for the name, the logo, the other marks, and the case of each model, with source and date.
- **REQ-02 — Own name searched:** The report shall list the trademarks, products, and domains found for "Calcseum" and names that sound or look alike, with source and date.
- **REQ-03 — Rating:** The report shall rate each finding as low, medium, or high risk by the criteria at its beginning, and give the reason.
- **REQ-04 — Gaps named:** IF a register cannot be searched, THEN the report shall name it as not checked.
- **REQ-05 — Lawyer named:** IF a finding stays at medium or high risk, THEN the report shall recommend that a lawyer checks it.
- **REQ-06 — Decisions:** The owner shall decide for each finding whether the name, the label, or the drawing stays or changes.
- **REQ-07 — Decisions applied:** The app, the package, the README, `CLAUDE.md`, and the forged idea shall follow these decisions.
- **REQ-08 — No logo:** The drawings, the icon, and the package shall contain no logo of a manufacturer.
- **REQ-09 — Independence shown:** The package shall state, like the README, that Calcseum is not connected with the manufacturers and that their names belong to them.
- **REQ-23 — Name in copies:** The README shall say whether a changed copy may use the name "Calcseum" and the icon.

## What is searched

| Object | Where Calcseum uses it |
| --- | --- |
| HP, Hewlett-Packard, HP-35 | menu, `--model`, plugin folder, README, code; the drawing shows only "35" |
| Texas Instruments, TI, Datamath, TI-2500 | menu (`TI-Datamath`), `--model`, plugin folder, README, code; the drawing shows only "II" |
| Casio, MG-880, Digital Invader | menu, `--model`, plugin folder, README, code; the drawing shows "MG-880" |
| Sharp, EL-531TH, ADVANCED D.A.L. | menu, `--model`, plugin folder, README, code; the drawing shows "EL-531TH" and nothing for D.A.L. |
| Cases and key arrangements of the four models | drawings |
| Calcseum; also Calceum, Calcuseum, Kalkseum, Calculseum, Calc Museum | app, package, icon texts, drawings, repository |

| Source | For |
| --- | --- |
| DPMAregister, EUIPO eSearch plus or TMview, WIPO Global Brand Database, USPTO | trademarks |
| DPMAregister, DesignView, USPTO design patents | designs |
| Web search, GitHub, nuget.org, app stores, domains `.com`, `.de`, `.app`, `.org` | products and names in use |
| Published trademark rules of the four manufacturers | what they allow and forbid |

## Rating

| Risk | Name or mark | Case or drawing |
| --- | --- | --- |
| Low | No entry found, or the entry has ended, or it covers unrelated goods; or the use only says which real device is meant | No design found, or its protection has ended |
| Medium | A similar entry for software or calculators; or a manufacturer forbids this kind of use in its rules | Protection is possible but unclear, for example for a model still sold |
| High | The same or nearly the same name is in force for software or calculators and Calcseum uses it as its own | A design in force shows this case |

## Invariants & Boundaries

- Binding invariants: `INV-1` (private until declared), `INV-2` (no legal assessment inside), `INV-3` (neutral app)
- Must not change: the behaviour of the models, their files such as the high score, and the plugin interface, unless the name Calcseum changes.
- Not part: a new drawing of a model; the decision for one becomes a story of its own.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01, REQ-02 | Each object of the first table with each fitting source of the second one | A finding, "nothing found", or "not checked", with address, search words, and date | Review of the report against both tables |
| REQ-03, REQ-05 | Each finding | A rating that follows the table; medium and high name the lawyer | Review |
| REQ-04 | A register that refuses a program | The owner searches with the given words, or it is listed as not checked | Person; review |
| REQ-06 | Each finding | A dated decision of the owner | Person |
| REQ-07 | A decision that changes a name or label | The new text everywhere it is used; the old one nowhere outside of finished epics | Automated test; search of the repository |
| REQ-07 | A changed model name | The app still starts with the model shown last, or else with the HP-35, without an error | Automated test |
| REQ-08 | The four drawings, the icon, and the files of the package | No logo of a manufacturer | Person looks at each drawing; review |
| REQ-09 | The unpacked zip file | A text with the statement of the README; the package script stops if it is missing | Package script |
| REQ-23 | README, section License | One clear sentence for the name and one for the icon | Review |
| INV-2 | `git status` and all commits of the story | The report is ignored and in no commit; no rating in any file or message | Search of the commits |

Verify: The owner opens the report, finds a source, a rating, and their decision for each finding, and sees in the unpacked app the names as decided and no logo.

## References

- parent — _bmad-output/epic-publication-readiness/epic-publication-readiness.md, section Requirements
- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Weak points
- trademark search — https://www.dpma.de/en/ip-search/search-for-ip-rights/search-for-trade-marks

## Notes

- Order: the report first, then the decisions of the owner, then the changes. The build stops for the decisions.
- Decision: 2026-12-23, The report is `private/names-and-designs.md`, written in German, because only the owner reads it. `.gitignore` gets `/private/` before the report is written. The folder is only on the computer of the owner and is not saved by Git.
- Decision: 2026-12-23, The decisions are listed without ratings in the Notes of this epic.
- Check beyond the criteria, because the risk is high: a second, independent search repeats each finding rated medium or high and each "nothing found" for "Calcseum".
- The report is a search and no legal advice.
