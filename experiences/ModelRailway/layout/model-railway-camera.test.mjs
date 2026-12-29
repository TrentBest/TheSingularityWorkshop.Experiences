import test from "node:test";
import assert from "node:assert/strict";
import {
  advanceFirstPersonCamera,
  createCabCameraSample,
  createWarehouseFirstPersonNavigation,
  createFirstPersonCameraSample,
} from "./model-railway-camera.mjs";

const finiteMatrix = values => values.every(Number.isFinite);

test("first-person camera builds a finite view from a grounded world position", () => {
  const sample = createFirstPersonCameraSample({
    position: [1, 0.84, 1],
    yawRadians: 0,
    pitchRadians: 0,
    aspect: 16 / 9,
    observerRevision: 7,
  });
  assert.deepEqual(sample.position, [1, 0.84, 1]);
  assert.equal(sample.observerRevision, 7);
  assert.equal(sample.view.length, 16);
  assert.equal(sample.projection.length, 16);
  assert.ok(finiteMatrix(sample.view));
  assert.ok(finiteMatrix(sample.projection));
  // At zero yaw the player looks down the negative Z axis.
  assert.ok(sample.view[10] > 0);
});

test("grounded FPS movement follows view-relative WASD axes", () => {
  const initial = { position: [1, 0.84, 1], yawRadians: 0, pitchRadians: 0 };
  const forward = advanceFirstPersonCamera(initial, { forward: true }, 0.25);
  assert.equal(forward.position[0], 1);
  assert.ok(forward.position[2] < 1);
  assert.equal(forward.position[1], initial.position[1]);

  const right = advanceFirstPersonCamera(initial, { right: true }, 0.25);
  assert.ok(right.position[0] > 1);
  assert.equal(right.position[2], 1);
});

test("diagonal movement is normalized and position remains inside table bounds", () => {
  const initial = { position: [2.37, 0.84, 1.16], yawRadians: 0, pitchRadians: 0 };
  const diagonal = advanceFirstPersonCamera(initial, { forward: true, right: true }, 0.25);
  assert.ok(diagonal.position[0] <= 2.38);
  assert.ok(diagonal.position[2] <= 1.17);
  assert.equal(diagonal.position[1], initial.position[1]);
  const single = advanceFirstPersonCamera(
    { position: [1, 0.84, 1], yawRadians: 0, pitchRadians: 0 },
    { forward: true },
    0.25,
  );
  const both = advanceFirstPersonCamera(
    { position: [1, 0.84, 1], yawRadians: 0, pitchRadians: 0 },
    { forward: true, right: true },
    0.25,
  );
  const singleDistance = Math.hypot(single.position[0] - 1, single.position[2] - 1);
  const bothDistance = Math.hypot(both.position[0] - 1, both.position[2] - 1);
  assert.ok(Math.abs(singleDistance - bothDistance) < 1e-12);
});

test("FPS movement collides with table footprints while allowing axis sliding", () => {
  const obstacle = { minX: 0.8, maxX: 1.2, minZ: 0.8, maxZ: 0.9 };
  const initial = { position: [1, 0.84, 1], yawRadians: 0, pitchRadians: 0 };
  const blockedForward = advanceFirstPersonCamera(
    initial,
    { forward: true },
    0.25,
    { obstacles: [obstacle] }
  );
  assert.equal(blockedForward.position[2], 1);

  const slideRight = advanceFirstPersonCamera(
    initial,
    { right: true },
    0.25,
    { obstacles: [obstacle] }
  );
  assert.ok(slideRight.position[0] > 1);
  assert.equal(slideRight.position[2], 1);
});

test("FPS warehouse bounds and obstacles prevent walking through the physical tables", () => {
  let camera = { position: [3, 1.65, 1], yawRadians: Math.PI, pitchRadians: -0.1 };
  const table = { minX: 2, maxX: 4, minZ: 2, maxZ: 4 };
  for (let step = 0; step < 20; step++) {
    camera = advanceFirstPersonCamera(
      camera,
      { forward: true },
      0.25,
      {
        minX: 0.25,
        maxX: 16,
        minZ: 0.25,
        maxZ: 10,
        obstacles: [table]
      }
    );
  }
  assert.ok(camera.position[2] < 2);
  assert.ok(camera.position[2] > 1.5);
  assert.equal(camera.position[1], 1.65);
});

test("warehouse navigation starts at the Donner display and bounds the full warehouse", () => {
  const navigation = createWarehouseFirstPersonNavigation({
    warehouse: {
      widthMetres: 16.2,
      depthMetres: 10.44,
      installations: [
        { originMetres: { x: 2, z: 4.76 }, widthMetres: 1.8288, depthMetres: 0.9144 },
        { originMetres: { x: 5.3288, z: 4.6096 }, widthMetres: 2.4384, depthMetres: 1.2192 },
        { originMetres: { x: 9.2672, z: 4 }, widthMetres: 4.8768, depthMetres: 2.4384 }
      ]
    },
    geographicTerrainDisplay: {
      displayPositionMetres: { x: 6.548, y: 0.9, z: 1.7 },
      panelSizeMetres: { width: 1.25, depth: 1.25 }
    }
  });

  assert.equal(navigation.camera.position[0], 6.548);
  assert.equal(navigation.camera.position[1], 1.65);
  assert.ok(Math.abs(navigation.camera.position[2] - 0.525) < 1e-12);
  assert.equal(navigation.camera.yawRadians, Math.PI);
  assert.equal(navigation.bounds.minX, 0.25);
  assert.equal(navigation.bounds.maxX, 15.95);
  assert.equal(navigation.bounds.minZ, 0.25);
  assert.equal(navigation.bounds.maxZ, 10.19);
  assert.equal(navigation.bounds.obstacles.length, 4);
});

test("warehouse navigation rejects missing terrain display placement", () => {
  assert.throws(
    () => createWarehouseFirstPersonNavigation({
      warehouse: { widthMetres: 10, depthMetres: 8, installations: [{}, {}, {}] }
    }),
    /terrain display placement/
  );
});

test("FPS movement rejects malformed collision rectangles", () => {
  assert.throws(
    () => advanceFirstPersonCamera(
      { position: [1, 1, 1], yawRadians: 0, pitchRadians: 0 },
      {},
      0.1,
      { obstacles: [{ minX: 2, maxX: 1, minZ: 0, maxZ: 1 }] }
    ),
    /bounds are invalid/
  );
});

test("mouse look changes yaw and clamps pitch", () => {
  const camera = advanceFirstPersonCamera(
    { position: [1, 0.84, 1], yawRadians: 0, pitchRadians: 1.34 },
    { lookX: 100, lookY: -100 },
    0,
  );
  assert.ok(camera.yawRadians < 0);
  assert.ok(camera.pitchRadians <= 1.35);
});

test("cab camera follows the locomotive pose at miniature scale", () => {
  const sample = createCabCameraSample({
    vehiclePose: {
      position: { x: 2, y: 0.77, z: 3 },
      headingRadians: 0,
    },
    aspect: 4 / 3,
    observerRevision: 11,
  });
  assert.ok(Math.abs(sample.position[0] - 2) < 1e-12);
  assert.ok(Math.abs(sample.position[1] - 0.815) < 1e-12);
  assert.ok(Math.abs(sample.position[2] - 3.035) < 1e-12);
  assert.equal(sample.observerRevision, 11);
  assert.ok(finiteMatrix(sample.view));
  assert.ok(finiteMatrix(sample.projection));
});

test("camera builders reject invalid pose, aspect, and pitch", () => {
  assert.throws(() => createFirstPersonCameraSample({
    position: [0, 1, 0], pitchRadians: Math.PI, aspect: 1, observerRevision: 1,
  }), /pitch/);
  assert.throws(() => createFirstPersonCameraSample({
    position: [0, 1, 0], aspect: 0, observerRevision: 1,
  }), /valid/);
  assert.throws(() => createCabCameraSample({
    vehiclePose: { position: { x: 0, y: 0, z: 0 }, headingRadians: NaN },
    aspect: 1, observerRevision: 1,
  }), /valid locomotive pose/);
});
