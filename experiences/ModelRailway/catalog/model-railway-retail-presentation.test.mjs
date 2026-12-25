import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { validateModelRailwayCatalogue } from "./model-railway-catalog.mjs";

const base = new URL("./", import.meta.url);
const catalogue = JSON.parse(await readFile(new URL("model-railway-catalog.example.json", base), "utf8"));
const retail = JSON.parse(await readFile(new URL("model-railway-retail-presentation.v1.json", base), "utf8"));

test("sourced GP40 retail variants are part of the validated railway catalogue", () => {
  const result = validateModelRailwayCatalogue(catalogue);
  assert.equal(result.valid, true, JSON.stringify(result.errors));
  const ids = new Set(catalogue.items.map(item => item.itemId));
  assert.ok(ids.has("bachmann.ho.gp40.csx-9704.63540"));
  assert.ok(ids.has("bachmann.ho.gp40.union-pacific-652.63538"));
});

test("every boxed display resolves to a catalogue item and has sourced package dimensions", () => {
  const ids = new Set(catalogue.items.map(item => item.itemId));
  for (const display of retail.displayProducts) {
    assert.ok(ids.has(display.itemId), `unresolved retail item: ${display.itemId}`);
    const item = catalogue.items.find(candidate => candidate.itemId === display.itemId);
    const packageClaim = item.claims.find(claim => claim.property === "retailPackageDimensions");
    assert.ok(packageClaim, `missing package dimensions: ${display.itemId}`);
    assert.equal(packageClaim.status, "sourced");
    assert.deepEqual(display.presentation.outerDimensionsInches, packageClaim.value);
  }
});

test("retail presentation does not impersonate Economy pricing or stock", () => {
  assert.equal(retail.currencyAuthority, "Economy");
  assert.match(retail.pricePolicy, /No price is assigned/);
  assert.match(retail.stockPolicy, /No stock quantity is assigned/);
  assert.equal(retail.economyIntegration.simulatedPurchase, "not connected");
});

test("display product identities and shelf slots are unique", () => {
  assert.equal(new Set(retail.displayProducts.map(item => item.displayId)).size, retail.displayProducts.length);
  const placements = retail.displayProducts.map(item => item.presentation.placement);
  assert.equal(new Set(placements).size, placements.length);
});
