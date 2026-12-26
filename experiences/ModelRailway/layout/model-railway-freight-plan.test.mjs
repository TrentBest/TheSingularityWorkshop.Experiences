import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayFreightPlan } from "./model-railway-freight-plan.mjs";

const square = [
  { x: 0, z: 0 }, { x: 10, z: 0 }, { x: 10, z: 10 }, { x: 0, z: 10 }
];

test("freight plan binds stable operating markers to the closed manifest route", () => {
  const plan = createRailwayFreightPlan({ route: square, trainId: "train-01" });
  assert.equal(plan.schema, "singularity.model-railway-freight-plan.v1");
  assert.equal(plan.routeLengthMetres, 40);
  assert.deepEqual(plan.stops.map(stop => stop.distanceMetres), [8, 26]);
  assert.equal(plan.cars[0].locationId, "departure-yard");
  assert.equal(plan.locations.find(item => item.locationId === "timber-mill").inventory.lumber, 8);
  assert.equal(plan.operatingPointKind, "authored-mainline-marker-no-siding-geometry");
});

test("freight plan rejects incomplete routes and invalid capacity", () => {
  assert.throws(() => createRailwayFreightPlan({ route: [{ x: 0, z: 0 }, { x: 1, z: 1 }] }), /at least three/);
  assert.throws(() => createRailwayFreightPlan({ route: square, capacityUnits: 2, cargoQuantity: 4 }), /invalid/);
});

test("freight plan is deterministic for an identical manifest route", () => {
  assert.deepEqual(
    createRailwayFreightPlan({ route: square, trainId: "train-01" }),
    createRailwayFreightPlan({ route: square, trainId: "train-01" })
  );
});
