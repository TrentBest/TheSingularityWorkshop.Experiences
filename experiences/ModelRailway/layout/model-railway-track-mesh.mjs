const finite = Number.isFinite;
const normalize = vector => {
  const length = Math.hypot(vector.x, vector.y, vector.z);
  if (length <= 1e-12) throw new RangeError("Track frame contains a degenerate axis.");
  return { x: vector.x / length, y: vector.y / length, z: vector.z / length };
};
const cross = (a, b) => ({
  x: a.y * b.z - a.z * b.y,
  y: a.z * b.x - a.x * b.z,
  z: a.x * b.y - a.y * b.x,
});

function positive(value, name) {
  if (!finite(value) || value <= 0) throw new RangeError(name + " must be finite and positive.");
}

/** Build a stable orthonormal track frame, including steep grades and vertical segments. */
function trackFrame(tangent) {
  const forward = normalize(tangent);
  const worldUp = { x: 0, y: 1, z: 0 };
  let lateralCandidate = cross(forward, worldUp);
  if (Math.hypot(lateralCandidate.x, lateralCandidate.y, lateralCandidate.z) <= 1e-8) {
    lateralCandidate = cross(forward, { x: 0, y: 0, z: 1 });
  }
  const lateral = normalize(lateralCandidate);
  const up = normalize(cross(lateral, forward));
  return { forward, lateral, up };
}

function appendBox(target, center, frame, halfLength, halfWidth, halfHeight) {
  const corners = [
    [-1, -1, -1], [1, -1, -1], [1, -1, 1], [-1, -1, 1],
    [-1, 1, -1], [1, 1, -1], [1, 1, 1], [-1, 1, 1],
  ];
  const base = target.positions.length / 3;
  for (const [along, up, across] of corners) {
    target.positions.push(
      center.x + frame.forward.x * along * halfLength + frame.up.x * up * halfHeight + frame.lateral.x * across * halfWidth,
      center.y + frame.forward.y * along * halfLength + frame.up.y * up * halfHeight + frame.lateral.y * across * halfWidth,
      center.z + frame.forward.z * along * halfLength + frame.up.z * up * halfHeight + frame.lateral.z * across * halfWidth,
    );
  }
  const faces = [
    0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7,
    0, 1, 5, 0, 5, 4, 1, 2, 6, 1, 6, 5,
    2, 3, 7, 2, 7, 6, 3, 0, 4, 3, 4, 7,
  ];
  for (const index of faces) target.indices.push(base + index);
}

function pathMetrics(centerline) {
  const segments = [];
  let totalLength = 0;
  for (let i = 0; i < centerline.length - 1; i++) {
    const a = centerline[i], b = centerline[i + 1];
    const dx = b.x - a.x, dy = (b.y ?? 0) - (a.y ?? 0), dz = b.z - a.z;
    const length = Math.hypot(dx, dy, dz);
    if (length <= 1e-9) throw new RangeError("Centerline segment " + i + " has zero length.");
    const tangent = { x: dx / length, y: dy / length, z: dz / length };
    segments.push({ a, b, length, tangent, frame: trackFrame(tangent), start: totalLength });
    totalLength += length;
  }
  return { segments, totalLength };
}

function samplePath(metrics, distance) {
  const d = Math.max(0, Math.min(metrics.totalLength, distance));
  const segment = metrics.segments.find(item => d <= item.start + item.length) ?? metrics.segments.at(-1);
  const t = (d - segment.start) / segment.length;
  return {
    point: {
      x: segment.a.x + (segment.b.x - segment.a.x) * t,
      y: (segment.a.y ?? 0) + ((segment.b.y ?? 0) - (segment.a.y ?? 0)) * t,
      z: segment.a.z + (segment.b.z - segment.a.z) * t,
    },
    tangent: segment.tangent,
    frame: segment.frame,
  };
}

/**
 * Compiles an explicitly dimensioned HO track centerline into separate rail and sleeper meshes.
 * The 16.5 mm gauge is the NMRA HO nominal track gauge (inner rail faces). Cross-sections are
 * authored visual dimensions, not manufacturer rail or sectional-track specifications.
 */
export function createHoTrackMesh({
  centerline,
  gaugeMetres = 0.0165,
  railHeadWidthMetres,
  railHeightMetres,
  tieLengthMetres,
  tieWidthMetres,
  tieHeightMetres,
  tieSpacingMetres,
}) {
  if (!Array.isArray(centerline) || centerline.length < 2) throw new TypeError("Track centerline requires at least two points.");
  centerline.forEach((point, index) => {
    if (!point || !finite(point.x) || !finite(point.z) || (point.y !== undefined && !finite(point.y))) {
      throw new TypeError("Centerline point " + index + " must have finite x, z, and optional y coordinates.");
    }
  });
  positive(gaugeMetres, "Gauge");
  positive(railHeadWidthMetres, "Rail head width");
  positive(railHeightMetres, "Rail height");
  positive(tieLengthMetres, "Tie length");
  positive(tieWidthMetres, "Tie width");
  positive(tieHeightMetres, "Tie height");
  positive(tieSpacingMetres, "Tie spacing");

  const metrics = pathMetrics(centerline);
  const rails = { positions: [], indices: [] };
  const ties = { positions: [], indices: [] };
  const railCenterOffset = (gaugeMetres + railHeadWidthMetres) / 2;

  for (const segment of metrics.segments) {
    const midpoint = {
      x: (segment.a.x + segment.b.x) / 2,
      y: ((segment.a.y ?? 0) + (segment.b.y ?? 0)) / 2,
      z: (segment.a.z + segment.b.z) / 2,
    };
    for (const side of [-1, 1]) {
      appendBox(rails, {
        x: midpoint.x + segment.frame.lateral.x * railCenterOffset * side + segment.frame.up.x * railHeightMetres / 2,
        y: midpoint.y + segment.frame.lateral.y * railCenterOffset * side + segment.frame.up.y * railHeightMetres / 2,
        z: midpoint.z + segment.frame.lateral.z * railCenterOffset * side + segment.frame.up.z * railHeightMetres / 2,
      }, segment.frame, segment.length / 2, railHeadWidthMetres / 2, railHeightMetres / 2);
    }
  }

  const tieCount = Math.floor(metrics.totalLength / tieSpacingMetres) + 1;
  if (!Number.isSafeInteger(tieCount) || tieCount > 100_000) throw new RangeError("Tie spacing would generate an unsafe number of sleepers.");
  for (let i = 0; i <= tieCount; i++) {
    const distance = Math.min(i * tieSpacingMetres, metrics.totalLength);
    const { point, frame } = samplePath(metrics, distance);
    appendBox(ties, {
      x: point.x - frame.up.x * tieHeightMetres / 2,
      y: point.y - frame.up.y * tieHeightMetres / 2,
      z: point.z - frame.up.z * tieHeightMetres / 2,
    }, frame, tieWidthMetres / 2, tieLengthMetres / 2, tieHeightMetres / 2);
    if (distance === metrics.totalLength) break;
  }

  return Object.freeze({
    schema: "singularity.model-railway-track-mesh.v1",
    representationScale: "HO",
    coordinateFrame: "track-piece-local",
    spatialUnit: "metres",
    gaugeMetres,
    gaugeDefinition: "inner-rail-face-to-inner-rail-face",
    totalLengthMetres: metrics.totalLength,
    railCenterOffsetMetres: railCenterOffset,
    rails: Object.freeze({ positions: Object.freeze(rails.positions), indices: Object.freeze(rails.indices) }),
    sleepers: Object.freeze({ positions: Object.freeze(ties.positions), indices: Object.freeze(ties.indices) }),
    evidenceClass: "parametric-visual-geometry-not-manufacturer-product-specification",
  });
}
