import { createTrackPieceDefinition } from "./model-railway-layout.mjs";

const finite = Number.isFinite;
const DEFAULT_CURVE_SEGMENT_RADIANS = Math.PI / 36;
const DEFAULT_ENVELOPE_MARGIN_METRES = 0.02;

function freeze(value) {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
}

function positive(value, name) {
  if (!finite(value) || value <= 0) throw new RangeError(name + " must be finite and positive.");
}

function boundsFor(points, margin) {
  const xs = points.map(point => point.x);
  const zs = points.map(point => point.z);
  return {
    minX: Math.min(...xs) - margin,
    minZ: Math.min(...zs) - margin,
    maxX: Math.max(...xs) + margin,
    maxZ: Math.max(...zs) + margin,
  };
}

function validateIdentity(partId, scaleId) {
  if (typeof partId !== "string" || !partId.trim()) throw new TypeError("A stable track part identity is required.");
  if (scaleId !== "HO") throw new RangeError("This geometry factory currently authors HO track only.");
}

function buildPiece({ partId, kind, points, entryHeadingRadians, exitHeadingRadians, envelopeMarginMetres }) {
  const definition = createTrackPieceDefinition({
    partId,
    scaleId: "HO",
    ports: [
      { id: "entry", x: points[0].x, z: points[0].z, headingRadians: entryHeadingRadians },
      { id: "exit", x: points.at(-1).x, z: points.at(-1).z, headingRadians: exitHeadingRadians },
    ],
    bounds: boundsFor(points, envelopeMarginMetres),
  });
  const geometryBinding = {
    placementId: partId,
    routes: [{
      fromPortId: "entry",
      toPortId: "exit",
      points: points.map(point => ({ x: point.x, y: point.y ?? 0, z: point.z })),
    }],
  };
  return freeze({
    schema: "singularity.model-railway-ho-track-piece-geometry.v1",
    partId,
    scaleId: "HO",
    kind,
    spatialUnit: "metres",
    coordinateFrame: "piece-local",
    definition,
    geometryBinding,
    centerline: geometryBinding.routes[0].points,
    centerlineLengthMetres: points.slice(1).reduce((sum, point, index) => {
      const prior = points[index];
      return sum + Math.hypot(point.x - prior.x, (point.y ?? 0) - (prior.y ?? 0), point.z - prior.z);
    }, 0),
    envelopeMarginMetres,
    evidenceClass: "original-parametric-visual-geometry-not-manufacturer-product-specification",
  });
}

/**
 * Creates an original HO straight track piece with explicit local centreline,
 * connector ports, and conservative sleeper-envelope bounds.
 */
export function createHoStraightTrackPiece({
  partId,
  scaleId = "HO",
  lengthMetres,
  envelopeMarginMetres = DEFAULT_ENVELOPE_MARGIN_METRES,
} = {}) {
  validateIdentity(partId, scaleId);
  positive(lengthMetres, "Straight length");
  positive(envelopeMarginMetres, "Envelope margin");
  return buildPiece({
    partId,
    kind: "straight",
    points: [{ x: 0, y: 0, z: 0 }, { x: 0, y: 0, z: lengthMetres }],
    entryHeadingRadians: Math.PI,
    exitHeadingRadians: 0,
    envelopeMarginMetres,
  });
}

/**
 * Creates an original constant-radius HO curve. The path starts tangent to +Z;
 * handedness is -1 for a left-hand curve and +1 for a right-hand curve.
 * Sweep is authored in radians and sampled at no more than five-degree steps.
 */
export function createHoCurvedTrackPiece({
  partId,
  scaleId = "HO",
  radiusMetres,
  sweepRadians,
  handedness = -1,
  maximumSegmentRadians = DEFAULT_CURVE_SEGMENT_RADIANS,
  envelopeMarginMetres = DEFAULT_ENVELOPE_MARGIN_METRES,
} = {}) {
  validateIdentity(partId, scaleId);
  positive(radiusMetres, "Curve radius");
  positive(maximumSegmentRadians, "Maximum curve segment angle");
  positive(envelopeMarginMetres, "Envelope margin");
  if (!finite(sweepRadians) || sweepRadians <= 1e-6 || sweepRadians > Math.PI) {
    throw new RangeError("Curve sweep must be positive, finite, and no greater than 180 degrees.");
  }
  if (handedness !== -1 && handedness !== 1) throw new RangeError("Curve handedness must be -1 (left) or 1 (right).");
  if (maximumSegmentRadians > Math.PI / 12) {
    throw new RangeError("Curve sampling cannot exceed a 15-degree segment.");
  }
  const magnitude = sweepRadians;
  const segments = Math.ceil(magnitude / maximumSegmentRadians);
  if (!Number.isSafeInteger(segments) || segments > 10_000) {
    throw new RangeError("Curve sampling would generate an unsafe number of centreline points.");
  }
  const points = Array.from({ length: segments + 1 }, (_, index) => {
    const angle = magnitude * index / segments;
    const x = handedness * radiusMetres * (1 - Math.cos(angle));
    return {
      x: x === 0 ? 0 : x,
      y: 0,
      z: radiusMetres * Math.sin(angle),
    };
  });
  return buildPiece({
    partId,
    kind: "constant-radius-curve",
    points,
    entryHeadingRadians: Math.PI,
    exitHeadingRadians: handedness * magnitude,
    envelopeMarginMetres,
  });
}
