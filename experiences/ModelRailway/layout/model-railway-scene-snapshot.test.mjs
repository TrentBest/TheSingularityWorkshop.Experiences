import test from "node:test";
import assert from "node:assert/strict";
import { createTrackPieceDefinition, createTrackLayout } from "./model-railway-layout.mjs";
import { createModelRailwaySceneSnapshot } from "./model-railway-scene-snapshot.mjs";

const straight = createTrackPieceDefinition({
  partId: "research.ho.straight-1000mm",
  scaleId: "HO",
  ports: [
    { id: "west", x: 0, z: 0, headingRadians: Math.PI },
    { id: "east", x: 1, z: 0, headingRadians: 0 },
  ],
  bounds: { minX: 0, minZ: -0.04, maxX: 1, maxZ: 0.04 },
});

function layout(revision = 3) {
  return createTrackLayout({
    scaleId: "HO",
    revision,
    tableWidth: 2,
    tableDepth: 1,
    placements: [{
      placementId: "track-placement-001",
      definition: straight,
      position: { x: 0.5, z: 0.5 },
      rotationRadians: Math.PI / 2,
    }],
  });
}

test("scene source snapshot preserves layout provenance and stable semantic identities", () => {
  const snapshot = createModelRailwaySceneSnapshot(layout());
  assert.equal(snapshot.schema, "singularity.model-railway-scene-source.v1");
  assert.equal(snapshot.sourceId, "experiences.model-railway.layout");
  assert.equal(snapshot.sourceRevision, 3);
  assert.equal(snapshot.sourceRevisionId, "model-railway-layout:3");
  assert.equal(snapshot.coordinateFrame, "model-railway-table-local");
  assert.equal(snapshot.spatialUnit, "metres");
  assert.equal(snapshot.representationScale, "HO");
  assert.equal(snapshot.entities[0].entityId, "track-placement-001");
  assert.equal(snapshot.entities[0].trackPartId, "research.ho.straight-1000mm");
  assert.equal(snapshot.entities[0].transform.translation.x, 0.5);
  assert.equal(snapshot.entities[0].transform.translation.y, 0);
  assert.equal(snapshot.entities[0].transform.translation.z, 0.5);
  assert.equal(snapshot.entities[0].transform.rotationRadiansAboutY, Math.PI / 2);
});

test("scene source snapshot is detached and deeply immutable", () => {
  const source = layout();
  const snapshot = createModelRailwaySceneSnapshot(source);
  assert.ok(Object.isFrozen(snapshot));
  assert.ok(Object.isFrozen(snapshot.entities));
  assert.ok(Object.isFrozen(snapshot.entities[0].transform.translation));
  assert.ok(Object.isFrozen(snapshot.entities[0].connectors[0]));
  assert.throws(() => { snapshot.entities[0].entityId = "changed"; }, TypeError);
  assert.equal(source.placements[0].placementId, "track-placement-001");
});

test("scene source snapshot rejects invalid source layouts and invalid provenance", () => {
  assert.throws(() => createModelRailwaySceneSnapshot(null), /revisioned Model Railway layout/);
  assert.throws(() => createModelRailwaySceneSnapshot(layout(), { sourceId: " " }), /source identity/);
  const invalid = {
    ...layout(),
    placements: [{
      ...layout().placements[0],
      position: { x: 2, z: 0.5 },
    }],
  };
  assert.throws(() => createModelRailwaySceneSnapshot(invalid), /invalid layout/);
});

test("scene source snapshot does not invent renderer resource identities", () => {
  const snapshot = createModelRailwaySceneSnapshot(layout());
  assert.equal("geometry" in snapshot.entities[0], false);
  assert.equal("material" in snapshot.entities[0], false);
});
