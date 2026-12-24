---
id: 3
type: story
title: "Only the owner changes the repository"
parent: epic-publication-readiness
covers: [REQ-16, REQ-17, REQ-18, REQ-19, REQ-20, REQ-21, REQ-22]
invariants: [INV-1, INV-2]
context: [_bmad-output/forge-calculator-models/forge-calculator-models.md]
after: [1, 2]
refined: true
hitl: true
risk: high
---

# Only the owner changes the repository

## Description

GitHub takes no pull requests, the documents say why and point to the plugin guide, and the whole history is checked for what must not become public. The owner changes the settings on GitHub, decides each finding, and gets the list of the last steps. The repository stays private.

## Requirements

- **REQ-16 — No pull requests:** The settings of the repository on GitHub shall have pull requests turned off.
- **REQ-17 — One writer:** GitHub shall report the owner as the only person with access, without an open invitation.
- **REQ-17 — No other access:** GitHub shall report no deploy key and no webhook.
- **REQ-17 — No app:** The owner shall confirm on the pages of their account that no app can write to the repository.
- **REQ-18 — Contributions explained:** `CONTRIBUTING.md` shall say that changes of others are refused, that own copies are allowed, and where the plugin guide is.
- **REQ-18 — Errors reported:** `CONTRIBUTING.md` shall say that reports of errors are welcome as issues.
- **REQ-18 — README:** The README shall state the same rule in short and link to `CONTRIBUTING.md`.
- **REQ-19 — All commits:** The check shall read each file version, path, message, author, and committer of all commits on all branches and tags.
- **REQ-19 — Findings listed:** The report shall list each finding with its kind, its commits, its files, and the ways to settle it.
- **REQ-19 — Kinds named:** The report shall say for each kind of REQ-19 how it was searched, also if nothing was found.
- **REQ-21 — Lost commits:** The check shall include each commit that GitHub still serves although no branch contains it.
- **REQ-22 — Decisions:** The owner shall decide for each finding whether it is removed, accepted, or becomes one of the last steps.
- **REQ-22 — Removal proved:** WHEN a finding is removed, a repeated check shall no longer find it.
- **REQ-22 — History kept safe:** IF a decision changes the history, THEN a full backup outside of the working folder shall exist before the change.
- **REQ-20 — Last steps:** The owner shall have an ordered list of the steps that make the repository, the package, and the guide public.
- **REQ-20 — Steps complete:** Each step shall name who does it, how its result is checked, and whether it can be undone.

## Invariants & Boundaries

- Binding invariants: `INV-1` (private until declared), `INV-2` (no legal assessment inside)
- Must not change: the app, the plugins, the package script, and the MIT licence.
- Not part: making the repository public, a release on GitHub, and signing the app; they are only steps in the list.
- Never: a change of the history, or a deletion on GitHub, without a clear yes of the owner to this one step.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-16 | Settings of the repository, read through the interface of GitHub | Pull requests are off, issues are on | Command |
| REQ-17 | Persons, invitations, deploy keys, webhooks | One person, the owner; nothing else | Command |
| REQ-17 | Installed and authorized apps of the account | None can write to this repository | Person |
| REQ-18 | `CONTRIBUTING.md` and README | The rule, the permission for copies, the way for errors, and working links | Review |
| REQ-19 | Report against the kinds of REQ-19 | Each kind has findings or "nothing found", with the way of the search | Review |
| REQ-19 | A made-up secret, a ROM, and a photo in a throwaway repository | The search finds all three, also after they were deleted in a later commit | Test run of the search |
| REQ-21 | List of the pushes that GitHub keeps for the repository | Each commit that was replaced is in the report | Command; review |
| REQ-22 | Each finding | A dated decision of the owner | Person |
| REQ-22 | Each removed finding | The repeated check finds nothing, and all tests pass | Command |
| REQ-20 | The list | Somebody who did not write it finds no missing step | Independent review |
| INV-1 | Settings of the repository | Still private | Command |
| INV-2 | All commits of this story | No finding and no rating | Search of the commits |

Verify: GitHub reports pull requests off and only the owner with access, each finding in the report has a decision, and the owner can read from the list what is left to do before the repository becomes public.

## References

- parent — _bmad-output/epic-publication-readiness/epic-publication-readiness.md, section Requirements
- pull requests — https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/enabling-features-for-your-repository/disabling-pull-requests
- visibility — https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility
- removing data — https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository

## Notes

- Order: the documents and the check first, then one stop for the settings and the decisions of the owner, then the changes, the repeated check, and the list.
- Decision: 2026-12-24, The findings are in `private/history-check.md` and the last steps in `private/last-steps.md`, both in German and outside of Git, because the steps would show the findings.
- Decision: 2026-12-24, The owner turns off pull requests on GitHub, or allows the assistant to do it with this one command. The assistant checks the result.
- Decision: 2026-12-24, The search uses only Git and a script of our own in the working folder for temporary files. Another tool is downloaded only after a yes of the owner.
- Decision: 2026-12-24, The risk is high, because what was public once cannot be taken back.
- GitHub offers rules that protect a branch only for public repositories or with a paid plan (checked on 2026-12-24). If the owner wants them, they are one of the last steps.
- Check beyond the criteria, because the risk is high: a second, independent search of the whole history by somebody who does not know the first report.
