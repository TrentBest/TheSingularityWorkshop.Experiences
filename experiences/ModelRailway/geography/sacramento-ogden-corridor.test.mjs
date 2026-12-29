import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import {
  getGeographicTableAssignments,
  validateGeographicCorridorPlan,
} from "./sacramento-ogden-corridor.mjs";

const plan = JSON.parse(await readFile(
  new URL("./sacramento-ogden-corridor.v1.json", import.meta.url),
  "utf8",
));

test("committed Sacramento–Ogden corridor plan validates its FRA source and route evidence", () => {
  const validated = validateGeographicCorridorPlan(plan);
  assert.equal(validated.corridorId, "sacramento-ogden-central-corridor");
  assert.equal(validated.segments[0].nodeCount, 341);
  assert.equal(validated.segments[0].edgeCount, 340);
  assert.equal(validated.segments[0].start.name, "Sacramento");
  assert.equal(validated.segments[0].end.name, "Ogden UP mainline terminal approach");
});

test("three physical tables are assigned to geographic corridor regions in route order", () => {
  const assignments = getGeographicTableAssignments(plan);
  assert.deepEqual(assignments.map(item => item.tableId), [
    "freight-yard", "intermediate-scenic", "home-compact",
  ]);
  assert.equal(assignments[1].terrainTileId, "donner-summit-3dep-dem");
  assert.ok(assignments.every(item =>
    item.sceneBindingStatus.startsWith("table-instance-bound-to-compressed-geographic-reference-ribbon;")
  ));
  assert.ok(assignments.every(item =>
    item.sceneBindingStatus.includes("rail-profile-clearance-and-operating-geometry-unverified")
  ));
});

test("duplicate physical table assignments are rejected", () => {
  const malformed = structuredClone(plan);
  malformed.tableAssignments[1].tableId = malformed.tableAssignments[0].tableId;
  assert.throws(() => validateGeographicCorridorPlan(malformed), /duplicated/);
});

test("table route measures cannot exceed the compiled geographic segment", () => {
  const malformed = structuredClone(plan);
  malformed.tableAssignments[2].routeMeasureEndKm = 1200;
  assert.throws(() => validateGeographicCorridorPlan(malformed), /exceeds/);
});

test("route evidence rejects disconnected edge/node counts and distant endpoint snaps", () => {
  const malformed = structuredClone(plan);
  malformed.segments[0].nodeCount = 103;
  assert.throws(() => validateGeographicCorridorPlan(malformed), /route geometry evidence/);
  const distant = structuredClone(plan);
  distant.segments[0].end.snapDistanceKm = 10;
  assert.throws(() => validateGeographicCorridorPlan(distant), /snap exceeds/);
});

test("table assignment must reference a known geographic route segment", () => {
  const malformed = structuredClone(plan);
  malformed.tableAssignments[0].segmentId = "unknown-segment";
  assert.throws(() => validateGeographicCorridorPlan(malformed), /unknown route segment/);
});
