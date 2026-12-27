import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createRailwayRetailDisplayParts } from "./model-railway-retail-display.mjs";

const catalogUrl = new URL("../catalog/model-railway-catalog.example.json", import.meta.url);
const presentationUrl = new URL("../catalog/model-railway-retail-presentation.v1.json", import.meta.url);
const catalogue = JSON.parse(await readFile(catalogUrl, "utf8"));
const presentation = JSON.parse(await readFile(presentationUrl, "utf8"));

function compile(overrides = {}) {
  return createRailwayRetailDisplayParts({
    catalogue,
    presentation,
    shopWallZ: 18,
    shopBayCount: 6,
    shopUsableWidth: 16,
    ...overrides
  });
}

test("sourced HO locomotive boxes compile into distinct shelf and product geometry", () => {
  const scene = compile();
  assert.equal(scene.schema, "singularity.model-railway-retail-display-scene.v1");
  assert.equal(scene.displayCount, 2);
  assert.equal(scene.displays.length, 2);
  assert.equal(new Set(scene.displays.map(item => item.entityKey)).size, 2);
  assert.equal(new Set(scene.displays.map(item => item.entityIdentity)).size, 2);
  assert.ok(scene.parts.length >= 20);
  assert.ok(scene.parts.every(part => part.positions.length > 0 && part.indices.length > 0));
  assert.ok(scene.parts.every(part => part.worldTransform.length === 16));
  assert.ok(scene.parts.every(part => part.detailTiers.includes("near")));
});

test("retail packages preserve sourced envelopes and keep the entry bay clear", () => {
  const scene = compile();
  assert.ok(scene.displays.every(item => item.bayIndex !== scene.entryBayIndex));
  const csx = scene.displays.find(item => item.itemId.endsWith("63540"));
  const up = scene.displays.find(item => item.itemId.endsWith("63538"));
  assert.ok(csx);
  assert.ok(up);
  assert.equal(csx.packageDimensionsMetres.length, 0.254);
  assert.equal(csx.packageDimensionsMetres.width, 1.75 * 0.0254);
  assert.equal(csx.packageDimensionsMetres.height, 3.5 * 0.0254);
  assert.equal(csx.productDimensionsMetres.length, 8.5 * 0.0254);
  assert.equal(csx.frontLabel.roadName, "CSX");
  assert.equal(up.frontLabel.roadName, "Union Pacific");
  assert.equal(csx.economyCommercialState, "not-configured");
  assert.equal(up.economyCommercialState, "not-configured");
  assert.ok(scene.parts.some(part => part.materialKey === "retail-csx-blue"));
  assert.ok(scene.parts.some(part => part.materialKey === "retail-up-yellow"));
});

test("retail display compilation rejects invented or inconsistent package dimensions", () => {
  const altered = structuredClone(presentation);
  altered.displayProducts[0].presentation.outerDimensionsInches.length = 99;
  assert.throws(() => createRailwayRetailDisplayParts({
    catalogue, presentation: altered, shopWallZ: 18, shopBayCount: 6, shopUsableWidth: 16
  }), /sourced catalogue claim/);
});

test("retail display compilation rejects unsourced catalogue items", () => {
  const altered = structuredClone(catalogue);
  const item = altered.items.find(candidate => candidate.itemId === presentation.displayProducts[0].itemId);
  item.recordStatus = "research-seed";
  assert.throws(() => createRailwayRetailDisplayParts({
    catalogue: altered, presentation, shopWallZ: 18, shopBayCount: 6, shopUsableWidth: 16
  }), /sourced catalogue item/);
});
