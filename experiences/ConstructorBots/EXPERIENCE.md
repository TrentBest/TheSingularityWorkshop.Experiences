# ConstructorBots — Experience Definition

**Status:** authored preforge definition; not yet a publishable ExperienceManifest v1 instance.

**Visitor promise:** arrive at a construction foundry, take responsibility for a real project, direct a fleet of construction machines, and watch a working logistics system turn materials and plans into a built result.

## Identity and ownership

- **Experience key:** `constructorbots` (proposed stable key; confirm against the ecosystem identity registry before publication).
- **Numeric Experience ID:** not yet allocated. Do not invent one or publish a manifest until the canonical allocator/registry confirms it.
- **Domain authority:** [ConstructorBots](https://github.com/TrentBest/ConstructorBots) owns construction and logistics simulation, vehicle/bot behavior, materials, routes, factories, projects, work orders, and authoritative outcomes.
- **Experience authority:** this repository owns the portable Experience definition, visitor intent, capability requirements, manifestation-neutral metadata, and immutable artifact references.
- **Narrative authority:** [StoryBuilder issue #47](https://github.com/TrentBest/StoryBuilder/issues/47) owns the Construction Foundry visitor journey. ConstructorBots issues [#39](https://github.com/TrentBest/ConstructorBots/issues/39) and [#40](https://github.com/TrentBest/ConstructorBots/issues/40) track the cinematic opener and playable slice.

ConstructorBots must not duplicate ExperienceManifest, StoryBuilder narrative records, FSM_COS composition, renderer ownership, or Physics solvers.

## The experience

The visitor enters a foundry with a visible construction project. The first encounter should establish scale and purpose: a site, a plan, a materials flow, and machines with jobs to do. The visitor then moves from spectacle into agency.

The core loop is:

1. **Survey** the project, site, constraints, and required materials.
2. **Inspect** the factory, warehouse, routes, and available machines.
3. **Plan** a feasible sequence of work and logistics.
4. **Dispatch** machines and material deliveries through validated domain commands.
5. **Observe** authoritative progress, blocked work, receipts, and outcomes.
6. **Improve** the plan and replay or compare the result.

A cinematic opener may stage the world and introduce the premise, but it is not gameplay evidence. Gameplay claims must be backed by the ConstructorBots simulation and its tests.

## Semantic capability requirements

The following names describe candidate semantic contracts, not registered providers or proof of complete host integration. Define payloads, version ranges, authorization, and deterministic effects with the owning domain before promoting them to required manifest entries.

| Capability ID | Intent | Initial policy |
| --- | --- | --- |
| `workshop.construction.project-inspection` | Read project scope, constraints, and progress | Required for the core visitor loop |
| `workshop.construction.material-inventory` | Inspect typed materials, stock, and receipts | Required for logistics gameplay |
| `workshop.construction.logistics-planning` | Request or inspect feasible routes and deliveries | Required for logistics gameplay |
| `workshop.construction.machine-dispatch` | Issue validated machine/work-order commands | Required for the playable worksite |
| `workshop.construction.project-execution` | Observe authoritative construction outcomes | Required for a simulation-backed playable slice |
| `workshop.construction.first-person-interaction` | Translate host input into semantic inspection/command requests | Preferred; host adapter remains separate |
| `workshop.construction.world-presentation` | Present the worksite through a compatible scene renderer | Preferred; not a domain capability |

The presentation capability is intentionally distinct from the domain capabilities. Renderer availability must not be used as proof that construction simulation exists, and simulation success must not be used as proof that a production 3D scene is integrated.

## Manifestation intent

- **WebApp/WebPage:** discovery, project briefing, and the bounded browser Yard/Garage experience where its current route is available.
- **First-person worksite:** intended immersive manifestation in which visitors walk the site and interact with machines and construction objects through host-neutral semantic requests.
- **AnyApp:** optional desktop companion for suitable non-frame-critical planning, simulation, or local computation.
- **MyVR:** intended immersive manifestation; pose, controller input, and frame-critical presentation remain local to the headset.
- **Renderer/Visualize:** own scene realization and detail prioritization; do not own construction state or invent simulation outcomes.
- **Physics:** owns physical contact, forces, and motion outcomes where integrated and validated; do not approximate these by scripted visual effects.

## Current maturity and evidence

The repository currently contains substantial .NET 10 simulation work and a bounded Yard/Garage browser experience. That is not equivalent to a complete first-person cross-host worksite.

Keep these gates visible:
- production Renderer/Visualize integration is not yet established;
- Physics grounding/contact integration is not yet established;
- live AnyApp and MyVR execution paths are not yet established;
- the cinematic opener must remain distinguishable from Simulation-backed gameplay;
- any benchmark or fleet-scale claim must be tied to a reproducible run and measured result.

Each advertised interaction should link to the owning domain API, tests, and a reproducible scenario. Do not turn planned features into current capability claims.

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

StoryBuilder owns the foundry's characters, scenes, visitor pacing, and narrative continuity. ConstructorBots owns simulation truth and playable domain behavior. Experiences binds the visitor promise to those capabilities and their evidence.

- [ConstructorBots domain repository](https://github.com/TrentBest/ConstructorBots)
- [StoryBuilder Construction Foundry journey](https://github.com/TrentBest/StoryBuilder/issues/47)
- [Cinematic opener and playable slice](https://github.com/TrentBest/ConstructorBots/issues/39) · [playable-slice coordination](https://github.com/TrentBest/ConstructorBots/issues/40)
- [Experiences coordination issue #82](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/82)


## Development-source maturity recheck — 2026-12-19

The current ConstructorBots development source has a substantial .NET 10 construction/logistics Simulation, a bounded browser-local Blazor WebAssembly Yard/Garage, typed material and cargo/receipt flows, constrained logistics and route/commissioning domains, project/work progression, deterministic replay/evidence scenarios, and a source-derived vehicle-bay proving journey. The StoryBuilder #47 brief is the narrative integration reference; its exact-source claims and action-run references must be refreshed by the owning repository as new commits land.

The first-person foundation has advanced but is not yet a first-person game. A host-neutral `FirstPersonPlayerSession` consumes FSM_UserIO semantic envelopes and uses FSM_API for session lifecycle; the Browser `/navigation-probe` maps keyboard/arrow/touch movement and pointer-lock/touch-drag look to planar pose telemetry. Deterministic assertions cover input equivalence, yaw/pitch, source-loss release, validation, inspection gating, lifecycle, and replay. A Physics-backed swept-AABB slide/top-face support adapter also has assertions, but it is not yet wired into the player loop or supplied a revisioned obstacle snapshot. The navigation probe has no camera/projection, world geometry, vertical movement, dynamic grounding, station interaction, or playable construction loop.

A Simulation-authoritative FSM_API ConstructionBot work agent advances real projects and reports Simulation-assigned ConstructionBot vehicle IDs; it is not yet connected to the first-person player session or rendered scene. Factory-fed vehicle manufacturing is a real domain path, but it does not yet provide physical inbound supply, durable order/work persistence, factory-to-Garage delivery, or a player-facing manufacturing scene. The current Yard/Garage remains bounded and browser-local/in-memory.

The provider-owned Visualize browser WebGPU pixel proof is a useful integration milestone, but it is one indexed, non-instanced draw and is not a live ConstructorBots Renderer/Visualize scene. The live Renderer → Visualize → ConstructorBots Browser path remains unintegrated. AnyApp and MyVR are not yet accepted as shared playable host paths; the current Quest 2 host still submits zero projection layers and has no Vulkan draw path. Do not substitute Three.js, Unity, a copied backend, or a local teaching FPS for the Workshop-native production path.

StoryBuilder #47 owns the expanded cinematic sequence and handoff: multi-site construction montage; working machines; staged conflict escalation; conceptual blue-frontier/shipyard/sea/air compositions; then an honest transition into the actual browser-local Yard/Garage with the explicit notice **“UNDER DEVELOPMENT — THIS IS WHAT WE HAVE SO FAR.”** The staged combat, water/shipyard spectacle, naval and air-versus-sea scenes are cinematic concepts—not implemented combat or player-operated vessel/aircraft gameplay. Preserve skip/replay, silent-first audio, captions/text equivalents, reduced-motion behavior, keyboard/touch access, and a direct route to the playable Yard. The cinematic must not fake a continuous 3D camera/pointer-lock handoff into the current Blazor experience.

The Experience should expose the current Yard/Garage as the actual playable route, and label `/navigation-probe` as an input/session diagnostic only. The first-person worksite, production Renderer/Visualize scene, Physics-backed movement/grounding, authorized station operation, and AnyApp/MyVR acceptance remain future gates. Public Pages deployment is owner-controlled through explicit `workflow_dispatch` with `deploy=true`; this Experience definition does not authorize deployment.

Evidence and ownership: [ConstructorBots development README](https://github.com/TrentBest/ConstructorBots/blob/development/README.md), [implementation/documentation matrix](https://github.com/TrentBest/ConstructorBots/blob/development/docs/IMPLEMENTATION_DOCUMENTATION_MATRIX.md), [first-person playable slice #40](https://github.com/TrentBest/ConstructorBots/issues/40), [cinematic handoff #39](https://github.com/TrentBest/ConstructorBots/issues/39), and [StoryBuilder Construction Foundry #47](https://github.com/TrentBest/StoryBuilder/issues/47).


## Cross-repository handoff recheck — 2026-12-19 (late)

The latest ConstructorBots development head reviewed for this handoff is `a151b1910355bab4f118e634b844b6e86f58b421`. The Physics integration boundary has advanced: ConstructorBots.Experience now contains a narrow `FirstPersonPhysicsAdapter` over Physics' bounded swept-AABB movement/support primitives. It preserves the producer's bounded outcomes and returns proposed bounds without committing actor state. This is a real first-person adapter, so the earlier wording that described the adapter itself as absent is superseded. The browser navigation route still does not call it or provide a revisioned obstacle snapshot; it is not dynamic grounding, a complete player collision loop, or vehicle-route traversal evidence.

StoryBuilder #47 and ConstructorBots #39/#40 now define a more explicit staged cinematic → actual playable Yard/Garage handoff and a separate first-person implementation sequence. The cinematic must distinguish source-backed Simulation facts from authored staging: construction montage and working bots may use verified domain evidence; weapons/conflict, smoke/fire/explosions, shipyard spectacle, sea battle, and air-versus-sea remain staged or conceptual unless their mechanics and physical/rendering evidence are implemented. The visitor must land in the actual bounded browser-local Yard/Garage with the exact notice **“UNDER DEVELOPMENT — THIS IS WHAT WE HAVE SO FAR.”** Preserve skip/replay, captions/text equivalents, reduced motion, keyboard/touch access, and a direct playable route. Do not imply continuous 3D camera or pointer-lock transfer.

The first-person playable slice remains gated on a complete deterministic Simulation loop, a real Renderer/Visualize scene, Physics consumption with a caller-owned revisioned obstacle snapshot, and host-specific acceptance. FSM_UserIO remains a semantic boundary, not an input library or authorization system. FSM_API compatibility must be checked against the selected dependency; development 2.0 APIs must not be mislabeled as compatible with the published legacy 1.x package. AnyApp/MyVR are not supported merely because a shared contract exists. No new Pages deployment is authorized by these handoffs.

Evidence: [ConstructorBots development commit](https://github.com/TrentBest/ConstructorBots/commit/a151b1910355bab4f118e634b844b6e86f58b421), [FirstPersonPhysicsAdapter contract](https://github.com/TrentBest/ConstructorBots/blob/development/docs/FIRST_PERSON_PHYSICS_ADAPTER.md), [StoryBuilder #47](https://github.com/TrentBest/StoryBuilder/issues/47), [cinematic #39](https://github.com/TrentBest/ConstructorBots/issues/39), and [first-person playable slice #40](https://github.com/TrentBest/ConstructorBots/issues/40).
