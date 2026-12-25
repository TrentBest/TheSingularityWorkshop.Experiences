import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayFreightOperations, listRailwayFreightCargo } from "./model-railway-freight-operations.mjs";

function yard() {
  return createRailwayFreightOperations({
    locations: [
      { locationId: "farm-loading-pen", name: "Farm loading pen", kind: "livestock-loading", inventory: { livestock: 8 }, outboundCargoTypes: ["livestock"] },
      { locationId: "stockyard", name: "Stockyard", kind: "livestock-unloading", inboundCargoTypes: ["livestock"] },
      { locationId: "dairy-platform", name: "Dairy platform", kind: "dairy-loading", inventory: { "milk-crates": 12 }, outboundCargoTypes: ["milk-crates"] },
      { locationId: "city-dairy", name: "City dairy", kind: "dairy-unloading", inboundCargoTypes: ["milk-crates"] }
    ],
    cars: [
      { carId: "stock-car-01", carType: "stock-car", capacityUnits: 6, locationId: "farm-loading-pen" },
      { carId: "reefer-01", carType: "reefer", capacityUnits: 10, locationId: "dairy-platform" }
    ]
  });
}

test("livestock can be loaded at a pen and delivered into a stockyard inventory", () => {
  const freight = yard();
  const loaded = freight.load({ eventId: "load-pigs-001", carId: "stock-car-01", locationId: "farm-loading-pen", cargoType: "livestock", quantity: 5 });
  assert.equal(loaded.cars.find(car => car.carId === "stock-car-01").loads[0].quantity, 5);
  assert.equal(loaded.locations.find(location => location.locationId === "farm-loading-pen").inventory.livestock, 3);
  assert.throws(() => freight.unload({ eventId: "unload-pigs-too-early", carId: "stock-car-01", locationId: "farm-loading-pen", cargoType: "livestock", quantity: 5 }), /does not receive/);
  freight.moveCar({ eventId: "move-stock-car-001", carId: "stock-car-01", fromLocationId: "farm-loading-pen", toLocationId: "stockyard" });
  const delivered = freight.unload({ eventId: "unload-pigs-001", carId: "stock-car-01", locationId: "stockyard", cargoType: "livestock", quantity: 5 });
  assert.equal(delivered.cars.find(car => car.carId === "stock-car-01").loads.length, 0);
  assert.equal(delivered.locations.find(location => location.locationId === "stockyard").inventory.livestock, 5);
});

test("milk crates move through a compatible reefer and into a receiving dairy", () => {
  const freight = yard();
  freight.load({ eventId: "milk-load-1", carId: "reefer-01", locationId: "dairy-platform", cargoType: "milk-crates", quantity: 8 });
  freight.moveCar({ eventId: "milk-move-1", carId: "reefer-01", fromLocationId: "dairy-platform", toLocationId: "city-dairy" });
  const state = freight.unload({ eventId: "milk-unload-1", carId: "reefer-01", locationId: "city-dairy", cargoType: "milk-crates", quantity: 8 });
  assert.equal(state.cars.find(car => car.carId === "reefer-01").loads.length, 0);
  assert.equal(state.locations.find(location => location.locationId === "city-dairy").inventory["milk-crates"], 8);
});

test("freight handling rejects incompatible cars, over-capacity loads, and missing inventory", () => {
  const freight = yard();
  assert.throws(() => freight.load({ eventId: "wrong-car", carId: "reefer-01", locationId: "dairy-platform", cargoType: "livestock", quantity: 1 }), /cannot carry/);
  assert.throws(() => freight.load({ eventId: "too-many-pigs", carId: "stock-car-01", locationId: "farm-loading-pen", cargoType: "livestock", quantity: 7 }), /capacity/);
  assert.throws(() => freight.load({ eventId: "no-pigs", carId: "stock-car-01", locationId: "farm-loading-pen", cargoType: "livestock", quantity: 9 }), /inventory/);
});

test("freight transfer events are idempotent and preserve their audit identity", () => {
  const freight = yard();
  const command = { eventId: "load-pigs-once", carId: "stock-car-01", locationId: "farm-loading-pen", cargoType: "livestock", quantity: 2 };
  const first = freight.load(command);
  const second = freight.load(command);
  assert.deepEqual(second, first);
  assert.equal(freight.getState().events.length, 1);
  assert.throws(() => freight.load({ ...command, quantity: 3 }), /cannot be reused/);
  assert.equal(freight.getState().locations.find(location => location.locationId === "farm-loading-pen").inventory.livestock, 6);
});

test("freight cars must be at the physical loading or unloading location", () => {
  const freight = yard();
  assert.throws(() => freight.load({ eventId: "wrong-location", carId: "stock-car-01", locationId: "dairy-platform", cargoType: "livestock", quantity: 1 }), /physically at/);
});

test("cargo registry exposes the initial visible freight handling families", () => {
  assert.deepEqual(listRailwayFreightCargo().map(item => item.cargoType), ["livestock", "milk-crates", "lumber", "coal", "containers"]);
});
