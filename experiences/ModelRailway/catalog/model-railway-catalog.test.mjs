import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { createModelRailwayCatalogueSnapshot, validateModelRailwayCatalogue } from "./model-railway-catalog.mjs";

const fixtureUrl = new URL("./model-railway-catalog.example.json", import.meta.url);
const fixture = JSON.parse(await readFile(fixtureUrl, "utf8"));

test("starter catalogue passes cross-record integrity validation", () => {
  const result = validateModelRailwayCatalogue(fixture);
  assert.equal(result.valid, true, JSON.stringify(result.errors));
});

test("snapshot is immutable and does not mutate the source", () => {
  const snapshot = createModelRailwayCatalogueSnapshot(fixture);
  assert.notEqual(snapshot, fixture);
  assert.ok(Object.isFrozen(snapshot));
  assert.ok(Object.isFrozen(snapshot.items));
  assert.ok(Object.isFrozen(snapshot.items[0]));
  assert.equal(Object.isFrozen(fixture), false);
});

test("duplicate item identity is rejected", () => {
  const invalid = structuredClone(fixture);
  invalid.items.push(structuredClone(invalid.items[0]));
  const result = validateModelRailwayCatalogue(invalid);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.path.endsWith(".itemId") && error.message.includes("Duplicate")));
});

test("undefined scale compatibility is rejected", () => {
  const invalid = structuredClone(fixture);
  invalid.items[0].scaleCompatibility = ["HO", "UNKNOWN"];
  const result = validateModelRailwayCatalogue(invalid);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.message.includes("undefined scale")));
});

test("claim references must resolve to a source on the same item", () => {
  const invalid = structuredClone(fixture);
  invalid.items[0].claims[0].sourceIds = ["missing-source"];
  const result = validateModelRailwayCatalogue(invalid);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.message.includes("unknown source")));
});

test("duplicate source and claim identities are rejected", () => {
  const invalid = structuredClone(fixture);
  invalid.items[0].claims.push(structuredClone(invalid.items[0].claims[0]));
  const result = validateModelRailwayCatalogue(invalid);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.message.includes("Duplicate claim identity")));
});

test("invalid catalogue cannot become a runtime snapshot", () => {
  const invalid = structuredClone(fixture);
  invalid.revision = 0;
  assert.throws(() => createModelRailwayCatalogueSnapshot(invalid), error =>
    error.validation?.errors.some(item => item.path === "$.revision"));
});

test("catalogue category vocabulary is accepted by the published JSON Schema", async () => {
  const schemaUrl = new URL("./model-railway-catalog.schema.json", import.meta.url);
  const schema = JSON.parse(await readFile(schemaUrl, "utf8"));
  const allowed = new Set(schema.$defs.item.properties.category.enum);
  for (const item of fixture.items) assert.ok(allowed.has(item.category), item.itemId + ": " + item.category);
});
