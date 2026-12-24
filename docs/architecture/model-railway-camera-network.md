# Model Railway Camera and Display Network

## Intent

The railway is a three-dimensional place that can be explored from trackside, from a locomotive cab, and through cameras installed around the layout. Physical displays in that world can show those camera views. A camera network is part of the authored experience, not a separate surveillance product or an unrelated dashboard.

## Player-facing example

A bridge-and-tunnel district has three cameras:

1. **Approach** watches a train enter the canyon and approach the bridge.
2. **Bridge** watches the train cross the span.
3. **Tunnel exit** watches it emerge on the far side.

A single wall display can cycle through these views in authored order. A second display can show all three at once. A synchronized display group can advance the displays together as the train enters the approach zone, reaches the bridge, and exits the tunnel. The player can walk up to either display in first person and inspect the live simulated view.

## Domain contracts

Keep these as manifest-authored, stable-ID domain records:

- **Camera** — identity, 3D pose, projection/FOV, clipping bounds, capture cadence/budget, enabled state, optional route-zone association.
- **Display** — identity, 3D pose, physical dimensions/aspect ratio, surface/material identity, feed layout, enabled state.
- **Feed** — camera identity, sequence order, optional transition duration, optional event/zone trigger.
- **Display group** — member display identities, synchronization policy, shared sequence/trigger state.

A display layout should support:
- one selected camera;
- an ordered sequence that cycles or advances on a trigger;
- a multi-view grid with a bounded number of feeds.

A display group may synchronize the same feed, different feeds, or a shared sequence across multiple physical display surfaces.

## Deterministic playback semantics

Train-zone events should be derived from route progress and stable zone identities, not from frame timing. Define behavior for:
- approach, enter, remain, exit and re-enter;
- pause while inside a zone;
- reverse through a zone;
- multiple trains entering the same zone;
- missing/disabled cameras and displays.

The first implementation should use deterministic host-side scene snapshots and authored camera transforms. It must not claim physical camera hardware, video streaming, or shared GPU texture support unless those capabilities are actually implemented and verified.

## 3D and rendering boundary

Camera pose, display pose, track elevation, bridge/tunnel geometry and train poses all belong to the same 3D world coordinate system. A feed is a view of the current scene state from a camera transform. An in-world display is geometry whose surface is driven by the selected feed output.

Reuse Workshop Renderer and Visualize frame/submission contracts. Do not introduce Three.js, Unity, or a parallel renderer. Capture cadence and view count must be budgeted; cameras should be updated according to authored priority and distance/focus policy rather than blindly rendered at full rate.

## Suggested implementation sequence

1. Define and validate manifest contracts for cameras, displays, feeds and groups.
2. Add deterministic route-zone events and sequence state.
3. Add camera pose/projection transforms against the shared 3D scene snapshot.
4. Add a small bridge/tunnel district with three camera positions.
5. Render one camera feed on one in-world display surface.
6. Add ordered sequence playback and a multi-view wall.
7. Add synchronized display groups and deterministic reverse/pause behavior.
8. Add FPS placement and inspection tools.

## Verification

Tests should cover stable identity, reference validation, transform validity, bounded feed count, sequence ordering, synchronization, event replay, pause/reverse semantics, and deterministic snapshots. Browser Pages should demonstrate a small bridge/tunnel scene with multiple viewpoints before claiming support in other hosts.

## Tracking

- Camera/display network: Issue #undefined
- Track plans and elevation: Issues #96 and #92
- Free camera, FPS and living environment: Issue #98
- Prototype mega-yard: Issue #97

## GUI ownership boundary

Do not implement a railway-specific screen/UI renderer. The Workshop GUI repository already specifies the semantic vocabulary we should consume: subject, representation, view, viewport, presentation surface, camera and transforms. See [GUI Spatial Contracts](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/master/docs/GUI_SPATIAL_CONTRACTS.md), [GUI Spatial Domain](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/master/docs/GUI_SPATIAL_DOMAIN.md), and [Manifest Boundary](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/master/docs/MANIFEST_BOUNDARY.md).

The current GUI implementation status is important: these spatial contracts are specified, but typed executable spatial surface/view/viewport contracts, camera contracts, serialization, data binding and capability negotiation are not yet stable Core APIs. Core currently provides a recursive `GuiNode` semantic tree. Therefore Model Railway must not claim that a complete in-world GUI surface is already available. The cross-repository contract work is tracked in [GUI Issue #114](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/114).

Target ownership:
- Model Railway world/experience: stable attachment identity, local 3D transform, physical dimensions, camera observation references, feed sequencing and train-zone events.
- GUI.Core: semantic view, viewport, presentation surface and interaction intent, through the reusable spatial contract being defined in GUI #114.
- Renderer / Visualize / host adapter: actual manifestation and rendering of the GUI surface in the 3D world.

Physical display dimensions are world units, not CSS pixels. The experience requests a GUI surface attached to a world entity and supplies the view content; it does not implement text, controls, hit testing or a second UI renderer.
