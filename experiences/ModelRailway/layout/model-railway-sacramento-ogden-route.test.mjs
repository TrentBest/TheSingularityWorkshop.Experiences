import test from "node:test";
import assert from "node:assert/strict";
import { SACRAMENTO_OGDEN_ROUTE, validateSacramentoOgdenRoute } from "./model-railway-sacramento-ogden-route.mjs";

test("historic Amtrak route study is bounded, stable, and geographically ordered", () => {
  const route = SACRAMENTO_OGDEN_ROUTE;
  assert.equal(route.routeId, "sacramento-ogden-historic-amtrak");
  assert.equal(route.routeIdentity.origin.code, "SAC");
  assert.equal(route.routeIdentity.destination.name, "Ogden Union Station");
  assert.equal(route.modelingStatus, "route-study-waypoints-awaiting-authored-track-geometry");
  assert.equal(validateSacramentoOgdenRoute(route).valid, true);
  assert.deepEqual(route.modules.map(item => item.moduleId), [
    "sacramento-valley", "sierra-ascent", "nevada-basins",
    "great-salt-lake-causeway", "ogden-arrival"
  ]);
});

test("historic service phases preserve the Ogden-era distinction", () => {
  const phases = SACRAMENTO_OGDEN_ROUTE.service.serviceNames;
  assert.deepEqual(phases.map(item => item.name), ["San Francisco Zephyr", "California Zephyr"]);
  assert.equal(phases[0].from, "1971-05-01");
  assert.equal(phases[1].through, "1983-10-30");
  assert.equal(SACRAMENTO_OGDEN_ROUTE.service.routeEra.through, "1983-10-30");
  assert.match(SACRAMENTO_OGDEN_ROUTE.routeIdentity.alignment, /Donner Pass/);
  assert.match(SACRAMENTO_OGDEN_ROUTE.routeIdentity.alignment, /Great Salt Lake causeway/);
});

test("waypoints resolve to real modules and remain in local module bounds", () => {
  const route = SACRAMENTO_OGDEN_ROUTE;
  const modules = new Set(route.modules.map(item => item.moduleId));
  for (const waypoint of route.waypoints) {
    assert.ok(modules.has(waypoint.moduleId), waypoint.id);
    assert.ok(waypoint.progress >= 0 && waypoint.progress <= 1, waypoint.id);
  }
  assert.equal(route.waypoints[0].id, "sacramento");
  assert.equal(route.waypoints.at(-1).id, "ogden");
});

test("validator rejects duplicate module and waypoint identities", () => {
  const route = structuredClone(SACRAMENTO_OGDEN_ROUTE);
  route.modules.push({ ...route.modules[0] });
  route.waypoints.push({ ...route.waypoints[0] });
  const result = validateSacramentoOgdenRoute(route);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(item => item.includes("module identities")));
  assert.ok(result.errors.some(item => item.includes("Waypoint identities")));
});

test("route remains narrative-neutral and explicitly reusable by story experiences", () => {
  assert.equal(SACRAMENTO_OGDEN_ROUTE.reuse.routeAndRailwayAssetsAreNarrativeNeutral, true);
  assert.equal(SACRAMENTO_OGDEN_ROUTE.reuse.storyLayerOwnsNarrativeAndCharacters, true);
  assert.ok(SACRAMENTO_OGDEN_ROUTE.reuse.compatibleStoryLayers.includes("fictional-onboard-mystery"));
});
