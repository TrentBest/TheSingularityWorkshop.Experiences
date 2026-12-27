import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";

const finite = Number.isFinite;
const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};

/**
 * Compile a static three-leg HO turnout as separate approach, straight-route,
 * and diverging-route rail/sleeper meshes. Centerlines are local metres.
 *
 * This is physical visual geometry only: it does not claim switch-blade motion,
 * frog engineering, electrical isolation, or a train-routing graph.
 */
export function createHoTurnoutMesh({
  approachCenterline,
  straightCenterline,
  divergingCenterline,
  ...trackProfile
}) {
  const paths = [
    ["approach", approachCenterline],
    ["straight", straightCenterline],
    ["diverging", divergingCenterline],
  ];
  for (const [name, centerline] of paths) {
    if (!Array.isArray(centerline) || centerline.length < 2) {
      throw new TypeError("Turnout " + name + " centerline requires at least two points.");
    }
    for (const [index, point] of centerline.entries()) {
      if (!point || !finite(point.x) || !finite(point.z)
        || (point.y !== undefined && !finite(point.y))) {
        throw new TypeError("Turnout " + name + " point " + index + " must have finite coordinates.");
      }
    }
  }

  const approach = createHoTrackMesh({ centerline: approachCenterline, ...trackProfile });
  const straight = createHoTrackMesh({ centerline: straightCenterline, ...trackProfile });
  const diverging = createHoTrackMesh({ centerline: divergingCenterline, ...trackProfile });
  const toe = approachCenterline.at(-1);
  const straightToe = straightCenterline[0];
  const divergingToe = divergingCenterline[0];
  const tolerance = 1e-6;
  const samePoint = (a, b) => Math.hypot(
    a.x - b.x,
    (a.y ?? 0) - (b.y ?? 0),
    a.z - b.z
  ) <= tolerance;
  if (!samePoint(toe, straightToe) || !samePoint(toe, divergingToe)) {
    throw new RangeError("Turnout approach endpoint must meet both route centerlines at one common toe.");
  }
  const straightEnd = straightCenterline.at(-1);
  const divergingEnd = divergingCenterline.at(-1);
  if (samePoint(straightEnd, divergingEnd)) {
    throw new RangeError("Turnout straight and diverging routes must terminate at distinct locations.");
  }
  const routeSeparationMetres = Math.hypot(
    straightEnd.x - divergingEnd.x,
    (straightEnd.y ?? 0) - (divergingEnd.y ?? 0),
    straightEnd.z - divergingEnd.z
  );
  return freeze({
    schema: "singularity.model-railway-turnout-mesh.v1",
    representationScale: "HO",
    spatialUnit: "metres",
    coordinateFrame: "turnout-local",
    gaugeMetres: approach.gaugeMetres,
    toeMetres: { x: toe.x, y: toe.y ?? 0, z: toe.z },
    routeSeparationMetres,
    legs: [
      { role: "approach", mesh: approach },
      { role: "straight-route", mesh: straight },
      { role: "diverging-route", mesh: diverging },
    ],
    totalRailPathLengthMetres: approach.totalLengthMetres
      + straight.totalLengthMetres + diverging.totalLengthMetres,
    evidenceClass: "parametric-static-turnout-track-geometry-no-moving-switch-or-routing-logic",
  });
}
