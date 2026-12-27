import test from "node:test";
import assert from "node:assert/strict";
import { createHoTurnoutMesh } from "./model-railway-turnout-mesh.mjs";

const profile = {
  gaugeMetres: 0.0165,
  railHeadWidthMetres: 0.0012,
  railHeightMetres: 0.002,
  tieLengthMetres: 0.034,
  tieWidthMetres: 0.0032,
  tieHeightMetres: 0.002,
  tieSpacingMetres: 0.018,
};

const turnout = {
  approachCenterline: [{ x: 0, z: 0 }, { x: 0.2, z: 0 }],
  straightCenterline: [{ x: 0.2, z: 0 }, { x: 0.55, z: 0 }],
  divergingCenterline: [{ x: 0.2, z: 0 }, { x: 0.38, z: 0.04 }, { x: 0.55, z: 0.14 }],
  ...profile,
};

test("HO turnout compiles three physically distinct rail and sleeper legs", () => {
  const mesh = createHoTurnoutMesh(turnout);
  assert.equal(mesh.schema, "singularity.model-railway-turnout-mesh.v1");
  assert.equal(mesh.representationScale, "HO");
  assert.equal(mesh.gaugeMetres, 0.0165);
  assert.deepEqual(mesh.legs.map(leg => leg.role), [
    "approach", "straight-route", "diverging-route",
  ]);
  for (const leg of mesh.legs) {
    assert.ok(leg.mesh.rails.positions.length > 0);
    assert.ok(leg.mesh.rails.indices.length > 0);
    assert.ok(leg.mesh.sleepers.positions.length > 0);
    assert.ok(leg.mesh.sleepers.indices.length > 0);
    assert.ok(leg.mesh.rails.positions.every(Number.isFinite));
    assert.ok(leg.mesh.sleepers.positions.every(Number.isFinite));
  }
  assert.ok(mesh.routeSeparationMetres > 0.1);
  assert.ok(Math.abs(mesh.totalRailPathLengthMetres
    - (0.2 + 0.35 + Math.hypot(0.18, 0.04) + Math.hypot(0.17, 0.1))) < 1e-12);
  assert.equal(mesh.evidenceClass,
    "parametric-static-turnout-track-geometry-no-moving-switch-or-routing-logic");
  assert.ok(Object.isFrozen(mesh.legs[0].mesh.rails.positions));
});

test("HO turnout rejects disconnected route toes and coincident route exits", () => {
  assert.throws(() => createHoTurnoutMesh({
    ...turnout,
    divergingCenterline: [{ x: 0.21, z: 0 }, { x: 0.55, z: 0.14 }],
  }), /common toe/);
  assert.throws(() => createHoTurnoutMesh({
    ...turnout,
    divergingCenterline: [{ x: 0.2, z: 0 }, { x: 0.55, z: 0 }],
  }), /distinct locations/);
});

test("HO turnout rejects malformed and degenerate branch geometry", () => {
  assert.throws(() => createHoTurnoutMesh({
    ...turnout,
    approachCenterline: [{ x: 0, z: 0 }],
  }), /at least two points/);
  assert.throws(() => createHoTurnoutMesh({
    ...turnout,
    straightCenterline: [{ x: 0.2, z: 0 }, { x: 0.2, z: 0 }],
  }), /zero length/);
  assert.throws(() => createHoTurnoutMesh({
    ...turnout,
    divergingCenterline: [{ x: 0.2, z: 0 }, { x: Number.NaN, z: 0.14 }],
  }), /finite coordinates/);
});
