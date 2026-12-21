# Model Railway layout kernel

This directory contains host-neutral layout-authoring contracts for the first HO trainset.

- Track part identities are separate from placed instances.
- Geometry is supplied by the selected track-part record in metres; this module does not invent manufacturer dimensions.
- Table bounds and conservative transformed track-piece envelopes are checked. Envelope overlap is rejected as an initial clearance safeguard; this may conservatively reject some curved arrangements whose bounding boxes overlap even when their rail centerlines do not.
- Connector ports carry local positions and tangent headings. Hermit's snap proposal aligns opposing connector tangents and validates the resulting placement against table bounds.
- Proposals are immutable and do not change the layout. The Experience commits only an explicit, valid proposal.
- A closed-loop predicate requires a connected cycle, exactly two ports per piece, and every connector paired once.
- This is layout geometry/connectivity only. It does not render track, prove electrical continuity, simulate train motion, or replace Physics.

The first tests use a synthetic quarter-curve fixture solely to prove the geometry contract. It is not a purchasable HO track specification. Physical model-locomotive motion is tracked separately in [Physics #87](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/87); the first playable trainset is tracked in [Experiences #92](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/92).
