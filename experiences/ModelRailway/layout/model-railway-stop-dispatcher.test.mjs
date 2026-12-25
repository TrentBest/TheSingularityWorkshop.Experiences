import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayStopDispatcher } from "./model-railway-stop-dispatcher.mjs";

test("detects forward industry-stop crossings in route order", () => {
  const stops = createRailwayStopDispatcher({
    routeLengthMetres: 10,
    trainId: "freight-01",
    stops: [
      { stopId: "dairy", distanceMetres: 7 },
      { stopId: "farm", distanceMetres: 3 }
    ]
  });
  assert.deepEqual(stops.advance(0), []);
  const arrivals = stops.advance(8);
  assert.deepEqual(arrivals.map(item => item.stopId), ["farm", "dairy"]);
  assert.deepEqual(arrivals.map(item => item.eventType), ["arrival", "arrival"]);
});

test("detects crossings over the route seam and assigns a new lap identity", () => {
  const stops = createRailwayStopDispatcher({
    routeLengthMetres: 10,
    stops: [{ stopId: "farm", distanceMetres: 2 }]
  });
  stops.advance(9);
  const arrivals = stops.advance(13);
  assert.equal(arrivals.length, 1);
  assert.equal(arrivals[0].cycleIndex, 1);
  assert.equal(arrivals[0].routeDistanceMetres, 12);
});

test("reverse travel detects every stop in reverse order across route cycles", () => {
  const stops = createRailwayStopDispatcher({
    routeLengthMetres: 10,
    stops: [
      { stopId: "farm", distanceMetres: 2 },
      { stopId: "dairy", distanceMetres: 7 }
    ]
  });
  stops.advance(12);
  const arrivals = stops.advance(1);
  assert.deepEqual(arrivals.map(item => item.stopId), ["dairy", "farm"]);
  assert.deepEqual(arrivals.map(item => item.direction), [-1, -1]);
  assert.deepEqual(arrivals.map(item => item.cycleIndex), [0, 0]);
});

test("arrival remains active until one explicit departure and cannot depart twice", () => {
  const stops = createRailwayStopDispatcher({
    routeLengthMetres: 10,
    stops: [{ stopId: "farm", distanceMetres: 2 }]
  });
  stops.advance(1);
  const [arrival] = stops.advance(3);
  assert.equal(stops.getState().activeVisits.length, 1);
  const departure = stops.depart(arrival.eventId);
  assert.equal(departure.eventType, "departure");
  assert.equal(departure.eventId, arrival.eventId + ":departure");
  assert.equal(stops.getState().activeVisits.length, 0);
  assert.throws(() => stops.depart(arrival.eventId), /active arrival/);
});

test("repeated stationary frames do not duplicate arrivals", () => {
  const stops = createRailwayStopDispatcher({
    routeLengthMetres: 10,
    stops: [{ stopId: "farm", distanceMetres: 2 }]
  });
  stops.advance(1);
  assert.equal(stops.advance(2).length, 1);
  assert.deepEqual(stops.advance(2), []);
  assert.deepEqual(stops.advance(2), []);
});

test("rejects invalid stop identities, distances, and Physics positions", () => {
  assert.throws(() => createRailwayStopDispatcher({ routeLengthMetres: 0 }), /route length/);
  assert.throws(() => createRailwayStopDispatcher({
    routeLengthMetres: 10,
    stops: [{ stopId: "bad", distanceMetres: 10 }]
  }), /within the route/);
  const stops = createRailwayStopDispatcher({ routeLengthMetres: 10 });
  assert.throws(() => stops.advance(Number.NaN), /finite/);
});
