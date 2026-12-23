# Model Railway Renderer / Visualize integration

This project is the first concrete CPU-side bridge from Model Railway mesh assets to the existing Workshop Renderer and Visualize contracts.

## What it does

- Accepts one revisioned source scene plus the observer view/revision supplied by the host.
- Requires explicit, non-zero numeric mappings for semantic entity IDs, part IDs, geometry resources, and material resources. It never hashes or truncates string identities.
- Converts metre-based XYZ position/index buffers into VisualizerGeometry snapshots and registers them in VisualizerResourceCatalog.
- Registers explicit linear-color material snapshots.
- Builds a Renderer RenderSceneSnapshot whose resources are typed and stamped with the exact source revision.
- Creates a Renderer frame from the supplied host view and observer revision.
- Adapts the frame with provenance, resolves all Visualize resources and draw ranges, and exports visualize.browser-submission.v1.

## Current limits

The adapter input is a typed host boundary; a runtime that reads the JavaScript Model Railway asset objects must map their source IDs and arrays into these records. It does not yet deserialize the JS files itself, own a browser loop, or prove a visible browser/WebGPU presentation. The browser submission JSON is a real, validated transport output—not proof that a train is already rendered on screen.

The current Visualize v1 geometry snapshot exposes position, normal, UV, and vertex color, while its browser exporter transports position-only geometry and material base color. This bridge derives vertex normals from triangle winding and supplies zero UVs / white vertex colors. It fails closed for malformed, degenerate, or unreferenced mesh vertices. A future richer exporter can preserve authored normals/UVs without changing the source provenance boundary.

Near/mid/far selection is expected to happen before this adapter: the host supplies only the parts selected for the current observer tier. The adapter does not pretend that a tier label alone reduces geometry. The host must supply a fresh frame after tier selection and retain the exact source and observer revisions.

## Source dependencies

The project links the current Visualize RendererAdapter project rather than depending on an unpublished package. The default Visualize checkout path is VisualizeSource/ beside the Experiences repository root. The Visualize checkout must contain its Renderer source at VisualizeSource/TheSingularityWorkshop.Renderer/. CI provisions both source repositories at those exact paths.

## Verification

tests/ModelRailway.VisualizeIntegration.Tests checks source/observer provenance, browser transport export, resource resolution, stable entity/part identity, missing identity rejection, invalid index rejection, and material identity consistency.

This is a source integration proof. It is not yet a live browser host, a GPU performance benchmark, a manufacturer-accurate rolling-stock model, or a playable railway.
