# Branch reconciliation audit

**Audit date:** 2026-12-06 UTC  
**Canonical policy:** exactly `development` and `master`.  
**Scope:** read-only live inventory and comparison against `development`. No branch, PR, or release state was changed.

## Live inventory

GitHub reports **15 branches**: the two canonical branches plus 13 additional branches. Sith Policy correctly reports non-compliance and blocks publication/deployment gates.

| Branch | Ahead of development | Behind development | Open draft PR / disposition |
|---|---:|---:|---|
| `codex/capsule-clinic-intent-smoke` | 1 | 384 | [#53](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/53) — semantic intent smoke workflow |
| `codex/experiences-branch-reconciliation-2026-11-12` | 5 | 384 | [#58](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/58) — publication gate and prior audit |
| `feature/blackjack-rules-kernel` | 59 | 296 | [#70](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/70) — Blackjack rules, round, virtual ledger adapter |
| `feature/ciai-v1-provenance-producer` | 3 | 384 | [#57](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/57) — CiAi v1 Minesweeper evidence producer |
| `feature/diegetic-painter-studio` | 1 | 165 | No open PR found; unique change is `experiences/VisualArts/PAINTER_STUDIO.md` |
| `feature/epersteins-island` | 5 | 315 | No open PR found; unique files include the Epersteins Island concept and demo |
| `feature/experience-microbundle-identity-map` | 16 | 315 | [#54](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/54) — portable identity/binding contract |
| `feature/experience-repository-binding-plan` | 29 | 315 | [#67](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/67) — verified local repository binding adapter |
| `feature/galactic-war-perception-and-perspective` | 85 | 384 | [#56](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/56) — Galactic War design and station-media prototype |
| `feature/holiday-sudoku-observatory` | 7 | 52 | [#78](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/78) — featured seasonal Holiday Sudoku exhibit |
| `feature/seasonal-logic-puzzles` | 2 | 293 | No open PR found; unique changes are Logic Puzzles seasonal documentation and skin data |
| `feature/warlords-first-playable` | 103 | 315 | [#63](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/63) — Warlords first playable domain |
| `work/experience-repository-binding` | 18 | 315 | [#66](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/66) — verified Experience closure binding |


## Pull request and CI observations

All ten associated PRs above are open drafts. They are not candidates for automatic closure or deletion. The two repository-binding PRs (#66 and #67) are separate branches and should be reviewed as a stack/overlap before either is retired. PR #54 is the portable contract foundation; #66/#67 are repository-local implementation layers.

CI evidence has since been refined for the repository-binding stack:

- PR #67 (`feature/experience-repository-binding-plan`, head `71c8b12719b1155a0ef5c96738d0b13350139ce2`) has a successful build workflow run. Its `source-integration-tests` job passed, including **Test verified Experience artifact bindings against filesystem repository**, plus the Moniker.Motion.Wave and other source-integration tests. This is positive exact-head evidence for that PR revision, not merge authorization.
- PR #66 (`work/experience-repository-binding`, head `54c4eb55fed31eb7e7a8d339f2e954f50b7642a9`) has a failed build workflow run. Its source-integration build failed because the MicroBundleRepository namespace/types were not available to that PR revision's integration project. The other listed build/test jobs passed. This is a concrete blocker for #66 at that revision, not a general failure of the feature.
- PR #78's latest recorded workflow state is queued in the draft description; fresh exact-head build/test and visitor-site verification remain required. For the other open PR heads, the workflow lookups inspected during this audit did not establish current feature-specific validation; Sith Policy failures/cancellation reflect the branch-count violation and do not validate feature code.

PR #66 and #67 are competing implementations of the same repository-local binding slice and should not both be integrated as independent public APIs. The current evidence favors continuing review on #67, stacked on #54, while preserving the portable identity → repository-local address → platform/FSM_COS slot boundary. #67 still needs review of its public surface and exact dependency-head compatibility. No PR is approved or merged by this audit.

Three branches have no matching open PR in the current open-PR search:
- `feature/diegetic-painter-studio`: one unique documentation change.
- `feature/epersteins-island`: five commits / four changed files, including a demo and concept.
- `feature/seasonal-logic-puzzles`: two commits / two changed files.

Their lack of an open PR does not prove their work is obsolete. Their outcomes should be captured in issues or explicitly dispositioned before the owner deletes them.

## Integration and preservation recommendations

1. Keep all nine open-PR branches intact while their draft PRs receive explicit review and current-head validation.
2. Review PR #54, #66, and #67 together. Preserve the portable identity contract separately from repository-local verification; resolve stacking/overlap before choosing a single integration path.
3. Keep the Warlords, Galactic War, Blackjack, Minesweeper evidence, and Capsule Clinic work discoverable through their existing draft PRs. Do not force-merge work that is 167–255 commits behind current development.
4. Create or update focused tracking issues for Painter Studio, Epersteins Island, and seasonal Logic Puzzles before deciding their fate.
5. Do not treat any extra branch as **READY FOR OWNER DELETION** based on this audit alone. No branch is certified deletion-ready: open PRs remain, and the three unassociated branches still contain unique work needing explicit disposition.

## Safety and final state

- `master` and `development` remain intact.
- No branch was deleted, renamed, force-pushed, or merged.
- No PR was closed or merged.
- No package was published and no Pages deployment was performed.
- The required final two-branch inventory can only be verified after the owner performs the cleanup.

**Evidence:** GitHub branch inventory and per-branch compare snapshots against `development`, retrieved 2026-12-06 UTC; open PR search and available PR-head workflow-run observations performed during this audit.
