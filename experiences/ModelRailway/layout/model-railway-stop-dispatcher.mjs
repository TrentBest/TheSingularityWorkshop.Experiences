const finite = Number.isFinite;

/**
 * Converts an unwrapped Physics route distance into deterministic industry-stop
 * crossings. The controller owns motion; this host owns stop identity and events.
 * Distances are absolute (not modulo route length), so laps and reverse travel do
 * not lose crossings at the route seam.
 */
export function createRailwayStopDispatcher({ routeLengthMetres, stops = [], trainId = "starter-local-freight" } = {}) {
  if (!finite(routeLengthMetres) || routeLengthMetres <= 0) {
    throw new RangeError("A positive finite route length is required.");
  }
  if (typeof trainId !== "string" || !trainId.trim()) {
    throw new TypeError("A stable train identity is required.");
  }
  if (!Array.isArray(stops)) throw new TypeError("Railway stops must be an array.");

  const identities = new Set();
  const normalizedStops = stops.map(stop => {
    if (!stop || typeof stop.stopId !== "string" || !stop.stopId.trim()
      || identities.has(stop.stopId) || !finite(stop.distanceMetres)
      || stop.distanceMetres < 0 || stop.distanceMetres >= routeLengthMetres) {
      throw new RangeError("Stops need unique IDs and distances within the route.");
    }
    identities.add(stop.stopId);
    return Object.freeze({
      stopId: stop.stopId,
      name: stop.name ?? stop.stopId,
      distanceMetres: stop.distanceMetres,
      locationId: stop.locationId ?? stop.stopId
    });
  });

  let previousDistance = null;
  const activeVisits = new Map();
  const completed = new Set();
  const history = [];

  function snapshot() {
    return Object.freeze({
      schema: "singularity.model-railway-stop-state.v1",
      trainId,
      previousDistanceMetres: previousDistance,
      activeVisits: [...activeVisits.values()].map(item => ({ ...item })),
      events: history.map(item => ({ ...item }))
    });
  }

  function advance(distanceMetres) {
    if (!finite(distanceMetres)) throw new TypeError("Physics route distance must be finite.");
    if (previousDistance === null) {
      previousDistance = distanceMetres;
      return Object.freeze([]);
    }
    if (distanceMetres === previousDistance) return Object.freeze([]);

    const forward = distanceMetres > previousDistance;
    const arrivals = [];
    for (const stop of normalizedStops) {
      const firstCycle = forward
        ? Math.floor((previousDistance - stop.distanceMetres) / routeLengthMetres) + 1
        : Math.ceil((distanceMetres - stop.distanceMetres) / routeLengthMetres);
      const lastCycle = forward
        ? Math.floor((distanceMetres - stop.distanceMetres) / routeLengthMetres)
        : Math.ceil((previousDistance - stop.distanceMetres) / routeLengthMetres) - 1;
      const cycles = [];
      for (let cycle = firstCycle; forward ? cycle <= lastCycle : cycle <= lastCycle; cycle++) {
        cycles.push(cycle);
      }
      if (!forward) cycles.reverse();
      for (const cycleIndex of cycles) {
        // Math.ceil can produce negative zero for reverse crossings at cycle zero.
        // Canonicalize it so event identities and serialized observations stay stable.
        const stableCycleIndex = cycleIndex === 0 ? 0 : cycleIndex;
        const crossingDistance = stableCycleIndex * routeLengthMetres + stop.distanceMetres;
        const direction = forward ? 1 : -1;
        const eventId = trainId + ":" + stop.stopId + ":" + stableCycleIndex + ":" + direction;
        if (completed.has(eventId) || activeVisits.has(eventId)) continue;
        const event = Object.freeze({
          eventId,
          eventType: "arrival",
          trainId,
          stopId: stop.stopId,
          stopName: stop.name,
          locationId: stop.locationId,
          cycleIndex: stableCycleIndex,
          direction,
          routeDistanceMetres: crossingDistance
        });
        activeVisits.set(eventId, event);
        history.push(event);
        arrivals.push(event);
      }
    }
    arrivals.sort((a, b) => forward
      ? a.routeDistanceMetres - b.routeDistanceMetres
      : b.routeDistanceMetres - a.routeDistanceMetres);
    previousDistance = distanceMetres;
    return Object.freeze(arrivals);
  }

  function depart(eventId) {
    if (typeof eventId !== "string" || !activeVisits.has(eventId)) {
      throw new RangeError("Departure requires an active arrival event.");
    }
    const arrival = activeVisits.get(eventId);
    activeVisits.delete(eventId);
    completed.add(eventId);
    const event = Object.freeze({
      eventId: eventId + ":departure",
      eventType: "departure",
      trainId,
      stopId: arrival.stopId,
      locationId: arrival.locationId,
      cycleIndex: arrival.cycleIndex,
      direction: arrival.direction,
      routeDistanceMetres: arrival.routeDistanceMetres
    });
    history.push(event);
    return event;
  }

  return Object.freeze({ advance, depart, getState: snapshot });
}
