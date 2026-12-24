---
title: 'Only the owner changes the repository'
type: chore
ticket: '3'
created: '2026-12-24'
status: built
baseline_revision: '33134569184f4ffc4d1b0ae1cebad4fdf0c51d82'
route: 'full'
route_source: 'auto'
risk: 'high'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-publication-readiness/tickets/story-only-the-owner-changes-the-repository.md', '_bmad-output/forge-calculator-models/forge-calculator-models.md', 'CLAUDE.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-16, REQ-17, REQ-18, REQ-19, REQ-20, REQ-21, REQ-22, INV-1, INV-2

**Problem:** GitHub still takes pull requests, no document says that changes of others are refused, and nobody has checked the whole history for what must not become public.

**Approach:** Write the documents, check the whole history and the lost commits into a report outside of Git, let the owner decide each finding and the settings, then apply the decisions, repeat the check, and write the list of the last steps.

## Boundaries & Constraints

**Always:**
- INV-1: the repository stays private.
- INV-2: findings are only in `private/history-check.md`, the steps only in `private/last-steps.md`, both in German. This plan, its notes and logs, commit messages, and all other files name no finding, not even by a hint.
- The search reads each blob, path, message, author, and committer of all commits on all branches and tags, and of the commits that GitHub still serves although no branch contains them.
- The kinds are: ROMs and firmware, photos, manuals or longer texts from them, secrets, personal data (also paths with a user name), files of others without a clear licence. Each kind gets the way of its search and its findings, or "nothing found".
- The report shows a found secret only in part, never in full.
- A second, independent search by somebody who does not know the first report.
- One stop for the owner: the settings on GitHub and the decision for each finding.
- A full backup outside of the working folder exists before any change of the history.

**Never:**
- A change of the history, a push with force, a deletion or a changed setting on GitHub, without a clear yes of the owner to this one step.
- A download of another search tool without a yes of the owner; sending any content of the repository to an outside service.
- Making the repository public, a release, a signature for the app.
- Changes to the app, the plugins, the package script, or the licence.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-19 | Search works | Throwaway repository with a made-up secret, ROM, and photo, deleted in a later commit | The search finds all three | A miss is a fault of the search |
| REQ-19 | Kind without a finding | - | "Nothing found", with the way of the search | - |
| REQ-21 | Lost commits | List of the pushes on GitHub | Each replaced commit that GitHub still serves is checked | A commit that cannot be read is named as not checked |
| REQ-16, REQ-17 | Settings | Read through the interface of GitHub | Compared with the target in the report | What cannot be read is a question to the owner |
| REQ-22 | Decision "removed" | The repeated check | Finds it no longer; all tests pass | The backup brings the old state back |
| INV-2 | Commit | `git status`, `git log -p` of the story | No finding | Not committed |

</frozen-after-approval>

## Code Map

- `README.md` -- sections "Build and run", "License"; the last paragraph and the one before must stay the last two, because `scripts/package.ps1` takes them by their beginning and the README names them so.
- `docs/plugin-guide.md` -- section "Your responsibility" already says that plugins of others live outside of the repository; link to it.
- `CLAUDE.md`, `AGENTS.md` -- no change needed.
- `private/` -- ignored by Git; `names-and-designs.md` shows the form of a report: short summary, findings with a number, table of decisions with a date.
- `.gitignore`, `skills-lock.json` -- the second names the source of the installed skills.
- GitHub, read with `gh api` on 2026-12-24: private; `has_issues` true; `has_pull_requests` true, a parameter of "Update a repository"; one collaborator, the owner; no invitations, deploy keys, webhooks, pull requests, issues, releases, or forks; Actions on, no workflow; rules for branches are not available for a private repository in this plan. `repos/{owner}/{repo}/activity` lists the pushes with the state before and after.
- Docs of GitHub: when a repository becomes public, stars and watchers are erased, logs of Actions become visible, and anybody can fork it. After a rewritten history, old commits stay reachable by their hash; Support helps only for sensitive data in certain cases.

## Tasks & Acceptance

**Execution:**
- [x] `CONTRIBUTING.md`, `README.md` -- the rule, own copies, reports of errors, link to the plugin guide -- REQ-18
- [x] Working folder for temporary files -- script for the search, tried on a throwaway repository -- REQ-19
- [x] `private/history-check.md` -- the way of the search, findings with the ways to settle them and a recommendation, settings of GitHub -- REQ-16, REQ-17, REQ-19, REQ-21
- [x] `private/history-check.md` -- independent second search, differences settled -- high risk
- [x] `private/last-steps.md` -- first version: steps that do not depend on a decision -- REQ-20
- [x] Stop: the owner decides each finding and the settings; enter each decision with its date -- REQ-16, REQ-17, REQ-22
- [x] Apply the decisions, with a backup first; repeat the check -- REQ-22
- [x] `private/last-steps.md` -- complete, read by somebody who did not write it -- REQ-20
- [x] `_bmad-output/epic-publication-readiness/epic-publication-readiness.md` -- decisions in Notes, in words that name no finding

**Acceptance Criteria:**
- REQ-18: `CONTRIBUTING.md` and the README shall say that changes of others are refused, that own copies are allowed, and where the plugin guide is.
- REQ-20: Each step shall name who does it, how its result is checked, and whether it can be undone.
- REQ-22: WHEN the story ends, each finding shall have a dated decision of the owner.

## Implementation Notes

- The owner approved the story with its assumptions on 2026-12-24 and asked for the build up to the stop. No decision is open at the plan.
- An implementer works up to the stop, returns there, and does not enter or assume a decision.

- The owner turned off pull requests and checked the apps on 2026-12-24, and decided each finding on the same day. No decision changes the history, so no backup was needed.

## Plan Change Log

- 2026-12-24, by the owner: decisions about current files are applied with normal commits, and the history stays. So the diff of this story can show old text that a decision removes. The rule that no commit names a finding counts for all added text.

## Review Triage Log

Pass 1, 2026-12-24: 5 medium, 4 low, 1 false.

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| Two notes in the epic said more than a decision | medium | patch | Both removed |
| Removed lines show old text in the diff | low | patch | Follows from the decision of the owner; recorded in the Plan Change Log |
| One old line in a finished plan was missed | medium | patch | Removed |
| No repeated check yet | medium | patch | Runs after the commit; the result goes into the report |
| No independent reading of the list yet | medium | patch | Done; its results go into the list |
| Order and command of a step in the list | medium | patch | Corrected in the list |
| The note about apps said more than the owner did | low | patch | It now says that the owner found them in order |
| `CONTRIBUTING.md` said that only the package is needed | low | patch | The guide also needs the .NET SDK and nuget.org; the sentence now speaks only about Calcseum |
| Links in `_bmad/LICENSE` lead nowhere | low | patch | The text stays as in the original; the README says where the files are |
| The check of `git log -p` cannot give its result | false | rejected | Same cause as the removed lines; the changed rule covers it |

## Design Notes

The way to settle a finding depends on where it is. Something in the current files can be changed in a normal commit, but stays in the history. Something in the history needs a rewritten history. Something that GitHub serves without a branch needs GitHub, or a new repository that gets only the clean history. The report says for each finding which of these ways works, and what it costs.

## Verification

**Commands:**
- `git check-ignore private/history-check.md private/last-steps.md` -- expected: both paths
- `gh api repos/{owner}/{repo} --jq "{private,has_issues,has_pull_requests}"` -- expected at the end: true, true, false
- `git log -p <baseline>..HEAD` -- expected: no finding
- `dotnet test Calcseum.slnx` -- only after a rewritten history or a change of files outside of the documents

**Manual checks:**
- Compare the report with the kinds: none is missing.
- Each link in `CONTRIBUTING.md` and the README leads to its place.
