import test from "node:test";
import assert from "node:assert/strict";
import { createTrackLayout } from "./model-railway-layout.mjs";
import { compileTrackGraphRouteCenterline } from "./model-railway-track-graph-centerline.mjs";
import {
  createHoCurvedTrackPiece,
  createHoStraightTrackPiece,
} from "./model-railway-track-piece-geometry.mjs";

test("HO straight piece exposes dimensioned centreline, opposing ports, and envelope", () => {
  const piece = createHoStraightTrackPiece({ partId: "ho-straight-100", lengthMetres: 0.1 });
  assert.equal(piece.schema, "singularity.model-railway-ho-track-piece-geometry.v1");
  assert.equal(piece.kind, "straight");
  assert.equal(piece.centerlineLengthMetres, 0.1);
  assert.deepEqual(piece.definition.ports.map(port => port.id), ["entry", "exit"]);
  assert.equal(piece.definition.ports[0].headingRadians, Math.PI);
  assert.equal(piece.definition.ports[1].headingRadians, 0);
  assert.deepEqual(piece.geometryBinding.routes[0].points, [
    { x: 0, y: 0, z: 0 },
    { x: 0, y: 0, z: 0.1 },
  ]);
  assert.ok(piece.definition.bounds.minX < 0);
  assert.ok(piece.definition.bounds.maxX > 0);
  assert.ok(Object.isFrozen(piece.definition.ports));
});

test("HO curve samples a true constant-radius arc and places its exit tangent", () => {
  const piece = createHoCurvedTrackPiece({
    partId: "ho-curve-r457-30-left",
    radiusMetres: 0.4572,
    sweepRadians: Math.PI / 6,
    handedness: -1,
  });
  assert.equal(piece.kind, "constant-radius-curve");
  assert.ok(piece.centerline.length >= 7);
  assert.ok(Math.abs(piece.centerline[0].x) < 1e-12);
  assert.ok(Math.abs(piece.centerline[0].z) < 1e-12);
  const endpoint = piece.centerline.at(-1);
  assert.ok(Math.abs(endpoint.x + 0.4572 * (1 - Math.cos(Math.PI / 6))) < 1e-12);
  assert.ok(Math.abs(endpoint.z - 0.4572 * Math.sin(Math.PI / 6)) < 1e-12);
  assert.ok(Math.abs(piece.definition.ports[1].headingRadians - (2 * Math.PI - Math.PI / 6)) < 1e-12);
  for (const point of piece.centerline) {
    const radialDistance = Math.hypot(point.x + 0.4572, point.z);
    assert.ok(Math.abs(radialDistance - 0.4572) < 1e-12);
  }
});

test("right-hand curves mirror left-hand curves without changing arc length", () => {
  const left = createHoCurvedTrackPiece({
    partId: "left-curve", radiusMetres: 0.5, sweepRadians: Math.PI / 4, handedness: -1,
  });
  const right = createHoCurvedTrackPiece({
    partId: "right-curve", radiusMetres: 0.5, sweepRadians: Math.PI / 4, handedness: 1,
  });
  assert.equal(left.centerlineLengthMetres, right.centerlineLengthMetres);
  assert.ok(Math.abs(left.centerline.at(-1).x + right.centerline.at(-1).x) < 1e-12);
  assert.ok(Math.abs(left.centerline.at(-1).z - right.centerline.at(-1).z) < 1e-12);
});

test("HO piece geometry rejects invalid dimensions, sweeps, and identities", () => {
  assert.throws(() => createHoStraightTrackPiece({ partId: "bad", lengthMetres: 0 }), /Straight length/);
  assert.throws(() => createHoCurvedTrackPiece({
    partId: "bad", radiusMetres: 0.5, sweepRadians: 0,
  }), /Curve sweep/);
  assert.throws(() => createHoCurvedTrackPiece({
    partId: "bad", radiusMetres: 0.5, sweepRadians: -Math.PI / 4,
  }), /positive/);
  assert.throws(() => createHoCurvedTrackPiece({
    partId: "bad", radiusMetres: 0.5, sweepRadians: Math.PI, maximumSegmentRadians: 0.000001,
  }), /unsafe number/);
  assert.throws(() => createHoCurvedTrackPiece({
    partId: "bad", radiusMetres: 0.5, sweepRadians: Math.PI / 4, handedness: 0,
  }), /handedness/);
  assert.throws(() => createHoCurvedTrackPiece({
    partId: "bad", radiusMetres: 0.5, sweepRadians: Math.PI / 4, maximumSegmentRadians: Math.PI / 6,
  }), /15-degree/);
  assert.throws(() => createHoStraightTrackPiece({ partId: " ", lengthMetres: 0.1 }), /identity/);
  assert.throws(() => createHoStraightTrackPiece({ partId: "bad", scaleId: "N", lengthMetres: 0.1 }), /HO track only/);
});

test("authored straight and curved pieces compile through a physically connected graph route", () => {
  const feeder = createHoStraightTrackPiece({ partId: "feeder-piece", lengthMetres: 0.2 });
  const approach = createHoStraightTrackPiece({ partId: "approach-piece", lengthMetres: 0.2 });
  const curve = createHoCurvedTrackPiece({
    partId: "curve-piece", radiusMetres: 0.4572, sweepRadians: Math.PI / 6, handedness: -1,
  });
  const destination = createHoStraightTrackPiece({ partId: "destination-piece", lengthMetres: 0.2 });
  const curveOrigin = { x: 1, z: 1.2 };
  const curveExit = curve.centerline.at(-1);
  const destinationOrigin = { x: curveOrigin.x + curveExit.x, z: curveOrigin.z + curveExit.z };
  const layout = createTrackLayout({
    scaleId: "HO", tableWidth: 3, tableDepth: 3,
    placements: [
      { placementId: "feeder", definition: feeder.definition, position: { x: 1, z: 0.8 }, rotationRadians: 0 },
      { placementId: "approach", definition: approach.definition, position: { x: 1, z: 1 }, rotationRadians: 0 },
      { placementId: "curve", definition: curve.definition, position: curveOrigin, rotationRadians: 0 },
      { placementId: "destination", definition: destination.definition, position: destinationOrigin, rotationRadians: -Math.PI / 6 },
    ],
  });
  const graphRoute = {
    schema: "singularity.model-railway-track-graph-route.v1",
    layoutRevision: layout.revision,
    startPlacementId: "approach",
    startEntryPortId: "entry",
    destinationPlacementId: "destination",
    trainId: "freight-test-01",
    steps: [
      {
        layoutRevision: layout.revision,
        fromPlacementId: "approach", entryPortId: "entry", exitPortId: "exit",
        toPlacementId: "curve", nextEntryPortId: "entry",
      },
      {
        layoutRevision: layout.revision,
        fromPlacementId: "curve", entryPortId: "entry", exitPortId: "exit",
        toPlacementId: "destination", nextEntryPortId: "entry",
      },
    ],
  };
  const geometryBindings = [
    { placementId: "approach", routes: approach.geometryBinding.routes },
    { placementId: "curve", routes: curve.geometryBinding.routes },
  ];
  const compiled = compileTrackGraphRouteCenterline(layout, graphRoute, geometryBindings);
  assert.equal(compiled.closed, false);
  assert.equal(compiled.segments.length, 2);
  assert.equal(compiled.segments[1].placementId, "curve");
  assert.ok(compiled.points.length >= 8);
  assert.ok(compiled.points.some(point => point.x < 1));
  assert.deepEqual(compiled.terminalConnector, { placementId: "destination", portId: "entry" });
});
