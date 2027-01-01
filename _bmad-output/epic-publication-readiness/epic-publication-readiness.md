---
type: epic
status: done
title: "Calcseum is ready to be public"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: []
after: []
refined: true
risk: high
---

# Calcseum is ready to be public

## Description

Before the repository can become public, three things are settled: the names, logos, and case designs of the manufacturers and the name Calcseum itself; that only the owner changes this repository; and how others write a calculator of their own outside of it. The epic prepares this. It does not make the repository public.

## Outcome

The owner can make the repository public at any time, with each known legal risk decided, and others can write plugins without touching the repository.

## Invariants

- **INV-1 — Private until declared:** The repository shall stay private until the owner makes it public.
- **INV-2 — No legal assessment inside:** The commits of this epic shall contain only decisions, no rating of legal risks and no finding of the history check.
- **INV-3 — Neutral app:** The app shall contain no code for a specific model, except the name of the start model.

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
- **REQ-10 — Plugin interface supplied:** The package shall contain the library `Calcseum.Plugins.dll` with its documentation for the editor, in a folder that the app does not load.
- **REQ-11 — Guide:** The guide shall lead from an empty folder outside of the repository to a calculator that appears in the menu of the packaged app.
- **REQ-12 — Contract explained:** The guide shall describe each member of the interface, the names of files and folders, and the needed versions of .NET and Avalonia.
- **REQ-13 — Example:** The guide shall contain the complete source of a small calculator with a neutral design.
- **REQ-14 — Faults explained:** The guide shall name the faults that make the app skip a plugin, those that end the app, and how the author finds them.
- **REQ-15 — Own responsibility:** The guide shall state that plugins of others live outside of this repository and that their authors answer for names, designs, and ROMs.
- **REQ-16 — No pull requests:** The repository on GitHub shall accept no pull request.
- **REQ-17 — One writer:** The repository on GitHub shall give write access to no person, deploy key, or app except its owner.
- **REQ-18 — Rule explained:** The README and `CONTRIBUTING.md` shall say that changes of others are refused, own copies are allowed, and where the plugin guide is.
- **REQ-19 — History checked:** A check of all commits shall list ROMs, photos, manuals, secrets, personal data, and files of others without a clear licence.
- **REQ-20 — Last steps:** The owner shall have an ordered list of the steps that make the repository, the package, and the guide public.
- **REQ-21 — Lost commits:** The check of REQ-19 shall include commits that GitHub still serves although no branch contains them.
- **REQ-22 — Findings settled:** The owner shall decide for each finding of the check whether it is removed, accepted, or becomes one of the last steps.
- **REQ-23 — Name in copies:** The README shall say whether a changed copy may use the name "Calcseum" and the icon.
- **REQ-24 — Libraries left out:** The guide shall name the libraries that the app supplies and a plugin must not bring.
- **REQ-25 — Guide as PDF:** The package shall contain the guide also as a PDF file made from its Markdown source.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | The names and designs are searched, decided, and the decisions are applied | REQ-01 to REQ-09, REQ-23 | INV-1, INV-2, INV-3 | none |
| **S2** | An author writes a calculator outside of the repository, with the package and the guide only | REQ-10 to REQ-15, REQ-24, REQ-25 | INV-1, INV-3 | none |
| **S3** | The repository takes no changes of others and is checked for the day it becomes public | REQ-16 to REQ-22 | INV-1, INV-2 | none |

## Done when

- The owner has decided each finding of the report, and the package shows the decisions.
- A calculator built in an empty folder, with only the guide and the package, appears in the menu and calculates.
- GitHub reports that pull requests are off and that the owner is the only one with write access.
- The owner has decided each finding of the history check, and the list of the last steps is complete.
- The repository is still private, and all tests pass.

## Boundaries

- Non-goal: making the repository public; the owner decides the day later.
- Non-goal: legal advice, the check by a lawyer, and the registration of a trademark.
- Non-goal: another licence than MIT; own copies stay allowed.
- Non-goal: a package on nuget.org, a template for `dotnet new`, and a directory of plugins of others.
- Non-goal: isolating plugins of others; they run with the rights of the app.
- Non-goal: new members of the plugin interface.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, sections Locked and Weak points
- pull requests — https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/enabling-features-for-your-repository/disabling-pull-requests

## Notes

- Decision: 2026-12-23, "Nobody except the owner changes the source code" means this repository. The MIT licence stays, so own copies may be changed.
- Decision: 2026-12-23, The assistant searches registers and sources, the owner decides. A lawyer is recommended for risks that stay open, but is no condition for closing the epic.
- Decision: 2026-12-23, Authors of plugins get the interface as a library in the package of the app, not from nuget.org.
- Decision: 2026-12-23, The epic ends with the preparation; the repository stays private.
- Decision: 2026-12-23, Story 2 comes after story 1, because a changed name would also change the interface, and both change the package script and the README.
- Decision: 2026-12-23, The report with the ratings and the findings of the history check lie in a folder that Git ignores, because the history becomes public with the repository. Story 1 creates it. It is not `artifacts`, which the package script empties.
- Decision: 2026-12-23, Older texts that mention open legal questions stay as they are, unless the history check says otherwise.
- Decision: 2026-12-23, The app stays as it is when it skips a plugin; only the guide helps the author. A message in the app would be a story of its own.
- Decision: 2026-12-23, Issues on GitHub stay open for reports of errors.
- Decision: 2026-12-23, The search covers Germany, the EU, and the USA (DPMA, EUIPO, WIPO, USPTO).
- Decision: 2026-12-23, The guide is in English and in the repository, like the other documents.
- Decision: 2026-12-23, If a decision asks for a new drawing of a model, it becomes a story of its own.
- Decision: 2026-12-24, The name Calcseum stays.
- Decision: 2026-12-24, The names of the models stay: `HP-35`, `TI-Datamath`, `Casio MG-880`, and `Sharp EL-531TH`.
- Decision: 2026-12-24, The drawings of all four models stay, with their labels.
- Decision: 2026-12-24, A changed copy must not use the name Calcseum as its own or the icon. It may say that it is based on Calcseum. An unchanged copy may keep both.
- Decision: 2026-12-24, The owner does not search in the registers that refuse a program.
- Decision: 2026-12-24, The guide is also made as a PDF file. The Markdown file stays the only source.
- Decision: 2026-12-24, The owner turned off pull requests on GitHub, and found the apps with access to the account in order.
- Decision: 2026-12-24, The history of Git stays as it is. The owner has decided each point of the check.
- Decision: 2027-01-01, The epic is marked as closed; all of its stories have been done and version 1.0.0 has been out since 2026-12-24.
