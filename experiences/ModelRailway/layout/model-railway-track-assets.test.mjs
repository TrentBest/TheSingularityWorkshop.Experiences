import test from "node:test";
import assert from "node:assert/strict";
import { createTrackLayout, createTrackPieceDefinition } from "./model-railway-layout.mjs";
import { createModelRailwaySceneSnapshot } from "./model-railway-scene-snapshot.mjs";
import { compileModelRailwayTrackAssets } from "./model-railway-track-assets.mjs";

const profile = {
  centerline: [{ x: 0, z: 0 }, { x: 0.5, z: 0 }],
  gaugeMetres: 0.0165,
  railHeadWidthMetres: 0.001,
  railHeightMetres: 0.002,
  tieLengthMetres: 0.03,
  tieWidthMetres: 0.003,
  tieHeightMetres: 0.002,
  tieSpacingMetres: 0.02,
};

function scene() {
  const definition = createTrackPieceDefinition({
    partId: "workshop-parametric-ho-flex-track",
    scaleId: "HO",
    ports: [
      { id: "a", x: 0, z: 0, headingRadians: Math.PI },
      { id: "b", x: 0.5, z: 0, headingRadians: 0 },
    ],
    bounds: { minX: 0, minZ: -0.02, maxX: 0.5, maxZ: 0.02 },
  });
  const layout = createTrackLayout({
    scaleId: "HO", tableWidth: 1, tableDepth: 0.5,
    placements: [{ placementId: "placement-1", definition, position: { x: 0.1, z: 0.25 }, rotationRadians: 0 }],
  });
  return createModelRailwaySceneSnapshot(layout);
}

test("track asset compiler resolves explicit geometry and preserves source provenance", () => {
  const result = compileModelRailwayTrackAssets(scene(), {
    "workshop-parametric-ho-flex-track": profile,
  });
  assert.equal(result.sourceId, "experiences.model-railway.layout");
  assert.equal(result.sourceRevision, 1);
  assert.equal(result.sourceRevisionId, "model-railway-layout:1");
  assert.equal(result.assets.length, 1);
  assert.equal(result.assets[0].entityId, "placement-1");
  assert.equal(result.assets[0].trackPartId, "workshop-parametric-ho-flex-track");
  assert.equal(result.assets[0].mesh.gaugeMetres, 0.0165);
  assert.ok(result.assets[0].mesh.rails.positions.length > 0);
  assert.ok(result.assets[0].mesh.sleepers.indices.length > 0);
  assert.ok(Object.isFrozen(result.assets[0].mesh.rails.positions));
});

test("track asset compiler rejects missing part geometry", () => {
  assert.throws(() => compileModelRailwayTrackAssets(scene(), {}), /No explicit geometry profile/);
});

test("track asset compiler rejects duplicate entities and non-HO scenes", () => {
  const source = scene();
  const duplicate = { ...source, entities: [source.entities[0], source.entities[0]] };
  assert.throws(() => compileModelRailwayTrackAssets(duplicate, {
    "workshop-parametric-ho-flex-track": profile,
  }), /Duplicate track entity/);
  assert.throws(() => compileModelRailwayTrackAssets({ ...source, representationScale: "N" }, {
    "workshop-parametric-ho-flex-track": profile,
  }), /supports HO representation only/);
});

test("track asset compiler rejects invalid mesh profile dimensions", () => {
  assert.throws(() => compileModelRailwayTrackAssets(scene(), {
    "workshop-parametric-ho-flex-track": { ...profile, tieSpacingMetres: 0 },
  }), /Tie spacing must be finite and positive/);
});
