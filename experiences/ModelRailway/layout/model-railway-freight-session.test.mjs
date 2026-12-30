import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayFreightSession } from "./model-railway-freight-session.mjs";

function session() {
  return createRailwayFreightSession({
    routeLengthMetres: 10,
    trainId: "local-freight-01",
    stops: [
      { stopId: "farm", name: "Farm loading pen", distanceMetres: 2, locationId: "farm-loading-pen" },
      { stopId: "stockyard", name: "Stockyard", distanceMetres: 7, locationId: "stockyard" }
    ],
    locations: [
      { locationId: "farm-loading-pen", name: "Farm loading pen", inventory: { livestock: 8 }, outboundCargoTypes: ["livestock"] },
      { locationId: "stockyard", name: "Stockyard", inboundCargoTypes: ["livestock"] }
    ],
    cars: [
      { carId: "stock-car-01", carType: "stock-car", capacityUnits: 6, locationId: "farm-loading-pen" }
    ]
  });
}

test("Physics-distance stop crossings do not teleport freight cars; confirmed car movement enables delivery", () => {
  const operating = session();
  assert.deepEqual(operating.advance(0).arrivals, []);

  const pickup = operating.advance(3).arrivals[0];
  assert.equal(pickup.stopId, "farm");
  assert.equal(operating.getState().freight.cars[0].locationId, "farm-loading-pen");

  const loaded = operating.load({
    arrivalEventId: pickup.eventId,
    eventId: "livestock-load-001",
    carId: "stock-car-01",
    cargoType: "livestock",
    quantity: 4
  });
  assert.equal(loaded.cars[0].loads[0].quantity, 4);
  assert.equal(loaded.locations.find(item => item.locationId === "farm-loading-pen").inventory.livestock, 4);
  operating.depart(pickup.eventId);

  const delivery = operating.advance(8).arrivals[0];
  assert.equal(delivery.stopId, "stockyard");
  assert.equal(operating.getState().freight.cars[0].locationId, "farm-loading-pen");
  assert.throws(() => operating.unload({
    arrivalEventId: delivery.eventId,
    eventId: "unload-before-car-arrival",
    carId: "stock-car-01",
    cargoType: "livestock",
    quantity: 4
  }), /physically at the loading point/);

  const moved = operating.moveCar({
    arrivalEventId: delivery.eventId,
    eventId: "stock-car-arrival-001",
    carId: "stock-car-01",
    fromLocationId: "farm-loading-pen"
  });
  assert.equal(moved.cars[0].locationId, "stockyard");

  const unloaded = operating.unload({
    arrivalEventId: delivery.eventId,
    eventId: "livestock-unload-001",
    carId: "stock-car-01",
    cargoType: "livestock",
    quantity: 4
  });
  assert.equal(unloaded.cars[0].loads.length, 0);
  assert.equal(unloaded.locations.find(item => item.locationId === "stockyard").inventory.livestock, 4);
  assert.equal(operating.getState().stops.events.filter(item => item.eventType === "arrival").length, 2);
});

test("freight transfer and car movement require a currently active arrival", () => {
  const operating = session();
  operating.advance(0);
  assert.throws(() => operating.load({
    arrivalEventId: "not-an-arrival",
    eventId: "load-without-arrival",
    carId: "stock-car-01",
    cargoType: "livestock",
    quantity: 1
  }), /active train arrival/);
  assert.throws(() => operating.moveCar({
    arrivalEventId: "not-an-arrival",
    eventId: "move-without-arrival",
    carId: "stock-car-01",
    fromLocationId: "farm-loading-pen"
  }), /active train arrival/);

  const pickup = operating.advance(3).arrivals[0];
  assert.throws(() => operating.unload({
    arrivalEventId: pickup.eventId,
    eventId: "unload-at-farm",
    carId: "stock-car-01",
    cargoType: "livestock",
    quantity: 1
  }), /does not receive/);
});

test("a stop cannot reference an unknown freight location", () => {
  assert.throws(() => createRailwayFreightSession({
    routeLengthMetres: 10,
    stops: [{ stopId: "ghost", distanceMetres: 2, locationId: "missing" }]
  }), /authored freight location/);
});

test("repeated Physics distance does not create duplicate visits or car movement events", () => {
  const operating = session();
  operating.advance(0);
  const first = operating.advance(3);
  const repeated = operating.advance(3);
  assert.equal(first.arrivals.length, 1);
  assert.deepEqual(repeated.arrivals, []);
  assert.equal(operating.getState().freight.events.filter(item => item.action === "move").length, 0);
});
