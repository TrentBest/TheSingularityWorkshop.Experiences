import test from "node:test";
import assert from "node:assert/strict";
import { createTrackPieceDefinition, createTrackLayout } from "./model-railway-layout.mjs";
import { createTurnoutDefinition, createTurnoutState, reserveTurnoutForTrain } from "./model-railway-turnout-routing.mjs";
import { resolveTrackGraphStep, resolveTrackGraphRoute } from "./model-railway-turnout-track-graph.mjs";

const straightTrack = createTrackPieceDefinition({
  partId: "ho-straight-test",
  scaleId: "HO",
  ports: [
    { id: "left", x: -0.5, z: 0, headingRadians: Math.PI },
    { id: "right", x: 0.5, z: 0, headingRadians: 0 },
  ],
  bounds: { minX: -0.5, minZ: -0.1, maxX: 0.5, maxZ: 0.1 },
});

const turnoutTrack = createTrackPieceDefinition({
  partId: "ho-turnout-test",
  scaleId: "HO",
  ports: [
    { id: "approach", x: -0.5, z: 0, headingRadians: Math.PI },
    { id: "straight", x: 0.5, z: 0, headingRadians: 0 },
    { id: "diverging", x: 0, z: 0.5, headingRadians: Math.PI / 2 },
  ],
  bounds: { minX: -0.5, minZ: -0.5, maxX: 0.5, maxZ: 0.5 },
});

const turnoutDefinition = createTurnoutDefinition({
  turnoutId: "yard-west-turnout",
  approachPortId: "approach",
  straightPortId: "straight",
  divergingPortId: "diverging",
});

function makeLayout({ includeStraight = true, includeDiverging = true } = {}) {
  const placements = [
    { placementId: "approach-source-track", definition: straightTrack, position: { x: 1, z: 3 }, rotationRadians: 0 },
    { placementId: "approach-track", definition: straightTrack, position: { x: 2, z: 3 }, rotationRadians: 0 },
    { placementId: "turnout", definition: turnoutTrack, position: { x: 3, z: 3 }, rotationRadians: 0 },
  ];
  if (includeStraight) {
    placements.push({
      placementId: "mainline-track",
      definition: straightTrack,
      position: { x: 4, z: 3 },
      rotationRadians: 0,
    });
  }
  if (includeDiverging) {
    placements.push({
      placementId: "yard-lead-track",
      definition: straightTrack,
      position: { x: 3, z: 4 },
      rotationRadians: Math.PI / 2,
    });
  }
  return createTrackLayout({
    scaleId: "HO",
    tableWidth: 8,
    tableDepth: 8,
    placements,
  });
}

const binding = state => [{ placementId: "turnout", state }];

test("track graph follows the selected straight turnout exit into its connected piece", () => {
  const layout = makeLayout();
  const state = createTurnoutState(turnoutDefinition, { position: "straight" });
  const step = resolveTrackGraphStep(layout, binding(state), {
    placementId: "turnout",
    entryPortId: "approach",
  });
  assert.equal(step.exitPortId, "straight");
  assert.equal(step.toPlacementId, "mainline-track");
  assert.equal(step.nextEntryPortId, "left");
  assert.equal(step.layoutRevision, layout.revision);
});

test("track graph follows the diverging exit and blocks the unselected branch", () => {
  const layout = makeLayout();
  const state = createTurnoutState(turnoutDefinition, { position: "diverging" });
  const step = resolveTrackGraphStep(layout, binding(state), {
    placementId: "turnout",
    entryPortId: "approach",
  });
  assert.equal(step.exitPortId, "diverging");
  assert.equal(step.toPlacementId, "yard-lead-track");
  assert.throws(() => resolveTrackGraphStep(layout, binding(state), {
    placementId: "turnout",
    entryPortId: "straight",
  }), /not aligned/);
});

test("track graph enforces train-owned turnout reservations", () => {
  const layout = makeLayout();
  const reserved = reserveTurnoutForTrain(
    createTurnoutState(turnoutDefinition),
    "freight-01",
  );
  assert.throws(() => resolveTrackGraphStep(layout, binding(reserved), {
    placementId: "turnout",
    entryPortId: "approach",
    trainId: "passenger-02",
  }), /reserved by another train/);
  const step = resolveTrackGraphStep(layout, binding(reserved), {
    placementId: "turnout",
    entryPortId: "approach",
    trainId: "freight-01",
  });
  assert.equal(step.turnoutTransition.trainId, "freight-01");
});

test("track graph fails closed when the selected turnout exit is disconnected", () => {
  const layout = makeLayout({ includeStraight: false, includeDiverging: false });
  const state = createTurnoutState(turnoutDefinition);
  assert.throws(() => resolveTrackGraphStep(layout, binding(state), {
    placementId: "turnout",
    entryPortId: "approach",
  }), /not connected/);
});

test("three-port track pieces require a turnout binding and ordinary pieces pass through", () => {
  const layout = makeLayout();
  assert.throws(() => resolveTrackGraphStep(layout, [], {
    placementId: "turnout",
    entryPortId: "approach",
  }), /explicit turnout-state binding/);
  const pass = resolveTrackGraphStep(layout, [], {
    placementId: "approach-track",
    entryPortId: "left",
  });
  assert.equal(pass.toPlacementId, "turnout");
  assert.equal(pass.nextEntryPortId, "approach");
});

test("track graph rejects disconnected entries and unknown placements", () => {
  const layout = makeLayout();
  assert.throws(() => resolveTrackGraphStep(layout, [], {
    placementId: "approach-source-track",
    entryPortId: "left",
  }), /not connected/);
  assert.throws(() => resolveTrackGraphStep(layout, [], {
    placementId: "missing",
    entryPortId: "left",
  }), /does not exist/);
});


test("route planner follows connected ordinary track and the selected straight turnout route", () => {
  const layout = makeLayout();
  const state = createTurnoutState(turnoutDefinition, { position: "straight" });
  const route = resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "mainline-track",
  });
  assert.equal(route.steps.length, 2);
  assert.deepEqual(route.steps.map(step => step.toPlacementId), ["turnout", "mainline-track"]);
  assert.equal(route.steps[1].turnoutTransition.selectedPosition, "straight");
  assert.equal(route.layoutRevision, layout.revision);
});

test("route planner follows a diverging turnout and refuses a destination on the unselected branch", () => {
  const layout = makeLayout();
  const state = createTurnoutState(turnoutDefinition, { position: "diverging" });
  const route = resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "yard-lead-track",
  });
  assert.equal(route.steps.length, 2);
  assert.equal(route.steps[1].toPlacementId, "yard-lead-track");
  assert.throws(() => resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "mainline-track",
  }), /not connected/);
});

test("route planner validates endpoints and stops cyclic or overlong paths", () => {
  const layout = makeLayout();
  const state = createTurnoutState(turnoutDefinition);
  assert.throws(() => resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "missing",
    startEntryPortId: "left",
    destinationPlacementId: "mainline-track",
  }), /start placement does not exist/);
  assert.throws(() => resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "missing",
  }), /destination placement does not exist/);
  assert.throws(() => resolveTrackGraphRoute(layout, binding(state), {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "mainline-track",
    maxSteps: 1,
  }), /step limit/);
});


test("zero-step routes still validate the physical layout, entry connector, and turnout bindings", () => {
  const layout = makeLayout();
  const samePlacement = resolveTrackGraphRoute(layout, [], {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "approach-track",
  });
  assert.equal(samePlacement.steps.length, 0);

  assert.throws(() => resolveTrackGraphRoute(layout, [], {
    startPlacementId: "approach-source-track",
    startEntryPortId: "left",
    destinationPlacementId: "approach-source-track",
  }), /start entry port is not connected/);

  assert.throws(() => resolveTrackGraphRoute(layout, null, {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "approach-track",
  }), /Turnout bindings must be an array/);

  assert.throws(() => resolveTrackGraphRoute({ ...layout, tableWidth: 0 }, [], {
    startPlacementId: "approach-track",
    startEntryPortId: "left",
    destinationPlacementId: "approach-track",
  }), /Track layout is invalid/);
});
