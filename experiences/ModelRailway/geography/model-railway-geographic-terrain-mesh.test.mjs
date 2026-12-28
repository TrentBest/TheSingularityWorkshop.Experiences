import assert from "node:assert/strict";
import test from "node:test";
import { createHash } from "node:crypto";
import { deflateSync } from "node:zlib";
import { createGeographicTerrainReliefMesh } from "./model-railway-geographic-terrain-mesh.mjs";

function makeSource(values = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11]) {
  const raw = Buffer.alloc(values.length * 4);
  values.forEach((value, index) => raw.writeFloatLE(value, index * 4));
  const compressed = deflateSync(raw);
  return {
    schema: "physics.terrain-heightfield-source-sample.v2",
    tileId: "donner-summit-3dep-dem",
    source: { rasterSha256: "raster-digest" },
    heightField: {
      width: 4,
      height: 3,
      originX: 100,
      originY: 200,
      originIsCellCentre: true,
      cellWidth: 10,
      cellHeight: 10,
      sampleBounds: { minX: 100, minY: 200, maxX: 130, maxY: 220 },
      coordinateFrameId: "EPSG:26910",
      verticalDatum: "UNVERIFIED:vertical-datum-not-declared",
      linearUnit: "metre",
      verticalUnit: "unknown",
      positiveVerticalDirection: "unverified-up",
      rowOrder: "south-to-north",
      columnOrder: "west-to-east",
      encoding: "zlib-base64-f32le",
      minimumElevation: Math.min(...values),
      maximumElevation: Math.max(...values),
      dataSha256: createHash("sha256").update(compressed).digest("hex"),
      uncompressedDataSha256: createHash("sha256").update(raw).digest("hex"),
      dataBase64: compressed.toString("base64")
    }
  };
}

test("builds a bounded decimated relief mesh and preserves unknown vertical provenance", () => {
  const result = createGeographicTerrainReliefMesh({
    heightFieldSource: makeSource(),
    widthMetres: 1.25,
    depthMetres: 1.25,
    displayReliefHeightMetres: 0.18,
    sampleStep: 2
  });

  assert.equal(result.schema, "experiences.model-railway-geographic-terrain-relief-mesh.v1");
  assert.equal(result.tileId, "donner-summit-3dep-dem");
  assert.equal(result.sourceCoordinateFrameId, "EPSG:26910");
  assert.deepEqual(result.sourceSampleBounds, { minX: 100, minY: 200, maxX: 130, maxY: 220 });
  assert.equal(result.sourceOriginIsCellCentre, true);
  assert.equal(result.horizontalUnit, "metre");
  assert.equal(result.verticalUnit, "unknown");
  assert.match(result.verticalDatum, /^UNVERIFIED:/);
  assert.equal(result.displayTransform.physicalScaleValidated, false);
  assert.equal(result.decimation.outputColumns, 3);
  assert.equal(result.decimation.outputRows, 2);
  assert.equal(result.decimation.displayVertexCount, 6);
  assert.equal(result.decimation.displayTriangleCount, 4);
  assert.equal(result.positions.length, 18);
  assert.equal(result.indices.length, 12);
  for (let index = 0; index < result.positions.length; index += 3) {
    assert.ok(result.positions[index] >= 0.04 - 1e-9);
    assert.ok(result.positions[index] <= 1.25 - 0.04 + 1e-9);
    assert.ok(result.positions[index + 1] >= 0.004 - 1e-9);
    assert.ok(result.positions[index + 1] <= 0.184 + 1e-9);
    assert.ok(result.positions[index + 2] >= 0.04 - 1e-9);
    assert.ok(result.positions[index + 2] <= 1.25 - 0.04 + 1e-9);
  }
});

test("rejects compressed payload digest mismatch", () => {
  const source = makeSource();
  source.heightField.dataSha256 = "0".repeat(64);
  assert.throws(
    () => createGeographicTerrainReliefMesh({ heightFieldSource: source, widthMetres: 1, depthMetres: 1 }),
    /compressed payload SHA-256/
  );
});

test("rejects missing vertical-unit provenance rather than inventing metres", () => {
  const source = makeSource();
  delete source.heightField.verticalUnit;
  assert.throws(
    () => createGeographicTerrainReliefMesh({ heightFieldSource: source, widthMetres: 1, depthMetres: 1 }),
    /unit provenance/
  );
});

test("rejects non-finite terrain samples", () => {
  const source = makeSource([0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, Number.NaN]);
  assert.throws(
    () => createGeographicTerrainReliefMesh({ heightFieldSource: source, widthMetres: 1, depthMetres: 1 }),
    /non-finite Float32/
  );
});
