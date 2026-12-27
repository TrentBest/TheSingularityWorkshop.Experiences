/**
 * Original route-study metadata for the historic Amtrak Sacramento–Ogden corridor.
 * This is a compressed model-railway sequence, not a surveyed full-size alignment.
 */
export const SACRAMENTO_OGDEN_ROUTE = Object.freeze({
  schema: "singularity.model-railway-route-study.v1",
  routeId: "sacramento-ogden-historic-amtrak",
  displayName: "Sacramento to Ogden — Historic Amtrak",
  scaleId: "HO",
  service: {
    serviceNames: [
      { name: "San Francisco Zephyr", from: "1971-05-01", through: "1983-04-23" },
      { name: "California Zephyr", from: "1983-04-24", through: "1983-10-30" }
    ],
    routeEra: { from: "1971-05-01", through: "1983-10-30" },
    description: "Historic Amtrak alignment serving Ogden before the westbound/eastbound service was rerouted to bypass Ogden in October 1983."
  },
  routeIdentity: {
    origin: { name: "Sacramento Valley Station", code: "SAC", state: "CA" },
    destination: { name: "Ogden Union Station", state: "UT" },
    direction: "eastbound",
    alignment: "Southern Pacific Donner Pass route, across northern Nevada and the Great Salt Lake causeway to Ogden",
    modelMode: "compressed-geographic-sequence-not-true-linear-mileage"
  },
  modules: [
    {
      moduleId: "sacramento-valley",
      name: "Sacramento Valley and Central Pacific origins",
      footprint: { widthFeet: 4, lengthFeet: 8 },
      scenery: ["Sacramento Valley", "American River crossing", "Sacramento rail yards", "Central Pacific historic context"],
      industries: ["railroad yard", "agricultural packing", "riverfront freight"],
      mood: "warm valley light, broad fields, dense railroad activity"
    },
    {
      moduleId: "sierra-ascent",
      name: "Roseville, Colfax and the Sierra ascent",
      footprint: { widthFeet: 4, lengthFeet: 8 },
      scenery: ["Roseville railroad yards", "Colfax", "Dutch Flat", "Emigrant Gap", "Donner Summit", "Donner Lake", "Truckee"],
      industries: ["railroad service facilities", "lumber", "mountain-side freight"],
      mood: "steep forested slopes, granite cuts, snow sheds, bridges and tunnels"
    },
    {
      moduleId: "nevada-basins",
      name: "Truckee River and northern Nevada basins",
      footprint: { widthFeet: 4, lengthFeet: 8 },
      scenery: ["Reno", "Truckee River", "high desert basins", "Winnemucca", "Humboldt River", "Elko", "Wells"],
      industries: ["livestock", "mining", "ranch freight", "railroad water and service points"],
      mood: "wide horizons, sagebrush, river corridors and distant ranges"
    },
    {
      moduleId: "great-salt-lake-causeway",
      name: "Wendover and the Great Salt Lake causeway",
      footprint: { widthFeet: 4, lengthFeet: 8 },
      scenery: ["West Wendover", "Bonneville salt flats", "Great Salt Lake causeway", "Lucin Cutoff railroad engineering"],
      industries: ["salt", "mineral freight", "railroad maintenance"],
      mood: "vast reflective water, salt flats, long causeway and open sky"
    },
    {
      moduleId: "ogden-arrival",
      name: "Ogden Union Station and the Wasatch Front",
      footprint: { widthFeet: 4, lengthFeet: 8 },
      scenery: ["Great Salt Lake eastern shore", "Wasatch Front", "Ogden Union Station", "historic transcontinental junction"],
      industries: ["railroad interchange", "passenger terminal", "classification and express freight"],
      mood: "urban railroad approach framed by the Wasatch mountains"
    }
  ],
  waypoints: [
    { id: "sacramento", name: "Sacramento Valley Station", moduleId: "sacramento-valley", progress: 0.08, kind: "amtrak-station", code: "SAC" },
    { id: "american-river", name: "American River crossing", moduleId: "sacramento-valley", progress: 0.34, kind: "scenic-landmark" },
    { id: "roseville", name: "Roseville", moduleId: "sierra-ascent", progress: 0.08, kind: "railroad-town", code: "RSV" },
    { id: "colfax", name: "Colfax", moduleId: "sierra-ascent", progress: 0.32, kind: "amtrak-station", code: "COX" },
    { id: "donner-summit", name: "Donner Summit and snow sheds", moduleId: "sierra-ascent", progress: 0.68, kind: "scenic-landmark" },
    { id: "truckee", name: "Truckee", moduleId: "sierra-ascent", progress: 0.9, kind: "amtrak-station", code: "TRU" },
    { id: "reno", name: "Reno", moduleId: "nevada-basins", progress: 0.12, kind: "amtrak-station", code: "RNO" },
    { id: "winnemucca", name: "Winnemucca", moduleId: "nevada-basins", progress: 0.48, kind: "amtrak-station", code: "WNN" },
    { id: "elko", name: "Elko", moduleId: "nevada-basins", progress: 0.78, kind: "amtrak-station", code: "ELK" },
    { id: "wendover", name: "West Wendover", moduleId: "great-salt-lake-causeway", progress: 0.18, kind: "railroad-corridor-landmark" },
    { id: "lucin-cutoff", name: "Great Salt Lake causeway / Lucin Cutoff", moduleId: "great-salt-lake-causeway", progress: 0.62, kind: "railroad-engineering-landmark" },
    { id: "ogden", name: "Ogden Union Station", moduleId: "ogden-arrival", progress: 0.88, kind: "amtrak-terminal" }
  ],
  provenance: [
    {
      source: "UtahRails — Ogden Union Railway & Depot chronology",
      url: "https://utahrails.net/ogden/ogden-ourd.html",
      supports: "Amtrak San Francisco Zephyr service through Ogden beginning May 1971 and the October 30, 1983 final California Zephyr service through Ogden."
    },
    {
      source: "UtahRails — Amtrak in Utah",
      url: "https://utahrails.net/utahrails/amtrak-in-ut.html",
      supports: "Historic Ogden routing, service-name change, and 1983 transition toward Salt Lake City."
    },
    {
      source: "Amtrak — California Zephyr",
      url: "https://www.amtrak.com/routes/california-zephyr-train.html",
      supports: "Current California Zephyr route context; current service runs via Salt Lake City and does not represent the historic Ogden alignment."
    },
    {
      source: "Amtrak Pioneer Route Passenger Rail Study",
      url: "https://transit509.com/wp-content/uploads/2014/01/amtrak_pioneerservicestudy.pdf",
      supports: "Pioneer service history and connections at Ogden / Salt Lake City."
    }
  ],
  modelingStatus: "route-study-waypoints-awaiting-authored-track-geometry",
  reuse: {
    routeAndRailwayAssetsAreNarrativeNeutral: true,
    compatibleStoryLayers: ["historical-rail-journey", "passenger-operations", "fictional-onboard-mystery"],
    storyLayerOwnsNarrativeAndCharacters: true
  }
});

export function validateSacramentoOgdenRoute(route = SACRAMENTO_OGDEN_ROUTE) {
  const errors = [];
  if (route.schema !== "singularity.model-railway-route-study.v1") errors.push("Unknown route-study schema.");
  if (!route.routeId || !Array.isArray(route.modules) || route.modules.length < 2) errors.push("A route needs a stable identity and multiple physical modules.");
  const moduleIds = new Set(route.modules.map(item => item.moduleId));
  if (moduleIds.size !== route.modules.length) errors.push("Route module identities must be unique.");
  const waypointIds = new Set();
  for (const waypoint of route.waypoints) {
    if (!waypoint.id || waypointIds.has(waypoint.id)) errors.push("Waypoint identities must be present and unique.");
    waypointIds.add(waypoint.id);
    if (!moduleIds.has(waypoint.moduleId)) errors.push("Waypoint references an unknown route module: " + waypoint.id);
    if (!Number.isFinite(waypoint.progress) || waypoint.progress < 0 || waypoint.progress > 1) errors.push("Waypoint progress must be within its module: " + waypoint.id);
  }
  for (const module of route.modules) {
    if (module.footprint.widthFeet !== 4 || module.footprint.lengthFeet !== 8) errors.push("Route modules must retain the authored 4×8 ft footprint: " + module.moduleId);
  }
  if (route.routeIdentity.origin.code !== "SAC" || route.routeIdentity.destination.name !== "Ogden Union Station") errors.push("Route endpoints do not match Sacramento to Ogden.");
  if (route.modelingStatus !== "route-study-waypoints-awaiting-authored-track-geometry") errors.push("Route geometry maturity must remain explicit.");
  return { valid: errors.length === 0, errors };
}
