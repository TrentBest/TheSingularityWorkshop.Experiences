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
    occupancy: null,
  });
}

function requireCurrentRevision(state, expectedRevision) {
  if (!Number.isSafeInteger(expectedRevision) || expectedRevision !== state.revision) {
    throw new RangeError("Turnout state revision is stale.");
  }
  if (state.revision === Number.MAX_SAFE_INTEGER) {
    throw new RangeError("Turnout revision cannot advance beyond the safe integer limit.");
  }
}

/**
 * Reserves the turnout for one train. A second train cannot acquire an occupied
 * turnout; repeated reservation by the owner is idempotent.
 */
export function reserveTurnoutForTrain(state, trainId, {
  expectedRevision = state?.revision,
} = {}) {
  if (!state || state.schema !== "singularity.model-railway-turnout-state.v1") {
    throw new TypeError("A Model Railway turnout state is required.");
  }
  requireId(trainId, "Train identity");
  if (!Number.isSafeInteger(expectedRevision) || expectedRevision !== state.revision) {
    throw new RangeError("Turnout state revision is stale.");
  }
  if (state.occupancy?.trainId === trainId) return state;
  if (state.occupancy) throw new RangeError("Turnout is already reserved by another train.");
  requireCurrentRevision(state, expectedRevision);
  return freeze({ ...state, revision: state.revision + 1, occupancy: { trainId } });
}

/** Releases a turnout only for the train that currently owns its reservation. */
export function releaseTurnoutFromTrain(state, trainId, {
  expectedRevision = state?.revision,
} = {}) {
  if (!state || state.schema !== "singularity.model-railway-turnout-state.v1") {
    throw new TypeError("A Model Railway turnout state is required.");
  }
  requireId(trainId, "Train identity");
  if (!Number.isSafeInteger(expectedRevision) || expectedRevision !== state.revision) {
    throw new RangeError("Turnout state revision is stale.");
  }
  if (!state.occupancy) return state;
  if (state.occupancy.trainId !== trainId) {
    throw new RangeError("Only the reserving train may release this turnout.");
  }
  requireCurrentRevision(state, expectedRevision);
  return freeze({ ...state, revision: state.revision + 1, occupancy: null });
}

/**
 * Changes the selected route using optimistic revision control. Repeating the
 * current position is idempotent and does not manufacture a new revision.
 * A different route cannot be selected while a train owns the turnout.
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
  if (state.occupancy) throw new RangeError("Turnout route cannot change while occupied by a train.");
  requireCurrentRevision(state, expectedRevision);
  return freeze({ ...state, revision: state.revision + 1, position });
}

/**
 * Resolves a legal movement through the selected route. A train may enter from
 * the approach only toward the selected branch, or trail from that selected
 * branch toward the approach. The unselected branch is deliberately blocked.
 */
export function resolveTurnoutTransition(state, entryPortId, { trainId } = {}) {
  if (!state || state.schema !== "singularity.model-railway-turnout-state.v1") {
    throw new TypeError("A Model Railway turnout state is required.");
  }
  requireId(entryPortId, "Entry port identity");
  if (state.occupancy && state.occupancy.trainId !== trainId) {
    throw new RangeError("Turnout is reserved by another train.");
  }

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
    trainId: state.occupancy?.trainId ?? trainId ?? null,
    entryPortId,
    exitPortId,
  });
}
