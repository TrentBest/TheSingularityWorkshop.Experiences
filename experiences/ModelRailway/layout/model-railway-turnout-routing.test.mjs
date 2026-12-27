import test from "node:test";
import assert from "node:assert/strict";
import {
  createTurnoutDefinition,
  createTurnoutState,
  setTurnoutPosition,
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
