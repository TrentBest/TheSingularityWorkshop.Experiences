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
