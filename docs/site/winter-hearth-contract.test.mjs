import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";

const schema = JSON.parse(readFileSync("experiences/WinterHearth/contracts/winter-hearth-room.schema.json", "utf8"));
const room = JSON.parse(readFileSync("experiences/WinterHearth/contracts/winter-hearth-room.example.json", "utf8"));

test("Winter Hearth scenario is versioned and deliberately not overstated", () => {
  assert.equal(schema.$schema, "https://json-schema.org/draft/2020-12/schema");
  assert.equal(schema.properties.experienceKey.const, "winter-hearth");
  assert.equal(room.schemaVersion, 1);
  assert.equal(room.experienceKey, "winter-hearth");
  assert.equal(room.status, "concept");
});

test("fire and snowfall remain Physics-owned with unresolved providers", () => {
  assert.deepEqual(room.phenomena.map(x => x.kind).sort(), ["fire", "snowfall"]);
  for (const phenomenon of room.phenomena) {
    assert.equal(phenomenon.physicalOwner, "Physics");
    assert.equal(phenomenon.presentationOwner, "Visualize");
    assert.equal(phenomenon.providerState, "unresolved");
    assert.ok(phenomenon.evidenceRequirement.length > 0);
    assert.ok(phenomenon.limitations.length > 0);
  }
});

test("host presentation and player comfort stay separate from physical truth", () => {
  for (const value of Object.values(room.hostBoundary)) assert.equal(value, "host-owned");
  assert.equal(room.comfort.contrast, "very-high");
  assert.equal(room.comfort.snowPresentation, "subtle");
  assert.equal(room.comfort.flameBrightness, "comfortable");
  assert.ok(room.evidenceRules.some(rule => /visual preview is not a Physics run/i.test(rule)));
  assert.ok(room.evidenceRules.some(rule => /presentation quality/i.test(rule)));
});

test("room anchors and game surface are stable and readable", () => {
  assert.ok(room.room.anchors.includes("window"));
  assert.ok(room.room.anchors.includes("hearth"));
  assert.ok(room.room.anchors.includes("game-table"));
  assert.equal(room.room.gameSurface.surfaceId, "winter-hearth.game-table");
  assert.equal(room.room.gameSurface.minimumContrastIntent, "very-high");
});
