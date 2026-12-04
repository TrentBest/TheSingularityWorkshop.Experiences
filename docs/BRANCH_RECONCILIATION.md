# Branch reconciliation audit

**Audit date:** 2026-12-04 UTC  
**Canonical policy:** exactly `development` and `master`.  
**Scope:** read-only inventory and comparison against `development`. No branch, PR, or release state was changed.

## Live inventory

GitHub reports **14 branches**: the two canonical branches plus 12 additional branches. Sith Policy correctly reports non-compliance and blocks publication/deployment gates.

| Branch | Ahead of development | Behind development | Open draft PR / disposition |
|---|---:|---:|---|
| `codex/capsule-clinic-intent-smoke` | 1 | 255 | [#53](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/53) — semantic intent smoke workflow |
| `codex/experiences-branch-reconciliation-2026-11-12` | 5 | 255 | [#58](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/58) — publication gate and prior audit |
| `feature/blackjack-rules-kernel` | 49 | 167 | [#70](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/70) — Blackjack rules, round, virtual ledger adapter |
| `feature/ciai-v1-provenance-producer` | 3 | 255 | [#57](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/57) — CiAi v1 Minesweeper evidence producer |
| `feature/diegetic-painter-studio` | 1 | 36 | No open PR found; unique change is `experiences/VisualArts/PAINTER_STUDIO.md` |
| `feature/epersteins-island` | 5 | 186 | No open PR found; unique files include the Epersteins Island concept and demo |
| `feature/experience-microbundle-identity-map` | 16 | 186 | [#54](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/54) — portable identity/binding contract |
| `feature/experience-repository-binding-plan` | 28 | 186 | [#67](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/67) — verified local repository binding adapter |
| `feature/galactic-war-perception-and-perspective` | 85 | 255 | [#56](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/56) — Galactic War design and station-media prototype |
| `feature/seasonal-logic-puzzles` | 2 | 164 | No open PR found; unique changes are Logic Puzzles seasonal documentation and skin data |
| `feature/warlords-first-playable` | 98 | 186 | [#63](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/63) — Warlords first playable domain |
| `work/experience-repository-binding` | 18 | 186 | [#66](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/66) — verified Experience closure binding |

## Pull request and CI observations

All nine associated PRs above are open drafts. They are not candidates for automatic closure or deletion. The two repository-binding PRs (#66 and #67) are separate branches and should be reviewed as a stack/overlap before either is retired. PR #54 is the portable contract foundation; #66/#67 are repository-local implementation layers.

The latest push-triggered workflow lookup for each open PR head returned only Sith Policy runs. Those runs failed (one was cancelled) because the live repository inventory violates the two-branch rule. That result is **not** evidence that the feature-specific code or tests pass or fail. Exact-head feature validation remains required before any integration decision.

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

**Evidence:** GitHub branch inventory and per-branch compare snapshots against `development`, retrieved 2026-12-04 UTC; open PR search and PR-head workflow-run lookups performed during this audit.
