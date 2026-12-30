import { createRailwayStopDispatcher } from "./model-railway-stop-dispatcher.mjs";
import { createRailwayFreightOperations } from "./model-railway-freight-operations.mjs";

/**
 * Joins Physics-distance stop events to the existing freight inventory contract.
 * Physics owns train motion; the host confirms a car's physical arrival before
 * calling moveCar. This adapter never teleports every car to a newly crossed stop.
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
    return Object.freeze({ arrivals, state: getState() });
  }

  /**
   * Records a car's arrival only after the host has confirmed its physical
   * movement with the train to the active stop. The caller supplies the
   * previously recorded location so stale or duplicate movement fails closed.
   */
  function moveCar({ arrivalEventId, eventId, carId, fromLocationId }) {
    const visit = activeVisit(arrivalEventId);
    if (typeof eventId !== "string" || !eventId.trim()) {
      throw new TypeError("A stable freight movement event ID is required.");
    }
    return freight.moveCar({
      eventId,
      carId,
      fromLocationId,
      toLocationId: visit.locationId
    });
  }

  function load({ arrivalEventId, eventId, carId, cargoType, quantity }) {
    const visit = activeVisit(arrivalEventId);
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight transfer event ID is required.");
    return freight.load({ eventId, carId, locationId: visit.locationId, cargoType, quantity });
  }

  function unload({ arrivalEventId, eventId, carId, cargoType, quantity }) {
    const visit = activeVisit(arrivalEventId);
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight transfer event ID is required.");
    return freight.unload({ eventId, carId, locationId: visit.locationId, cargoType, quantity });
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

  return Object.freeze({ advance, moveCar, load, unload, depart, getState });
}
