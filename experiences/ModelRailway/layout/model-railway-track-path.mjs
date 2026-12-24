const finite = Number.isFinite;
const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};
const distance3 = (a, b) => Math.hypot(b.x-a.x, b.y-a.y, b.z-a.z);

/**
 * Creates an immutable, metre-based 3D polyline path with arc-length sampling.
 * This is a geometry/domain contract: it does not compile meshes or simulate forces.
 */
export function createRailwayTrackPath({ pathId, points, closed = false } = {}) {
  if (typeof pathId !== "string" || !pathId.trim()) throw new TypeError("A stable track path identity is required.");
  if (!Array.isArray(points) || points.length < 2) throw new RangeError("A track path requires at least two points.");
  const normalized = points.map((point, index) => {
    if (!point || ![point.x, point.y ?? 0, point.z].every(finite)) {
      throw new TypeError(`Track path point ${index} must contain finite x, optional y, and z coordinates.`);
    }
    return { x: point.x, y: point.y ?? 0, z: point.z };
  });
  if (closed && normalized.length < 3) throw new RangeError("A closed track path requires at least three points.");
  const segments = [];
  let totalLengthMetres = 0;
  const segmentCount = normalized.length - 1 + (closed ? 1 : 0);
  for (let i = 0; i < segmentCount; i++) {
    const a = normalized[i];
    const b = normalized[(i + 1) % normalized.length];
    const lengthMetres = distance3(a, b);
    if (lengthMetres <= 1e-9) throw new RangeError(`Track path segment ${i} has zero length.`);
    const tangent = { x: (b.x-a.x)/lengthMetres, y: (b.y-a.y)/lengthMetres, z: (b.z-a.z)/lengthMetres };
    segments.push({ startMetres: totalLengthMetres, lengthMetres, from: a, to: b, tangent });
    totalLengthMetres += lengthMetres;
  }
  return freeze({
    schema: "singularity.model-railway-track-path.v1",
    pathId, coordinateFrame: "railway-world", spatialUnit: "metres", closed,
    points: normalized, segments, totalLengthMetres,
  });
}

/** Samples position and normalized 3D tangent at an arc-length distance. */
export function sampleRailwayTrackPath(path, distanceMetres) {
  if (!path || path.schema !== "singularity.model-railway-track-path.v1") throw new TypeError("A validated railway track path is required.");
  if (!finite(distanceMetres)) throw new TypeError("Track distance must be finite.");
  const d = path.closed
    ? ((distanceMetres % path.totalLengthMetres) + path.totalLengthMetres) % path.totalLengthMetres
    : Math.max(0, Math.min(path.totalLengthMetres, distanceMetres));
  let segment = path.segments.find(item => d < item.startMetres + item.lengthMetres);
  if (!segment) segment = path.segments[path.segments.length - 1];
  const t = Math.max(0, Math.min(1, (d - segment.startMetres) / segment.lengthMetres));
  return freeze({
    distanceMetres: d,
    position: {
      x: segment.from.x + (segment.to.x-segment.from.x)*t,
      y: segment.from.y + (segment.to.y-segment.from.y)*t,
      z: segment.from.z + (segment.to.z-segment.from.z)*t,
    },
    tangent: { ...segment.tangent },
  });
}
