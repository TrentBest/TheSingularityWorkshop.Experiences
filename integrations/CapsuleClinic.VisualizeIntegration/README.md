![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Capsule Clinic presentation integration

This project is the Experience-owned bridge between Capsule Clinic's authoritative snapshot and the generic Renderer → Visualize → GUI.SVG presentation path.

## Responsibilities

- Convert a captured `CapsuleArenaSnapshot` or session-issued `CapsuleClinicPresentationSnapshot` into deterministic Renderer draw commands and a Visualize resource catalog.
- Preserve the authoritative source revision with the exact snapshot through the render-frame factory; the snapshot-only compatibility path deliberately carries no invented revision.
- Assign board-cell and active-segment entity IDs from pane, coordinate, and semantic role rather than traversal order.
- Project the session capture into an immutable Renderer `RenderSceneSnapshot` with a revision-matched resource catalog, then export it through `RendererFrameSubmissionExporter.ExportSnapshot` using host-supplied observer identity and revision.
- Preserve the four-pane layout, settled cell colors, and active capsule segments in the detailed interactive representation.
- Build a distinct coarse semantic representation by aggregating each 2×2 board region into one tile. Occupied regions retain one representative capsule silhouette/color; active capsule motion is intentionally omitted from this far-field view.
- Adapt either Renderer frame to Visualize and manifest it through GUI.SVG.
- Return the SVG as a string for the browser host or integration tests.

The `CapsuleClinicRenderSceneSnapshotFactory` is the source-owned scene projection seam. It builds its `RenderSceneSnapshot` and `VisualizerResourceCatalog` from one `CapsuleClinicPresentationSnapshot`, declares the exact geometry/material resource kinds, and refuses commands without stable entity IDs and semantic roles. Its `Export` method passes the host's `RenderView`, observer ID, and observer revision to the existing browser-v1 exporter. The integration test covers an unrecognized intent (same source revision), an accepted intent (new source revision), stable board-cell IDs, resource resolution, wrong-kind/missing-resource rejection, exact provider-to-snapshot identity binding, and two exact observer-provenance envelopes. This is a CPU-side immutable snapshot/export proof, not a GPU or browser-pixel proof.

The detailed frame uses `RendererRepresentation.Interactive`. The coarse frame uses `RendererRepresentation.Semantic`, contains fewer commands, and is built from the same immutable presentation snapshot and source revision. The coarse output is a lower-detail semantic summary, not a pixel-equivalent replacement for interactive detail.

The `CapsuleClinicLocalSession` owns the monotonic source revision and stamps captures with the authoritative room ID as their source identity. It starts at revision 1 and advances only after an accepted authoritative intent; rejected and unrecognized intents leave it unchanged. `CapturePresentationSnapshot()` captures the revision and arena snapshot together. The browser host uses this envelope for `/api/state` and `/api/arena.svg`, and returns the revision with intent responses.

The current browser slice exposes accepted intents as its only mutation boundary. If simulation ticks or round replacement are later exposed, those authoritative mutation paths must advance this same revision contract. Per-player accepted-command sequences are not global source revisions.

The browser's `/api/arena.svg` endpoint now uses `CapsuleClinicRepresentationHandoff`:
- The coarse semantic frame is the initially visible representation.
- The detailed interactive frame is staged separately with the same source revision and a fixed browser-view revision.
- An independent Renderer geometry bucket issues a refresh ticket. A superseded ticket is rejected without replacing the coarse frame.
- The detailed candidate can commit only after the bucket accepts its output, the candidate is ready, the caller confirms complete four-pane viewport coverage, and source/observer revisions still match.
- The browser host prepares outside the session lock, then reacquires the lock and compares the candidate against the live session source revision immediately before commit. An accepted intent during preparation therefore prevents stale promotion.
- If preparation, coverage, or revision validation fails, the coarse frame remains selected.

The browser currently has one fixed four-pane arena viewport, identified by observer revision 1. If viewport geometry or observer movement becomes configurable, the host must own and advance this revision and establish coverage for that new view before allowing promotion. This is a synchronous CPU/SVG handoff proof, not an animated fade, GPU proof, pixel-equivalence proof, or performance claim.

It does **not** own the session, advance rules, accept player intents, or make gameplay decisions. Those remain in the Experiences domain and browser host.

## Source dependencies

The integration currently links the in-development source repositories instead of depending on an unpublished package. By default it expects the Visualize checkout at `VisualizeSource/` beside the Experiences repository root. Visualize in turn expects Renderer at `VisualizeSource/integrations/RendererAdapter/RendererSource/` and GUI at `VisualizeSource/integrations/GuiSvg/GuiSource/`. The browser workflow provisions these paths explicitly.

This source-linked arrangement is an integration proof, not a claim that the cross-repository package distribution story is finished.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
