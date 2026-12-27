import test from "node:test";
import assert from "node:assert/strict";
import {
  createTurnoutDefinition,
  createTurnoutState,
  setTurnoutPosition,
  reserveTurnoutForTrain,
  releaseTurnoutFromTrain,
  resolveTurnoutTransition,
} from "./model-railway-turnout-routing.mjs";

const definition = createTurnoutDefinition({
  turnoutId: "yard-west-turnout",
  approachPortId: "approach",
  straightPortId: "mainline",
  divergingPortId: "yard-lead",
});

test("turnout definitions require four distinct stable identities", () => {
  assert.equal(definition.turnoutId, "yard-west-turnout");
  assert.throws(() => createTurnoutDefinition({
    turnoutId: "same", approachPortId: "same",
    straightPortId: "straight", divergingPortId: "diverging",
  }), /must be unique/);
});

test("turnout state is immutable, revisioned, and validates its initial position", () => {
  const state = createTurnoutState(definition);
  assert.equal(state.revision, 1);
  assert.equal(state.position, "straight");
  assert.ok(Object.isFrozen(state));
  assert.ok(Object.isFrozen(state.ports));
  assert.throws(() => createTurnoutState(definition, { revision: 0 }), /positive safe integer/);
  assert.throws(() => createTurnoutState(definition, { position: "both" }), /straight or diverging/);
});

test("approach movement follows only the selected straight route", () => {
  const state = createTurnoutState(definition, { position: "straight" });
  const movement = resolveTurnoutTransition(state, "approach");
  assert.equal(movement.exitPortId, "mainline");
  assert.equal(movement.turnoutRevision, 1);
  assert.throws(() => resolveTurnoutTransition(state, "yard-lead"), /not aligned/);
});

test("selecting the diverging route changes revision and enables both directions", () => {
  const initial = createTurnoutState(definition);
  const diverging = setTurnoutPosition(initial, "diverging", { expectedRevision: 1 });
  assert.equal(diverging.revision, 2);
  assert.equal(diverging.position, "diverging");
  assert.equal(resolveTurnoutTransition(diverging, "approach").exitPortId, "yard-lead");
  assert.equal(resolveTurnoutTransition(diverging, "yard-lead").exitPortId, "approach");
  assert.throws(() => resolveTurnoutTransition(diverging, "mainline"), /not aligned/);
  assert.equal(initial.position, "straight");
  assert.equal(initial.revision, 1);
});

test("repeated selection is idempotent and stale switch commands are rejected", () => {
  const state = createTurnoutState(definition, { revision: 4, position: "diverging" });
  assert.equal(setTurnoutPosition(state, "diverging"), state);
  assert.throws(
    () => setTurnoutPosition(state, "straight", { expectedRevision: 3 }),
    /stale/,
  );
});

test("unknown entry ports and malformed states fail closed", () => {
  const state = createTurnoutState(definition);
  assert.throws(() => resolveTurnoutTransition(state, "platform"), /does not belong/);
  assert.throws(() => resolveTurnoutTransition(null, "approach"), /state is required/);
});


test("turnout reservations lock route changes and authorize only the owning train", () => {
  const initial = createTurnoutState(definition);
  const reserved = reserveTurnoutForTrain(initial, "freight-01", { expectedRevision: 1 });
  assert.equal(reserved.revision, 2);
  assert.deepEqual(reserved.occupancy, { trainId: "freight-01" });
  assert.equal(reserveTurnoutForTrain(reserved, "freight-01"), reserved);
  assert.throws(() => reserveTurnoutForTrain(reserved, "passenger-02"), /another train/);
  assert.throws(() => setTurnoutPosition(reserved, "diverging"), /occupied by a train/);
  assert.throws(() => resolveTurnoutTransition(reserved, "approach"), /reserved by another train/);
  assert.equal(resolveTurnoutTransition(reserved, "approach", { trainId: "freight-01" }).exitPortId, "mainline");
  assert.throws(() => resolveTurnoutTransition(reserved, "approach", { trainId: "passenger-02" }), /reserved by another train/);
  assert.throws(() => releaseTurnoutFromTrain(reserved, "passenger-02"), /reserving train/);
  const released = releaseTurnoutFromTrain(reserved, "freight-01", { expectedRevision: 2 });
  assert.equal(released.revision, 3);
  assert.equal(released.occupancy, null);
  assert.equal(setTurnoutPosition(released, "diverging").position, "diverging");
  assert.equal(initial.occupancy, null);
});

test("turnout reservation and release reject stale revisions and preserve idempotence", () => {
  const state = createTurnoutState(definition());
  assert.throws(() => reserveTurnoutForTrain(state, "freight-01", { expectedRevision: 0 }), /stale/);
  const reserved = reserveTurnoutForTrain(state, "freight-01");
  assert.throws(() => releaseTurnoutFromTrain(reserved, "freight-01", { expectedRevision: 1 }), /stale/);
  const released = releaseTurnoutFromTrain(reserved, "freight-01");
  assert.equal(releaseTurnoutFromTrain(released, "freight-01"), released);
  assert.throws(() => reserveTurnoutForTrain(state, " "), /non-empty string/);
});
