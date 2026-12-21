# Branch reconciliation audit

**Audit date:** 2026-12-21 UTC  
**Audited development head:** `ca60772d714b63d50f0e613dfabbe31612aa57db`  
**Canonical policy:** exactly `development` and `master`.  
**Scope:** read-only branch/PR/CI comparison. No branch, PR, release, or package state was changed.

## Live inventory

GitHub reports **16 branches**: the two canonical branches plus **14 extras**. The Sith Policy workflow correctly reports non-compliance and blocks publication gates.

| Branch | Ahead | Behind | PR / durable tracking | Latest PR-head workflow evidence |
|---|---:|---:|---|---|
| `codex/capsule-clinic-intent-smoke` | 1 | 624 | Draft [#53](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/53) | Browser slice + build succeeded |
| `codex/experiences-branch-reconciliation-2026-11-12` | 5 | 624 | Draft [#58](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/58) | Build succeeded |
| `feature/blackjack-rules-kernel` | 59 | 536 | Draft [#70](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/70) | No PR workflow run returned for current head |
| `feature/ciai-v1-provenance-producer` | 3 | 624 | Draft [#57](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/57) | Build succeeded |
| `feature/diegetic-painter-studio` | 1 | 405 | [#75](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/75); no open PR | No PR workflow evidence; unique Painter Studio contract |
| `feature/epersteins-island` | 5 | 555 | [#93](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/93); no open PR | No PR workflow evidence; unique fictional concept + prototype |
| `feature/experience-microbundle-identity-map` | 16 | 555 | Draft [#54](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/54) | Build succeeded |
| `feature/experience-repository-binding-plan` | 29 | 555 | Draft [#67](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/67), stacked on #54 | Build succeeded |
| `feature/galactic-war-perception-and-perspective` | 85 | 624 | Draft [#56](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/56) | Build failed |
| `feature/holiday-sudoku-observatory` | 7 | 292 | Draft [#78](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/78) | Build + visitor-site verification succeeded |
| `feature/seasonal-logic-puzzles` | 2 | 533 | [#71](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/71); no open PR | No PR workflow evidence; unique seasonal catalogue/docs |
| `feature/warlords-first-playable` | 103 | 555 | Draft [#63](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/63) | No PR workflow run returned for current head |
| `work/bunnies-constructorbots-experience-definitions` | 13 | 68 | Draft [#83](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/83) | Build + visitor-site verification succeeded |
| `work/experience-repository-binding` | 18 | 555 | Draft [#66](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/66), stacked on #54 | Build failed |

All eleven associated PRs are open drafts. A successful build is evidence for that exact head only; it is not merge authorization. Missing workflow evidence is not a pass.

## Unique work and integration observations

- **Capsule Clinic (#53):** one workflow-only smoke-test change. Keep its draft PR until the semantic-intent proof is explicitly accepted or superseded.
- **Branch reconciliation (#58):** publication-gate workflow changes plus an earlier audit. This audit refreshes the living document on `development`, but does not make the PR redundant; review the workflow diff before disposition.
- **Blackjack (#70):** rules, round, wager book, casino-ledger adapter, tests and workflow; 59 unique commits. Keep for domain review; current head has no observed PR workflow run.
- **CiAi provenance (#57):** one workflow change to Minesweeper candidate validation; draft PR remains open.
- **Painter Studio:** one unique `experiences/VisualArts/PAINTER_STUDIO.md` contract. Its outcome is preserved in issue #75 and MyVR #41.
- **Eperstein's Island:** five commits / four changed files, including the fictional evidence-literacy contract and The Closed Ledger browser prototype. Its outcome is preserved in issue #93. The prototype is explicitly fictional; no real-world allegations or sensitive-source ingestion are authorized by that issue.
- **Experience identity/binding stack (#54/#66/#67):** these branches overlap and are deliberately stacked. #54 is the portable identity/plan foundation; #66 and #67 are alternative repository-local binding implementations. Do not integrate both as independent public APIs. #67 currently has successful exact-head build evidence; #66 currently fails its build. Review the public surface and dependency boundaries before choosing one path.
- **Galactic War (#56):** 85 unique commits / 23 changed files spanning worldbuilding, perception, first-contact and station-media prototype; latest observed PR build failed. Preserve through the draft PR and repair/review rather than force-merging.
- **Holiday Sudoku (#78):** seven commits / four changed files including Observatory presentation changes; build and visitor-site verification succeeded on the inspected head. This is distinct from the seasonal catalogue branch.
- **Seasonal Logic Puzzles:** two unique files, the Logic Puzzles README and `seasonal-skins.json`; tracked by issue #71.
- **Warlords (#63):** 103 unique commits / 32 changed files, including rules/runtime, seed vector, console/web samples and tests. No PR workflow run was returned for its current head; review before integration.
- **Bunnies/ConstructorBots definitions (#83):** 13 commits / seven changed files, with only 68 commits behind development; build and visitor-site verification succeeded. This is a comparatively near branch but remains an open draft PR.
- **Experience repository binding (#66):** 18 commits / 11 changed files; build failed on its inspected head. It is stacked on #54 and overlaps #67.

## Preservation and deletion readiness

The three branches without an open PR have durable tracking homes now:

- `feature/diegetic-painter-studio` → issue #75.
- `feature/epersteins-island` → issue #93.
- `feature/seasonal-logic-puzzles` → issue #71.

**READY FOR OWNER DELETION: none.** Open draft PRs remain on eleven branches. The three branches without open PRs still contain unique work, now preserved in issues but not yet explicitly adopted or discarded. Tracking an idea in an issue is not, by itself, proof that deleting its source branch is safe.

The owner may decide to close/discard or adopt work after reviewing each PR/issue. This audit does not merge, close, delete, force-push, or change `master`.

## Sith Policy evidence

The latest Sith Policy run for the audited development head failed as expected because the remote inventory contains 16 branches rather than exactly `master` + `development`:
https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/50708310730

The check ran on `development`, so it did not publish or mutate the default-branch badge. Publication must remain fail-closed until the owner performs branch cleanup and a fresh inventory verifies exactly two branches.

## Safety and final state

- `master` and `development` remain intact.
- No branch was deleted, renamed, force-pushed, or merged.
- No PR was closed or merged.
- No package was published.
- The Observatory Pages deployment for the audited development line succeeded; it does not imply Sith compliance.
- The required final two-branch inventory can only be verified after owner cleanup.

**Evidence:** GitHub branch inventory and per-branch compare snapshots against `development`; open PR inventory and exact-head pull-request workflow runs; retrieved 2026-12-21 UTC.
