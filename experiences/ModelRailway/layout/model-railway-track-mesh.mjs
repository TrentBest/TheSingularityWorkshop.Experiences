const finite = Number.isFinite;

function positive(value, name) {
  if (!finite(value) || value <= 0) throw new RangeError(`${name} must be finite and positive.`);
}

function appendBox(target, center, tangent, halfLength, halfWidth, halfHeight) {
  const lateral = { x: -tangent.z, z: tangent.x };
  const corners = [
    [-1, -1, -1], [1, -1, -1], [1, -1, 1], [-1, -1, 1],
    [-1, 1, -1], [1, 1, -1], [1, 1, 1], [-1, 1, 1],
  ];
  const base = target.positions.length / 3;
  for (const [along, up, across] of corners) {
    target.positions.push(
      center.x + tangent.x * along * halfLength + lateral.x * across * halfWidth,
      center.y + up * halfHeight,
      center.z + tangent.z * along * halfLength + lateral.z * across * halfWidth,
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
    if (Math.abs((b.y ?? 0) - (a.y ?? 0)) > 1e-9) {
      throw new RangeError("Track mesh compiler currently accepts level centerlines only; graded geometry needs a 3D sweep.");
    }
    const dx = b.x - a.x, dz = b.z - a.z;
    const length = Math.hypot(dx, dz);
    if (length <= 1e-9) throw new RangeError(`Centerline segment ${i} has zero length.`);
    const segment = { a, b, dx, dz, length, tangent: { x: dx / length, z: dz / length }, start: totalLength };
    segments.push(segment);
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
  };
}

/**
 * Compiles an explicitly dimensioned HO track centerline into separate rail and sleeper meshes.
 * The 16.5 mm gauge is the NMRA HO nominal track gauge (inner rail faces). Rail and sleeper
 * cross-sections remain explicit asset inputs; this function does not pretend to reproduce a
 * manufacturer's rail profile, tie dimensions, fasteners, or sectional-track geometry.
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
  if (!Array.isArray(centerline) || centerline.length < 2) {
    throw new TypeError("Track centerline requires at least two points.");
  }
  centerline.forEach((point, index) => {
    if (!point || !finite(point.x) || !finite(point.z) || (point.y !== undefined && !finite(point.y))) {
      throw new TypeError(`Centerline point ${index} must have finite x, z, and optional y coordinates.`);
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
    const lateral = { x: -segment.tangent.z, z: segment.tangent.x };
    for (const side of [-1, 1]) {
      appendBox(rails, {
        x: midpoint.x + lateral.x * railCenterOffset * side,
        y: midpoint.y + railHeightMetres / 2,
        z: midpoint.z + lateral.z * railCenterOffset * side,
      }, segment.tangent, segment.length / 2, railHeadWidthMetres / 2, railHeightMetres / 2);
    }
  }

  const tieCount = Math.floor(metrics.totalLength / tieSpacingMetres) + 1;
  if (!Number.isSafeInteger(tieCount) || tieCount > 100_000) {
    throw new RangeError("Tie spacing would generate an unsafe number of sleepers.");
  }
  for (let i = 0; i <= tieCount; i++) {
    const distance = Math.min(i * tieSpacingMetres, metrics.totalLength);
    const { point, tangent } = samplePath(metrics, distance);
    appendBox(ties, {
      x: point.x,
      y: point.y - tieHeightMetres / 2,
      z: point.z,
    }, { x: -tangent.z, z: tangent.x },
    tieLengthMetres / 2, tieWidthMetres / 2, tieHeightMetres / 2);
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
