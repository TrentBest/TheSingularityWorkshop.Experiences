import test from "node:test";
import assert from "node:assert/strict";
import { createTrainVisualFrame } from "./model-railway-frame.mjs";

const manifest = {
  consist: [
    { stockId: "diesel-01", entityIdentity: 101 },
    { stockId: "boxcar-01", entityIdentity: 102 },
    { stockId: "caboose-01", entityIdentity: 103 },
  ],
};
const state = {
  vehicles: [
    { carId: "diesel-01", pose: { position: { x: 1, z: 2 }, headingRadians: 0 } },
    { carId: "boxcar-01", pose: { position: { x: 0.8, z: 2 }, headingRadians: 0 } },
    { carId: "caboose-01", pose: { position: { x: 0.6, z: 2 }, headingRadians: 0 } },
  ],
};
const base = {
  schema: "visualize.browser-submission.v1",
  commands: [101, 102, 103].map(entityId => ({ entityId, worldTransform: Array(16).fill(0) })),
};

test("binds every controller pose to its stable Visualize entity identity", () => {
  const frame = createTrainVisualFrame({ baseSubmission: base, manifest, state });
  assert.deepEqual(frame.commands.map(command => command.entityId), [101, 102, 103]);
  assert.equal(frame.commands[0].worldTransform[12], 1);
  assert.equal(frame.commands[1].worldTransform[12], 0.8);
  assert.equal(frame.commands[2].worldTransform[12], 0.6);
  assert.equal(base.commands[0].worldTransform[12], 0, "authored base frame remains unchanged");
});

test("fails closed when a vehicle has no stable manifest identity", () => {
  const broken = { ...manifest, consist: manifest.consist.filter(item => item.stockId !== "boxcar-01") };
  assert.throws(() => createTrainVisualFrame({ baseSubmission: base, manifest: broken, state }),
    /missing a stable render identity for boxcar-01/);
});

test("fails closed when the Visualize frame has no command for a consist vehicle", () => {
  const incomplete = { ...base, commands: base.commands.filter(command => command.entityId !== 102) };
  assert.throws(() => createTrainVisualFrame({ baseSubmission: incomplete, manifest, state }),
    /no render commands for boxcar-01/);
});

test("rejects invalid poses before creating a render submission", () => {
  const invalid = { vehicles: [{ carId: "diesel-01", pose: { position: { x: NaN, z: 2 }, headingRadians: 0 } }] };
  assert.throws(() => createTrainVisualFrame({ baseSubmission: base, manifest, state: invalid }), /invalid pose/);
});

test("preserves train elevation in the Visualize world transform", () => {
  const gradedState = {
    vehicles: [{ carId: "diesel-01", pose: { position: { x: 1, y: 0.42, z: 2 }, headingRadians: 0.3 } }],
  };
  const frame = createTrainVisualFrame({ baseSubmission: base, manifest, state: gradedState });
  assert.equal(frame.commands[0].worldTransform[13], 0.42);
});
