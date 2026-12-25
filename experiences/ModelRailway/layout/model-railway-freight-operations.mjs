const CARGO = Object.freeze({
  livestock: Object.freeze({ cargoType: "livestock", unitName: "head", label: "Livestock" }),
  "milk-crates": Object.freeze({ cargoType: "milk-crates", unitName: "crate", label: "Milk crates" }),
  lumber: Object.freeze({ cargoType: "lumber", unitName: "bundle", label: "Lumber" }),
  coal: Object.freeze({ cargoType: "coal", unitName: "tonne", label: "Coal" }),
  containers: Object.freeze({ cargoType: "containers", unitName: "container", label: "Shipping containers" }),
});

const CAR_TYPES = Object.freeze({
  "stock-car": Object.freeze(["livestock"]),
  boxcar: Object.freeze(["milk-crates", "lumber"]),
  flatcar: Object.freeze(["lumber", "containers"]),
  hopper: Object.freeze(["coal"]),
  reefer: Object.freeze(["milk-crates"]),
});

const finitePositive = value => Number.isSafeInteger(value) && value > 0;
const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};

/**
 * Deterministic freight handling domain. It owns inventory transfers, not train
 * motion or visual effects. A host moves the car to a loading point and issues
 * a stable transfer event; Renderer can then visualize the resulting cargo state.
 */
export function createRailwayFreightOperations({ locations = [], cars = [] } = {}) {
  if (!Array.isArray(locations) || !Array.isArray(cars)) throw new TypeError("Freight locations and cars must be arrays.");
  const locationState = new Map();
  for (const location of locations) {
    if (!location || typeof location.locationId !== "string" || !location.locationId.trim()
      || locationState.has(location.locationId)) throw new TypeError("Freight locations need unique stable identities.");
    const inventory = { ...(location.inventory ?? {}) };
    for (const [cargoType, quantity] of Object.entries(inventory)) {
      if (!CARGO[cargoType] || !finitePositive(quantity)) throw new RangeError("Location inventory contains an unsupported cargo type or quantity.");
    }
    const outboundCargoTypes = [...(location.outboundCargoTypes ?? Object.keys(inventory))];
    const inboundCargoTypes = [...(location.inboundCargoTypes ?? [])];
    if ([...outboundCargoTypes, ...inboundCargoTypes].some(type => !CARGO[type])) throw new RangeError("Location cargo compatibility is invalid.");
    locationState.set(location.locationId, {
      locationId: location.locationId, name: location.name ?? location.locationId,
      kind: location.kind ?? "industry", inventory,
      outboundCargoTypes, inboundCargoTypes,
    });
  }
  const carState = new Map();
  for (const car of cars) {
    if (!car || typeof car.carId !== "string" || !car.carId.trim() || carState.has(car.carId)
      || !CAR_TYPES[car.carType] || !finitePositive(car.capacityUnits)
      || !locationState.has(car.locationId)) throw new TypeError("Freight cars need unique IDs, a supported car type, capacity, and an existing location.");
    carState.set(car.carId, {
      carId: car.carId, carType: car.carType, capacityUnits: car.capacityUnits,
      locationId: car.locationId, loads: [],
    });
  }
  const events = [];
  const eventResults = new Map();
  const snapshot = () => freeze({
    schema: "singularity.model-railway-freight-state.v1",
    locations: [...locationState.values()].map(item => ({ ...item, inventory: { ...item.inventory }, outboundCargoTypes: [...item.outboundCargoTypes], inboundCargoTypes: [...item.inboundCargoTypes] })),
    cars: [...carState.values()].map(item => ({ ...item, loads: item.loads.map(load => ({ ...load })) })),
    events: events.map(event => ({ ...event })),
  });
  function transfer({ eventId, action, carId, locationId, cargoType, quantity }) {
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight event ID is required.");
    if (eventResults.has(eventId)) {
      const prior = eventResults.get(eventId);
      if (prior.command !== JSON.stringify({ action, carId, locationId, cargoType, quantity })) {
        throw new RangeError("A freight event ID cannot be reused for a different command.");
      }
      return prior.result;
    }
    if (!["load", "unload"].includes(action) || !finitePositive(quantity) || !CARGO[cargoType]) {
      throw new RangeError("Freight transfer action, cargo type, or quantity is invalid.");
    }
    const car = carState.get(carId), location = locationState.get(locationId);
    if (!car || !location) throw new RangeError("Freight transfer references an unknown car or location.");
    if (car.locationId !== locationId) throw new RangeError("The freight car must be physically at the loading point.");
    if (!CAR_TYPES[car.carType].includes(cargoType)) throw new RangeError("This freight-car type cannot carry the selected cargo.");
    if (action === "load") {
      if (!location.outboundCargoTypes.includes(cargoType)) throw new RangeError("This industry does not ship the selected cargo.");
      if ((location.inventory[cargoType] ?? 0) < quantity) throw new RangeError("Industry inventory is insufficient for this load.");
      const occupied = car.loads.reduce((sum, item) => sum + item.quantity, 0);
      if (occupied + quantity > car.capacityUnits) throw new RangeError("Freight-car capacity would be exceeded.");
      location.inventory[cargoType] -= quantity;
      if (location.inventory[cargoType] === 0) delete location.inventory[cargoType];
      const existing = car.loads.find(item => item.cargoType === cargoType);
      if (existing) existing.quantity += quantity;
      else car.loads.push({ cargoType, quantity });
    } else {
      if (!location.inboundCargoTypes.includes(cargoType)) throw new RangeError("This destination does not receive the selected cargo.");
      const loaded = car.loads.find(item => item.cargoType === cargoType);
      if (!loaded || loaded.quantity < quantity) throw new RangeError("The freight car does not contain enough of the selected cargo.");
      loaded.quantity -= quantity;
      if (loaded.quantity === 0) car.loads = car.loads.filter(item => item !== loaded);
      location.inventory[cargoType] = (location.inventory[cargoType] ?? 0) + quantity;
    }
    const event = freeze({ eventId, action, carId, locationId, cargoType, quantity, unitName: CARGO[cargoType].unitName });
    events.push(event);
    const result = snapshot();
    eventResults.set(eventId, { command: JSON.stringify({ action, carId, locationId, cargoType, quantity }), result });
    return result;
  }
  function moveCar({ eventId, carId, fromLocationId, toLocationId }) {
    if (typeof eventId !== "string" || !eventId.trim()) throw new TypeError("A stable freight event ID is required.");
    const command = JSON.stringify({ action: "move", carId, fromLocationId, toLocationId });
    if (eventResults.has(eventId)) {
      const prior = eventResults.get(eventId);
      if (prior.command !== command) throw new RangeError("A freight event ID cannot be reused for a different command.");
      return prior.result;
    }
    const car = carState.get(carId);
    if (!car || car.locationId !== fromLocationId || !locationState.has(toLocationId)) {
      throw new RangeError("Freight car movement must start at its current location and end at an existing location.");
    }
    car.locationId = toLocationId;
    events.push(freeze({ eventId, action: "move", carId, fromLocationId, toLocationId }));
    const result = snapshot();
    eventResults.set(eventId, { command, result });
    return result;
  }
  return Object.freeze({
    getState: snapshot,
    load: command => transfer({ ...command, action: "load" }),
    unload: command => transfer({ ...command, action: "unload" }),
    moveCar,
  });
}

export function listRailwayFreightCargo() {
  return Object.freeze(Object.values(CARGO).map(item => freeze({ ...item })));
}

export function listRailwayFreightCarTypes() {
  return freeze(Object.entries(CAR_TYPES).map(([carType, cargoTypes]) => ({ carType, cargoTypes: [...cargoTypes] })));
}
