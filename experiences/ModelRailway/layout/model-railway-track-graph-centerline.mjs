import { validateTrackLayout } from "./model-railway-layout.mjs";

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
  const layoutValidation = validateTrackLayout(layout);
  if (!layoutValidation.valid) {
    throw new RangeError("Track layout is invalid: " + layoutValidation.errors.map(error => error.message).join(" "));
  }
  if (typeof graphRoute.startPlacementId !== "string" || typeof graphRoute.destinationPlacementId !== "string") {
    throw new TypeError("Graph route endpoints must identify track placements.");
  }
  const startPlacement = layout.placements.find(item => item.placementId === graphRoute.startPlacementId);
  const destinationPlacement = layout.placements.find(item => item.placementId === graphRoute.destinationPlacementId);
  if (!startPlacement || !destinationPlacement) {
    throw new RangeError("Graph route endpoints must exist in the current layout.");
  }
  if (typeof graphRoute.startEntryPortId !== "string"
    || !startPlacement.definition.ports.some(port => port.id === graphRoute.startEntryPortId)) {
    throw new RangeError("Graph route start connector must belong to its start placement.");
  }
  if (!layoutValidation.connections.has(graphRoute.startPlacementId + "/" + graphRoute.startEntryPortId)) {
    throw new RangeError("Graph route start connector is not connected to another track placement.");
  }
  if (!graphRoute.steps.length && graphRoute.startPlacementId !== graphRoute.destinationPlacementId) {
    throw new RangeError("An empty graph route must start and end on the same placement.");
  }
  if (!graphRoute.steps.length) {
    throw new RangeError("A graph centreline requires at least one traversed track edge.");
  }
  for (const [index, step] of graphRoute.steps.entries()) {
    if (!step || step.layoutRevision !== layout.revision) {
      throw new RangeError("Graph route contains a missing or stale step.");
    }
    const placement = layout.placements.find(item => item.placementId === step.fromPlacementId);
    if (!placement || !placement.definition.ports.some(port => port.id === step.entryPortId)
      || !placement.definition.ports.some(port => port.id === step.exitPortId)) {
      throw new RangeError("Graph route step references an unknown placement connector.");
    }
    if (index === 0 && (step.fromPlacementId !== graphRoute.startPlacementId
      || step.entryPortId !== graphRoute.startEntryPortId)) {
      throw new RangeError("Graph route steps do not begin at the declared start connector.");
    }
    if (index > 0) {
      const previous = graphRoute.steps[index - 1];
      if (step.fromPlacementId !== previous.toPlacementId
        || step.entryPortId !== previous.nextEntryPortId) {
        throw new RangeError("Graph route steps are not connector-contiguous.");
      }
    }
    const connectedKey = layoutValidation.connections.get(step.fromPlacementId + "/" + step.exitPortId);
    if (connectedKey !== step.toPlacementId + "/" + step.nextEntryPortId) {
      throw new RangeError("Graph route step does not follow a physical track connector.");
    }
  }
  if (graphRoute.steps.length
    && graphRoute.steps.at(-1).toPlacementId !== graphRoute.destinationPlacementId) {
    throw new RangeError("Final graph step does not reach the declared route destination.");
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
    const connectedExit = layoutValidation.connections.get(step.fromPlacementId + "/" + step.exitPortId);
    const expectedNext = step.toPlacementId + "/" + step.nextEntryPortId;
    if (connectedExit !== expectedNext) {
      throw new RangeError("Graph route exit does not match the physical layout connector graph.");
    }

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
