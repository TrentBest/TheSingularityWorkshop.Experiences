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

These are intended host roles, not claims of current cross-host compatibility. The host boundaries are owned by [AnyApp #70](https://github.com/TrentBest/AnyApp/issues/70), [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42), [ServerApp #4/#29](https://github.com/TrentBest/TheSingularityWorkshop.ServerApp/issues/29), and [FSM_API.ConsoleApp #3](https://github.com/TrentBest/FSM_API.ConsoleApp/issues/3).

- **WebApp/WebPage:** browser discovery, project briefing, and the currently verified Yard/Garage and first-person Worksite Pages/WebAssembly manifestations.
- **AnyApp:** intended desktop host and optional companion for suitable non-frame-critical planning, simulation, or local computation; no ConstructorBots AnyApp execution path is accepted yet.
- **MyVR:** intended immersive manifestation; pose, controller input, and frame-critical presentation remain local to the headset; no ConstructorBots MyVR execution path is accepted yet.
- **ServerApp:** intended headless/server-side computation or authoritative service role where the shared Experience and execution contracts declare it; no ConstructorBots ServerApp compatibility is accepted yet.
- **ConsoleApp:** intended command-line/headless bootstrap, diagnostics, or automation role where declared by the shared contracts; no ConstructorBots ConsoleApp compatibility is accepted yet.
- **Renderer/Visualize:** own scene realization and detail prioritization; do not own construction state or invent simulation outcomes.
- **Physics:** owns physical contact, forces, and motion outcomes where integrated and validated; do not approximate these by scripted visual effects.

## Current maturity and evidence

The repository now contains substantial .NET 10 construction/logistics Simulation, the bounded Yard/Garage browser experience, and a source-composed first-person Worksite at `/fabrication-yard/worksite/`. The Worksite is a real browser Pages/WebAssembly proof, not yet the manifest-loaded five-host Experience runtime.

Keep these gates visible:
- Renderer → Visualize scene composition is established for the browser Worksite proof; the state-colored ConstructorBot and realized output are source-composed, not yet loaded through an immutable MicroBundle closure.
- Physics-backed player movement/support and static AABB collision are integrated in the Worksite world (revision 2); dynamic bot/vehicle collision, gravity, jumping, mesh/terrain collision, and a production character controller remain unimplemented.
- The ConstructorBot work agent is dispatched through the existing FSM_API `ConstructionBotWorkAgent`, advances a real three-unit `ConstructionSystem` project, consumes RawOre delivered to its initially empty dedicated workcell by a Simulation construction-delivery order, and explicitly realizes a Refinery only after `WorkComplete`. Its visual is a state-driven block-part assembly, not a full skeletal rig.
- Only the browser Pages/WebAssembly host path is accepted. AnyApp, WebApp as a distinct native host, MyVR, ServerApp, and ConsoleApp compatibility must be declared and tested explicitly; do not infer it from a browser build.
- The canonical Experience ID and immutable artifact root are still unallocated/unpublished. Keep the ExperienceManifest v1 binding gate below closed; do not invent numeric IDs, MicroBundle identities, versions, or SHA-256 values.
- StoryBuilder's cinematic opener and canonical Foundry visitor sequence remain distinct from Simulation-backed gameplay.
- Any benchmark or fleet-scale claim must be tied to a reproducible run and measured result.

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

Historical checkpoint; the first-person/Renderer/Physics statements below are superseded by the 2026-12-20 recheck at the end of this document.

The current ConstructorBots development source has a substantial .NET 10 construction/logistics Simulation, a bounded browser-local Blazor WebAssembly Yard/Garage, typed material and cargo/receipt flows, constrained logistics and route/commissioning domains, project/work progression, deterministic replay/evidence scenarios, and a source-derived vehicle-bay proving journey. The StoryBuilder #47 brief is the narrative integration reference; its exact-source claims and action-run references must be refreshed by the owning repository as new commits land.

The first-person foundation has advanced but is not yet a first-person game. A host-neutral `FirstPersonPlayerSession` consumes FSM_UserIO semantic envelopes and uses FSM_API for session lifecycle; the Browser `/navigation-probe` maps keyboard/arrow/touch movement and pointer-lock/touch-drag look to planar pose telemetry. Deterministic assertions cover input equivalence, yaw/pitch, source-loss release, validation, inspection gating, lifecycle, and replay. A Physics-backed swept-AABB slide/top-face support adapter also has assertions, but it is not yet wired into the player loop or supplied a revisioned obstacle snapshot. The navigation probe has no camera/projection, world geometry, vertical movement, dynamic grounding, station interaction, or playable construction loop.

A Simulation-authoritative FSM_API ConstructionBot work agent advances real projects and reports Simulation-assigned ConstructionBot vehicle IDs; it is not yet connected to the first-person player session or rendered scene. Factory-fed vehicle manufacturing is a real domain path, but it does not yet provide physical inbound supply, durable order/work persistence, factory-to-Garage delivery, or a player-facing manufacturing scene. The current Yard/Garage remains bounded and browser-local/in-memory.

The provider-owned Visualize browser WebGPU pixel proof is a useful integration milestone, but it is one indexed, non-instanced draw and is not a live ConstructorBots Renderer/Visualize scene. The live Renderer → Visualize → ConstructorBots Browser path remains unintegrated. AnyApp and MyVR are not yet accepted as shared playable host paths; the current Quest 2 host still submits zero projection layers and has no Vulkan draw path. Do not substitute Three.js, Unity, a copied backend, or a local teaching FPS for the Workshop-native production path.

StoryBuilder #47 owns the expanded cinematic sequence and handoff: multi-site construction montage; working machines; staged conflict escalation; conceptual blue-frontier/shipyard/sea/air compositions; then an honest transition into the actual browser-local Yard/Garage with the explicit notice **“UNDER DEVELOPMENT — THIS IS WHAT WE HAVE SO FAR.”** The staged combat, water/shipyard spectacle, naval and air-versus-sea scenes are cinematic concepts—not implemented combat or player-operated vessel/aircraft gameplay. Preserve skip/replay, silent-first audio, captions/text equivalents, reduced-motion behavior, keyboard/touch access, and a direct route to the playable Yard. The cinematic must not fake a continuous 3D camera/pointer-lock handoff into the current Blazor experience.

The Experience should expose the current Yard/Garage as the actual playable route, and label `/navigation-probe` as an input/session diagnostic only. The first-person worksite, production Renderer/Visualize scene, Physics-backed movement/grounding, authorized station operation, and AnyApp/MyVR acceptance remain future gates. Public Pages deployment is owner-controlled through explicit `workflow_dispatch` with `deploy=true`; this Experience definition does not authorize deployment.

Evidence and ownership: [ConstructorBots development README](https://github.com/TrentBest/ConstructorBots/blob/development/README.md), [implementation/documentation matrix](https://github.com/TrentBest/ConstructorBots/blob/development/docs/IMPLEMENTATION_DOCUMENTATION_MATRIX.md), [first-person playable slice #40](https://github.com/TrentBest/ConstructorBots/issues/40), [cinematic handoff #39](https://github.com/TrentBest/ConstructorBots/issues/39), and [StoryBuilder Construction Foundry #47](https://github.com/TrentBest/StoryBuilder/issues/47).


## Cross-repository handoff recheck — 2026-12-19 (late)

Historical checkpoint; the browser Worksite, constructor-bot integration, and authorized Pages deployment described in the 2026-12-20 recheck below supersede this snapshot.

The latest ConstructorBots development head reviewed for this handoff is `a151b1910355bab4f118e634b844b6e86f58b421`. The Physics integration boundary has advanced: ConstructorBots.Experience now contains a narrow `FirstPersonPhysicsAdapter` over Physics' bounded swept-AABB movement/support primitives. It preserves the producer's bounded outcomes and returns proposed bounds without committing actor state. This is a real first-person adapter, so the earlier wording that described the adapter itself as absent is superseded. The browser navigation route still does not call it or provide a revisioned obstacle snapshot; it is not dynamic grounding, a complete player collision loop, or vehicle-route traversal evidence.

StoryBuilder #47 and ConstructorBots #39/#40 now define a more explicit staged cinematic → actual playable Yard/Garage handoff and a separate first-person implementation sequence. The cinematic must distinguish source-backed Simulation facts from authored staging: construction montage and working bots may use verified domain evidence; weapons/conflict, smoke/fire/explosions, shipyard spectacle, sea battle, and air-versus-sea remain staged or conceptual unless their mechanics and physical/rendering evidence are implemented. The visitor must land in the actual bounded browser-local Yard/Garage with the exact notice **“UNDER DEVELOPMENT — THIS IS WHAT WE HAVE SO FAR.”** Preserve skip/replay, captions/text equivalents, reduced motion, keyboard/touch access, and a direct playable route. Do not imply continuous 3D camera or pointer-lock transfer.

The first-person playable slice remains gated on a complete deterministic Simulation loop, a real Renderer/Visualize scene, Physics consumption with a caller-owned revisioned obstacle snapshot, and host-specific acceptance. FSM_UserIO remains a semantic boundary, not an input library or authorization system. FSM_API compatibility must be checked against the selected dependency; development 2.0 APIs must not be mislabeled as compatible with the published legacy 1.x package. AnyApp/MyVR are not supported merely because a shared contract exists. No new Pages deployment is authorized by these handoffs.

Evidence: [ConstructorBots development commit](https://github.com/TrentBest/ConstructorBots/commit/a151b1910355bab4f118e634b844b6e86f58b421), [FirstPersonPhysicsAdapter contract](https://github.com/TrentBest/ConstructorBots/blob/development/docs/FIRST_PERSON_PHYSICS_ADAPTER.md), [StoryBuilder #47](https://github.com/TrentBest/StoryBuilder/issues/47), [cinematic #39](https://github.com/TrentBest/ConstructorBots/issues/39), and [first-person playable slice #40](https://github.com/TrentBest/ConstructorBots/issues/40).

## Development-source maturity recheck — 2026-12-20

The current ConstructorBots `development` source has advanced from the 2026-12-19 first-person foundation into a source-composed player-operated Worksite. Exact source `264eae0b4ba4185b539597d1ed0829b4d4fd8234` passed [Pages run #1234](https://github.com/TrentBest/ConstructorBots/actions/runs/50601440768): .NET 10 build, deterministic Simulation projection, WebAssembly publish, Yard/Garage and Worksite Chromium acceptance, exact-source CiAi/Simulation gates, canonical two-branch gate, artifact upload, and deployment. The Simulation matrix passed on Ubuntu, Windows, and macOS. Follow-up [Pages run #1237](https://github.com/TrentBest/ConstructorBots/actions/runs/50601974913) also passed and deployed the Yard fleet identity/state display and the updated Experience destination evidence. Exact source `17016b9842225b936f3ca6a57d309bb8e7df31a0` then passed [Pages run #1245](https://github.com/TrentBest/ConstructorBots/actions/runs/50604202486), adding the declared `construction.machine-dispatch` Act capability and validating the semantic dispatch path in Chromium with the same three-platform Simulation, CiAi, two-branch, and deployment gates. Exact source `16b0cc3a43e0a0db17d11e693b063aeea6cb1a7e` passed [Pages run #1250](https://github.com/TrentBest/ConstructorBots/actions/runs/50605641640), adding a real RawOre construction-delivery order to the empty bot workcell and verifying that dispatch remains unavailable until delivery completes.

### Verified browser Worksite

- `FirstPersonPlayerSession` consumes FSM_UserIO semantic envelopes and uses FSM_API for lifecycle. The Browser host now runs the actual Worksite route, not only the `/navigation-probe` diagnostic.
- `WorksiteSceneLayout` supplies the authored metre-scale static world, station anchors, and revisioned Physics AABB snapshot. World revision 2 adds the static `bot-workcell` bench collider. The player consumes the Physics swept-AABB/one-plane-slide and top-face support result; it does not claim gravity, jump eligibility, or dynamic-body collision.
- `FabricationYardSceneComposer` uses the shared Renderer → Visualize path to render the worksite, a state-colored block-part ConstructorBot, its working tool pose, and the realized Refinery module. This is source-composed browser integration; it is not a MicroBundle-loaded scene.
- The Yard fleet map identifies the commissioned unit as Constructor Bot / `BOT-01` and shows its staged FSM state.

### Verified ConstructorBot work loop

- `FabricationYardSession` manufactures and commissions a real `ConstructionBot` using BridgeKit factory stock, creates an empty `yard-bot-workcell` Warehouse, and stages an approved three-work-unit project requiring that bot and one RawOre.
- The Worksite exposes a proximity-gated machine-dispatch control that emits `workshop.construction.machine-dispatch` / `workshop.construction.machine-dispatch.v1`. The Experience declares `construction.machine-dispatch` in `Act` mode; `FabricationYardSession.ApplyInteraction` validates the semantic envelope, declared capability, exact workcell/vehicle/project targets, and host-provided station authorization before creating the per-agent FSM_API handle.
- The agent advances the real `ConstructionSystem` project. The host calls `RealizeDesignedFacility` only after the project reaches `WorkComplete`, producing the planned Refinery output.
- Chromium verifies the bot transitions through Working and Completed, consumes the RawOre, and exposes the realized output. The Yard smoke test verifies the fleet identity and staged state.

### Candidate capability evidence — not portable MicroBundle registrations

| Candidate capability | Current source evidence | Portable/provider status |
|---|---|---|
| `workshop.construction.project-inspection` | Yard/Worksite snapshots expose project state, work completed/required, assigned bot identity, and output realization state. | Domain evidence exists; no separately published MicroBundle provider. |
| `workshop.construction.material-inventory` | Simulation facility stock is visible; the bot workcell starts empty, receives one RawOre through a Simulation construction-delivery order, and the work loop consumes it. | Domain evidence exists; inventory access is not yet a portable semantic provider. |
| `workshop.construction.logistics-planning` | The bounded Yard path supports service-hauler assignment, mine delivery, and a bot-workcell RawOre construction-delivery order. | The delivery is a bounded scenario order, not a general route planner. The new delivery controls still call direct host-specific C# session methods; no semantic logistics Act capability or portable MicroBundle is registered. |
| `workshop.construction.machine-dispatch` | The Experience declares `InteractionCapability("construction.machine-dispatch", Act)` and emits the `workshop.construction.machine-dispatch` semantic intent with schema `workshop.construction.machine-dispatch.v1`; `FabricationYardSession.ApplyInteraction` validates correlation, intent, schema, exact target IDs, declared Act capability, host station authorization, and duplicate dispatch before starting the existing FSM_API `ConstructionBotWorkAgent`. | Host-neutral semantic request and declared Act capability are Simulation/browser-verified. `InteractionCapability` declares availability, not permission; host authorization remains separate. This is not yet a registered portable MicroBundle provider/artifact or ExperienceManifest v1 binding. |
| `workshop.construction.project-execution` | The agent advances a real `ConstructionSystem` project and realizes its planned Refinery only after `WorkComplete`. | Simulation behavior is verified; no portable MicroBundle artifact/provider is published. |
| `workshop.construction.world-presentation` | Renderer → Visualize composes the Worksite, state-driven ConstructorBot parts, and realized output module. | Browser source composition is verified; no immutable presentation MicroBundle is published. |

These rows describe evidence behind the candidate requirements, not registered capability IDs, portable MicroBundles, or manifest entries. The next gameplay/API refinement is to route the RawOre delivery and advance controls through a declared semantic logistics Act capability with host-provided station authorization. The next shared-runtime refinement is to publish the semantic commands through the portable MicroBundle/provider/manifest chain. Physics contact and StoryBuilder progression remain separate supporting contracts, not substitutes for these domain capabilities.
### Shared manifest/runtime boundary — intentionally not duplicated

The Worksite is **not yet** a manifest-loaded five-host runtime. ConstructorBots will supply its world, Simulation rules, semantic interactions, and visual assets to the shared Workshop pipeline; it will not implement a local session-manifest parser, MicroBundle resolver, RuntimeAssembly builder, or second execution engine.

Reuse the existing owner contracts: [Experiences #11](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/11) for the canonical session manifest and [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74) for canonical immutable published Experience identity; [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28) and [MicroBundleRepository #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24) for portable immutable artifact identity and retrieval; [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51) and [#57](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/57) for closure/composition and the execution boundary; [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) for typed RuntimeAssembly execution; [AnyApp #65/#70](https://github.com/TrentBest/AnyApp/issues/70) for portable composition and manifest-first host admission; and [CiAi #140](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/140) for source-backed capability/manifest provenance and explicit host compatibility.

Experiences #11 currently names WebPage, WebApp, and AnyApp in its opening scope. The product target is AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp; the session manifest and compatibility declarations must be reconciled with that five-host target. No ConstructorBots compatibility is claimed for AnyApp, MyVR, ServerApp, or ConsoleApp. The current verified execution surface is browser Pages/WebAssembly only. The ExperienceManifest v1 schema exists, but issue #74 remains open for immutable identity allocation; no numeric Experience ID or immutable MicroBundle artifact root/SHA-256 has been assigned.
FSM_COS already contains source-integrated `PortableRuntimeManifest`, `IPortableFsmCos`, and `RuntimeAssembly` contracts, and MicroBundleRepository contains `RestPortableMicroBundleCatalog` plus a portable artifact materializer. These are sibling building blocks, not a completed ConstructorBots runtime integration: `ConstructorBots.Experience.csproj` does not yet reference FSM_COS or MicroBundleRepository, and FSM_Execution #23 still tracks the typed RuntimeAssembly execution handoff. Reuse those owner contracts when the closure is ready; do not add a local loader or runner.

### Remaining boundaries

- The bot workcell delivery is a bounded Simulation construction-delivery order. It currently reuses the Yard RawOre hauler, so simultaneous use of that hauler by another RawOre order is not yet handled with a dedicated vehicle or availability gate. Delivery/advance controls are still direct host-specific C# calls, not semantic logistics requests.
- The ConstructorBot is a state-driven block-part visual, not a full articulated rig, and the bot itself is not a dynamic Physics collider.
- Physics currently supplies the bounded player/static-AABB path; gravity, jump eligibility, dynamic bot/vehicle collision, mesh/terrain collision, depenetration, and a production character controller remain open.
- The Worksite is source-composed, not yet loaded from an immutable ExperienceManifest/MicroBundle closure.
- The numeric Experience ID and immutable artifact roots required by ExperienceManifest v1 have not been allocated/published. The v1 binding gate remains closed.
- StoryBuilder #47 owns the Foundry narrative/cinematic sequence, including the staged bot-workcell dispatch and completed-output reveal; that narrative sequence is not claimed as implemented.

Evidence and coordination: [ConstructorBots issue #40](https://github.com/TrentBest/ConstructorBots/issues/40), [StoryBuilder Construction Foundry #47](https://github.com/TrentBest/StoryBuilder/issues/47), [Physics character/world collision #73](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/73), [ConstructorBots implementation matrix](https://github.com/TrentBest/ConstructorBots/blob/development/docs/IMPLEMENTATION_DOCUMENTATION_MATRIX.md), [Pages run #1234](https://github.com/TrentBest/ConstructorBots/actions/runs/50601440768), and [Pages run #1237](https://github.com/TrentBest/ConstructorBots/actions/runs/50601974913).