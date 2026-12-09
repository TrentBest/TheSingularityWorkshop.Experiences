# Experience Composition Model

**Status:** architecture model with an implemented host-neutral manifest/metadata resolver, a separate Repository-backed verified-byte adapter, and a first version of host-neutral destination, relationship, readiness, and transition-admission value contracts. These declarations do not implement relationship discovery/resolution, host compatibility negotiation, the host runtime, embedding protocol, connection protocol, continuation-state migration, or activation.

## Executable subset today

The repository has a real, host-neutral contract and deterministic resolver for the first part of this model:

- `src/Contracts/ExperienceManifest.cs` implements manifest schema v1, stable non-zero Experience identity, authored version/title, immutable artifact roots (bundle ID, version, SHA-256), semantic requirements, strict JSON parsing, validation, and deterministic compact serialization.
- `docs/contracts/experience-manifest.schema.json` and `docs/contracts/experience-manifest.example.json` describe and demonstrate that v1 wire contract.
- `src/Contracts/SemanticRequirements.cs` implements semantic contract-version ranges, provider matching, explicit ambiguity failure, immutable artifact dependency-closure traversal, and structured contract diagnostics. `ArtifactIdentity.BundleId` is the historical field name for the canonical hierarchical ontology string—not a numeric ID—and its validation now matches MicroBundleRepository: Unicode Form C, exact ordinal ontology text, no ambiguous/unsafe path segments, a single storage-safe version segment, and a 64-character SHA-256.
- `src/Contracts/ExperienceManifestResolver.cs` combines manifest validation, provider selection, and dependency-first artifact closure resolution. It is deliberately pure: it performs no repository I/O, byte/hash verification, executable loading, host selection, or runtime activation.
- `src/Contracts/ExperienceDestinationContracts.cs` adds a separately versioned v1 destination projection that derives exact identity and artifact roots from `ExperienceManifest` v1; explicit Embedding / Connection / Continuation relationship declarations; ordered readiness evidence gates (authored, artifact-resolvable, host-compatible, artifact-verified, enterable); and host-facing transition request/admission-decision value objects. It does not add fields to manifest v1, create a second registry, or execute transitions.
- `tests/Contracts.Tests/ExperienceDestinationContractsTests.cs` covers manifest identity projection, stale revision/artifact rejection, fail-closed readiness progression, explicit continuation handoff contracts, and transition diagnostics.
- `src/Contracts/ExperienceRelationshipResolver.cs` resolves a declared edge only for an exact source revision, exact destination revision, declared relationship kind, and accepted contract version. Unsupported edges, self-edges, invalid declarations, missing edges, and ambiguous matches fail closed. Its host-compatibility resolver checks required and optional semantic requirements against a host's declared capabilities and deterministically selects the highest compatible version; this is a declaration check, not proof that a host implementation is operational.
- `tests/Contracts.Tests/ExperienceRelationshipResolverTests.cs` covers exact relationship matching, missing/unsupported/self/ambiguous edges, invalid declarations, deterministic host-version selection, optional requirements, and invalid/duplicate inputs.
- `src/Contracts/ExperienceDestinationAssessmentResolver.cs` now evaluates the domain-owned readiness sequence from manifest/descriptor agreement, the existing metadata artifact resolver, declared host capabilities, and an externally supplied verified-artifact closure. It requires an exact set match (no missing, extra, invalid, or duplicate artifact identities) and deliberately leaves `Enterable` as `Unknown`; only the host/FSM_COS lifecycle can prove activation.
- `tests/Contracts.Tests/ExperienceDestinationAssessmentResolverTests.cs` covers successful domain evidence without claiming runtime entry, missing/duplicate verified artifacts, missing host capabilities, and stale destination projections.
- `src/RepositoryIntegration/VerifiedExperienceArtifactClosureResolver.cs` is a separate repository adapter. It consumes the resolved dependency-first closure through MicroBundleRepository's `IMicroBundleIdentityRepository`, resolves each exact ontology/version/SHA-256 revision, retrieves the Repository-owned `MicroBundleArtifact` verified-byte value, checks the exact returned address, and returns the complete verified byte closure in dependency-first order. Experiences does not duplicate Repository's hashing or storage implementation. Repository-local numeric addresses are scoped to the adapter operation and are not exposed in the result.
- `tests/Contracts.Tests/ExperienceManifestTests.cs` and `ExperienceManifestResolverTests.cs` exercise identity validation, canonical serialization, strict parsing, provider selection, missing/ambiguous capability failures, and deterministic artifact closure behavior.

This is a meaningful executable foundation, not the complete Experience domain. Relationship declarations and transition-boundary value objects now exist, but relationship compatibility resolution, instance/session identity, continuation-state serialization/migration, host lifecycle, executable materialization, cache integration, and host/FSM_COS activation remain unimplemented or separately owned. Repository-backed retrieval and SHA-256 verification now exist as a separate adapter, but verified bytes are not loaded or activated. A manifest or successful metadata resolution alone does not prove that an Experience is enterable.

## Portable artifact to host composition handoff (planned)

### Repository-backed byte verification (implemented adapter slice)

The `RepositoryIntegration` project consumes `ExperienceResolution` without changing the portable manifest or pure metadata resolver. It asks Repository for each exact `(ontology, version, SHA-256)` binding, retrieves the corresponding artifact bytes, checks the returned address, recomputes SHA-256, and returns a complete dependency-first set of verified bytes. A missing revision, missing byte object, mismatched address, duplicate identity, aliased repository handle, or digest mismatch fails the entire result with no partial artifact list. The repository-local address map remains private to the adapter call.

This does **not** materialize assemblies, populate an AnyApp/platform cache, assign FSM_COS slots, translate Domain IDs, or activate an Experience. The source-integration test uses the real filesystem Repository adapter from its `development` source checkout; no package publication is involved.

The authored Experience manifest is already shaped for the portable identity boundary:

- `ExperienceManifest.Artifacts` contains root artifact identities as canonical ontology string + exact version + SHA-256. The historical `ArtifactIdentity.BundleId` property is the ontology string; it is never a numeric handle.
- The Experiences metadata resolver can expand those roots through its catalog's portable `ArtifactDescriptor.Dependencies` into a deterministic dependency-first closure. This is metadata resolution, not byte retrieval or runtime composition.
- The host may project each root to Domain's `PortableMicroBundleReference(ontology, version, sha256)`. Request configuration remains separate from artifact identity.

The neighboring development-source integration has a separate, host-owned path:

1. MicroBundleRepository's `RestPortableMicroBundleCatalog.PreloadClosureAsync` accepts digest-pinned portable roots, resolves and verifies repository artifacts, materializes `IPortableMicroBundle` instances, follows their portable dependency declarations, assigns platform-local slots, and returns a `PlatformMicroBundleDomainBindingSet`. This is a source-integration path; it currently requires SHA-256 pins on roots and transitive dependencies.
2. The binding set records the explicit relationship between each platform-local slot and the materialized Domain numeric ID. Repository storage handles remain inside Repository.
3. FSM_COS's current `RuntimeManifest` still carries numeric Domain roots. Its repository-source `Execute` overload accepts the explicit binding set and validates portable dependency projection before activation. It does not yet accept an `ExperienceManifest` directly.
4. A host integration must resolve each Experience root ontology through the returned binding set, build the legacy-compatible numeric root manifest from the corresponding Domain IDs and exact versions, and pass the same binding set to FSM_COS. It must also compare the Experiences metadata closure with the materialized Domain portable closure by exact ontology/version/digest before activation; missing or extra dependencies fail closed.

This handoff is **not implemented in the Experiences library**. Experiences remains host-neutral and does not take a runtime dependency on FSM_COS. The host owns orchestration and activation; Repository owns byte retrieval/integrity and private storage; FSM_COS owns platform-local slots, dependency composition, and the explicit Domain-ID binding. The numeric RuntimeManifest remains a compatibility surface, not the authored portable manifest. No successful Experience manifest parse, repository binding, or metadata closure alone proves composition or playability.



## The central distinction

An Experience is an independently identifiable interactive thing. It is not necessarily a world, a game, a scene, or a window.

A tool is an Experience. An editor is an Experience. A laboratory is an Experience. A board game is an Experience. An RPG world is an Experience. Their differences are not captured by one simplistic hierarchy.

The Workshop must distinguish four concerns:

1. **Identity** — what this Experience is, who owns its semantics, and which version is running.
2. **Behavior** — rules, state transitions, domain operations, and interaction contracts.
3. **Manifestation** — how it is rendered and interacted with (browser, desktop, VR, tabletop surface, diegetic in-world object, etc.).
4. **Context relationship** — whether it can be hosted inside another Experience, runs as its own environment, or connects to another Experience.

A change of scenery must not require rewriting the behavior. A change of renderer must not create a different game. A sequel must not become a hidden mode inside its predecessor.

## A useful vocabulary (provisional)

The phrase **environment-independent Experience** describes an Experience whose interaction and rules do not require one particular world or setting. It can be hosted in many contexts.

The phrase **environment-bound Experience** describes an Experience whose own world, setting, spatial logic, or persistent context is intrinsic to what it is. It may connect to other Experiences, but that does not make it an insertable activity.

These are descriptive terms, not immutable types. An Experience can expose more than one hosting mode. The manifest should declare actual capabilities rather than infer them from a category label.

A shorter creator-facing name for an environment-independent, insertable Experience could be **portable Experience**. Keep this as a candidate term until the product language is settled.

## Three distinct relationships

Do not collapse embedding, connection, and continuation into one generic "composition" feature.

### 1. Embedding: run this Experience inside that context

An embeddable Experience supplies a bounded interaction surface and contract. A host Experience supplies the surrounding context and decides where and how the activity appears.

Examples:

- A domino table appears in a tavern while the party waits for an NPC.
- The same domino game appears on a spacecraft table overlooking a gas giant.
- A dice roller appears in a tabletop RPG character sheet.
- A chessboard appears in a museum exhibit.
- A code editor appears inside a learning laboratory.
- A scientific instrument appears as a workstation in a research station.

The embedded Experience keeps its own identity, rules, state model, version, and tests. The host does not fork or absorb those semantics.

The host may provide:
- scenery and spatial placement;
- lighting, soundscape, and diegetic framing;
- theme tokens, textures, icons, and typography;
- entry/exit affordances;
- local narrative context and rewards;
- host-specific input adapters.

The embedded Experience provides:
- its own interaction contract;
- authoritative rules and state transitions;
- semantic events and results;
- accessibility and input requirements;
- optional presentation assets and theme slots;
- lifecycle and persistence requirements.

A host may decorate or reskin an Experience only through supported theme/presentation contracts. It must not silently change the rules.

### 2. Connection: let these Experiences interact

Connected Experiences remain independently addressable. They exchange explicitly scoped events, references, or state through versioned contracts.

Examples:
- A laboratory sends a measured result to a design editor.
- A character creator hands a character identity to an RPG.
- A museum exhibit links to a deeper simulation.
- A campaign world opens a separate tactical encounter Experience.

Connection does not imply containment. Opening a connected Experience may navigate to it, launch another manifestation, or establish a session link.

### 3. Continuation: move a journey across releases

A continuation edge declares that one Experience can hand a user/session/story forward to another independently versioned Experience.

Examples:
- Experience 1 ends and offers its sequel.
- The sequel imports a character, decisions, inventory, discoveries, or world-state snapshot under an explicit migration contract.
- A later release can accept multiple prior outcomes or provide a deliberate new-game path.

A sequel is not an embedded minigame. It remains its own Experience with its own identity, release cadence, and presentation. Continuity is provided by a versioned handoff, not by pretending the two experiences are one executable.

Continuation must define:
- source and destination Experience identities and compatible versions;
- which state is exported and which state is authoritative;
- schema/version migration;
- consent and user choice (continue, branch, restart, or decline);
- provenance of imported decisions;
- deterministic handling of missing, stale, or incompatible handoff data.

## A relationship graph, not a giant application

The long-term Workshop model is a graph of independent Experiences and explicit relationships.

```mermaid
flowchart LR
  subgraph HostA["Tavern / RPG Experience"]
    T["Tavern context"]
    D["Domino activity"]
    R["Dice activity"]
    T -->|hosts| D
    T -->|hosts| R
  end
  subgraph HostB["Orbital Observatory Experience"]
    O["Observatory context"]
    D2["Domino activity instance"]
    O -->|hosts| D2
  end
  A["Campaign: Chapter I"] -->|continuation handoff| B["Campaign: Chapter II"]
  B -->|continuation handoff| C["Campaign: Chapter III"]
  L["Laboratory Experience"] -->|connects result| E["Engineering Editor"]
```

This graph contains different relationship types. It is not a dependency graph and not a command to load every connected Experience at once.

## Experience families are useful for discovery, not authority

A creator-facing directory can describe common families:

| Family | Examples | Typical relationship |
|---|---|---|
| Games and activities | Dominoes, dice, chess, cards, puzzles | Often portable / embeddable |
| Tools and editors | BIM editor, world builder, code editor, Forge | Often portable, sometimes standalone |
| Instruments and simulations | Physics lab, calculator, oscilloscope, chemistry experiment | Often embeddable or standalone |
| Worlds and adventures | Tavern RPG, space exploration, city, campaign | Usually environment-bound; often connectable |
| Learning and exhibits | Museum exhibit, guided lesson, interactive textbook | Can be portable, connected, or standalone |
| Creative studios | Music studio, story studio, design workbench | Often portable, but may own a substantial workspace |

These are discovery labels, not runtime types. A family must never determine hosting permissions by itself.

## The host contract

An embeddable Experience should eventually publish a host contract describing:

- stable Experience identity and compatible versions;
- supported hosting modes (standalone, embedded, or both);
- minimum viewport/space and responsive behavior;
- input capabilities (pointer, touch, keyboard, controller, gaze, etc.);
- theme slots and customization boundaries;
- lifecycle operations (create, enter, pause, resume, exit, dispose);
- session/state ownership and persistence policy;
- semantic events and result payloads;
- required and optional capabilities;
- security/trust assumptions and resource limits.

The host negotiates capabilities. It does not assume a feature exists because the Experience category suggests it.

## Reskinning without forking

A theme is data plus asset references constrained by an Experience-defined theme contract.

For a domino game, the rules engine should reason about tile identity and pip values—not whether the tile is carved bone, painted wood, holographic glass, or a skull.

A theme may map:
- tile face and back;
- pip/value representation;
- table/felt/material;
- typography and score display;
- sound and interaction feedback;
- ambient lighting hooks where the host supports them.

A theme must not alter legal moves, scoring, turn order, or win conditions unless the creator explicitly selects a different ruleset. Theme and ruleset are separate configuration identities.

The same separation applies to dice: the rules consume a roll result and a declared die definition; the manifestation can show carved bone, metal, crystal, or luminous holograms.

## Example: the domino family

The Workshop should deliberately build two different domino Experiences, not blur them into one.

### Domino Table

The actual tile-matching game:
- legal placement and matching;
- draw/pass rules and game variants;
- turn order, scoring, round/game completion;
- player count and optional AI opponents;
- deterministic rule tests and replayable actions;
- themes (classic pips, skulls, runes, faction insignia);
- host contract for embedding in taverns, ships, lounges, museums, or standalone play.

Its rules engine must not depend on the Tavern, the gas giant, the renderer, or the theme. The host provides the scene; the game provides the table interaction.

### Domino Toppling Studio

The physics experiment:
- upright dominoes with the short edge on the support surface and the long dimension vertical;
- layout construction and inspection;
- any domino may be selected as the initial trigger;
- the first intervention is a physical tap/impulse at that domino;
- subsequent movement and collisions are determined by Physics, not a scripted fall sequence;
- reset restores the exact ready state;
- alternative layouts expose spacing, orientation, gaps, choke points, and failure propagation;
- run records capture initial state, trigger identity, impulse, solver/model versions, timestep, and contact observations.

The experiment should make failure informative. If a chain stops, show where and why the physical model says it stopped (no contact, insufficient transfer, unstable support, collision geometry, or an explicitly unknown cause). Do not invent an explanation when the solver cannot provide one.

A selected domino is an intervention point, not a special animation trigger. The same arrangement can be tested from many starting points to reveal different propagation paths.

The two Domino Experiences may share domain vocabulary and visual assets, but they have different state machines, tests, and runtime dependencies. The tabletop game does not require Physics. The toppling experiment does.

## Dice and other reusable activities

Dice are a natural next family, but distinguish the reusable die/roll capability from particular games:

- a die definition specifies faces, values, weights (if non-uniform), and identity;
- a roll operation accepts an explicit random source or supplied outcome for deterministic testing;
- a presentation chooses the physical or visual manifestation;
- a game consumes results according to its own rules.

A six-sided die, percentile dice, custom RPG dice, and a physics-simulated tumbling die can share a vocabulary without pretending they have identical behavior. A virtual result generator and a physical tumbling simulation are different implementations with different evidence requirements.

Other candidates include cards, chess, checkers, mahjong, puzzles, clocks, musical instruments, measuring tools, editors, and scientific instruments.

## Identity and manifest evolution

The existing Experience manifest v1 establishes identity, version, immutable artifact references, and capability requirements. Do not silently overload those fields or make v1 readers guess at new semantics.

The hosting, theme, and relationship contracts described here should be introduced as separately versioned contracts or a deliberate manifest schema revision. Until then, this document is the design target, not an executable schema.

An Experience's public identity must remain stable across manifestations and themes. An embedded instance may have a distinct instance/session identity, but it must still point to the canonical Experience identity and immutable version.

## Acceptance principles

1. Independent Experiences remain independently identifiable, versionable, testable, and publishable.
2. Embedding never requires copying the embedded Experience's rules into the host.
3. The host controls context and scenery; the activity controls its semantics.
4. Theme customization cannot silently alter rules.
5. Connection does not imply embedding.
6. Continuation is a versioned state handoff, not an implicit shared database.
7. Runtime capability is proven by executable contracts and tests, not by manifest labels.
8. Every unavailable or incompatible relationship fails explicitly and safely.
9. A relationship graph never becomes permission for arbitrary code execution or unrestricted state sharing.
10. Build a small working host/embedded activity pair before generalizing the entire runtime.

## First demonstrators

Build in this order:

1. Finish Domino Table as a complete host-neutral game with a theme contract and one embedded host.
2. Keep Domino Toppling Studio as a separate Physics-backed experiment; deliver arbitrary trigger, real propagation, reset, and multiple layouts.
3. Introduce a dice definition/roll capability and embed a dice activity in the same host to prove that the host is not domino-specific.
4. Demonstrate one environment-bound Experience handing a deliberate continuation package to a second independent Experience.
5. Only then generalize the runtime relationship resolver and creator tooling around demonstrated contracts.

The point is not to build one universal game framework. It is to prove that the Workshop can compose independent Experiences without erasing their identity.
