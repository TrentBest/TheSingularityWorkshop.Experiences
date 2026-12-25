import { createRailwayStopDispatcher } from "./model-railway-stop-dispatcher.mjs";
import { createRailwayFreightOperations } from "./model-railway-freight-operations.mjs";

/**
 * Joins Physics-distance stop events to the existing freight inventory contract.
 * This is a deterministic operating-session domain adapter: it does not own train
 * motion, infer physical sidings, or render cargo. The host supplies authored stops.
 */
export function createRailwayFreightSession({
  routeLengthMetres,
  trainId = "starter-local-freight",
  stops = [],
  locations = [],
  cars = []
} = {}) {
  if (!Array.isArray(locations) || !Array.isArray(cars) || !Array.isArray(stops)) {
    throw new TypeError("Freight session locations, cars, and stops must be arrays.");
  }
  const locationIds = new Set(locations.map(location => location?.locationId));
  for (const stop of stops) {
    if (!stop || typeof stop.locationId !== "string" || !locationIds.has(stop.locationId)) {
      throw new RangeError("Every railway stop must reference an authored freight location.");
    }
  }

  const dispatcher = createRailwayStopDispatcher({ routeLengthMetres, trainId, stops });
  const freight = createRailwayFreightOperations({ locations, cars });

  function activeVisit(arrivalEventId) {
    if (typeof arrivalEventId !== "string" || !arrivalEventId.trim()) {
      throw new TypeError("A stable active arrival event ID is required.");
    }
    const visit = dispatcher.getState().activeVisits.find(item => item.eventId === arrivalEventId);
    if (!visit) throw new RangeError("Freight handling requires an active train arrival.");
    return visit;
  }

  function advance(physicsDistanceMetres) {
    const arrivals = dispatcher.advance(physicsDistanceMetres);
    for (const arrival of arrivals) {
      const state = freight.getState();
      for (const car of state.cars) {
        if (car.locationId === arrival.locationId) continue;
        freight.moveCar({
          eventId: arrival.eventId + ":car:" + car.carId,
          carId: car.carId,
          fromLocationId: car.locationId,
          toLocationId: arrival.locationId
        });
      }
    }
    return Object.freeze({
      arrivals,
      state: getState()
    });
  }

  function load({ arrivalEventId, eventId, carId, cargoType, quantity }) {
    const visit = activeVisit(arrivalEventId);
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight transfer event ID is required.");
    return freight.load({
      eventId,
      carId,
      locationId: visit.locationId,
      cargoType,
      quantity
    });
  }

  function unload({ arrivalEventId, eventId, carId, cargoType, quantity }) {
    const visit = activeVisit(arrivalEventId);
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight transfer event ID is required.");
    return freight.unload({
      eventId,
      carId,
      locationId: visit.locationId,
      cargoType,
      quantity
    });
  }

  function depart(arrivalEventId) {
    activeVisit(arrivalEventId);
    return dispatcher.depart(arrivalEventId);
  }

  function getState() {
    return Object.freeze({
      schema: "singularity.model-railway-freight-session.v1",
      trainId,
      stops: dispatcher.getState(),
      freight: freight.getState()
    });
  }

  return Object.freeze({ advance, load, unload, depart, getState });
}
