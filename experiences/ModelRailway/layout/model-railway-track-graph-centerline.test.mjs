// Included by the Model Railway workflow's layout/*.test.mjs validation glob.
import test from "node:test";
import assert from "node:assert/strict";
import { createTrackPieceDefinition, createTrackLayout } from "./model-railway-layout.mjs";
import { compileTrackGraphRouteCenterline } from "./model-railway-track-graph-centerline.mjs";

const straight = createTrackPieceDefinition({
  partId: "centerline-test-straight",
  scaleId: "HO",
  ports: [
    { id: "west", x: -0.5, z: 0, headingRadians: Math.PI },
    { id: "east", x: 0.5, z: 0, headingRadians: 0 },
  ],
  bounds: { minX: -0.5, minZ: -0.1, maxX: 0.5, maxZ: 0.1 },
});

function fixture(rotationRadians = 0) {
  const layout = createTrackLayout({
    scaleId: "HO", tableWidth: 4, tableDepth: 3,
    placements: [
      { placementId: "a", definition: straight, position: { x: 1, z: 1 }, rotationRadians },
      { placementId: "b", definition: straight, position: {
        x: rotationRadians === 0 ? 2 : 1,
        z: rotationRadians === 0 ? 1 : 2,
      }, rotationRadians },
    ],
  });
  const route = {
    schema: "singularity.model-railway-track-graph-route.v1",
    layoutRevision: layout.revision,
    startPlacementId: "a",
    startEntryPortId: "west",
    destinationPlacementId: "b",
    trainId: "freight-01",
    steps: [{
      layoutRevision: layout.revision,
      fromPlacementId: "a", entryPortId: "west", exitPortId: "east",
      toPlacementId: "b", nextEntryPortId: "west",
    }],
  };
  const geometryBindings = [{
    placementId: "a",
    routes: [{ fromPortId: "west", toPortId: "east", points: [
      { x: -0.5, z: 0 }, { x: 0, z: 0 }, { x: 0.5, z: 0 },
    ] }],
  }];
  return { layout, route, geometryBindings };
}

test("rejects a zero-step route instead of emitting an unusable empty centreline", () => {
  const { layout } = fixture();
  const emptyRoute = {
    schema: "singularity.model-railway-track-graph-route.v1",
    layoutRevision: layout.revision,
    startPlacementId: "a",
    startEntryPortId: "west",
    destinationPlacementId: "a",
    steps: [],
  };
  assert.throws(
    () => compileTrackGraphRouteCenterline(layout, emptyRoute, []),
    /at least one traversed track edge/,
  );
});

test("compiles a graph edge into world-space authored centreline points", () => {
  const { layout, route, geometryBindings } = fixture();
  const compiled = compileTrackGraphRouteCenterline(layout, route, geometryBindings);
  assert.equal(compiled.schema, "singularity.model-railway-track-graph-centerline.v1");
  assert.equal(compiled.closed, false);
  assert.deepEqual(compiled.points, [
    { x: 0.5, y: 0, z: 1 },
    { x: 1, y: 0, z: 1 },
    { x: 1.5, y: 0, z: 1 },
  ]);
  assert.deepEqual(compiled.terminalConnector, { placementId: "b", portId: "west" });
  assert.equal(compiled.segments[0].placementId, "a");
});

test("reverses authored geometry when traversing a piece from the opposite connector", () => {
  const { layout, route, geometryBindings } = fixture();
  const reversedGeometry = [{
    placementId: "a",
    routes: [{
      fromPortId: "east", toPortId: "west",
      points: [{ x: 0.5, z: 0 }, { x: 0, z: 0 }, { x: -0.5, z: 0 }],
    }],
  }];
  const compiled = compileTrackGraphRouteCenterline(layout, route, reversedGeometry);
  assert.deepEqual(compiled.points.map(point => point.x), [0.5, 1, 1.5]);
  assert.equal(compiled.segments[0].reversed, true);
});

test("rotates local centreline geometry with its physical placement", () => {
  const { layout, route, geometryBindings } = fixture(Math.PI / 2);
  const compiled = compileTrackGraphRouteCenterline(layout, route, geometryBindings);
  assert.ok(Math.abs(compiled.points[0].x - 1) < 1e-9);
  assert.ok(Math.abs(compiled.points[0].z - 0.5) < 1e-9);
  assert.ok(Math.abs(compiled.points.at(-1).z - 1.5) < 1e-9);
});

test("fails closed for stale routes, missing geometry, and connector mismatch", () => {
  const { layout, route, geometryBindings } = fixture();
  assert.throws(() => compileTrackGraphRouteCenterline(layout, { ...route, layoutRevision: 2 }, geometryBindings), /stale/);
  assert.throws(() => compileTrackGraphRouteCenterline(layout, route, []), /geometry is missing/);
  const invalid = [{
    placementId: "a",
    routes: [{ fromPortId: "west", toPortId: "east", points: [
      { x: -0.4, z: 0 }, { x: 0.5, z: 0 },
    ] }],
  }];
  assert.throws(() => compileTrackGraphRouteCenterline(layout, route, invalid), /endpoints do not match/);
});

test("rejects duplicate geometry bindings and malformed centreline points", () => {
  const { layout, route, geometryBindings } = fixture();
  assert.throws(() => compileTrackGraphRouteCenterline(layout, route, [
    ...geometryBindings, geometryBindings[0],
  ]), /only one geometry binding/);
  const malformed = [{
    placementId: "a",
    routes: [{ fromPortId: "west", toPortId: "east", points: [
      { x: -0.5, z: 0 }, { x: Number.NaN, z: 0.5 },
    ] }],
  }];
  assert.throws(() => compileTrackGraphRouteCenterline(layout, route, malformed), /finite/);
});

test("zero-step centreline routes still require a real connected start connector", () => {\n  const { layout, route } = fixture();\n  const zeroStep = { ...route, destinationPlacementId: "a", steps: [] };\n  const compiled = compileTrackGraphRouteCenterline(layout, zeroStep, []);\n  assert.deepEqual(compiled.points, []);\n  assert.equal(compiled.terminalConnector, null);\n  assert.throws(() => compileTrackGraphRouteCenterline(layout, { ...zeroStep, startEntryPortId: "missing-port" }, []), /must belong to its start placement/);\n  assert.throws(() => compileTrackGraphRouteCenterline(layout, { ...zeroStep, startPlacementId: "b", startEntryPortId: "east" }, []), /not connected to another track placement/);\n});\n\ntest("rejects graph steps that do not follow connector-contiguous route order", () => {
  const { layout, route, geometryBindings } = fixture();
  const disconnected = {
    ...route,
    steps: [
      route.steps[0],
      { ...route.steps[0], fromPlacementId: "b", entryPortId: "east" },
    ],
  };
  assert.throws(() => compileTrackGraphRouteCenterline(layout, disconnected, geometryBindings), /not connector-contiguous/);
  assert.throws(() => compileTrackGraphRouteCenterline(layout, {
    ...route,
    steps: [{ ...route.steps[0], fromPlacementId: "b" }],
  }, geometryBindings), /do not begin/);
});

test("requires every compiled graph edge to match the physical layout connection", () => {
  const { layout, route, geometryBindings } = fixture();
  assert.throws(() => compileTrackGraphRouteCenterline(layout, {
    ...route,
    steps: [{ ...route.steps[0], nextEntryPortId: "east" }],
  }, geometryBindings), /physical layout connector graph/);
});
