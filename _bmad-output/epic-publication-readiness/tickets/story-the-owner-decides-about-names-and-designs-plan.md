---
title: 'The owner decides about names and designs'
type: chore
ticket: '1'
created: '2026-12-23'
status: built
baseline_revision: '07f531577952d432442ab12c8b513e6a0231a1e7'
route: 'full'
route_source: 'auto'
risk: 'high'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-publication-readiness/tickets/story-the-owner-decides-about-names-and-designs.md', '_bmad-output/forge-calculator-models/forge-calculator-models.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-23, INV-1, INV-2, INV-3

**Problem:** Nobody has checked the names, logos, and cases of the four manufacturers or the name Calcseum, so the repository cannot become public. The package does not say that Calcseum is independent, and nothing says whether a changed copy may use the name and the icon.

**Approach:** Write a report outside of Git from registers and other sources, let the owner decide each finding, and then apply the decisions to the app, the package, and the documents.

## Boundaries & Constraints

**Always:**
- INV-1: the repository stays private.
- INV-2: ratings and findings are only in `private/names-and-designs.md` (German). This plan with its notes and review log, the commit messages, and all other files contain only decisions.
- INV-3: the app contains no code for a specific model, except the name of the start model.
- `/private/` is in `.gitignore` before the report is written.
- The objects, sources, and rating criteria are the three tables of the story. Each finding has an address, search words, a date, a rating, and a reason; each pair of object and fitting source ends as a finding, "nothing found", or "not checked".
- Requests to outside services contain only the search words of the story, never the name, the e-mail address, or the repository of the owner. Domains are looked up at the registries (RDAP or DNS), not at a seller of domains.
- A second, independent search repeats each finding rated medium or high and each "nothing found" for "Calcseum".
- The build stops twice for the owner: for searches that a register refuses to a program, and for the decisions, including the one for the name and the icon in changed copies.

**Never:**
- Getting around a captcha or a block of a register; a decision in the place of the owner; legal advice.
- A new drawing of a model (a story of its own), a change of the plugin interface or of the behaviour of the models, unless the name Calcseum changes.
- The plugin guide and the interface in the package (story 2); `CONTRIBUTING.md`, settings on GitHub, and the history check (story 3).
- Changes in finished epics and in `docs/vision`.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01, REQ-02 | Search | Object and fitting source | Finding or "nothing found", with address, words, date | See REQ-04 |
| REQ-04 | Register refuses a program | Captcha, block, no answer | The owner searches with given words | Otherwise "not checked", with the reason |
| REQ-03, REQ-05 | Medium or high | Rated finding | Reason, and advice to ask a lawyer | - |
| REQ-07 | Changed model name | `last-model.txt` holds the old name | The app starts with the HP-35 | No error message |
| REQ-09 | Package | `scripts/package.ps1` | The zip file holds `NOTICE.txt` with the statement of the README | The script stops if the statement or the file is missing |
| INV-2 | Commit | `git status`, `git log -p` of the story | No path in `private/`, no rating | Not committed |

</frozen-after-approval>

## Code Map

- `.gitignore` -- block for each topic with a comment; `/roms/` is the pattern to follow.
- `README.md`, section License -- its last paragraph is the statement "Calcseum is an independent project ..."; the only source for the text in the package.
- `scripts/package.ps1` -- fills `$package`, checks the content after `Compress-Archive`, and stops with `throw`. Add the notice before the zip file, the check to the block that reads `$archive`.
- `src/Calcseum.*.Plugin/*Model.cs` -- `Name`: `HP-35`, `TI-Datamath`, `Casio MG-880`, `Sharp EL-531TH`; used by the menu and `--model`.
- `src/Calcseum.*.Plugin/*.csproj` -- `PluginFolder`.
- `src/Calcseum.App/StartWindow.cs:12` -- `FirstModel`, the only model name in the app.
- Drawn marks: `src/Calcseum.CasioMg880.Plugin/CaseDrawing.cs:66-71`, `src/Calcseum.SharpEl531th.Plugin/FrontLabels.cs:24-28`, `src/Calcseum.Datamath.Plugin/LineLabel.cs:52`, `src/Calcseum.Hp35.Plugin/CaseDrawing.cs`.
- `tests/Calcseum.App.Tests/StartTests.cs:180` -- `WithoutArgumentTheLastModelAppears` already covers a stored name that no longer exists.
- `CLAUDE.md` section Legal, `_bmad-output/forge-calculator-models/forge-calculator-models.md` section Weak points -- both call the names, logos, and designs open.

## Tasks & Acceptance

**Execution:**
- [x] `.gitignore` -- add `/private/` -- the report must never be in a commit
- [x] `private/names-and-designs.md` -- criteria first, then findings for each manufacturer and for Calcseum, then what was not checked -- REQ-01 to REQ-05
- [x] `private/names-and-designs.md` -- independent second search, differences settled -- high risk
- [x] Stop: the owner makes the refused searches and decides each finding; enter each decision with its date -- REQ-04, REQ-06
- [x] `_bmad-output/epic-publication-readiness/epic-publication-readiness.md` -- decisions without ratings in Notes -- the record that Git keeps
- [x] `scripts/package.ps1` -- write `NOTICE.txt` from the README and check it in the zip file -- REQ-09
- [x] `README.md` -- one sentence for the name and one for the icon in changed copies -- REQ-23
- [x] `CLAUDE.md`, `forge-calculator-models.md` -- replace the open point with the decisions -- REQ-07
- [x] Models, projects, tests, `README.md` -- only where a decision changes a name or label; tests first -- REQ-07

**Acceptance Criteria:**
- REQ-06: WHEN the story ends, each finding in the report shall have a dated decision of the owner.
- REQ-07: WHERE a decision changes a name or label, the old one shall appear nowhere outside of finished epics and `docs/vision`.
- REQ-08: The four drawings, the icon, and the package shall show no logo of a manufacturer, checked by the owner on pictures of the running app.
- REQ-23: The README shall say in its section License whether a changed copy may use the name and the icon.

## Implementation Notes

- Decision of the owner, 2026-12-23: the owner does not make the searches in the registers that refuse a program (DPMAregister, WIPO Global Brand Database). The report lists them as "not checked" with the reason, and the first stop for the owner is dropped.
- Resumed on 2026-12-23. `private/names-and-designs.md` holds an interim report; treat its findings as unverified. Its section 6 lists the open pairs.
- Before any further search in TMview or DesignView, read their terms of use. If the terms forbid programs, do not search there again, and name this in the report. If the terms cannot be read, say so in the report and do not search there again either.
- The second search is made by someone who has not seen the ratings and results of the first one, only the objects, sources, and criteria.
- Decision of the owner, 2026-12-24: the remaining search and the second search are limited to the topics that the report names. Every other open pair is listed there as "not checked", with this decision as the reason.
- Decision of the owner, 2026-12-24: the name Calcseum stays.
- Decisions of the owner, 2026-12-24: the names of the four models and all four drawings stay; a changed copy must not use the name Calcseum as its own or the icon. No name or label changes, so no model, project, or test changes.
- The README excepts the name and the icon from the MIT licence, because the licence alone would allow both in a changed copy.
- The package script checks the statement of the README before it builds, and compares `NOTICE.txt` in the zip file with it. The same goes for the paragraph about the name and the icon.
- Decision of the owner, 2026-12-24: an unchanged copy may keep the name and the icon.
- Check of the owner, 2026-12-24 (REQ-08): no logo of a manufacturer on the four drawings and the icon.
- An implementer works up to the stop for the decisions of the owner, returns there, and does not enter or assume a decision. The tasks after the stop follow once the owner has decided.

## Plan Change Log

- 2026-12-24, by the owner: the frozen block asks for a second search of more findings and for a stop for searches of the owner. The owner limited the second search to the topics that the report names and dropped the stop. The report lists what was not repeated or not checked.

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| A plan note said more about the findings than a decision (INV-2) | medium | patch | The note is neutral now; the file was never in a commit |
| No record of the check of the owner for logos (REQ-08) | medium | patch | The owner checked on 2026-12-24 and saw no logo; recorded in the notes |
| The zip file did not say that the licence excepts the name and the icon | medium | patch | `NOTICE.txt` holds that paragraph too; the script stops if it is missing in the README |
| "An unchanged copy may keep both" is not a decision of the owner | medium | patch | Asked the owner, who agreed; recorded in the notes and in the epic |
| The report lists products of others without a rating (REQ-03, REQ-06) | low | patch | Added to the report as a finding with a rating and a decision |
| The second search is smaller than the frozen block asks for | false | rejected | The owner limited it; now recorded in the Plan Change Log |

## Design Notes

The package script reads the statement from the README, so the text exists once. `NOTICE.txt` lies beside `Calcseum.exe`, where a user sees it, and not among the licences.

The size of the last task depends on the decisions. If the name Calcseum changes, the plan returns to the owner before the change, because it touches every project.

## Verification

**Commands:**
- `git check-ignore private/names-and-designs.md` -- expected: prints the path
- `dotnet test Calcseum.slnx` -- expected: all tests pass; without a ROM file, those for the original program are skipped
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: a zip file with `NOTICE.txt`; with the statement removed from the README, the script stops
- `git log -p <baseline>..HEAD` -- expected: nothing from the report

**Manual checks:**
- Compare the report with both tables of the story: no pair of object and fitting source is missing.
- The owner looks at each drawing and the icon.
