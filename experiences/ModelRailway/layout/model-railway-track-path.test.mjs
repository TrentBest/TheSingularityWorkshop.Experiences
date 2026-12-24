import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayTrackPath, sampleRailwayTrackPath } from "./model-railway-track-path.mjs";

test("3D track path samples position and normalized tangent across a grade", () => {
  const path = createRailwayTrackPath({
    pathId: "bridge-approach",
    points: [{ x: 0, y: 0, z: 0 }, { x: 3, y: 4, z: 0 }, { x: 3, y: 4, z: 2 }],
  });
  assert.equal(path.totalLengthMetres, 7);
  const sample = sampleRailwayTrackPath(path, 2.5);
  assert.deepEqual(sample.position, { x: 1.5, y: 2, z: 0 });
  assert.deepEqual(sample.tangent, { x: 0.6, y: 0.8, z: 0 });
  assert.equal(sampleRailwayTrackPath(path, 99).position.z, 2);
});

test("closed path wraps positive and negative arc-length samples", () => {
  const path = createRailwayTrackPath({
    pathId: "triangle",
    closed: true,
    points: [{ x: 0, z: 0 }, { x: 1, z: 0 }, { x: 1, z: 1 }],
  });
  assert.equal(path.totalLengthMetres, 2 + Math.sqrt(2));
  assert.deepEqual(sampleRailwayTrackPath(path, path.totalLengthMetres).position, { x: 0, y: 0, z: 0 });
  assert.deepEqual(sampleRailwayTrackPath(path, -1).position, sampleRailwayTrackPath(path, path.totalLengthMetres - 1).position);
});

test("track paths reject invalid identities, coordinates, and degenerate segments", () => {
  assert.throws(() => createRailwayTrackPath({ pathId: "", points: [{x:0,z:0},{x:1,z:0}] }), /identity/);
  assert.throws(() => createRailwayTrackPath({ pathId: "bad", points: [{x:0,z:0},{x:0,y:NaN,z:0}] }), /finite/);
  assert.throws(() => createRailwayTrackPath({ pathId: "bad", points: [{x:0,z:0},{x:0,z:0}] }), /zero length/);
  assert.throws(() => sampleRailwayTrackPath(null, 0), /validated/);
});
