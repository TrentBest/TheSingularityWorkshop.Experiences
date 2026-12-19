# SingularityBunnies — Experience Definition

**Status:** authored preforge definition; not yet a publishable ExperienceManifest v1 instance.

**Visitor promise:** enter a living habitat, notice a rabbit, change the conditions, and discover how individual needs and behavior create a changing population.

## Identity and ownership

- **Experience key:** `singularity-bunnies` (proposed stable key; confirm against the ecosystem identity registry before publication).
- **Numeric Experience ID:** not yet allocated. Do not invent one or publish a manifest until the canonical allocator/registry confirms it.
- **Domain authority:** [SingularityBunnies](https://github.com/TrentBest/SingularityBunnies) owns rabbit simulation, identity and lifecycle, behavior, needs, reproduction and mortality, habitat/ecology, population snapshots, and simulation telemetry.
- **Experience authority:** this repository owns the portable Experience definition, visitor intent, capability requirements, manifestation-neutral metadata, and artifact references.
- **Narrative authority:** [StoryBuilder issue #37](https://github.com/TrentBest/StoryBuilder/issues/37) owns the Living Field Station journey; [issue #57](https://github.com/TrentBest/StoryBuilder/issues/57) and [issue #58](https://github.com/TrentBest/StoryBuilder/issues/58) cover the field guide and Hermit interaction continuity.

The Experience must not copy rabbit rules, simulation state machines, population algorithms, or telemetry ownership into this repository.

## The experience

The visitor arrives at a field station overlooking a habitat. A guide invites them to observe before intervening. Visitors can follow an individual rabbit, inspect its visible needs and behavior, adjust supported habitat conditions, and watch the population respond over time.

The experience should make ecological relationships discoverable through play:

1. **Observe** an individual and its immediate surroundings.
2. **Wonder** why it behaves as it does.
3. **Change** one supported condition or resource.
4. **Watch** the actual simulation response.
5. **Compare** observations across time or repeated runs.
6. **Understand** the model, assumptions, and limitations through the field guide.

Do not imply that every visually plausible behavior is simulated. Each affordance must be backed by an actual domain capability and its evidence.

## Semantic capability requirements

The following are Experience-side semantic requirements, not claims that a provider or host adapter already exists. Before any is made a required v1 manifest entry, its payload, version, authority, and deterministic effects must be agreed with the owning repository.

| Capability ID | Intent | Initial policy |
| --- | --- | --- |
| `workshop.ecology.rabbit-observation` | Read an individual rabbit's public observation state | Required for the core visitor loop |
| `workshop.ecology.habitat-observation` | Inspect habitat conditions and resources | Required for the core visitor loop |
| `workshop.ecology.population-snapshot` | Compare authoritative population snapshots | Preferred for deeper exploration |
| `workshop.ecology.habitat-intervention` | Request a supported habitat change | Optional until command authority and safety rules are explicit |
| `workshop.ecology.simulation-control` | Pause, resume, or advance a simulation | Optional; host policy must define who may control time |

These names are proposed contract identifiers. They must not be treated as implemented provider registrations until the domain and provider tests prove them.

## Manifestation intent

- **WebApp/WebPage:** intended discovery and browser visitor entry when a real route is integrated.
- **AnyApp:** optional desktop companion for suitable non-frame-critical simulation work, local evidence capture, or heavier computation.
- **MyVR:** intended immersive field-station manifestation. Immediate pose, controller input, and frame-critical presentation remain local to the VR device.
- **Renderer/Visualize:** may realize the habitat and rabbit presentation; neither becomes the source of ecological truth.
- **Physics:** supplies physical outcomes only where the actual simulation integrates and validates those contracts.

A browser exhibit is not proof of native simulation integration. A future VR scene is not a current VR capability claim.

## Maturity and evidence

Current maturity must be read from the SingularityBunnies implementation and tests, not inferred from this design. The Experience entry should expose a runnable route only when that route exists and should label a design preview as such.

Before advertising a behavior, record:
- the domain API and implementation version that owns it;
- the test or reproducible scenario proving it;
- the observation/event fields exposed to the visitor;
- known assumptions and limitations;
- whether the behavior is simulation-backed, presentation-only, or illustrative.

## ExperienceManifest v1 binding gate

The canonical wire contract is [Experience Manifest v1](../../docs/contracts/experience-manifest.schema.json). This definition intentionally does not fabricate a conforming manifest: v1 requires a numeric Experience ID and at least one immutable artifact root (bundle ID, version, SHA-256). Neither may be guessed.

When the identity is allocated and a publishable artifact exists:
1. author the v1 manifest using the exact allocated ID and stable key;
2. pin only immutable artifacts whose published bytes have been hashed;
3. translate the approved semantic capabilities above into versioned v1 requirements;
4. validate against the checked-in schema and the C# Contracts implementation;
5. add canonical JSON and validation tests; and
6. update this document and the directory with the exact runnable manifestation and evidence.

## Story and implementation coordination

StoryBuilder owns the visitor's characters, scenes, chronology, field guide voice, and Hermit continuity. SingularityBunnies owns simulation truth. Experiences binds the visitor promise to the domain capabilities and their evidence. Keep these responsibilities separate while linking them through stable IDs and explicit contracts.

- [SingularityBunnies domain repository](https://github.com/TrentBest/SingularityBunnies)
- [StoryBuilder Living Field Station journey](https://github.com/TrentBest/StoryBuilder/issues/37)
- [Experiences coordination issue #82](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/82)


## Development-source maturity recheck — 2026-12-19

The current `SingularityBunnies/development` source has a deterministic .NET 10 headless population core: fixed-capacity parallel-array storage; stable non-reused rabbit IDs; explicit seeded scenarios; fixed-tick wandering/resting/recovery; bounded energy/age mortality; optional interval reproduction; immutable individual snapshots and aggregate telemetry; NUnit coverage; and a benchmark harness with 100–100,000-rabbit checkpoints. These facts do not imply that every benchmark tier has been measured successfully or that 100,000-rabbit throughput is a performance guarantee.

A native snapshot → Renderer Event Horizon adapter → Visualize CPU/SVG composition proof passed at Bunnies source `745e74caa2dc260895ec427263d880d56319419d` (Actions run [50436583370](https://github.com/TrentBest/SingularityBunnies/actions/runs/50436583370)). This is an actual cross-repository composition artifact, but it is a top-down diagnostic SVG—not an interactive 3D scene, browser-hosted Visualize surface, GPU performance proof, or complete observer-relative simulation cadence.

The current public [Living Field Station](https://trentbest.github.io/SingularityBunnies/) is a temporary Three.js/WebGL browser exhibit with a duplicate JavaScript simulation. Its Chromium acceptance and deployment verify that temporary exhibit only. It is explicitly not the production implementation and must not be adopted as the Workshop rendering stack. The native production path remains: authoritative .NET snapshots → Renderer → Visualize, with FSM_UserIO semantic visitor input and a host-owned player/camera. The rabbit FSM_API hierarchy, independent ear/joint processes, richer perception/social ecology, food/water ecology, and observer-reactive behavior remain design/roadmap work until the owning source and tests prove them. The current core does not create per-rabbit FSM_API handles.

StoryBuilder #37's expanded field-station sequence is therefore a narrative target, not a list of existing simulation affordances. In particular, ambient foraging, awareness/ear tracking, close-range flight, individual follow behavior, and the proposed telemetry breakdown must remain labeled as future beats until implemented and tested. Do not make habitat interventions, food/resource observation, or pause/advance controls live visitor commands merely because they appear in the authored visitor journey.

Evidence and ownership: [domain model](https://github.com/TrentBest/SingularityBunnies/blob/development/docs/DOMAIN_MODEL.md), [exhibit migration gates](https://github.com/TrentBest/SingularityBunnies/blob/development/docs/EXHIBIT.md), [FSM_API rabbit hierarchy](https://github.com/TrentBest/SingularityBunnies/blob/development/docs/FSM_API_RABBIT_HIERARCHY.md), and [StoryBuilder #37](https://github.com/TrentBest/StoryBuilder/issues/37).


## Cross-repository handoff recheck — 2026-12-19 (late)

The latest Bunnies development documentation head is `4a72c2a84e115cb6548636386b551441e988b31a`. Its exhibit note now records a configured browser-demo capacity of 256 and a per-tick 2D uniform-grid neighbor lookup (1.5-unit cells, 3×3 neighborhood) replacing the previous all-rabbits scan for browser-only personal-space steering. This is a bounded exhibit optimization, not a measured throughput guarantee, a native-core change, or evidence of food/resource ecology. The browser remains a separate JavaScript state loop and does not load the authoritative .NET core.

StoryBuilder #37's latest handoff now explicitly binds the future observer-reactive sequence to three domain boundaries: Bunnies owns rabbit decisions and ecological state; FSM_UserIO #15 owns semantic movement/look handoff (not raw device acquisition or camera movement); and Gestures #45 owns reusable articulation procedures/evaluation (not rabbit behavior, collision, or rendering). The planned FSM_API hierarchy remains the required behavioral architecture, with independent processes/handles only where justified and benchmarked. Ambient foraging, awareness/ear tracking, close-range flight, individual follow, food-resource ecology, and fidelity-tier telemetry remain future beats until the domain implementation and tests prove them. Renderer Event Horizon selection remains a representation/fidelity hint, not a biological decision.

Evidence: [latest Bunnies development commit](https://github.com/TrentBest/SingularityBunnies/commit/4a72c2a84e115cb6548636386b551441e988b31a), [StoryBuilder #37](https://github.com/TrentBest/StoryBuilder/issues/37), [FSM_UserIO #15](https://github.com/TrentBest/FSM_UserIO/issues/15), and [Gestures #45](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/45).
