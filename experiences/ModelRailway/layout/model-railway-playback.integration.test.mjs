import test from "node:test";
import assert from "node:assert/strict";
import { createTrainController } from "./model-railway-train-controller.mjs";
import { createTrainVisualFrame } from "./model-railway-frame.mjs";

const route = Array.from({ length: 32 }, (_, index) => {
  const angle = index / 32 * Math.PI * 2;
  return { x: 1.05 + Math.cos(angle) * 0.9, z: 0.6 + Math.sin(angle) * 0.38 };
});
const manifest = {
  consist: [
    { stockId: "locomotive-01", entityIdentity: 101 },
    { stockId: "boxcar-01", entityIdentity: 102 },
    { stockId: "caboose-01", entityIdentity: 103 },
  ],
};
const baseSubmission = {
  schema: "visualize.browser-submission.v1",
  commands: [101, 102, 103].map(entityId => ({
    entityId,
    worldTransform: Array(16).fill(0),
  })),
};

test("player throttle motion reaches all three stable Visualize vehicle commands", () => {
  const train = createTrainController({ route });
  const parked = createTrainVisualFrame({
    baseSubmission, manifest, state: train.getState(),
  });
  train.start();
  train.setThrottle(1);
  const movingState = train.advance(0.25);
  const moving = createTrainVisualFrame({
    baseSubmission, manifest, state: movingState,
  });

  assert.deepEqual(moving.commands.map(command => command.entityId), [101, 102, 103]);
  assert.notEqual(
    moving.commands[0].worldTransform[12],
    parked.commands[0].worldTransform[12],
    "the locomotive render transform follows the controller's route progression",
  );
  for (const [index, vehicle] of movingState.vehicles.entries()) {
    const transform = moving.commands[index].worldTransform;
    assert.equal(transform[12], vehicle.pose.position.x);
    assert.equal(transform[14], vehicle.pose.position.z);
  }
  assert.deepEqual(
    baseSubmission.commands.map(command => command.worldTransform),
    Array.from({ length: 3 }, () => Array(16).fill(0)),
    "each playback frame leaves the authored base submission untouched",
  );
});

test("reverse and stop commands are reflected by the rendered consist", () => {
  const train = createTrainController({ route });
  train.start();
  train.setThrottle(1);
  train.advance(0.25);
  train.setDirection(-1);
  const reversingState = train.advance(0.25);
  const reversing = createTrainVisualFrame({
    baseSubmission, manifest, state: reversingState,
  });

  assert.equal(reversingState.direction, -1);
  assert.ok(reversingState.speedMetresPerSecond < 0);
  for (const [index, vehicle] of reversingState.vehicles.entries()) {
    const transform = reversing.commands[index].worldTransform;
    assert.equal(transform[12], vehicle.pose.position.x);
    assert.equal(transform[14], vehicle.pose.position.z);
  }

  const stoppedState = train.stop();
  const stopped = createTrainVisualFrame({
    baseSubmission, manifest, state: stoppedState,
  });
  assert.equal(stoppedState.running, false);
  assert.equal(stoppedState.speedMetresPerSecond, 0);
  assert.deepEqual(
    stopped.commands.map(command => command.worldTransform),
    reversing.commands.map(command => command.worldTransform),
    "stopping preserves the consist pose while removing motion",
  );
});
