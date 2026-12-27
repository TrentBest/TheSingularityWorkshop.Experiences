# Model Railway layout and scene-source contracts

This directory contains host-neutral contracts for the first HO trainset.

- Track part identities are separate from placed instances.
- Geometry is supplied by the selected track-part record in metres; this module does not invent manufacturer dimensions.
- Table bounds and conservative transformed track-piece envelopes are checked. Envelope overlap is rejected as an initial clearance safeguard; this may conservatively reject some curved arrangements whose bounding boxes overlap even when their rail centerlines do not.
- Connector ports carry local positions and tangent headings. Hermit's snap proposal aligns opposing connector tangents and validates the resulting placement against table bounds.
- Proposals are immutable and do not change the layout. The Experience commits only an explicit, valid proposal.
- A closed-loop predicate requires a connected cycle, exactly two ports per piece, and every connector paired once.
- `createModelRailwaySceneSnapshot` projects an accepted layout revision into a detached, immutable, source-owned semantic scene description. It preserves placement identity, part identity, revision provenance, coordinate frame, metre units, HO representation scale, transforms, bounds, and connector metadata.
- `compileModelRailwayTrackAssets` resolves each semantic track entity through an explicit geometry registry keyed by stable part ID, compiles local HO rail/sleeper mesh buffers, and preserves the source identity/revision token. Missing profiles fail closed; geometry is never inferred from catalogue display names.
- The track asset resolver is still a domain-side mesh adapter, not a Visualize resource registration or Renderer `RenderSceneSnapshot`. It does not invent geometry/material resource IDs or draw ranges. A Renderer-facing host adapter must register actual Visualize resources and create the exact source-revision snapshot consumed by Renderer.
- `createHoRollingStockMesh` now compiles semantic HO car/locomotive parts (body, roof, glazing, doors, underframe, bogies, wheelsets, couplers, and locomotive cab/hood/headlights) into separate mesh buffers. Stable part IDs and material keys are preserved across near/mid/far detail tiers so Renderer can reduce far-field work without losing the semantic asset model. The geometry remains explicitly parametric, not manufacturer-specific, and is not yet registered with Visualize.
- These layout contracts do not own train motion or prove electrical continuity. The deployed browser controller now calls the Physics-owned HO stepper through the .NET WebAssembly boundary documented below.

The first geometry tests use synthetic fixtures solely to prove the contract. They are not purchasable HO track specifications. The `workshop-parametric-ho-flex-track` fixture is an explicitly named synthetic geometry profile used only to exercise the resolver; it is not a manufacturer product. Physical model-locomotive motion is tracked separately in [Physics #87](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/87); the first playable trainset is tracked in [Experiences #92](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/92).

- `createHoTrackMesh` compiles an explicitly dimensioned local centerline into separate rail and sleeper mesh buffers. HO nominal gauge defaults to 16.5 mm measured between inner rail faces, following NMRA S-3.2. Rail-head width/height and sleeper dimensions/spacing remain explicit asset parameters: the generated rectangular-profile mesh is a parametric visualization asset, not a manufacturer-specific rail profile or purchasable track specification.
- Track mesh output carries HO representation scale, local coordinate-frame identity, metre units, and an explicit evidence classification. It does not create resource IDs or claim a live Renderer frame.
- Mesh compiler and asset resolver tests cover nominal gauge, straight and bent centerlines, source provenance, missing profiles, invalid dimensions, and unsupported scale rejection.

## First-playable milestone

- `createStarterRailwayLayout` fits the authored HO oval, figure-eight, and over-under routes to three physically distinct plywood table presets: compact home, intermediate scenic, and large freight-yard footprint. Each table carries its own benchwork assembly and Renderer geometry.
- The browser player now uses `createPhysicsTrainController`, a fixed-step adapter over the Physics-owned `HoElectricTrainStepper` compiled to .NET 10 WebAssembly. Start, throttle, stop, and reversal are controller commands; the browser cannot assign train speed or position.
- Stop and reversal apply bounded braking through Physics. The Physics route distance remains unwrapped and authoritative; the adapter samples that distance on the authored closed route only to create presentation poses.
- The older `createTrainController` remains a deterministic kinematic fixture/test helper for layout composition. It is not the deployed browser motion authority.
- The deployed Pages player is Physics-backed for the supported longitudinal HO model, not for articulated bogies, per-car coupler dynamics, derailment, collision response, or deformation. Its illustrative parameters are not manufacturer-calibrated.

## Renderer-backed browser player

- `create-model-railway-showcase-input.mjs` composes the starter layout, HO track meshes, semantic rolling-stock meshes, stable numeric host identities, and initial poses into a deterministic input record.
- `samples/ModelRailwayShowcase` maps that input into the typed Model Railway Visualize integration and exports the exact `visualize.browser-submission.v1` envelope through `VisualizerFrameSubmissionExporter`.
- The Pages player consumes that exporter-produced envelope with the Visualize-owned browser runtime and WebGPU backend. It submits each frame through the Visualize browser frame host. This is a real Workshop Visualize WebGPU presentation path, not a CSS/SVG/canvas substitute.
- Browser control calls the Physics-owned stepper through [ModelRailway.BrowserPhysics](../../../integrations/ModelRailway.BrowserPhysics/README.md), while [ModelRailway.PhysicsIntegration](../../../integrations/ModelRailway.PhysicsIntegration/README.md) preserves the read-only source observation boundary. Renderer/Visualize maps the returned integrated distance to track poses; it does not author motion. A live Renderer observer/evaluation loop and articulated wheelsets, couplers, derailment, collision response and deformation remain future work.
- Published player entry: [Model Railway — First HO Run](../../docs/site/model-railway/index.html). GitHub Pages URL: `https://trentbest.github.io/TheSingularityWorkshop.Experiences/model-railway/`.

## Camera and in-world display network

- `createRailwayCameraNetwork` validates stable camera, physical display, feed and synchronized display-group identities. Camera/display poses are finite 3D vectors; projection, capture cadence and physical screen dimensions are explicit.
- Displays support a single feed, ordered sequence, or bounded multi-view grid. Feed references and sequence order are validated before a network is accepted.
- `createCameraDisplayPlayback` and `advanceCameraDisplayPlayback` provide deterministic, immutable display selection state driven by authored route-zone events. Event IDs make repeated delivery idempotent; enter, exit, reverse-enter and pause are distinct event kinds.
- This is currently a host-neutral domain contract and deterministic playback state only. It does not yet capture a scene, render camera feeds, or put pixels onto a Visualize display surface. Those are subsequent Renderer/Visualize integration milestones.
- The initial three-camera bridge/tunnel fixture demonstrates a sequential wall, a multi-view monitor and a synchronized display group. See [camera network architecture](../../../docs/architecture/model-railway-camera-network.md) and [Issue #99](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/99).

## Shared 3D track-path foundation

- `createRailwayTrackPath` defines an immutable, metre-based polyline in the `railway-world` coordinate frame. Points support elevation, and each segment records arc-length and a normalized 3D tangent.
- `sampleRailwayTrackPath` samples by travelled distance, clamps open paths, and wraps closed paths. This gives train pose, camera placement, and future mesh sweeps a common geometric reference.
- The path contract is intentionally separate from mesh compilation and physics. The current `createHoTrackMesh` still accepts level centerlines only; the new path contract does not claim that elevated rail geometry is rendered yet.
- Tests cover graded segments, tangent normalization, closed-loop wrapping, clamping, and invalid/degenerate input.

## Selectable route presets

- `createRailwayLayoutPreset` supplies deterministic `oval`, `figure-eight`, and `over-under` centreline presets with 192 samples by default.
- `createStarterRailwayLayout({ layoutId })` composes each preset into the same HO track-mesh and three-car consist pipeline; `createStarterRailwaySimulation({ layoutId })` binds the selected route to deterministic train controls.
- The over-under preset is a continuous figure-eight with two plan-view crossings at distinct elevations (0 m and 0.12 m), joined by graded track. It is parametric demonstration geometry, not a clearance-certified or manufacturer track plan.
- These presets are selectable through the Pages player. The player now uses an orbiting perspective camera: drag to orbit, Shift/right-drag to pan, wheel to dolly, WASD/arrows to move, and Q/E to orbit. The camera is framed from the selected table's physical dimensions.


## Warehouse presentation and freight handling foundation

- The showcase exporter now places each table assembly inside an open industrial warehouse bay with a concrete floor, steel columns, roof girders, and a rear cladding wall. These are ordinary authored Renderer parts with stable identities and near/mid/far detail tiers; they are not a separate rendering engine.
- The perspective camera targets the selected physical table rather than the fixed overhead observer. The plan-view camera is no longer the only presentation.
- `createRailwayFreightOperations` introduces a deterministic, auditable freight-transfer contract for livestock, milk crates, lumber, coal, and containers. It models compatible stock cars, reefers, boxcars, flatcars, and hoppers; source inventory; car capacity; physical siding location; loading; car movement between locations; unloading; and idempotent event IDs.
- `createRailwayFreightSession` composes the route-distance stop dispatcher with the freight inventory contract. Physics-distance arrivals move freight-car location identities to the authored stop; load/unload requires that active arrival; explicit departure closes the visit. The deterministic livestock fixture proves pickup at a farm pen, travel to a stockyard, and destination inventory update. This is a domain-level operating session, not yet a live browser UI, visible cargo mesh, loading chute, or physical siding implementation; those remain in [Issue #108](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/108).
- Warehouse proportions and benchwork lumber/plywood values are visualization assumptions, not structural engineering certification or manufacturer-specific building specifications.


## Research-informed warehouse layout batch

- `model-railway-layout-catalog.mjs` deterministically generates 24 original layout design studies: eight operating concepts crossed with three scenic regions. Every study has a stable identity, HO scale, one or more physical 4×8 ft plywood table modules, module positions and joins, authored schematic track centerlines, industry-site positions, freight families, operating topology, terrain brief, and research provenance.
- The eight operating concepts include farm/dairy, coal/mineral, timber/sawmill, harbor/intermodal, classification yard, urban switching, passenger junction, and grain elevator. The scenic identities are Cascade foothills, high plains, and industrial riverfront.
- The catalogue is surfaced in the Pages player as a browseable set of named design studies with their module footprints and schematic track counts. Eight distinct track-topology recipes generate the centerline network across the 24 identities. These centerlines are not yet detailed rail meshes: turnout geometry, curve-radius validation, module-joint rail alignment, vertical profiles and individual Renderer scenes remain to be built. The three existing live route scenes remain the currently selectable physical track builds.
- Research starting points include [SCARM's public plan archive](https://www.scarm.info/layouts/track_plans.php), the [MRH community plan database index](https://forum.mrhmag.com/post/track-plan-database-index-12199953), the [NMRA layout-planning guide](https://www.nmra.org/beginners-guide-part-2-layout-planning), the [Layout Design Special Interest Group](https://ldsig.net/), and the [C. Robert Craig Memorial Library catalogue](https://www.crcml.org/books.php), [Model Railroad Planning 2026](https://shop.trains.com/products/model-railroad-planning-2026), and the [Model Railroader 2010–2019 archive](https://shop.trains.com/collections/dvds/products/model-railroader-10-year-archive-2010-2019-dvd-rom).
- SCARM and MRH provide plan discovery and examples; NMRA describes a repeatable design process, operational layout elements, modular benchwork concepts, grade and clearance considerations. The batch borrows the taxonomy and lessons, not protected diagrams or book/magazine text. Provenance remains attached to each plan.
- The next catalogue increment is to turn each schematic topology into independently validated track geometry with real curve radii, turnout assets, module-joint alignment, scenic heightfields and reachable freight jobs; then compile and stress-test the entire batch through Renderer and Workshop Physics.


## Three-table warehouse showcase

- The browser scene exporter now stages all three physical table presets in one warehouse world: compact home oval, intermediate scenic figure-eight, and large freight-yard over-under installation.
- Each installation has its own translated track rails, sleepers, individual 2×4 framing members, plywood deck panels, rolling stock, and stable entity/part identities. The selected installation is the one whose train is connected to the live Physics stepper; the other two are static display installations.
- The warehouse has a shared concrete floor, steel corner columns, front/rear girders and rear cladding. The camera initially frames the whole bay, then supports orbit, pan and dolly zoom so the visitor can inspect individual tables.
- This is a three-installation warehouse showcase, not yet the full 24-layout warehouse. The 24-plan catalogue currently carries original schematic track centerlines and industry sites; the next step is to compile those plans into individual detailed rail meshes and scenery.

- `createRailwayFreightPlan` derives a deterministic freight operating plan from the selected manifest's closed route length. It authors a timber-mill pickup marker, building-supply delivery marker, departure yard, one compatible boxcar, and a bounded lumber transfer. These are operating markers on the authored main line, not physical sidings or loading equipment.
- The Pages player now connects Physics-integrated route distance to `createRailwayFreightSession`; arrival moves the freight car's domain location, and explicit load/unload/depart controls mutate the inventory only during an active visit. The visible HUD reports the authoritative cargo/inventory state. A rendered cargo load mesh, siding geometry, and loading machinery are still future work.


## Walk-up warehouse controls and Hobby Shop frontage

- The warehouse exporter now adds a mounted operator console to the visitor-facing edge of each of the three physical table installations. Each mount has a stable installation identity, world-space position, semantic control parts, and a manifest declaration of the train-operation intents it can express.
- Each mounted console now exports four individually identified physical controls—transport toggle, throttle decrease, throttle increase, and direction reverse—with matching world-space control positions and application-owned intent names. The layout test executes the scene exporter and verifies all 12 control meshes, their stable IDs, and their mount metadata. This is a precise interaction contract for the upcoming host adapter, not yet pointer picking, proximity acquisition, or live FSM_UserIO dispatch.
- These are scene objects, not the final interaction implementation. The experience host must acquire the real browser/VR source, enforce source lifecycle and table proximity, translate discrete controls into application-owned FSM_UserIO `SemanticInteraction` values, validate them, and apply accepted commands to the Physics controller. Camera orbit/pan/zoom remains host-local and cannot issue train commands.
- The adjoining warehouse wall now has a full-width Singularity Hobby Shop facade: sign band, display glazing/bays, frame members, entry door and display plinth. The manifest declares Economy as owner of inventory, reusable parts and catalogue data. Experiences owns only the room geometry and the integration boundary; it must consume Economy-owned asset identities rather than fork a second parts catalogue.
- Current evidence is limited to exported Renderer geometry and manifest metadata. The browser's side-panel throttle remains a development control surface until the in-world console is connected to a host-owned interaction adapter and tested through the same Physics controller. Economy's live shop catalogue/assets are not yet loaded into the facade.
- Next visual room increments: warm, broad-area warehouse lighting; clearer walk-around circulation and door approach; shop display fixtures and readable signage; and richer table-side controller detailing. Next interaction increment: host adapter tests for proximity, focus/source loss, semantic intent validation, and accepted/rejected Physics commands.

- `model-railway-sacramento-ogden-route.mjs` defines a narrative-neutral historic Amtrak route study with five 4×8 ft modules from Sacramento Valley through the Sierra, northern Nevada and Great Salt Lake causeway to Ogden Union Station. Its service metadata distinguishes the San Francisco Zephyr (1971–1983) and the short California Zephyr Ogden-era alignment that ended in October 1983. It is currently waypoint/route metadata only; detailed route track geometry, scenic meshes and train consists remain future work.
- The route provenance distinguishes the historic Ogden alignment from today's California Zephyr routing via Salt Lake City. Its narrative reuse contract allows a separate fictional passenger mystery to reference the route and rolling stock without coupling story logic to the railway simulation.
