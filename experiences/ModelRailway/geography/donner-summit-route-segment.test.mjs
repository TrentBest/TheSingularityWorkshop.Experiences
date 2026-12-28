import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { validateDonnerRouteSegment } from "./sacramento-ogden-corridor.mjs";

const fixture = JSON.parse(await readFile(
  new URL("./donner-summit-route-segment.v1.json", import.meta.url),
  "utf8",
));

test("Donner route overlay is projected into the real DEM horizontal frame", () => {
  const segment = validateDonnerRouteSegment(fixture);
  assert.equal(segment.coordinateReferenceSystem, "EPSG:26910");
  assert.equal(segment.terrainTileId, "donner-summit-3dep-dem");
  assert.equal(segment.trackEdgeCount, 4);
  assert.equal(segment.clippedVertexCount, 78);
  assert.equal(segment.routeMeasureStartKm, 160.68371587392565);
  assert.equal(segment.routeMeasureEndKm, 170.33427968251422);
  assert.ok(Math.abs(segment.clippedGeometryLengthMetres - 5680.552043452497) < 1e-6);
  assert.equal(segment.terrainBoundsKind, "heightfield-sample-centre-domain");
  assert.equal(segment.terrainBounds.minX, 727526.4651368331);
  assert.equal(segment.terrainBounds.maxX, 732853.5337017684);
  assert.deepEqual(segment.trackEdges.map(edge => edge.fraArcId), [
    335515, 337941, 328707, 344850,
  ]);
});

test("every clipped Donner route point is inside the DEM raster bounds", () => {
  const segment = validateDonnerRouteSegment(fixture);
  for (const line of segment.geometry.coordinates) {
    for (const [x, y] of line) {
      assert.ok(x >= segment.terrainBounds.minX - 1e-6);
      assert.ok(x <= segment.terrainBounds.maxX + 1e-6);
      assert.ok(y >= segment.terrainBounds.minY - 1e-6);
      assert.ok(y <= segment.terrainBounds.maxY + 1e-6);
    }
  }
});

test("rejects a route overlay in the wrong CRS", () => {
  assert.throws(
    () => validateDonnerRouteSegment({ ...fixture, coordinateReferenceSystem: "EPSG:4326" }),
    /projected frame/,
  );
});

test("rejects duplicate or non-UP freight edges", () => {
  const duplicate = {
    ...fixture,
    trackEdges: [...fixture.trackEdges, fixture.trackEdges[0]],
    trackEdgeCount: fixture.trackEdgeCount + 1,
  };
  assert.throws(() => validateDonnerRouteSegment(duplicate), /duplicate or non-UP freight edge/);
});

test("rejects route points that escape the DEM tile bounds", () => {
  const altered = structuredClone(fixture);
  altered.geometry.coordinates[0][0][0] = altered.terrainBounds.maxX + 1;
  assert.throws(() => validateDonnerRouteSegment(altered), /outside the DEM tile bounds/);
});

test("rejects geometry evidence when clipped vertex count is stale", () => {
  assert.throws(
    () => validateDonnerRouteSegment({ ...fixture, clippedVertexCount: 77 }),
    /counts or length/,
  );
});
