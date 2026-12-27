# History Museum Grand Hall — spatial and podium design

**Status:** authored spatial design contract. The room, first-person runtime, world-space GUI surfaces, and live podium actions are not yet claimed as implemented.

## Product premise

The visitor does not browse a museum webpage. The visitor **enters and inhabits a museum**.

The first destination is one large, open architectural room. The player exists inside it at human scale, can look independently in every direction, walk across the floor, approach physical exhibits, stop at a podium, operate its controls, and leave again. The architecture must communicate scale through actual geometry, perspective, materials, lighting, and spatial relationships—not through a small 3D viewport, a camera orbit, or a CSS illusion.

The museum's GUI is not an afterthought. **GUI is how visitors control the museum and its exhibits.** Its semantic controls should appear throughout the world: on podiums, at exhibit stations, on wall-mounted information surfaces, and eventually on interactive instruments and machinery. Each surface belongs to a real object and controls a real, authorized capability.

## 1. Grand Hall architectural envelope

Initial authored target:

| Property | Target |
|---|---:|
| Interior width | 40 m |
| Interior depth | 28 m |
| Clear interior height | 6 m |
| Floor area | 1,120 m² |
| Height baseline for design comparison | 3 m |
| Height relationship | 2× the baseline |

The 3 m comparison is a design reference, not a building-code assertion. Dimensions may be tuned after the first host-backed scene is measured, but the first manifestation must preserve the large, open, double-height character.

### Spatial character

- One continuous central volume with generous clear floor area. Do not subdivide the first room into a corridor or a maze of small galleries.
- A visible ceiling plane and structural rhythm that make the full 6 m height legible from the arrival point.
- Long views across the 40 m span and 28 m depth. The visitor should be able to identify the far side of the room and several exhibit destinations.
- Real floor, wall, ceiling, structural, and lighting elements with coherent material response.
- A clear entrance threshold and an arrival/orientation landmark.
- Perimeter exhibit zones and freestanding podiums, leaving circulation space around each object.
- Human-scale references: doors, railings where appropriate, seating, display plinths, and podium heights.
- A restrained architectural palette. Use light, contrast, material changes, and spatial composition to guide attention rather than filling every surface with labels.
- Accessibility and comfortable navigation are design constraints, not later polish.

### First layout (top-down intent)

Coordinates are in metres. Origin is the southwest interior corner; +X runs east across the 40 m width, +Z runs north through the 28 m depth. The host's world coordinate convention is authoritative and may map these axes differently.

| Element | Approximate center (X, Z) | Initial footprint / intent |
|---|---:|---|
| Main entrance / arrival | (20, 1.5) | 6 m clear approach |
| Orientation landmark | (20, 7) | Low, visible from entrance |
| Welcome podium | (20, 10) | Freestanding, approachable from all sides |
| Castle Sieges booth zone | (7, 19) | Perimeter exhibit with its own display composition |
| Exhibit View podium | (20, 19) | Shared control station for the selected exhibit |
| Curator / Provenance podium | (33, 19) | Perimeter research station |
| Open circulation zone | (20, 14) | Keep the central route unobstructed |

These are layout anchors, not hard-coded runtime transforms. Final transforms, collision volumes, approach distances, and navigation surfaces belong to the host/scene composition path. Keep the entrance-to-center-to-exhibits route legible and provide enough clearance to approach and leave each podium without clipping through exhibits.

## 2. Visitor experience loop

1. **Arrive inside the Grand Hall.** The visitor begins at human height, facing into the open volume. The initial view should reveal the ceiling height, room breadth, orientation landmark, and at least two exhibit destinations.
2. **Orient.** A Welcome podium and architectural cues explain the room and show available destinations without blocking the view.
3. **Explore.** The visitor moves and looks independently, chooses a route, and approaches an exhibit. Movement/look input is not conflated with GUI activation.
4. **Focus a podium.** The host identifies the physical target and establishes the appropriate interaction/focus context. The podium's semantic GUI surface becomes operable.
5. **Operate controls.** A real GUI action is dispatched through the host's authorization boundary. The exhibit or museum state changes, and the visitor sees an acknowledgement or updated value.
6. **Inspect.** The visitor can examine the displayed content's source and revision, distinguish evidence from interpretation/reconstruction, and understand what a control changed.
7. **Leave and return.** Focus and capture end cleanly. The same stable podium/exhibit identities and session-owned state remain coherent when the visitor returns.

Provide an accessible 2D route to the same essential actions and information. It is an alternate manifestation of the same Experience semantics, not a second museum definition.

## 3. Podiums: physical objects with GUI control surfaces

A podium is an authored exhibit-control object, not merely a screen mesh. Each podium definition needs:

- A stable Experience-owned semantic identity.
- Its exhibit or museum capability relationship.
- An authored placement reference and orientation.
- A physical approach/interaction region supplied by the host.
- One or more GUI semantic trees/surfaces, each with stable surface and target identity.
- Explicit action identifiers and declared input/value contracts.
- A host-dispatched action boundary, authorization result, and visible acknowledgement.
- Accessible labels and an equivalent 2D presentation path.
- A content/artifact revision reference for the data it exposes.

The GUI tree is not baked into a screenshot or treated as an uninteractive texture. A world-space surface is the manifestation of GUI semantics on a host-owned physical target. The host owns hit testing, focus, capture, cancellation, authorization, and command routing.

The first adapter seam is implemented in `src/HistoryMuseum.GuiIntegration/MuseumGuiWorldSurfaceBinding.cs`. It preserves the Museum's `SurfaceKey` and `TargetKey`, requires the host to provide the GUI content-root identity and full world-surface placement, and delegates exact-root/unique-target membership proof to GUI's `GuiWorldSurfaceTargetBinding.TryCreate`. The adapter can produce a `GuiInteractionIntent` carrying those validated identities. It deliberately does not claim that a physical hit occurred, that the current host tree revision is still active, or that the visitor is authorized. The host remains responsible for those checks and all physical placement conversion.

### Initial podium catalogue

#### A. Welcome / Museum Guide

Purpose: visitor orientation and navigation.

Initial useful controls:
- Select an available exhibit destination.
- Show a concise room map / orientation view.
- Return to the Grand Hall from a booth.
- Toggle concise guidance versus expanded accessible instructions.

A destination control must navigate to a registered Experience destination; do not make a button that only changes its own label.

#### B. Castle Sieges

Purpose: operate the existing Castle Sieges booth and inspect its sourced content.

Initial useful controls:
- Choose chronology, glossary, place/fortification, or source-inspection view when those views are available.
- Filter claims by evidence/provenance classification.
- Select an existing stable Castle Siege scene object for inspection.
- Open source details for a claim.

The podium must reuse [Castle Sieges exhibit design](exhibits/CastleSieges/EXHIBIT_DESIGN.md) and the Castle Siege Experience's stable identities. It must not invent historical facts or imply an experiment exists when no Physics-backed output is connected.

#### C. Exhibit View Controls

Purpose: operate the actual selected exhibit presentation.

Initial useful controls:
- Change to a supported observer/viewpoint preset.
- Toggle a supported content layer or exhibit element's visibility.
- Choose a comparison view only when both compared data sets exist.
- Reset to the exhibit's declared default view.

A control is enabled only when its capability is supported by the active exhibit and host. The result must be visible in the rendered exhibit state and acknowledged. No fake toggles.

#### D. Curator / Provenance

Purpose: make trust and interpretation inspectable.

Initial useful controls:
- Inspect the exact content/artifact revision being displayed.
- Inspect a claim's source and source location.
- Filter or distinguish documented evidence, scholarly interpretation, uncertainty/dispute, and illustrative reconstruction.
- Show whether a displayed element is historical evidence, fictional canon, authored interpretation, or experiment output.

This station reads provenance from the owning content/artifact contracts. It does not become a new historical database.

## 4. GUI manifestation rules

- Use GUI's semantic tree and existing world-surface contracts.
- Every visible actionable control must have a real action target and a host-owned dispatch path.
- Stable target identity must survive re-rendering when the semantic target remains the same; replaced/stale trees must not accept old interactions.
- Focus, begin/update/commit/cancel, capture, and teardown must follow the existing FSM_UserIO and host lifecycle contracts.
- A visitor should be able to operate a podium without first opening a separate GUI editor.
- GUI should appear on multiple physical objects and in multiple contexts across the museum, not just on one kiosk.
- Use world-space scale, contrast, spacing, and type size that remain readable at human viewing distance. Never rely on tiny text.
- Noninteractive labels and display content must remain distinguishable from actionable controls.
- Provide equivalent accessible controls in 2D and expose meaningful semantic labels.
- If a capability is not implemented, omit it or mark it unavailable. Never imply success for a no-op.

## 5. Workshop ownership and collaboration

| Repository / system | Contribution to this Experience | Must not take over |
|---|---|---|
| Experiences / History Museum | Room/exhibit intent, podium identities and relationships, visitor journey, authored content references, maturity/evidence declarations | Player controller, renderer, GUI runtime, physics engine, global data store |
| AnyApp / WebApp / MyVR | Player/observer state, locomotion/look, input acquisition, collision/reachability, spatial hit testing, focus/capture/cancel, session lifecycle, host authorization | Museum canon or exhibit content authority |
| FSM_UserIO | Platform-neutral semantic interaction intent and lifecycle contracts | Device polling, platform input acquisition, host authorization |
| GUI | Semantic controls, composition, accessibility, world-surface descriptors, GUI diagnostics | Scene geometry, locomotion, physical hit testing, command authorization |
| Renderer | Observer-relative representation, visibility/fidelity policy, materials, frame policy | Experience authoring or GUI command routing |
| Visualize | Scene composition/geometry realization and presentation execution | A competing scene graph/renderer or museum-specific camera |
| FSM_API | Appropriate state-machine lifecycle/orchestration where the owning domain requires it | Duplicate domain logic or host input acquisition |
| StoryBuilder | Canonical authored arrival, place/scene/beat continuity and visitor guidance | Runtime camera, scene rendering, or GUI semantics |
| MicroBundleDomain / MicroBundleRepository / FSM_COS | Canonical artifact identity, immutable retrieval, dependency resolution, and composition | A second private registry or duplicate artifact identity system |
| Castle Siege / historical content | Stable authored scene identities and reviewed historical claims/sources | Museum layout or host interaction |
| Physics | Actual simulation outputs for explicitly labeled experiments | Historical claims or illustrative reconstructions |
| DataWarehouse | Curated collection indexing/analytics only when a measured workload needs it | Source-of-truth historical claims, artifact identity, or content revision |
| CiAi | Exact-source build/test/evidence and governed publication | Bypassing repository gates |

Contributions should be made in their owning repositories and linked back to the museum issue. The museum consumes these capabilities; it does not clone them.



## 5A. First authored 3D placement schedule

The initial architectural blockout is now represented by `GrandHallSpatialLayout.CreateInitial()` in `src/HistoryMuseum/GrandHallSpatialLayout.cs`. This is a source-owned placement schedule, not a general-purpose scene graph. Each placement carries a stable object identity, semantic architectural role, local center, positive dimensions, yaw, and a logical `ContentKey`. It deliberately contains no camera, draw commands, renderer resource IDs, mesh data, GUI runtime, or host policy.

The first schedule includes the 40 m × 28 m floor and ceiling planes, four enclosing walls, four perimeter columns, and one physical podium placement for every podium in `GrandHallDefinition`. The podium centers and X/Z footprints are derived from the authored room definition, so the layout does not fork podium identity or position. The initial podium blockout height is 1.2 m. The stable source identity is `history-museum.grand-hall`, revision 1, in `history-museum.grand-hall.local-right-handed-y-up` metres.

The `ContentKey` values are logical references only; they do not assert that corresponding mesh/material assets have been authored, packaged, or resolved. The next consumer adapter must map this source into the existing Renderer-owned scene input and Visualize-owned manifestation contracts, preserve stable entity/resource provenance, and fail closed when required content is unavailable. Do not silently equate `GrandHallSpatialLayout`, Renderer `RenderSceneSnapshot`, and Visualize `VisualizerSceneSnapshot`: they have different owners and purposes.

Tests in `tests/HistoryMuseum.Tests/GrandHallSpatialLayoutTests.cs` cover stable source metadata, the 40 × 28 × 6 m envelope, architectural placements, podium identity/anchor/footprint preservation, and rejection of missing, duplicate, malformed, or incomplete content. This proves authored placement data only—not a running walkable room, resolved meshes, GPU output, or executable podium controls.

## 6. First executable vertical slice

The first proof is deliberately narrow:

1. A host-backed first-person player can enter the actual 40 × 28 × 6 m room and perceive its full spatial scale.
2. The player can walk, turn, and look independently using the shared host and FSM_UserIO path.
3. The scene is authored as Experience content and manifested through the existing Renderer → Visualize path.
4. At least three podiums exist as distinct physical objects with stable identities and live GUI surfaces.
5. Welcome, Castle Sieges, and Exhibit View each expose at least one meaningful, implemented action.
6. Each accepted action changes authoritative host/exhibit state and yields a visible acknowledgement.
7. The player can approach, focus, operate, leave, and return without stale target or stuck capture state.
8. An accessible 2D route exposes the same essential actions.
9. Evidence records exact source revisions, host/browser, tests, and limitations. A browser proof is not automatically proof of desktop-native or headset behavior.

### Required test coverage

- Room envelope and podium placements remain within the declared interior bounds.
- Podium and GUI surface identities resolve to the intended semantic targets.
- Wrong-root, missing-target, duplicate-target, and stale-revision interactions are rejected.
- Begin/update/commit/cancel sequences preserve the host interaction lifecycle.
- Focus loss, pointer cancellation, leaving interaction range, scene replacement, and teardown release capture safely.
- Unauthorized commands do not mutate exhibit state.
- Authorized commands produce the declared state transition and acknowledgement.
- Repeated approach/leave cycles do not duplicate subscriptions or lose state.
- 2D accessible actions and world-space controls reach the same domain action contract.

## 7. Explicit non-goals for the first room

- No museum-owned FPS engine, camera controller, physics solver, scene graph, renderer, GUI runtime, or global database.
- No Three.js or competing rendering framework.
- No screenshot-based interaction, fake buttons, decorative-only podium controls presented as live, or unverified success states.
- No requirement to build the whole Siege Wing before the first room is inhabitable.
- No Quest/VR support claim until tested through an actual supported MyVR session.
- No NuGet publication, master mutation, branch deletion, branch creation, or release-gate bypass.

## 8. Coordination references

- [Grand Hall implementation issue #107](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/107)
- [FPS Holodeck destination contract #79](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79)
- [AnyApp shared first-person host #75](https://github.com/TrentBest/AnyApp/issues/75)
- [GUI in-world Foundry #112](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/112)
- [Visualize scene-content contract #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61)
- [Visualize browser manifestation #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62)
- [FSM_UserIO interaction lifecycle #15](https://github.com/TrentBest/FSM_UserIO/issues/15)
- [StoryBuilder continuity #21](https://github.com/TrentBest/StoryBuilder/issues/21)

---

The design is ready to be consumed by the owning runtime repositories. It is not a claim that those runtime capabilities have already been integrated.
