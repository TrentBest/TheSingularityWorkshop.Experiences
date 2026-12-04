![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Capsule Clinic presentation integration

This project is the Experience-owned bridge between Capsule Clinic's authoritative snapshot and the generic Renderer → Visualize → GUI.SVG presentation path.

## Responsibilities

- Convert a captured `CapsuleArenaSnapshot` or session-issued `CapsuleClinicPresentationSnapshot` into deterministic Renderer draw commands and a Visualize resource catalog.
- Preserve the authoritative source revision with the exact snapshot through the render-frame factory; the snapshot-only compatibility path deliberately carries no invented revision.
- Preserve the four-pane layout, settled cell colors, and active capsule segments in the detailed interactive representation.
- Build a distinct coarse semantic representation by aggregating each 2×2 board region into one tile. Occupied regions retain one representative capsule silhouette/color; active capsule motion is intentionally omitted from this far-field view.
- Adapt either Renderer frame to Visualize and manifest it through GUI.SVG.
- Return the SVG as a string for the browser host or integration tests.

The detailed frame uses `RendererRepresentation.Interactive`. The coarse frame uses `RendererRepresentation.Semantic`, contains fewer commands, and is built from the same immutable presentation snapshot and source revision. The coarse output is a lower-detail semantic summary, not a pixel-equivalent replacement for interactive detail.

The `CapsuleClinicLocalSession` owns the monotonic source revision. It starts at revision 1 and advances only after an accepted authoritative intent; rejected and unrecognized intents leave it unchanged. `CapturePresentationSnapshot()` captures the revision and arena snapshot together. The browser host uses this envelope for `/api/state` and `/api/arena.svg`, and returns the revision with intent responses.

The current browser slice exposes accepted intents as its only mutation boundary. If simulation ticks or round replacement are later exposed, those authoritative mutation paths must advance this same revision contract. Per-player accepted-command sequences are not global source revisions.

The coarse factory currently prepares a separate frame; it does not yet schedule or commit a live observer-driven handoff. The browser route remains on the detailed interactive representation until the Renderer handoff is wired to a real observer/view revision and validated coverage result. No GPU, pixel-equivalence, or performance claim is made.

It does **not** own the session, advance rules, accept player intents, or make gameplay decisions. Those remain in the Experiences domain and browser host.

## Source dependencies

The integration currently links the in-development source repositories instead of depending on an unpublished package. By default it expects the Visualize checkout at `VisualizeSource/` beside the Experiences repository root. Visualize in turn expects Renderer at `VisualizeSource/integrations/RendererAdapter/RendererSource/` and GUI at `VisualizeSource/integrations/GuiSvg/GuiSource/`. The browser workflow provisions these paths explicitly.

This source-linked arrangement is an integration proof, not a claim that the cross-repository package distribution story is finished.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
