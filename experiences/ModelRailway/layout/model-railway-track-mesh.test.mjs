import test from "node:test";
import assert from "node:assert/strict";
import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";

const profile = {
  gaugeMetres: 0.0165,
  railHeadWidthMetres: 0.0015,
  railHeightMetres: 0.002,
  tieLengthMetres: 0.03,
  tieWidthMetres: 0.003,
  tieHeightMetres: 0.002,
  tieSpacingMetres: 0.02,
};

test("straight HO track mesh preserves the nominal gauge between inner rail faces", () => {
  const mesh = createHoTrackMesh({ centerline: [{ x: 0, z: 0 }, { x: 1, z: 0 }], ...profile });
  assert.equal(mesh.schema, "singularity.model-railway-track-mesh.v1");
  assert.equal(mesh.representationScale, "HO");
  assert.equal(mesh.spatialUnit, "metres");
  assert.equal(mesh.gaugeMetres, 0.0165);
  assert.equal(mesh.gaugeDefinition, "inner-rail-face-to-inner-rail-face");
  assert.equal(mesh.totalLengthMetres, 1);
  assert.equal(mesh.rails.positions.length, 2 * 8 * 3);
  assert.equal(mesh.rails.indices.length, 2 * 36);
  const leftRailOuterZ = Math.min(...mesh.rails.positions.filter((_, i) => i % 3 === 2).slice(0, 8));
  const firstRailZ = mesh.rails.positions[2];
  const secondRailZ = mesh.rails.positions[8 * 3 + 2];
  const railCenters = [firstRailZ, secondRailZ].sort((a, b) => a - b);
  const innerFaceGap = (railCenters[1] - profile.railHeadWidthMetres / 2)
    - (railCenters[0] + profile.railHeadWidthMetres / 2);
  assert.ok(Math.abs(innerFaceGap - profile.gaugeMetres) < 1e-9);
  assert.ok(Number.isFinite(leftRailOuterZ));
  assert.ok(mesh.sleepers.positions.length > 0);
  assert.ok(mesh.sleepers.indices.length > 0);
});

test("curved centerline produces oriented rails and sleepers", () => {
  const mesh = createHoTrackMesh({
    centerline: [{ x: 0, z: 0 }, { x: 0.5, z: 0 }, { x: 0.5, z: 0.5 }],
    ...profile,
  });
  assert.ok(Math.abs(mesh.totalLengthMetres - 1) < 1e-12);
  assert.equal(mesh.rails.indices.length, 4 * 36);
  assert.ok(mesh.sleepers.indices.length >= 2 * 36);
});

test("track mesh rejects missing dimensions and degenerate paths", () => {
  assert.throws(() => createHoTrackMesh({ centerline: [{ x: 0, z: 0 }, { x: 1, z: 0 }] }), /Rail head width must be finite and positive/);
  assert.throws(() => createHoTrackMesh({ centerline: [{ x: 0, z: 0 }, { x: 0, z: 0 }], ...profile }), /zero length/);
  assert.throws(() => createHoTrackMesh({ centerline: [{ x: 0, z: 0 }, { x: 1, z: 0, y: 0.01 }], ...profile }), /level centerlines only/);
  assert.throws(() => createHoTrackMesh({
    centerline: [{ x: 0, z: 0 }, { x: 1000, z: 0 }],
    ...profile,
    tieSpacingMetres: 0.000001,
  }), /unsafe number of sleepers/);
  assert.throws(() => createHoTrackMesh({ centerline: [{ x: 0, z: 0 }], ...profile }), /at least two points/);
});
