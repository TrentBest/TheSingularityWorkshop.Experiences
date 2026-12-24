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
- These layout contracts do not own train motion or prove electrical continuity. The separate starter controller is kinematic; the source-level Physics adapter is documented below.

The first geometry tests use synthetic fixtures solely to prove the contract. They are not purchasable HO track specifications. The `workshop-parametric-ho-flex-track` fixture is an explicitly named synthetic geometry profile used only to exercise the resolver; it is not a manufacturer product. Physical model-locomotive motion is tracked separately in [Physics #87](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/87); the first playable trainset is tracked in [Experiences #92](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/92).

- `createHoTrackMesh` compiles an explicitly dimensioned local centerline into separate rail and sleeper mesh buffers. HO nominal gauge defaults to 16.5 mm measured between inner rail faces, following NMRA S-3.2. Rail-head width/height and sleeper dimensions/spacing remain explicit asset parameters: the generated rectangular-profile mesh is a parametric visualization asset, not a manufacturer-specific rail profile or purchasable track specification.
- Track mesh output carries HO representation scale, local coordinate-frame identity, metre units, and an explicit evidence classification. It does not create resource IDs or claim a live Renderer frame.
- Mesh compiler and asset resolver tests cover nominal gauge, straight and bent centerlines, source provenance, missing profiles, invalid dimensions, and unsupported scale rejection.

## First-playable milestone

- `createStarterRailwayLayout` authors the first fixed HO oval on a 2.4 m × 1.2 m table, with a closed centreline, explicit 16.5 mm gauge, parametric rail/sleeper mesh, and a three-vehicle starter consist.
- `createTrainController` provides deterministic player controls: start, stop, throttle, forward/reverse, and bounded simulation steps. It advances the locomotive around the closed route and samples trailing vehicle poses at stable coupler spacing.
- The controller is intentionally kinematic at this stage. It is a playable-control contract and testable motion model, not Physics-owned traction, wheel/rail contact, braking curves, electrical pickup, or derailment simulation.
- The Pages/browser host now consumes the Visualize payload and presents live controls, so the first oval is playable as a deterministic kinematic showcase. Do not describe that browser motion as Physics-backed yet.

## Renderer-backed browser player

- `create-model-railway-showcase-input.mjs` composes the starter layout, HO track meshes, semantic rolling-stock meshes, stable numeric host identities, and initial poses into a deterministic input record.
- `samples/ModelRailwayShowcase` maps that input into the typed Model Railway Visualize integration and exports the exact `visualize.browser-submission.v1` envelope through `VisualizerFrameSubmissionExporter`.
- The Pages player consumes that exporter-produced envelope with the Visualize-owned browser runtime and WebGPU backend. It uses the starter route/controller to update vehicle world transforms and submits each immutable frame through the Visualize browser frame host. This is a real Workshop Visualize WebGPU presentation path, not a CSS/SVG/canvas substitute.
- Current boundary: the initial geometry and resource snapshots are Renderer/Visualize-exported; browser train pose updates are still deterministic host kinematics submitted through the Visualize backend. The new source integration in [ModelRailway.PhysicsIntegration](../../../integrations/ModelRailway.PhysicsIntegration/README.md) calls the Physics-owned HO stepper and emits revision-bound read-only observations with electrical/traction/slip evidence. CI tests this bridge against the sibling Physics development source, but the browser host does not invoke it yet. A live Renderer observer/evaluation loop and articulated wheelsets, couplers, derailment, collision response and deformation remain future work.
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
- These presets are now selectable through the domain API. The existing Pages player has not yet gained a visible layout picker; that requires wiring the host UI and rebuilding its Visualize submission for the selected layout.
