const finite = Number.isFinite;

/**
 * Deterministic HO route presets in railway-world metres.
 * The over-under preset is a single continuous figure-eight route whose two
 * geometric crossings occupy different elevations; the transitions are graded.
 */
export function createRailwayLayoutPreset(layoutId = "oval", { sampleCount = 192 } = {}) {
  if (!Number.isSafeInteger(sampleCount) || sampleCount < 48 || sampleCount > 4096 || sampleCount % 2 !== 0) {
    throw new RangeError("Layout sample count must be an even integer from 48 through 4096.");
  }
  if (!["oval", "figure-eight", "over-under"].includes(layoutId)) {
    throw new RangeError("Unknown railway layout preset: " + layoutId);
  }
  const points = Array.from({ length: sampleCount }, (_, index) => {
    const t = index / sampleCount * Math.PI * 2;
    if (layoutId === "oval") {
      return Object.freeze({ x: 1.2 + 0.96 * Math.cos(t), y: 0, z: 0.6 + 0.42 * Math.sin(t) });
    }
    const x = 1.2 + 0.82 * Math.sin(t);
    const z = 0.6 + 0.34 * Math.sin(2 * t);
    const y = layoutId === "over-under" ? 0.12 * (1 + Math.cos(t)) / 2 : 0;
    return Object.freeze({ x, y, z });
  });
  if (points.some(point => ![point.x, point.y, point.z].every(finite))) {
    throw new Error("Preset generation produced non-finite track coordinates.");
  }
  return Object.freeze({
    layoutId,
    points: Object.freeze(points),
    closedCenterline: Object.freeze([...points, points[0]]),
    maximumElevationMetres: Math.max(...points.map(point => point.y)),
    minimumElevationMetres: Math.min(...points.map(point => point.y)),
    evidenceClass: "authored-parametric-layout-preset-not-a-manufacturer-track-plan",
  });
}
