import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayBenchworkAssembly } from "./model-railway-benchwork.mjs";
import { createRailwayBenchworkRenderParts } from "./model-railway-benchwork-render.mjs";

test("benchwork exports every physical member and deck panel as Renderer geometry", () => {
  const assembly = createRailwayBenchworkAssembly("home-compact");
  const parts = createRailwayBenchworkRenderParts(assembly);
  assert.equal(parts.length, assembly.members.length + assembly.plywoodPanels.length);
  assert.equal(parts.filter(part => part.semanticRole === "benchwork-leg").length, 4);
  assert.equal(parts.filter(part => part.semanticRole === "benchwork-joist").length,
    assembly.members.filter(member => member.kind === "cross-joist").length);
  assert.equal(parts.filter(part => part.semanticRole === "benchwork-plywood-deck").length,
    assembly.plywoodPanels.length);
  for (const part of parts) {
    assert.equal(part.positions.length, 24);
    assert.equal(part.indices.length, 36);
    assert.equal(part.worldTransform.length, 16);
    assert.ok(part.positions.every(Number.isFinite));
    assert.ok(part.indices.every(index => Number.isInteger(index) && index >= 0 && index < 8));
    assert.deepEqual(part.detailTiers, ["near", "mid", "far"]);
  }
});

test("benchwork renderer export preserves independent stable identities", () => {
  const assembly = createRailwayBenchworkAssembly("freight-yard");
  const first = createRailwayBenchworkRenderParts(assembly);
  const second = createRailwayBenchworkRenderParts(assembly);
  assert.deepEqual(first, second);
  assert.equal(new Set(first.map(part => part.partKey)).size, first.length);
  assert.ok(first.some(part => part.semanticRole === "benchwork-perimeter-rail"));
});
