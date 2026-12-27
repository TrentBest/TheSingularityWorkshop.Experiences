import { validateTrackLayout } from "./model-railway-layout.mjs";
import { resolveTurnoutTransition } from "./model-railway-turnout-routing.mjs";

const requireId = (value, label) => {
  if (typeof value !== "string" || !value.trim()) {
    throw new TypeError(`${label} must be a non-empty string.`);
  }
  return value;
};

function findConnectedPort(layout, connectionKey) {
  for (const placement of layout.placements) {
    for (const port of placement.definition.ports) {
      const key = `${placement.placementId}/${port.id}`;
      if (key === connectionKey) return { placementId: placement.placementId, portId: port.id };
    }
  }
  return null;
}

/**
 * Advances one track-graph edge from the piece a train has entered.
 *
 * Ordinary two-port pieces pass movement to their other port. Three-port
 * pieces must have an explicit turnout-state binding; their internal route is
 * resolved by the turnout interlocking contract. Both external connectors
 * must exist in the validated physical layout graph.
 */
export function resolveTrackGraphStep(layout, turnoutBindings, {
  placementId,
  entryPortId,
  trainId,
} = {}) {
  requireId(placementId, "Current placement identity");
  requireId(entryPortId, "Entry port identity");
  if (!layout || !Array.isArray(layout.placements)) {
    throw new TypeError("A track layout snapshot is required.");
  }
  if (!Array.isArray(turnoutBindings)) {
    throw new TypeError("Turnout bindings must be an array.");
  }

  const validation = validateTrackLayout(layout);
  if (!validation.valid) {
    throw new RangeError(`Track layout is invalid: ${validation.errors.map(error => error.message).join(" ")}`);
  }

  const placement = layout.placements.find(item => item.placementId === placementId);
  if (!placement) throw new RangeError("Current track placement does not exist.");
  const entry = placement.definition.ports.find(port => port.id === entryPortId);
  if (!entry) throw new RangeError("Entry port does not belong to the current track placement.");

  const entryKey = `${placementId}/${entryPortId}`;
  if (!validation.connections.has(entryKey)) {
    throw new RangeError("Train entry port is not connected to another track placement.");
  }

  const bindings = new Map();
  for (const binding of turnoutBindings) {
    if (!binding || typeof binding.placementId !== "string" || !binding.state) {
      throw new TypeError("Each turnout binding needs a placement identity and state.");
    }
    if (bindings.has(binding.placementId)) {
      throw new RangeError("A track placement cannot have multiple turnout states.");
    }
    bindings.set(binding.placementId, binding.state);
  }

  const turnoutState = bindings.get(placementId);
  let exitPortId;
  let turnoutTransition = null;

  if (turnoutState) {
    const declaredPortIds = Object.values(turnoutState.ports ?? {});
    const physicalPortIds = placement.definition.ports.map(port => port.id);
    if (turnoutState.schema !== "singularity.model-railway-turnout-state.v1"
      || placement.definition.ports.length !== 3
      || declaredPortIds.length !== 3
      || new Set(declaredPortIds).size !== 3
      || physicalPortIds.some(id => !declaredPortIds.includes(id))
      || declaredPortIds.some(id => !physicalPortIds.includes(id))) {
      throw new RangeError("Turnout state ports must map one-to-one to the three physical turnout connectors.");
    }
    turnoutTransition = resolveTurnoutTransition(turnoutState, entryPortId, { trainId });
    exitPortId = turnoutTransition.exitPortId;
  } else {
    if (placement.definition.ports.length !== 2) {
      throw new RangeError("Multi-port track pieces require an explicit turnout-state binding.");
    }
    exitPortId = placement.definition.ports.find(port => port.id !== entryPortId).id;
  }

  const exitKey = `${placementId}/${exitPortId}`;
  const connectedKey = validation.connections.get(exitKey);
  if (!connectedKey) {
    throw new RangeError("Selected track exit is not connected to another track placement.");
  }
  const next = findConnectedPort(layout, connectedKey);
  if (!next) throw new RangeError("Track graph connection references an unknown external port.");

  return Object.freeze({
    schema: "singularity.model-railway-track-graph-step.v1",
    layoutRevision: layout.revision,
    fromPlacementId: placementId,
    entryPortId,
    exitPortId,
    toPlacementId: next.placementId,
    nextEntryPortId: next.portId,
    turnoutTransition,
  });
}


/**
 * Follows the currently aligned physical graph from a start connector to a
 * destination placement. Switch positions are treated as authoritative; this
 * planner does not throw switches or silently reroute around an interlocking.
 */
export function resolveTrackGraphRoute(layout, turnoutBindings, {
  startPlacementId,
  startEntryPortId,
  destinationPlacementId,
  trainId,
  maxSteps,
} = {}) {
  requireId(startPlacementId, "Route start placement identity");
  requireId(startEntryPortId, "Route start entry port identity");
  requireId(destinationPlacementId, "Route destination placement identity");
  if (!layout || !Array.isArray(layout.placements)) {
    throw new TypeError("A track layout snapshot is required.");
  }
  if (!Array.isArray(turnoutBindings)) {
    throw new TypeError("Turnout bindings must be an array.");
  }
  const validation = validateTrackLayout(layout);
  if (!validation.valid) {
    throw new RangeError(`Track layout is invalid: ${validation.errors.map(error => error.message).join(" ")}`);
  }
  const destination = layout.placements.find(item => item.placementId === destinationPlacementId);
  if (!destination) throw new RangeError("Route destination placement does not exist.");
  const start = layout.placements.find(item => item.placementId === startPlacementId);
  if (!start) throw new RangeError("Route start placement does not exist.");
  const startEntry = start.definition.ports.find(port => port.id === startEntryPortId);
  if (!startEntry) throw new RangeError("Entry port does not belong to the route start placement.");
  if (!validation.connections.has(`${startPlacementId}/${startEntryPortId}`)) {
    throw new RangeError("Route start entry port is not connected to another track placement.");
  }
  const stepLimit = maxSteps ?? layout.placements.reduce(
    (count, item) => count + item.definition.ports.length,
    0,
  );
  if (!Number.isSafeInteger(stepLimit) || stepLimit < 1) {
    throw new RangeError("Route step limit must be a positive safe integer.");
  }

  let currentPlacementId = startPlacementId;
  let currentEntryPortId = startEntryPortId;
  const visited = new Set();
  const steps = [];

  if (currentPlacementId === destinationPlacementId) {
    return Object.freeze({
      schema: "singularity.model-railway-track-graph-route.v1",
      layoutRevision: layout.revision,
      startPlacementId,
      startEntryPortId,
      destinationPlacementId,
      trainId: trainId ?? null,
      steps: Object.freeze(steps),
      visitedStates: Object.freeze([]),
    });
  }

  while (steps.length < stepLimit) {
    const stateKey = `${currentPlacementId}/${currentEntryPortId}`;
    if (visited.has(stateKey)) {
      throw new RangeError("Selected track graph route enters a cycle before reaching its destination.");
    }
    visited.add(stateKey);

    const step = resolveTrackGraphStep(layout, turnoutBindings, {
      placementId: currentPlacementId,
      entryPortId: currentEntryPortId,
      trainId,
    });
    steps.push(step);

    if (step.toPlacementId === destinationPlacementId) {
      return Object.freeze({
        schema: "singularity.model-railway-track-graph-route.v1",
        layoutRevision: layout.revision,
        startPlacementId,
        startEntryPortId,
        destinationPlacementId,
        trainId: trainId ?? null,
        steps: Object.freeze(steps),
        visitedStates: Object.freeze([...visited]),
      });
    }

    currentPlacementId = step.toPlacementId;
    currentEntryPortId = step.nextEntryPortId;
  }

  throw new RangeError("Selected track graph route exceeded its step limit before reaching the destination.");
}
