import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayBenchworkAssembly, listRailwayTablePresets } from "./model-railway-benchwork.mjs";

test("three table presets are physically distinct installations", () => {
  const tables = listRailwayTablePresets();
  assert.equal(tables.length, 3);
  assert.deepEqual(tables.map(table => table.tableId), ["home-compact", "intermediate-scenic", "freight-yard"]);
  assert.equal(new Set(tables.map(table => table.operatingRole)).size, 3);
  assert.equal(new Set(tables.map(table => table.widthMetres + "x" + table.depthMetres)).size, 3);
});

test("compact home benchwork exposes individual framing members and cut plywood", () => {
  const assembly = createRailwayBenchworkAssembly("home-compact");
  assert.equal(assembly.schema, "singularity.model-railway-benchwork.v1");
  assert.equal(assembly.table.widthMetres, 1.8288);
  assert.ok(assembly.members.filter(item => item.kind === "perimeter-rail").length === 4);
  assert.ok(assembly.members.some(item => item.kind === "cross-joist"));
  assert.equal(assembly.members.filter(item => item.kind === "table-leg").length, 4);
  assert.ok(assembly.plywoodPanels.length >= 1);
  assert.ok(assembly.plywoodPanels.every(panel => panel.size.y === 0.018));
  assert.ok(assembly.supportRelationships.every(item => item.supportIds.length >= 4));
});

test("freight yard benchwork is modular and receives intermediate leg support", () => {
  const assembly = createRailwayBenchworkAssembly("freight-yard");
  assert.equal(assembly.table.widthMetres, 4.8768);
  assert.equal(assembly.moduleBoundariesMetres.length, 3);
  assembly.moduleBoundariesMetres.forEach((value, index) => assert.ok(Math.abs(value - [1.2192, 2.4384, 3.6576][index]) < 1e-9));
  assert.ok(assembly.members.filter(item => item.kind === "table-leg").length > 4);
  assert.equal(assembly.plywoodPanels.length, 4);
  assert.ok(assembly.members.every(item => item.memberId && item.size.x > 0 && item.size.y > 0 && item.size.z > 0));
});

test("framing uses actual dressed 2x4 dimensions, not nominal dimensions", () => {
  const assembly = createRailwayBenchworkAssembly("intermediate-scenic");
  assert.equal(assembly.materials.framing.nominalSize, "2x4");
  assert.equal(assembly.materials.framing.actualWidthMetres, 0.0381);
  assert.equal(assembly.materials.framing.actualDepthMetres, 0.0889);
  assert.match(assembly.evidenceClass, /not-structural-engineering-certification/);
});

test("unknown table identities fail closed", () => {
  assert.throws(() => createRailwayBenchworkAssembly("mega-super-layout"), /Unknown railway table preset/);
});
