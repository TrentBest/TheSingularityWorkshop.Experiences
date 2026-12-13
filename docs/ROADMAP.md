# Experience Vertical Slice Roadmap

The roadmap is ordered around a working path rather than repository completeness.

## Phase 0 — Theory

- [x] Establish Experience repository.
- [x] Define manifestation model.
- [x] Define WebApp to AnyApp relationship.
- [x] Define initial security boundary.
- [x] Define VR as another manifestation.
- [x] Define creator-owned compute requirements and capability negotiation.
- [ ] Review theory against existing WebApp, AnyApp, FSM_COS, and MicroBundleRepository implementations.
- [x] Define an atomic ontology test corpus using Elements, Digital Logic, and Software Design Patterns.

## Elemental Weaving Academy — first portable domain slice

- [x] Define six aspect identities: Fire, Water, Air, Earth, Spirit and Soul; each cast presents four common aspects and exactly one alignment aspect.
- [x] Define materially composed emblem grammars and distinct quiet/sustained/peak/spatial acoustic identities.
- [x] Define recipe-authorized casting audio cue events with normalized intensity, sequence metadata, asset identity and shared-world audibility.
- [x] Author six original mono PCM SFX assets with a stable manifest; validate WAV headers and package the assets with the domain project.
- [x] Generate exactly five rune placements on a regular pentagon with a deterministic seed; Spirit is fixed at the upper vertex and Soul at the lower vertex.
- [x] Require both semantic hand triggers for casting admission.
- [x] Keep alignment-required, reinforcing and reductive policies distinct and require an opaque SURPS rule reference for non-neutral interactions.
- [x] Add C# domain tests and browser-layout golden-vector tests.
- [x] Add a clearly labelled simulated Academy lesson exhibit to the Observatory.
- [ ] Bind spell/alignment eligibility and consequences to canonical SURPS rules.
- [ ] Adapt Gestures spatial acceptance to Experience spell recipes without duplicating the gesture evaluator.
- [ ] Integrate MyVR device observations through its supported host contract; keep Quest hardware evidence separate.
- [x] Define versioned recipe records with ordered one-hand/two-hand phases, sustained holds, alternating presses and explicit strain policy.
- [x] Evaluate accepted hand/aspect connections deterministically, including switching, arm-to-elbow/elbow-to-sphere thread progress and sphere accumulation.
- [x] Interrupt on lost tracking, invalid/mismatched frames, stale/out-of-order observations, premature trigger release and cancellation.
- [x] Evaluate recipe-supplied strain/recovery thresholds and terminal burnout; keep fixture values out of global defaults.
- [x] Emit asset-bound casting audio events only when a recipe phase completes; verify sequence, intensity and shared-world audibility.
- [x] Implement reusable C# observer-perception policy for caster, magic-user and non-magic-user observers; preserve universal casting audibility and completed-manifestation visibility.
- [x] Implement campus-vs-field instructional affordance policy without changing spell identity or evaluation.
- [ ] Add skill/difficulty acceptance envelopes through the Gestures contract without duplicating spatial recognition.
- [ ] Render the evaluated thread/sphere contribution model through Renderer/Visualize.
- [ ] Coordinate the academy's canonical school, faculty, campus and lesson continuity with StoryBuilder.

## Phase 1 — Independent artifacts

- [x] Create independent Forge MicroBundle project.
- [x] Create independent Moniker MicroBundle project.
- [x] Ensure they do not depend on AnyApp source projects.
- [x] Build deterministic assembly artifacts.
- [x] Calculate immutable content hashes.
- [x] Add controlled Azure publication tooling for immutable MicroBundle artifacts.
- [ ] Execute the first Azure publication against the Workshop storage account.
- [ ] Publish the Moniker Experience artifact and bootstrap identity alongside its MicroBundle.

## Story Forge — StoryBuilder-owned capability

Story Forge's implementation and tests have moved to [StoryBuilder](https://github.com/TrentBest/StoryBuilder). Experiences retains only a migration pointer at `src/StoryForge/README.md`; it must not maintain a second story-domain engine or treat historical Story Forge milestones as active Experiences work.

- [x] Establish the ownership boundary: StoryBuilder owns story records, temporal semantics, provenance, publication coverage, and temporal queries.
- [x] Move the implementation and tests to StoryBuilder.
- [x] Retain a migration pointer in Experiences and remove the former local implementation/tests.
- [ ] Continue Story Forge implementation and validation in [StoryBuilder's development branch](https://github.com/TrentBest/StoryBuilder/tree/development/src/StoryBuilder.StoryForge).
- [ ] Keep Experiences integration limited to stable Experience/MicroBundle contracts; do not add a StoryBuilder dependency.

See the [Story Forge ownership and migration record](https://github.com/TrentBest/StoryBuilder/blob/development/docs/STORY_FORGE_OWNERSHIP_AND_MIGRATION.md) and [Story Forge vision](https://github.com/TrentBest/StoryBuilder/blob/development/docs/STORY_FORGE_VISION.md).

## Castle Siege — first physics-backed game Experience

Castle Siege is being authored as a preforge construct under [`experiences/CastleSiege/`](../experiences/CastleSiege/README.md). The design contract is linked from that home and expanded in [Castle Siege Experience](../experiences/CastleSiege/design/EXPERIENCE.md). The `src/CastleSiege` project is only an entry-surface/integration artifact at this stage—not the Experience's source of truth. This is not a new physics engine or a competing host: Physics supplies verified outcomes; WebPage/WebApp owns the scene manifestation and controls.

- [x] Establish cross-repository ownership, staged physics gates, equal-kit build rules, alternating-turn rules, and truthful capability labels.
- [x] Reserve a stable Experience/bundle identity and define the initial semantic entry-surface contract.
- [x] Define the Castle Siege v1 manifest/artifact contract, canonical serializer, capability requirements, JSON Schema, and example (`docs/CASTLE_SIEGE_MANIFEST.md`).
- [x] Add an independently buildable Castle Siege MicroBundle using the current GUI Core contract.
- [x] Add an entry surface that clearly distinguishes the current scene-only shell from working simulation.
- [x] Define and contract-test a JSON adapter for the Physics v1 trajectory run-record shape without duplicating the solver.
- [ ] Source-integrate the adapter with an actual Physics experiment result; the current adapter tests use a contract fixture.
- [ ] Deliver the first single-player slice: one siege engine, one target region, real trajectory samples, and a hit/miss/indeterminate result.
- [ ] Add impact diagnostics and a bounded, testable target response before presenting damage as computed.
- [ ] Define canonical build-piece identities, placement/connection validation, and immutable locked-build snapshots.
- [ ] Implement local equal-kit build phase and alternating attacks with canonical command/event history.
- [ ] Add structural failure/debris only when supported by Physics contracts.
- [ ] Add online match authority, reconnect behavior, and anti-duplicate command handling only after deterministic local matches work.

## Phase 2 — Immutable Experience manifests

The host-neutral manifest v1 and pure metadata resolver are implemented in `src/Contracts`. The checked-in JSON Schema and example are the wire-contract references. Canonical JSON is deterministic within this implementation; it is not a cross-language signing standard. Resolution verifies declared metadata and dependency closure, not downloaded bytes or executable behavior.

- [x] Define immutable artifact identity using bundle ID, artifact version, and SHA-256.
- [x] Define deterministic canonical serialized representation for manifest v1.
- [x] Define creator-declared semantic capability requirements and contract-version ranges.
- [x] Validate Experience identity, artifact roots, and semantic requirements during strict parsing.
- [x] Resolve declared capability providers and dependency-first immutable artifact metadata closure; fail on missing/ambiguous providers, missing artifacts, or dependency cycles.
- [ ] Remove the need for host-compiled MicroBundle discovery through repository-backed artifact resolution and verified materialization.
- [x] Retrieve repository-backed artifact bytes through the Repository-owned verified-artifact contract and preserve the manifest's exact SHA-256 identity before any executable materialization (`src/RepositoryIntegration`); executable materialization remains a later gate.


## Phase 3 — Capability-driven repository-backed composition

- [ ] Retrieve MicroBundle artifacts from MicroBundleRepository from the WebPage/AnyApp host.
- [ ] Verify artifact identity.
- [ ] Materialize verified assemblies.
- [ ] Bind them to FSM_COS on the composition side.
- [ ] Evaluate Experience requirements against available manifestation capabilities.
- [ ] Keep repository storage semantics independent of FSM_COS.
- [ ] Compose an atomic corpus example from independently published MicroBundles.

## Phase 4 — WebApp to AnyApp

- [ ] Present an explicit Open in AnyApp action in the MVP WebApp.
- [ ] Launch AnyApp through the registered protocol.
- [ ] Resolve the immutable Experience identity.
- [ ] Establish the bridge session.
- [ ] Exchange capabilities and requirements.
- [ ] Publish Experience lifecycle/state.
- [ ] Record explicit connection events.

## Phase 5 — Co-entangled Experience

- [ ] WebApp, AnyApp, and MyVR can share the same Experience identity.
- [ ] Define the first shared state field.
- [ ] Define one browser-originated event.
- [ ] Define one AnyApp-originated result.
- [ ] Demonstrate disconnect/reconnect behavior.
- [ ] Demonstrate creator-defined required vs optional capabilities.
- [ ] Keep the MVP functional when optional manifestations are unavailable.

## Phase 6 — VR pathway

- [ ] Add WebXR capability discovery where appropriate.
- [ ] Demonstrate a user-gesture XR session request.
- [ ] Reuse Experience identity/session concepts.
- [ ] Establish VR to AnyApp communication requirements.
- [ ] Measure latency-sensitive work.
- [ ] Keep frame-critical operations on the VR device.
- [ ] Move suitable heavy/local computation to AnyApp.
- [ ] Demonstrate an Experience that intentionally uses WebApp + MyVR + AnyApp simultaneously.

The first demonstration is complete when one Experience can be opened from the WebApp, run by AnyApp, and visibly remain the same logical Experience across the manifestations.
