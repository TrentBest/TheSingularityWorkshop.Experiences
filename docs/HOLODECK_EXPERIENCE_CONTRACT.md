# FPS Holodeck Experience destination contract

**Status:** partially implemented domain contract. Versioned destination/relationship value contracts, exact-revision relationship resolution, and declared host-capability compatibility checks are implemented and tested. A live destination directory, runtime readiness proof, player runtime, and transition protocol/activation remain unimplemented.
**Owner:** TheSingularityWorkshop.Experiences
**Coordination:** [Experiences #79](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79), [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21), and [StoryBuilder #26](https://github.com/TrentBest/StoryBuilder/issues/26).

## Player-facing north star

The player enters a shared Workshop Holodeck in first person. The construct is visible and spatially legible: a place the player can inhabit and inspect, not a flat list of links. Available Experiences appear as discoverable in-world destinations. The player can approach a destination, inspect what it is and whether it is actually enterable, choose it, experience it, return to the shared construct, and choose another.

The Holodeck is the shared environment and host manifestation. An Experience is the destination content/behavior. The player should not have to understand repository boundaries to move through the Workshop.

## Ownership: stay in the right lane

| Concern | Owner |
|---|---|
| Experience identity, authored meaning, domain behavior, content, manifest, artifact requirements, maturity and evidence | Experiences |
| Shared-world canon, characters, places, events, chronology, narrative continuity and provenance | StoryBuilder |
| First-person camera/input, locomotion, spatial interaction, Holodeck geometry/presentation, door interaction, runtime lifecycle and transitions | AnyApp / MyVR / WebApp host |
| Capability arbitration and MicroBundle composition | FSM_COS |
| Behavior execution | FSM_API |
| Rendering, visualization and semantic GUI presentation | Renderer / Visualize / GUI |
| Immutable artifact storage and retrieval | MicroBundleRepository |
| Exact-SHA validation, CI evidence and governed Pages deployment | CiAi |

Experiences must not grow a second FPS engine, renderer, runtime scheduler, host, artifact store, or StoryBuilder narrative database. It supplies the domain objects and verified destination facts that those owners consume.

## Identity and discovery

The existing ExperienceManifest schema v1 is the identity authority. It supplies:

- non-zero ExperienceId;
- stable ExperienceKey;
- authored Version;
- display Title;
- immutable artifact roots identified by bundle ID, version, and SHA-256;
- semantic capability requirements.

A destination door must resolve to that canonical identity. A display title, URL, repository path, storage address, or host-local slot is not an Experience identity.

The current v1 manifest does **not** describe hosting relationships, spatial placement, transition behavior, or runtime readiness. Do not add those semantics by overloading v1, and do not create a parallel numeric ID registry. A separately versioned destination projection now exists in `src/Contracts/ExperienceDestinationContracts.cs`. It derives identity and immutable artifact roots from manifest v1 without changing the manifest schema. `ExperienceRelationshipResolver` resolves a declaration only for an exact source revision, destination revision, relationship kind, and accepted contract version; it rejects missing, unsupported, self, invalid, and ambiguous edges. `ExperienceHostCompatibilityResolver` checks declared host capabilities against required/optional semantic requirements and deterministically chooses the highest compatible version. These are pure declaration resolvers, not a live directory or proof that host code is operational. `ExperienceDestinationAssessmentResolver` now combines manifest/descriptor agreement, metadata artifact closure resolution, host capability declaration checks, and exact verified-artifact-closure comparison into the first four readiness gates. It intentionally leaves the fifth (`Enterable`) unknown: the host and FSM_COS must still prove composition and activation.

## Discovery is a sequence of proofs

A destination's visibility and enterability are different facts. A host should be able to show a destination with an honest status even when it cannot be entered.

1. **Authored** — a source-owned Experience definition and canonical identity exist.
2. **Artifact-resolvable** — every required immutable artifact can be located by the repository path.
3. **Compatible** — the current host can satisfy the Experience's required semantic capabilities and manifestation requirements.
4. **Verified** — the exact artifact closure has passed the required integrity and compatibility checks.
5. **Enterable** — the host has accepted the explicit transition request and completed composition/activation.

No stage implies a later stage. In particular:

- a README or catalogue entry is not a runnable Experience;
- a valid manifest is not proof that its artifact bytes are available;
- available artifacts are not proof that a host has the required capabilities;
- a successful Pages build is not proof of a playable FPS Experience;
- a visual preview is not proof of domain execution.

Unavailable, incompatible, stale, or unverified destinations may be discoverable with clear labels, but must not be presented as enterable.

## Door inspection and transition

The Experience domain should provide enough stable, host-neutral information for a host to present an inspectable destination:

- canonical Experience identity and version;
- purpose and visitor-facing description;
- current maturity/evidence classification;
- immutable artifact roots;
- required and optional semantic capabilities;
- supported relationship/hosting semantics, once that contract is defined;
- provenance/source references.

The player interaction belongs to the host:

1. The player approaches/selects a door.
2. The host resolves the canonical destination and presents its grounded summary and readiness.
3. The player explicitly chooses Enter.
4. The host submits a transition request referencing the canonical identity and immutable artifact closure.
5. FSM_COS resolves and composes the selected capabilities; the host owns activation and presentation.
6. On rejection, the host preserves the current session and exposes an inspectable reason. It must not partially activate a destination or silently substitute a different version.
7. On successful exit/return, the host restores the shared Holodeck context and refreshes destination readiness before another selection.

The request and admission-decision value objects now exist in `ExperienceDestinationContracts.cs`. Relationship resolution and host capability declaration checks are implemented, but the end-to-end transition protocol is not: the host must still supply real readiness evidence, compose the exact artifact closure through FSM_COS, activate it, preserve the current session on failure, and prove the return path. Domain admission is not runtime entry.

## Shared construct and destination content

The shared Holodeck is not duplicated into every Experience. It is a host-owned environment that can expose Experience destinations. Experiences supplies destination meaning and content contracts; the host supplies the spatial door, scene, player controller, and transition lifecycle.

An environment-bound Experience may own its own world. An embeddable Experience may appear as an activity inside another environment. A connected Experience may be entered as a separate destination. A continuation may import an explicitly versioned handoff. These relationships are distinct; they must not be inferred from a category label.

The same canonical Experience identity must survive browser, desktop, and future VR manifestations. A first-person manifestation changes observation and interaction, not the Experience's underlying rules or identity.

## StoryBuilder coordination

StoryBuilder owns the shared narrative explanation of where the Holodeck belongs in the Workshop, why destinations exist, and how journeys/continuity connect them. Experiences owns the factual description and evidence for each destination. A narrative door label must not invent implementation maturity, and an implementation catalogue must not become a competing source of canon.

Coordinate the five-beat visitor grammar and shared-world continuity through StoryBuilder #21/#26. Use stable destination references and ordinary links until a shared declaration/roster contract is agreed. Do not copy StoryBuilder's narrative roster or author a competing destination-ID scheme here.

## Pages: Observatory versus runtime

The Experiences Pages root is currently the **Observatory**: a public arrival, discovery, preview, and evidence surface. It has a five-beat cinematic threshold, a fixed-stage instrument deck, a searchable catalogue paged in bounded six-destination groups, and a How it works view that explains the five readiness gates. The readiness card is an authored contract explainer, not a live directory status feed or a simulated transition.

It is not yet the FPS Holodeck runtime. It does not currently prove first-person locomotion, a visible 3D construct, in-world doors, live artifact-backed destination discovery, FSM_COS composition from a door selection, or a return-to-Holodeck transition.

The Pages surface may preview the intended Holodeck journey and link to real Experience destinations, but it must label conceptual spatial imagery as conceptual. It must not simulate a door transition and imply that a real runtime accepted it.

## Implementation gates

1. Audit existing manifest v1, Experience composition, authored directory, and room catalogs.
2. Specify relationship/destination semantics without changing manifest v1.
3. Add validation and contract tests for identity, artifact closure, compatibility, staleness, and fail-closed transition outcomes. **Implemented subset:** exact-revision relationship resolution and declared host-capability compatibility are tested; runtime readiness, artifact verification handoff, and host activation remain open.
4. Represent existing Experiences with maturity labels derived from actual evidence.
5. Coordinate the shared-world and visitor narrative with StoryBuilder.
6. Have the host owner implement the FPS construct, player interaction, in-world doors, and transition lifecycle against the agreed contract.
7. Verify the exact artifact, host build, playable first-person behavior, switch-to-second-Experience path, and return path independently.
8. Keep Pages verification, artifact inspection, deployment authorization, and public-route observation as separate gates.

## Non-goals

- A second Experience registry or numeric identity allocator.
- Host-specific camera, movement, rendering, UI, audio, or input code in Experiences.
- A duplicate FSM_COS/FSM_API runtime or custom scheduler.
- A duplicate StoryBuilder narrative database.
- Treating all authored catalogue entries as runnable.
- Adding arbitrary v2/parallel manifest shapes before the v1 contract is mature.
- Publishing packages, releasing, deploying Pages, merging, deleting branches, or changing credentials as an implied consequence of this contract.
