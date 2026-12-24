# Model Railway Renderer / Visualize integration

This project is the CPU-side bridge from Model Railway mesh assets to the existing Workshop Renderer and Visualize contracts.

## What it does

- Accepts one revisioned source scene plus the observer view/revision supplied by the host.
- Requires explicit, non-zero numeric mappings for semantic entity IDs, part IDs, geometry resources, and material resources. It never hashes or truncates string identities.
- Converts metre-based XYZ position/index buffers into VisualizerGeometry snapshots and registers them in VisualizerResourceCatalog.
- Registers explicit linear-color material snapshots.
- Builds a Renderer RenderSceneSnapshot whose resources are typed and stamped with the exact source revision.
- Creates a Renderer frame from the supplied host view and observer revision.
- Adapts the frame with provenance, resolves all Visualize resources and draw ranges, and exports visualize.browser-submission.v1.

## Observer-selected geometry

The Model Railway showcase input now preserves each authored mesh part's near/mid/far membership. The host measures each rolling-stock entity from the declared overhead observer and calls the sibling Renderer `ObserverRepresentationPolicy` through `ModelRailwayObserverDetailSelector`. The policy maps its Event Horizons to near, mid, and far authored tiers. The host filters out parts not authored for the selected tier before it creates the Renderer scene snapshot.

This is actual geometry selection: a far-tier locomotive does not submit near-only doors, glazing, or other omitted parts. Rails and sleepers remain resident at all tiers as structural layout geometry. The Renderer representation value is also carried on each submitted entity part. The showcase logs per-tier part counts and per-vehicle decisions so the build can be audited.

## Current limits

The observer is currently the fixed overhead camera used by the Pages showcase. Tier selection is made during deterministic scene generation; the browser's moving train pose updates do not yet trigger camera movement or a new tier-selection pass. A later interactive camera should advance its observer revision and request a fresh selected frame. The current browser submission is a real, validated transport output, not proof of GPU performance or manufacturer-accurate rolling stock.

The current Visualize v1 geometry snapshot exposes position, normal, UV, and vertex color, while its browser exporter transports position-only geometry and material base color. This bridge derives vertex normals from triangle winding and supplies zero UVs / white vertex colors. It fails closed for malformed, degenerate, or unreferenced mesh vertices. A future richer exporter can preserve authored normals/UVs without changing the source provenance boundary.

## Source dependencies

The project links the current Visualize RendererAdapter project rather than depending on an unpublished package. The default Visualize checkout path is VisualizeSource/ beside the Experiences repository root. The Visualize checkout must contain its Renderer source at VisualizeSource/TheSingularityWorkshop.Renderer/. CI provisions both source repositories at those exact paths.

## Verification

`tests/ModelRailway.VisualizeIntegration.Tests` checks source/observer provenance, browser transport export, resource resolution, stable entity/part identity, missing identity rejection, invalid index rejection, and material identity consistency. Observer detail selector tests cover near/mid/far boundaries, Renderer representation mapping, cadence, and invalid vectors.

This is a source integration proof. It is not yet a GPU performance benchmark, a manufacturer-accurate rolling-stock model, or a fully interactive camera-driven railway.
