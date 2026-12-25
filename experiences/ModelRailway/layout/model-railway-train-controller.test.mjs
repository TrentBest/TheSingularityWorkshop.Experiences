import test from "node:test";
import assert from "node:assert/strict";
import { createTrainController } from "./model-railway-train-controller.mjs";

const oval = Array.from({ length: 32 }, (_, index) => {
  const angle = index / 32 * Math.PI * 2;
  return { x: 1.05 + Math.cos(angle) * 0.9, z: 0.6 + Math.sin(angle) * 0.38 };
});

test("starter train is parked until the player starts it", () => {
  const train = createTrainController({ route: oval });
  assert.equal(train.getState().running, false);
  assert.equal(train.getState().vehicles.length, 3);
  assert.equal(train.getState().headDistanceMetres, 0);
  train.advance(0.25);
  assert.equal(train.getState().speedMetresPerSecond, 0);
});

test("throttle accelerates the locomotive and all cars follow at stable spacing", () => {
  const train = createTrainController({ route: oval });
  train.start();
  train.setThrottle(1);
  const before = train.getState();
  const after = train.advance(0.25);
  assert.ok(after.speedMetresPerSecond > 0);
  assert.ok(after.headDistanceMetres > before.headDistanceMetres);
  assert.ok(after.headDistanceMetres < after.routeLengthMetres);
  assert.ok(after.vehicles[0].pose.distanceMetres > before.vehicles[0].pose.distanceMetres);
  assert.equal(after.vehicles[1].distanceBehindMetres, 0.16);
  assert.equal(after.vehicles[2].distanceBehindMetres, 0.32);
});

test("stop is immediate and removes throttle", () => {
  const train = createTrainController({ route: oval });
  train.start();
  train.setThrottle(1);
  train.advance(0.25);
  const stopped = train.stop();
  assert.equal(stopped.running, false);
  assert.equal(stopped.throttle, 0);
  assert.equal(stopped.speedMetresPerSecond, 0);
});

test("reverse changes travel direction without changing train identity", () => {
  const train = createTrainController({ route: oval });
  train.start();
  train.setThrottle(1);
  train.advance(0.25);
  const forwardDistance = train.getState().vehicles[0].pose.distanceMetres;
  train.setDirection(-1);
  train.advance(0.25);
  const reverse = train.getState();
  assert.equal(reverse.direction, -1);
  assert.ok(reverse.speedMetresPerSecond < 0);
  assert.notEqual(reverse.vehicles[0].pose.distanceMetres, forwardDistance);
});

test("invalid route, throttle, direction, and time steps fail closed", () => {
  assert.throws(() => createTrainController({ route: [{ x: 0, z: 0 }, { x: 0, z: 0 }, { x: 1, z: 1 }] }), /zero-length/);
  const train = createTrainController({ route: oval });
  assert.throws(() => train.setThrottle(Number.NaN), /finite number/);
  assert.throws(() => train.setDirection(0), /Direction must be/);
  assert.throws(() => train.advance(0.5), /between 0 and 0.25/);
});

test("three-car consist completes repeated laps and preserves spacing across the route seam", () => {
  const train = createTrainController({ route: oval });
  train.start();
  train.setThrottle(1);
  const initialIds = train.getState().vehicles.map(vehicle => vehicle.carId);
  let previous = train.getState().vehicles[0].pose.distanceMetres;
  let forwardWraps = 0;
  for (let step = 0; step < 800; step++) {
    const state = train.advance(0.25);
    const lead = state.vehicles[0].pose.distanceMetres;
    if (lead < previous) forwardWraps++;
    previous = lead;
  }
  let state = train.getState();
  assert.ok(forwardWraps >= 4, `expected multiple forward laps, observed ${forwardWraps} route wraps`);
  assert.deepEqual(state.vehicles.map(vehicle => vehicle.carId), initialIds);
  const routeLength = state.routeLengthMetres;
  const forwardSpacing = (state.vehicles[0].pose.distanceMetres - state.vehicles[1].pose.distanceMetres + routeLength) % routeLength;
  const forwardCabooseSpacing = (state.vehicles[0].pose.distanceMetres - state.vehicles[2].pose.distanceMetres + routeLength) % routeLength;
  assert.ok(Math.abs(forwardSpacing - 0.16) < 1e-6);
  assert.ok(Math.abs(forwardCabooseSpacing - 0.32) < 1e-6);

  train.setDirection(-1);
  previous = train.getState().vehicles[0].pose.distanceMetres;
  let reverseWraps = 0;
  for (let step = 0; step < 800; step++) {
    state = train.advance(0.25);
    const lead = state.vehicles[0].pose.distanceMetres;
    if (lead > previous) reverseWraps++;
    previous = lead;
  }
  assert.ok(reverseWraps >= 4, `expected multiple reverse laps, observed ${reverseWraps} route wraps`);
  const reverseBoxcarSpacing = (state.vehicles[0].pose.distanceMetres - state.vehicles[1].pose.distanceMetres + routeLength) % routeLength;
  const reverseCabooseSpacing = (state.vehicles[0].pose.distanceMetres - state.vehicles[2].pose.distanceMetres + routeLength) % routeLength;
  assert.ok(Math.abs(reverseBoxcarSpacing - (routeLength - 0.16)) < 1e-6);
  assert.ok(Math.abs(reverseCabooseSpacing - (routeLength - 0.32)) < 1e-6);
});

test("train poses follow 3D elevation and expose grade pitch", () => {
  const route = [
    { x: 0, y: 0, z: 0 },
    { x: 1, y: 1, z: 0 },
    { x: 2, y: 0, z: 0 },
  ];
  const train = createTrainController({ route });
  train.start();
  train.setThrottle(1);
  const state = train.advance(0.25);
  assert.ok(state.vehicles[0].pose.position.y > 0);
  assert.ok(state.vehicles[0].pose.pitchRadians > 0);
  assert.ok(Math.abs(Math.hypot(
    state.vehicles[0].pose.tangent.x,
    state.vehicles[0].pose.tangent.y,
    state.vehicles[0].pose.tangent.z,
  ) - 1) < 1e-12);
});
