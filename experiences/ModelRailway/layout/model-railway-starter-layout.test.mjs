import test from "node:test";
import assert from "node:assert/strict";
import { createStarterRailwayLayout } from "./model-railway-starter-layout.mjs";

test("starter HO layout is a closed oval inside the authored hobby table", () => {
  const layout = createStarterRailwayLayout();
  assert.equal(layout.scaleId, "HO");
  assert.equal(layout.table.widthMetres, 2.4);
  assert.equal(layout.table.depthMetres, 1.2);
  assert.equal(layout.route.length, 48);
  assert.deepEqual(layout.track.centerline[0], layout.track.centerline.at(-1));
  for (const point of layout.route) {
    assert.ok(point.x > 0 && point.x < layout.table.widthMetres);
    assert.ok(point.z > 0 && point.z < layout.table.depthMetres);
  }
  assert.ok(layout.track.mesh.rails.indices.length > 0);
  assert.ok(layout.track.mesh.sleepers.indices.length > 0);
  assert.equal(layout.track.gaugeMetres, 0.0165);
  assert.equal(layout.consist.length, 3);
});

test("starter layout returns deterministic geometry and stable identities", () => {
  const first = createStarterRailwayLayout();
  const second = createStarterRailwayLayout();
  assert.deepEqual(first.route, second.route);
  assert.equal(first.layoutId, second.layoutId);
  assert.equal(first.consist[0].stockId, "starter-diesel-01");
});
