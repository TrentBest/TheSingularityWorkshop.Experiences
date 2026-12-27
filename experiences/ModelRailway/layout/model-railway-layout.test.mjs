import test from "node:test";
import assert from "node:assert/strict";
import {
  createTrackPieceDefinition, createTrackLayout, proposeSnapPlacement,
  commitTrackPlacement, validateTrackLayout, isSingleClosedLoop,
} from "./model-railway-layout.mjs";

const quarterCurve = createTrackPieceDefinition({
  partId: "research.ho.quarter-curve",
  scaleId: "HO",
  ports: [
    { id: "entry", x: 0, z: 0, headingRadians: Math.PI },
    { id: "exit", x: 1, z: 1, headingRadians: Math.PI / 2 },
  ],
  bounds: { minX: 0, minZ: 0, maxX: 1, maxZ: 1 },
});

function oval() {
  let layout = createTrackLayout({ scaleId: "HO", tableWidth: 2, tableDepth: 2 });
  const placements = [
    { placementId: "curve-1", rotationRadians: 0, position: { x: 1, z: 0 } },
    { placementId: "curve-2", rotationRadians: Math.PI / 2, position: { x: 2, z: 1 } },
    { placementId: "curve-3", rotationRadians: Math.PI, position: { x: 1, z: 2 } },
    { placementId: "curve-4", rotationRadians: Math.PI * 1.5, position: { x: 0, z: 1 } },
  ];
  layout = createTrackLayout({
    scaleId: "HO", tableWidth: 2, tableDepth: 2,
    placements: placements.map(p => ({ ...p, definition: quarterCurve })),
  });
  return layout;
}

test("four compatible quarter curves form one closed HO loop", () => {
  const layout = oval();
  assert.equal(validateTrackLayout(layout).valid, true);
  assert.equal(isSingleClosedLoop(layout), true);
});

test("a missing curve leaves open connectors and is not a closed loop", () => {
  const layout = createTrackLayout({
    scaleId: "HO", tableWidth: 2, tableDepth: 2,
    placements: oval().placements.slice(0, 3),
  });
  assert.equal(isSingleClosedLoop(layout), false);
});

test("layout rejects a track piece outside the table", () => {
  assert.throws(() => createTrackLayout({
    scaleId: "HO", tableWidth: 2, tableDepth: 2,
    placements: [{ placementId: "outside", definition: quarterCurve, position: { x: 1.5, z: 1.5 }, rotationRadians: 0 }],
  }), /extends beyond the table/);
});

test("layout rejects overlapping track-piece envelopes", () => {
  const straight = createTrackPieceDefinition({
    partId: "research.ho.clearance-straight",
    scaleId: "HO",
    ports: [
      { id: "left", x: 0, z: 0, headingRadians: Math.PI },
      { id: "right", x: 1, z: 0, headingRadians: 0 },
    ],
    bounds: { minX: 0, minZ: -0.05, maxX: 1, maxZ: 0.05 },
  });
  assert.throws(() => createTrackLayout({
    scaleId: "HO", tableWidth: 4, tableDepth: 2,
    placements: [
      { placementId: "first", definition: straight, position: { x: 1, z: 1 }, rotationRadians: 0 },
      { placementId: "overlapping", definition: straight, position: { x: 1.5, z: 1 }, rotationRadians: 0 },
    ],
  }), /envelope overlaps placement/);
});

test("Hermit snap proposal aligns opposing connector headings and commits only when valid", () => {
  const straight = createTrackPieceDefinition({
    partId: "research.ho.straight",
    scaleId: "HO",
    ports: [
      { id: "left", x: 0, z: 0, headingRadians: Math.PI },
      { id: "right", x: 1, z: 0, headingRadians: 0 },
    ],
    bounds: { minX: 0, minZ: -0.05, maxX: 1, maxZ: 0.05 },
  });
  const initial = createTrackLayout({
    scaleId: "HO", tableWidth: 4, tableDepth: 2,
    placements: [{ placementId: "first", definition: straight, position: { x: 1, z: 1 }, rotationRadians: 0 }],
  });
  const proposal = proposeSnapPlacement(initial, straight, {
    placementId: "second", targetPlacementId: "first", targetPortId: "right", candidatePortId: "left",
  });
  assert.equal(proposal.valid, true);
  assert.equal(proposal.placement.position.x, 2);
  const committed = commitTrackPlacement(initial, proposal);
  assert.equal(committed.placements.length, 2);
  assert.equal(committed.revision, initial.revision + 1);
  assert.equal(initial.revision, 1);
  assert.equal(initial.placements.length, 1);
});

test("layout snapshots preserve explicit revisions and reject invalid revisions", () => {
  const revision = createTrackLayout({ scaleId: "HO", revision: 7, tableWidth: 2, tableDepth: 2 });
  assert.equal(revision.revision, 7);
  assert.throws(() => createTrackLayout({ scaleId: "HO", revision: 0, tableWidth: 2, tableDepth: 2 }), /positive safe integer/);
  assert.throws(() => createTrackLayout({ scaleId: "HO", revision: 1.5, tableWidth: 2, tableDepth: 2 }), /positive safe integer/);
});

test("scale mismatch and incompatible connector headings are rejected", () => {
  const wrongScale = createTrackPieceDefinition({
    partId: "research.n.straight", scaleId: "N",
    ports: [{ id: "a", x: 0, z: 0, headingRadians: 0 }, { id: "b", x: 1, z: 0, headingRadians: Math.PI }],
    bounds: { minX: 0, minZ: 0, maxX: 1, maxZ: 0.1 },
  });
  assert.throws(() => createTrackLayout({
    scaleId: "HO", tableWidth: 2, tableDepth: 2,
    placements: [{ placementId: "wrong", definition: wrongScale, position: { x: 0, z: 0 }, rotationRadians: 0 }],
  }), /scale does not match/);
  const wrongJoin = createTrackPieceDefinition({
    partId: "research.ho.heading-mismatch",
    scaleId: "HO",
    ports: [
      { id: "left", x: 0, z: 0, headingRadians: Math.PI },
      { id: "right", x: 1, z: 0, headingRadians: 0 },
    ],
    bounds: { minX: 0, minZ: -0.05, maxX: 1, maxZ: 0.05 },
  });
  const invalid = {
    schema: "singularity.model-railway-layout.v1", scaleId: "HO", tableWidth: 3, tableDepth: 2,
    placements: [
      { placementId: "a", definition: wrongJoin, position: { x: 0, z: 1 }, rotationRadians: 0 },
      { placementId: "b", definition: wrongJoin, position: { x: 1, z: 1 }, rotationRadians: Math.PI },
    ],
  };
  assert.ok(validateTrackLayout(invalid).errors.some(error => error.message.includes("incompatible heading")));
});


test("layout accepts a three-port turnout node without misclassifying it as a closed loop", () => {
  const turnout = createTrackPieceDefinition({
    partId: "research.ho.three-port-turnout",
    scaleId: "HO",
    ports: [
      { id: "approach", x: 0, z: 0.15, headingRadians: Math.PI },
      { id: "straight", x: 1, z: 0.15, headingRadians: 0 },
      { id: "diverging", x: 0.9, z: 0.3, headingRadians: Math.PI / 4 },
    ],
    bounds: { minX: 0, minZ: 0, maxX: 1, maxZ: 0.3 },
  });
  const layout = createTrackLayout({
    scaleId: "HO", tableWidth: 2, tableDepth: 1,
    placements: [{
      placementId: "yard-turnout",
      definition: turnout,
      position: { x: 0.5, z: 0.3 },
      rotationRadians: 0,
    }],
  });
  const validation = validateTrackLayout(layout);
  assert.equal(validation.valid, true);
  assert.equal(validation.totalPortCount, 3);
  assert.equal(validation.connectedPortCount, 0);
  assert.equal(isSingleClosedLoop(layout), false);
});

test("a three-port turnout connects approach, straight, and diverging track without hiding unrelated collisions", () => {
  const turnout = createTrackPieceDefinition({
    partId: "research.ho.connected-turnout", scaleId: "HO",
    ports: [
      { id: "approach", x: 0, z: 0.15, headingRadians: Math.PI },
      { id: "straight", x: 1, z: 0.15, headingRadians: 0 },
      { id: "diverging", x: 0.9, z: 0.3, headingRadians: Math.PI / 4 },
    ],
    bounds: { minX: 0, minZ: 0, maxX: 1, maxZ: 0.3 },
  });
  const rail = createTrackPieceDefinition({
    partId: "research.ho.branch-rail", scaleId: "HO",
    ports: [
      { id: "entry", x: 0, z: 0, headingRadians: Math.PI },
      { id: "exit", x: 0.6, z: 0, headingRadians: 0 },
    ],
    bounds: { minX: 0, minZ: -0.04, maxX: 0.6, maxZ: 0.04 },
  });
  const initial = createTrackLayout({
    scaleId: "HO", tableWidth: 5, tableDepth: 3,
    placements: [{ placementId: "turnout", definition: turnout, position: { x: 2, z: 1 }, rotationRadians: 0 }],
  });
  let layout = initial;
  for (const [placementId, targetPortId, candidatePortId] of [
    ["approach-track", "approach", "exit"],
    ["straight-track", "straight", "entry"],
    ["diverging-track", "diverging", "entry"],
  ]) {
    const proposal = proposeSnapPlacement(layout, rail, {
      placementId, targetPlacementId: "turnout", targetPortId, candidatePortId,
    });
    assert.equal(proposal.valid, true, proposal.errors.map(error => error.message).join("; "));
    layout = commitTrackPlacement(layout, proposal);
  }
  const validation = validateTrackLayout(layout);
  assert.equal(validation.valid, true);
  assert.equal(validation.connectedPortCount, 6);
  assert.equal(validation.totalPortCount, 9);
  assert.equal(isSingleClosedLoop(layout), false);

  const unrelatedOverlap = {
    ...layout,
    placements: [...layout.placements, {
      placementId: "unrelated-overlap", definition: rail,
      position: { x: 2.2, z: 1.1 }, rotationRadians: 0,
    }],
  };
  assert.ok(validateTrackLayout(unrelatedOverlap).errors.some(error => error.message.includes("envelope overlaps")));
});
