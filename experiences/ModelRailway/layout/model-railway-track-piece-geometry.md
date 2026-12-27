# Original HO track-piece geometry

The Model Railway layout graph stores connector topology; this module supplies authored geometry for individual pieces. It currently creates reusable straight and constant-radius curve pieces in local metres.

## Straight piece

`createHoStraightTrackPiece({ partId, lengthMetres })` returns:
- an immutable HO track-piece definition with stable `entry` and `exit` ports;
- an explicit local centreline;
- a graph-centreline geometry binding;
- conservative rectangular bounds expanded by the configured envelope margin.

The path runs from local origin along +Z. Its entry port faces outward opposite the path direction; its exit port faces along the path direction.

## Constant-radius curve

`createHoCurvedTrackPiece({ partId, radiusMetres, sweepRadians, handedness })` authors an arc from a +Z entry tangent. The default handedness is -1 (left); +1 mirrors the curve to the right. The sweep is a positive angle; handedness selects the side of the curve. The curve is sampled at no more than five-degree angular intervals by default, with a hard 10,000-point safety bound. The endpoint connector heading is the actual exit tangent, not the chord heading.

A 0.4572 m radius (18 in) and 30-degree sweep are example design parameters, not a claim about any manufacturer's sectional-track product.

## Scope and evidence

The 16.5 mm HO nominal gauge remains a separate track-mesh concern. These piece definitions provide topology-compatible ports and authored centreline geometry; they do not certify NMRA clearances, turnout frog geometry, sectional-track compatibility, or manufacturer dimensions. The bounds are conservative layout envelopes, not exact rail clearance tests.

Turnouts remain a distinct multi-route piece and must supply one authored centreline per traversable port pair. No route chord is inferred from connector positions.
