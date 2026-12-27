# Model Railway — HO turnout geometry milestone

The warehouse showcase now compiles a three-leg static HO turnout demonstrator. The geometry has a common approach toe and two distinct exits: a straight route and a diverging route. Each leg exports separate rail and sleeper meshes in local metre coordinates, using the same 16.5 mm nominal HO gauge profile as the starter track.

The demonstrator is rendered as a small, freestanding engineering display in front of the freight-yard installation. It is deliberately separate from the active train route so the scene does not imply that a branch is routable when the controller still owns one closed mainline route.

## Implemented

- Explicit approach, straight-route, and diverging-route centerlines.
- Shared-toe validation and distinct route-exit validation.
- Parametric rail and sleeper meshes for all three legs.
- Finite-coordinate, degenerate-segment, and malformed-path rejection.
- Renderer scene export for the display plinth, rails, and sleepers.
- Manifest provenance describing the display placement and its static-only status.

## Not claimed

This is not yet an operating turnout or a physical freight siding connected to the train's route graph. It does not yet model moving switch blades, a frog, electrical isolation, throw controls, route reservation, occupancy detection, or a Physics/controller branch-selection command. The freight stop markers remain mainline operating markers, not sidings.

## Next engineering steps

1. Add turnout-specific rail details (switch blades, stock rails, closure rails, and frog) with explicit geometry and clearance tests.
2. Extend the track-layout topology to support a three-port turnout and branch connectivity without weakening closed-loop validation for ordinary two-port pieces.
3. Add route selection and occupancy-aware branch traversal to the Physics-owned train controller.
4. Move the demonstrator geometry into the freight-yard benchwork as a real connected siding, then add a loading platform and visible cargo transfer.

The current geometry is an inspectable rendering milestone, not evidence of a functioning railway turnout.
