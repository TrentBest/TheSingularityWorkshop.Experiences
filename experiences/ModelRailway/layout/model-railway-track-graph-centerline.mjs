import { getWorldPorts } from "./model-railway-layout.mjs";

const finite = Number.isFinite;
const distance3 = (a, b) => Math.hypot(
  a.x - b.x,
  (a.y ?? 0) - (b.y ?? 0),
  a.z - b.z,
);
const rotate = (point, angle) => ({
  x: point.x * Math.cos(angle) - point.z * Math.sin(angle),
  y: point.y ?? 0,
  z: point.x * Math.sin(angle) + point.z * Math.cos(angle),
});
const requireId = (value, label) => {
  if (typeof value !== "string" || !value.trim()) throw new TypeError(label + " is required.");
  return value;
};

/**
 * Compiles a topology route into an authored world-space centreline.
 *
 * Geometry is supplied separately from connector topology so the graph
 * planner never invents curves from port positions. Each placement binding
 * provides one or more local port-to-port paths; a path is reversed when the
 * train traverses it in the opposite direction. Missing or stale geometry
 * fails closed. The returned path is open and ends at the destination
 * connector; it is deliberately not wrapped into a closed loop.
 */
export function compileTrackGraphRouteCenterline(layout, graphRoute, geometryBindings, {
  endpointToleranceMetres = 0.002,
} = {}) {
  if (!layout || !Array.isArray(layout.placements)) throw new TypeError("A track layout snapshot is required.");
  if (!graphRoute || graphRoute.schema !== "singularity.model-railway-track-graph-route.v1"
    || !Array.isArray(graphRoute.steps)) throw new TypeError("A validated track graph route is required.");
  if (graphRoute.layoutRevision !== layout.revision) throw new RangeError("Track graph route is stale for this layout revision.");
  if (!Array.isArray(geometryBindings)) throw new TypeError("Track geometry bindings must be an array.");
  if (!finite(endpointToleranceMetres) || endpointToleranceMetres <= 0) {
    throw new RangeError("Endpoint tolerance must be a finite positive distance.");
  }

  const bindings = new Map();
  for (const binding of geometryBindings) {
    if (!binding || typeof binding.placementId !== "string" || !Array.isArray(binding.routes)) {
      throw new TypeError("Each geometry binding needs a placement identity and route array.");
    }
    if (bindings.has(binding.placementId)) throw new RangeError("A placement can have only one geometry binding.");
    bindings.set(binding.placementId, binding.routes);
  }

  const placements = new Map(layout.placements.map(placement => [placement.placementId, placement]));
  const points = [];
  const segments = [];

  for (const [index, step] of graphRoute.steps.entries()) {
    const placement = placements.get(step.fromPlacementId);
    if (!placement) throw new RangeError("Graph route references a missing source placement.");
    const entryPort = placement.definition.ports.find(port => port.id === step.entryPortId);
    const exitPort = placement.definition.ports.find(port => port.id === step.exitPortId);
    if (!entryPort || !exitPort) throw new RangeError("Graph route references an unknown piece connector.");

    const candidates = bindings.get(step.fromPlacementId) ?? [];
    const match = candidates.find(route =>
      (route.fromPortId === step.entryPortId && route.toPortId === step.exitPortId)
      || (route.fromPortId === step.exitPortId && route.toPortId === step.entryPortId));
    if (!match || !Array.isArray(match.points) || match.points.length < 2) {
      throw new RangeError("Authored centreline geometry is missing for " + step.fromPlacementId
        + " (" + step.entryPortId + " to " + step.exitPortId + ").");
    }

    const reversed = match.fromPortId === step.exitPortId;
    const localPoints = reversed ? [...match.points].reverse() : match.points;
    const first = localPoints[0], last = localPoints[localPoints.length - 1];
    if (!first || !last || ![first.x, first.z, last.x, last.z].every(finite)
      || localPoints.some(point => !point || !finite(point.x) || !finite(point.z)
        || (point.y !== undefined && !finite(point.y)))) {
      throw new TypeError("Authored centreline points must have finite x, y, and z coordinates.");
    }
    if (distance3(first, entryPort) > endpointToleranceMetres
      || distance3(last, exitPort) > endpointToleranceMetres) {
      throw new RangeError("Authored centreline endpoints do not match the traversed connector ports.");
    }

    const worldPoints = localPoints.map(point => {
      const rotated = rotate(point, placement.rotationRadians);
      return Object.freeze({
        x: rotated.x + placement.position.x,
        y: rotated.y,
        z: rotated.z + placement.position.z,
      });
    });
    const startIndex = points.length ? points.length - 1 : 0;
    if (points.length) {
      if (distance3(points.at(-1), worldPoints[0]) > endpointToleranceMetres) {
        throw new RangeError("Adjacent authored centrelines do not meet at their shared track connector.");
      }
      points.push(...worldPoints.slice(1));
    } else {
      points.push(...worldPoints);
    }
    segments.push(Object.freeze({
      stepIndex: index,
      placementId: step.fromPlacementId,
      entryPortId: step.entryPortId,
      exitPortId: step.exitPortId,
      startPointIndex: startIndex,
      endPointIndex: points.length - 1,
      reversed,
    }));
  }

  if (graphRoute.steps.length && points.length < 2) throw new RangeError("Compiled route needs at least two centreline points.");
  return Object.freeze({
    schema: "singularity.model-railway-track-graph-centerline.v1",
    layoutRevision: layout.revision,
    startPlacementId: graphRoute.startPlacementId,
    destinationPlacementId: graphRoute.destinationPlacementId,
    trainId: graphRoute.trainId ?? null,
    closed: false,
    points: Object.freeze(points),
    segments: Object.freeze(segments),
    terminalConnector: graphRoute.steps.length ? Object.freeze({
      placementId: graphRoute.steps.at(-1).toPlacementId,
      portId: graphRoute.steps.at(-1).nextEntryPortId,
    }) : null,
  });
}
