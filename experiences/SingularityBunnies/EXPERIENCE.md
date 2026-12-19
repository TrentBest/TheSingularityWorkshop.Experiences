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
