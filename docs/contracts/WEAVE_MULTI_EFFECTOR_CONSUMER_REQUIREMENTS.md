# Multi-effector phase handoff — consumer requirements

**Status:** proposal for cross-repository agreement; not an implemented API or schema.  
**Consumer:** Elemental Weaving Academy (src/ElementalWeaving).  
**Procedure authority:** TheSingularityWorkshop.Gestures.  
**Observation authority:** TheSingularityWorkshop.MyVR.

## Why this seam exists

The Academy already evaluates a recipe phase that may require both hands. Its current WeaveObservation is a single normalized sample containing left and right contacts at one timestamp. This is sufficient for deterministic domain fixtures, but it does not prove that two independently sampled effectors were accepted together inside a bounded synchronization window.

Gestures currently exposes deterministic spatial acceptance for one semantic effector at a time. Do not treat two successful single-effector results as an atomic two-hand phase. The reusable procedure layer must own synchronization and phase acceptance; Experiences must not reimplement that evaluator.

## Proposed aggregate result

Gestures should expose a versioned, immutable phase-evaluation result with these semantics (names are illustrative until the provider agrees):

- **Procedure identity:** stable procedure ID and version.
- **Phase identity:** stable phase ID and ordered phase/sequence identity.
- **Evaluation identity:** deterministic result/sequence identity suitable for replay and correlation.
- **Time basis:** monotonic nanoseconds, plus the phase's declared synchronization window.
- **Coordinate basis:** one named frame after host normalization; incompatible frames are rejected, not silently mixed.
- **Effector results:** one result per required semantic effector, keyed by stable effector role/ID. Each preserves its observation timestamp, target/affordance status, tracking/confidence status, and reason.
- **Aggregate outcome:** accepted, rejected, interrupted, unavailable, or indeterminate. Accepted means every required effector passed and the provider's synchronization rule passed.
- **Failure semantics:** missing, stale, out-of-order, lost-tracking, low-confidence, frame-mismatched, expired, and out-of-window inputs must have deterministic outcomes. An interrupted result must not be confused with an ordinary target miss.
- **Replay evidence:** the result must be reproducible from the versioned procedure, policy, and captured observations.

The provider owns the exact schema, synchronization algorithm, tolerance semantics, and generic phase graph. Experiences should consume the agreed result; it must not mint a competing Gestures schema.

## Academy consumer mapping

For an Academy recipe phase, Experiences maps its declared left/right hand roles and required elemental contacts to the provider's generic effector roles. The aggregate result is accepted only for the matching recipe phase. It then becomes evidence supplied to WeaveSession; the session remains authoritative for:

- recipe phase order and elemental identity;
- hold/rhythm interpretation and recipe-bounded power;
- thread and sphere contribution state;
- Experience-owned strain, recovery, burnout and interruption;
- spell completion and asset-bound casting cue events.

Gestures must not know Fire, Water, Air, Earth, Spirit, Soul, spell recipes, alignment, strain, or campus policy. In particular, the Academy's canonical alignment term is **Soul**, never Darkness.

## Ownership and integration sequence

1. MyVR continues to normalize device observations, source identity, monotonic timestamps, coordinate frames, confidence and tracking loss. It may deliver independent effector observations; it does not decide spell success.
2. Gestures defines and tests the generic atomic multi-effector phase result and deterministic replay contract.
3. CiAi's exact-commit dependency-policy gate must authorize any consumer reference before Experiences adds a Gestures project/package dependency. Until then, keep this boundary represented by fixtures/documentation only.
4. Experiences adds a narrow adapter from the agreed provider result to its recipe-owned phase evaluator, with tests for matching phase, both effectors accepted, out-of-window rejection, missing effector, tracking loss, stale/out-of-order data, interruption and replay.
5. MyVR's Android/OpenXR host must separately prove live acquisition and delivery. Portable contract tests are not Quest hardware evidence.

## Evidence boundary

The current C# Academy evaluator is deterministic and consumes normalized per-hand contacts plus an already-computed affordance acceptance flag. The current Gestures spatial evaluator accepts one effector at a time. The current MyVR portable observation core normalizes spatial samples, but the Android host has not proven live controller/hand acquisition. The browser Academy page is a teaching simulation and does not execute the C# evaluator.

This proposal does not claim an atomic Gestures phase evaluator, a live adapter, a Quest runtime, a spell runtime, or a package dependency.