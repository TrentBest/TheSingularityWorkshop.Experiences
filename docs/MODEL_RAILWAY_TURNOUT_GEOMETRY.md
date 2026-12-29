# Model Railway — HO turnout engineering milestone

The warehouse showcase contains a three-leg HO turnout demonstrator. Its common approach toe and two distinct exits (straight and diverging) are represented as separate rail and sleeper meshes in local metre coordinates, using the same 16.5 mm nominal HO gauge profile as the starter track.

The visible demonstrator remains a freestanding engineering display in front of the freight-yard installation. It is intentionally separate from the active train route: the existence of branch geometry must not be mistaken for a physically integrated, controller-driven freight siding.

## Implemented: geometry

- Explicit approach, straight-route, and diverging-route centerlines.
- Shared-toe validation and distinct route-exit validation.
- Parametric rail and sleeper meshes for all three legs.
- Finite-coordinate, degenerate-segment, and malformed-path rejection.
- Renderer scene export for the display plinth, rails, and sleepers.
- Manifest provenance describing the display placement and static visual status.

## Implemented: domain routing prototype

The operating-domain layer now goes beyond the static mesh:

- `model-railway-turnout-routing.mjs` defines stable turnout/port identities, immutable versioned state, straight/diverging position, and optimistic revision checks.
- Train reservations are exclusive. The reserving train alone may traverse or release the turnout; a held reservation prevents route changes.
- Repeated commands are idempotent, stale revisions fail closed, and movement through an unselected branch is rejected.
- `model-railway-turnout-track-graph.mjs` binds turnout state to a validated three-port physical layout and resolves the next connected graph edge or a route through the currently aligned graph.
- Deterministic Node tests cover identity validation, position changes, stale commands, exclusive reservation, release ownership, and branch traversal.

These modules establish route intent and deterministic graph traversal. They do **not** yet prove that a moving Physics train consumes the resolved graph step or that the visible turnout animates to match it.

## Explicit integration gaps

- No moving switch blades, stock-rail/closure-rail contact, frog detail, electrical isolation, or actuator/throw animation is claimed by the current display mesh.
- Turnout state is currently an immutable domain snapshot in the JavaScript routing module; it is not yet authoritative FSM_API state.
- The route graph prototype is not yet connected end-to-end to the Physics-owned train controller, GUI controls, FSM_REST commands, or a persisted/replayable operating event stream.
- Block occupancy, signal aspects, route reservations across multiple blocks, interlocking, and competing-train conflict resolution remain to be integrated.
- The freight stop markers remain mainline operating markers, not physical sidings.

## Next engineering steps

1. Connect the validated graph-step contract to the Physics-owned train controller so branch traversal changes actual train movement without teleportation.
2. Promote switch, block, reservation, and interlocking state into the existing FSM_API authority; do not create a parallel state engine.
3. Expose validated read/command operations through FSM_REST and GUI semantic controls, with deterministic rejection and audit/replay events.
4. Add occupancy-aware multi-block route reservation and conflict tests before enabling competing trains.
5. Extend turnout rail details and animate the visible blades from the same authoritative state.
6. Move the demonstrator into the freight-yard benchwork as a connected siding, then add a loading platform and visible cargo transfer.

The current milestone is a static rendered turnout plus a tested domain-routing prototype. It is not yet an end-to-end operating turnout driven by the Physics controller.
