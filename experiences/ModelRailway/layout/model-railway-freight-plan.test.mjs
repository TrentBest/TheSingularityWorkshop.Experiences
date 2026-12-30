import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayFreightPlan } from "./model-railway-freight-plan.mjs";
import { createRailwayFreightSession } from "./model-railway-freight-session.mjs";

const square = [
  { x: 0, z: 0 }, { x: 10, z: 0 }, { x: 10, z: 10 }, { x: 0, z: 10 }
];

test("freight plan binds stable operating markers to the closed manifest route", () => {
  const plan = createRailwayFreightPlan({ route: square, trainId: "train-01" });
  assert.equal(plan.schema, "singularity.model-railway-freight-plan.v1");
  assert.equal(plan.routeLengthMetres, 40);
  assert.deepEqual(plan.stops.map(stop => stop.distanceMetres), [8, 26]);
  assert.equal(plan.cars[0].locationId, "departure-yard");
  assert.equal(plan.cars[0].carType, "flatcar");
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

test("route-derived freight plan drives a complete timber pickup and delivery", () => {
  const plan = createRailwayFreightPlan({ route: square, trainId: "manifest-train" });
  const session = createRailwayFreightSession(plan);
  assert.deepEqual(session.advance(0).arrivals, []);
  const pickup = session.advance(plan.routeLengthMetres * 0.25).arrivals[0];
  assert.equal(pickup.locationId, "timber-mill");
  session.moveCar({
    arrivalEventId: pickup.eventId,
    eventId: "manifest-train:flatcar-arrival:timber-mill",
    carId: plan.transfer.carId,
    fromLocationId: "departure-yard"
  });
  const loaded = session.load({
    arrivalEventId: pickup.eventId,
    eventId: "manifest-train:lumber-load:1",
    ...plan.transfer
  });
  assert.equal(loaded.cars[0].loads[0].quantity, plan.transfer.quantity);
  session.depart(pickup.eventId);
  const delivery = session.advance(plan.routeLengthMetres * 0.7).arrivals[0];
  assert.equal(delivery.locationId, "building-supply");
  session.moveCar({
    arrivalEventId: delivery.eventId,
    eventId: "manifest-train:flatcar-arrival:building-supply",
    carId: plan.transfer.carId,
    fromLocationId: "timber-mill"
  });
  const unloaded = session.unload({
    arrivalEventId: delivery.eventId,
    eventId: "manifest-train:lumber-unload:2",
    ...plan.transfer
  });
  assert.equal(unloaded.cars[0].loads.length, 0);
  assert.equal(unloaded.locations.find(item => item.locationId === "building-supply").inventory.lumber, plan.transfer.quantity);
});
