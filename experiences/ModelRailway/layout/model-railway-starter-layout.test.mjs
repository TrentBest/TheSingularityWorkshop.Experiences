import test from "node:test";
import assert from "node:assert/strict";
import { createStarterRailwayLayout } from "./model-railway-starter-layout.mjs";

test("starter HO oval is fitted to the physically compact home table", () => {
  const layout = createStarterRailwayLayout();
  assert.equal(layout.scaleId, "HO");
  assert.equal(layout.table.tableId, "home-compact");
  assert.equal(layout.table.widthMetres, 1.8288);
  assert.equal(layout.table.depthMetres, 0.9144);
  assert.equal(layout.route.length, 192);
  assert.deepEqual(layout.track.centerline[0], layout.track.centerline.at(-1));
  for (const point of layout.route) {
    assert.ok(point.x >= 0.1 && point.x <= layout.table.widthMetres - 0.1);
    assert.ok(point.z >= 0.1 && point.z <= layout.table.depthMetres - 0.1);
  }
  assert.ok(layout.track.mesh.rails.indices.length > 0);
  assert.ok(layout.track.mesh.sleepers.indices.length > 0);
  assert.equal(layout.track.gaugeMetres, 0.0165);
  assert.equal(layout.consist.length, 3);
});

test("starter simulation composes visible rolling-stock assets with player controls", async () => {
  const { createStarterRailwaySimulation } = await import("./model-railway-starter-layout.mjs");
  const simulation = createStarterRailwaySimulation();
  assert.equal(simulation.rollingStock.length, 3);
  assert.equal(simulation.rollingStock[0].kind, "locomotive");
  assert.ok(simulation.rollingStock[0].parts.some(part => part.semanticRole === "locomotive-cab"));
  assert.ok(simulation.rollingStock[1].parts.some(part => part.semanticRole === "freight-deck"));
  assert.ok(!simulation.rollingStock[1].parts.some(part => part.semanticRole === "car-body"));
  assert.equal(simulation.controller.getState().running, false);
  simulation.controller.start();
  simulation.controller.setThrottle(1);
  const moving = simulation.controller.advance(0.25);
  assert.ok(moving.speedMetresPerSecond > 0);
});

test("starter layout returns deterministic geometry and stable identities", () => {
  const first = createStarterRailwayLayout();
  const second = createStarterRailwayLayout();
  assert.deepEqual(first.route, second.route);
  assert.equal(first.layoutId, second.layoutId);
  assert.equal(first.consist[0].stockId, "starter-diesel-01");
});

test("three selectable track plans occupy three physically distinct tables", () => {
  const compact = createStarterRailwayLayout({ layoutId: "oval" });
  const scenic = createStarterRailwayLayout({ layoutId: "figure-eight" });
  const yard = createStarterRailwayLayout({ layoutId: "over-under" });
  assert.deepEqual(
    [compact.table.tableId, scenic.table.tableId, yard.table.tableId],
    ["home-compact", "intermediate-scenic", "freight-yard"],
  );
  assert.equal(new Set([compact, scenic, yard].map(layout => layout.table.widthMetres + "x" + layout.table.depthMetres)).size, 3);
  for (const layout of [compact, scenic, yard]) {
    for (const point of layout.route) {
      assert.ok(point.x >= 0.1 && point.x <= layout.table.widthMetres - 0.1);
      assert.ok(point.z >= 0.1 && point.z <= layout.table.depthMetres - 0.1);
    }
  }
});

test("selectable figure-eight preset stays level and compiles both loops", () => {
  const layout = createStarterRailwayLayout({ layoutId: "figure-eight" });
  assert.equal(layout.layoutId, "starter-ho-figure-eight");
  assert.equal(layout.table.tableId, "intermediate-scenic");
  assert.equal(layout.route.length, 192);
  assert.ok(layout.route.every(point => point.y === 0));
  assert.ok(layout.track.mesh.rails.indices.length > 0);
  assert.ok(layout.track.mesh.sleepers.indices.length > 0);
});

test("over-under preset separates the two figure-eight crossings by elevation", () => {
  const layout = createStarterRailwayLayout({ layoutId: "over-under" });
  assert.equal(layout.layoutId, "starter-ho-over-under");
  assert.equal(layout.table.tableId, "freight-yard");
  assert.ok(layout.track.maximumElevationMetres > 0.11);
  assert.equal(layout.track.minimumElevationMetres, 0);
  const upperCrossing = layout.route[0];
  const lowerCrossing = layout.route[96];
  assert.ok(Math.hypot(upperCrossing.x - lowerCrossing.x, upperCrossing.z - lowerCrossing.z) < 1e-9);
  assert.ok(upperCrossing.y > lowerCrossing.y + 0.11);
  assert.ok(layout.track.mesh.rails.positions.some((value, index) => index % 3 === 1 && value > 0.1));
});

test("unknown layout and table presets fail closed", () => {
  assert.throws(() => createStarterRailwayLayout({ layoutId: "pretend-mountain" }), /Unknown railway layout preset/);
  assert.throws(() => createStarterRailwayLayout({ tableId: "mega-super-layout" }), /Unknown railway table preset/);
});
