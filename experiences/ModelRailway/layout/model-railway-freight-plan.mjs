const finite = Number.isFinite;

/**
 * Produces a deterministic operating plan from the active manifest route.
 * Stops are explicit main-line operating markers, not claims of built sidings.
 */
export function createRailwayFreightPlan({
  route,
  trainId = "starter-local-freight",
  carId = "starter-boxcar-01",
  capacityUnits = 12,
  cargoQuantity = 4
} = {}) {
  if (!Array.isArray(route) || route.length < 3
    || route.some(point => !point || !finite(point.x) || !finite(point.z))) {
    throw new TypeError("A freight plan requires at least three finite authored route points.");
  }
  if (typeof trainId !== "string" || !trainId.trim()
    || typeof carId !== "string" || !carId.trim()
    || !Number.isSafeInteger(capacityUnits) || capacityUnits <= 0
    || !Number.isSafeInteger(cargoQuantity) || cargoQuantity <= 0
    || cargoQuantity > capacityUnits) {
    throw new RangeError("Freight plan identities, capacity, and cargo quantity are invalid.");
  }

  let routeLengthMetres = 0;
  for (let index = 0; index < route.length; index++) {
    const current = route[index];
    const next = route[(index + 1) % route.length];
    routeLengthMetres += Math.hypot(next.x - current.x, (next.y ?? 0) - (current.y ?? 0), next.z - current.z);
  }
  if (!finite(routeLengthMetres) || routeLengthMetres <= 0) {
    throw new RangeError("The authored route must have a positive finite closed-loop length.");
  }

  const stops = Object.freeze([
    Object.freeze({
      stopId: "timber-mill",
      name: "Timber mill · loading marker",
      distanceMetres: routeLengthMetres * 0.2,
      locationId: "timber-mill"
    }),
    Object.freeze({
      stopId: "building-supply",
      name: "Building supply · delivery marker",
      distanceMetres: routeLengthMetres * 0.65,
      locationId: "building-supply"
    })
  ]);
  return Object.freeze({
    schema: "singularity.model-railway-freight-plan.v1",
    trainId,
    routeLengthMetres,
    operatingPointKind: "authored-mainline-marker-no-siding-geometry",
    stops,
    locations: Object.freeze([
      Object.freeze({ locationId: "departure-yard", name: "Departure yard", inventory: {}, outboundCargoTypes: [], inboundCargoTypes: [] }),
      Object.freeze({ locationId: "timber-mill", name: "Timber mill", kind: "industry", inventory: { lumber: 8 }, outboundCargoTypes: ["lumber"], inboundCargoTypes: [] }),
      Object.freeze({ locationId: "building-supply", name: "Building supply", kind: "industry", inventory: {}, outboundCargoTypes: [], inboundCargoTypes: ["lumber"] })
    ]),
    cars: Object.freeze([
      Object.freeze({ carId, carType: "flatcar", capacityUnits, locationId: "departure-yard" })
    ]),
    transfer: Object.freeze({ carId, cargoType: "lumber", quantity: cargoQuantity, unitName: "bundle" })
  });
}
