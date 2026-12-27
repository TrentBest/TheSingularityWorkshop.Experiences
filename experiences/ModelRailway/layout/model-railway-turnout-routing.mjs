const POSITIONS = Object.freeze(["straight", "diverging"]);

const requireId = (value, label) => {
  if (typeof value !== "string" || !value.trim()) {
    throw new TypeError(`${label} must be a non-empty string.`);
  }
  return value;
};

const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};

/**
 * Defines the three external connector identities and the two legal internal
 * routes of a model-railway turnout. Geometry and track-piece placement remain
 * owned by the layout/Renderer layers; this module owns route intent only.
 */
export function createTurnoutDefinition({
  turnoutId,
  approachPortId,
  straightPortId,
  divergingPortId,
}) {
  const ids = [
    requireId(turnoutId, "Turnout identity"),
    requireId(approachPortId, "Approach port identity"),
    requireId(straightPortId, "Straight port identity"),
    requireId(divergingPortId, "Diverging port identity"),
  ];
  if (new Set(ids).size !== ids.length) {
    throw new RangeError("Turnout and port identities must be unique.");
  }
  return freeze({
    schema: "singularity.model-railway-turnout.v1",
    turnoutId: ids[0],
    ports: {
      approach: ids[1],
      straight: ids[2],
      diverging: ids[3],
    },
    positions: POSITIONS,
  });
}

/** Creates an immutable, revisioned turnout position snapshot. */
export function createTurnoutState(definition, {
  revision = 1,
  position = "straight",
} = {}) {
  if (!definition || definition.schema !== "singularity.model-railway-turnout.v1") {
    throw new TypeError("A Model Railway turnout definition is required.");
  }
  if (!Number.isSafeInteger(revision) || revision < 1) {
    throw new RangeError("Turnout revision must be a positive safe integer.");
  }
  if (!POSITIONS.includes(position)) {
    throw new RangeError("Turnout position must be straight or diverging.");
  }
  return freeze({
    schema: "singularity.model-railway-turnout-state.v1",
    turnoutId: definition.turnoutId,
    ports: { ...definition.ports },
    revision,
    position,
  });
}

/**
 * Changes the selected route using optimistic revision control. Repeating the
 * current position is idempotent and does not manufacture a new revision.
 */
export function setTurnoutPosition(state, position, {
  expectedRevision = state?.revision,
} = {}) {
  if (!state || state.schema !== "singularity.model-railway-turnout-state.v1") {
    throw new TypeError("A Model Railway turnout state is required.");
  }
  if (!Number.isSafeInteger(expectedRevision) || expectedRevision !== state.revision) {
    throw new RangeError("Turnout state revision is stale.");
  }
  if (!POSITIONS.includes(position)) {
    throw new RangeError("Turnout position must be straight or diverging.");
  }
  if (position === state.position) return state;
  if (state.revision === Number.MAX_SAFE_INTEGER) {
    throw new RangeError("Turnout revision cannot advance beyond the safe integer limit.");
  }
  return freeze({ ...state, revision: state.revision + 1, position });
}

/**
 * Resolves a legal movement through the selected route. A train may enter from
 * the approach only toward the selected branch, or trail from that selected
 * branch toward the approach. The unselected branch is deliberately blocked.
 */
export function resolveTurnoutTransition(state, entryPortId) {
  if (!state || state.schema !== "singularity.model-railway-turnout-state.v1") {
    throw new TypeError("A Model Railway turnout state is required.");
  }
  requireId(entryPortId, "Entry port identity");

  const selectedExit = state.position === "straight"
    ? state.ports.straight
    : state.ports.diverging;
  const selectedEntry = selectedExit;
  let exitPortId;

  if (entryPortId === state.ports.approach) {
    exitPortId = selectedExit;
  } else if (entryPortId === selectedEntry) {
    exitPortId = state.ports.approach;
  } else if (entryPortId === state.ports.straight || entryPortId === state.ports.diverging) {
    throw new RangeError("Turnout route is not aligned for the requested branch movement.");
  } else {
    throw new RangeError("Entry port does not belong to this turnout.");
  }

  return freeze({
    schema: "singularity.model-railway-turnout-transition.v1",
    turnoutId: state.turnoutId,
    turnoutRevision: state.revision,
    selectedPosition: state.position,
    entryPortId,
    exitPortId,
  });
}
