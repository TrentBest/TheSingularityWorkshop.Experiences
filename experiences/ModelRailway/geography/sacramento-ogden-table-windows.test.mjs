import assert from "node:assert/strict";
import test from "node:test";
import { compileSacramentoOgdenTableWindows } from "./sacramento-ogden-table-windows.mjs";

const corridorPlan = {
  schema: "singularity.model-railway-geographic-corridor.v1",
  corridorId: "sacramento-ogden-central-corridor",
  tableAssignments: [
    { tableId: "freight-yard", region: "Sacramento / Roseville", purpose: "Yard approaches", routeMeasureStartKm: 0, routeMeasureEndKm: 35 },
    { tableId: "intermediate-scenic", region: "Donner Summit / Sierra Nevada", purpose: "Mountain crossing", routeMeasureStartKm: 140, routeMeasureEndKm: 190 },
    { tableId: "home-compact", region: "Lakeside subdivision / Ogden", purpose: "Terminal approach", routeMeasureStartKm: 1050, routeMeasureEndKm: 1098.986 }
  ]
};

function makeRoute() {
  return {
    schema: "fsm-rest.rail-corridor-route.v1",
    routeId: "sacramento-ogden-up-freight-candidate",
    route: {
      nodeCount: 8,
      edgeCount: 7,
      steps: Array.from({ length: 7 }, (_, index) => ({ fraArcId: index + 1 })),
      geometryLengthKm: 1098.986,
      geometry: {
        type: "LineString",
        coordinates: [
          [-121.5, 38.5], [-121.1, 38.8], [-120.7, 39.0],
          [-120.4, 39.2], [-120.3, 39.3], [-120.0, 39.5],
          [-112.5, 41.0], [-112.0, 41.2]
        ]
      },
      routeMeasureKmByVertex: [0, 35, 140, 160, 190, 1050, 1070, 1098.986]
    }
  };
}

test("compiles three real route-measure windows into bounded physical table footprints", () => {
  const result = compileSacramentoOgdenTableWindows({
    route: makeRoute(),
    corridorPlan
  });

  assert.equal(result.schema, "singularity.model-railway-sacramento-ogden-table-windows.v1");
  assert.equal(result.routeId, "sacramento-ogden-up-freight-candidate");
  assert.equal(result.windows.length, 3);
  for (const window of result.windows) {
    assert.ok(window.sourcePointCount >= 2);
    assert.ok(window.localPoints.length >= 2);
    assert.ok(window.localPoints.every(point =>
      point.x >= window.tableEdgeClearanceMetres - 1e-9
      && point.x <= window.tableDimensionsMetres.width - window.tableEdgeClearanceMetres + 1e-9
      && point.z >= window.tableEdgeClearanceMetres - 1e-9
      && point.z <= window.tableDimensionsMetres.depth - window.tableEdgeClearanceMetres + 1e-9
    ));
    assert.ok(window.localEquirectangularTransform.geographicMetresPerTableMetre > 1000);
    assert.equal(window.sourceCoordinateReferenceSystem, "EPSG:4326");
    assert.match(window.trackGeometryBindingStatus, /reference-ribbon-ready/);
    assert.match(window.evidenceClass, /not-survey-grade-track/);
  }
});

test("interpolates geographic route window boundaries when no source vertex lies at the measure", () => {
  const route = makeRoute();
  const localPlan = structuredClone(corridorPlan);
  localPlan.tableAssignments[0].routeMeasureStartKm = 10;
  localPlan.tableAssignments[0].routeMeasureEndKm = 30;

  const result = compileSacramentoOgdenTableWindows({ route, corridorPlan: localPlan });
  const window = result.windows.find(item => item.tableId === "freight-yard");

  assert.equal(window.routeMeasureStartKm, 10);
  assert.equal(window.routeMeasureEndKm, 30);
  assert.equal(window.sourcePointCount, 2);
  assert.ok(window.sourceGeographicCoordinates[0][0] > -121.5);
  assert.ok(window.sourceGeographicCoordinates[1][0] < -121.1);
});

test("accepts repeated route vertices with non-decreasing measures without losing route order", () => {
  const route = makeRoute();
  route.route.geometry.coordinates.splice(1, 0, [-121.5, 38.5]);
  route.route.routeMeasureKmByVertex.splice(1, 0, 0);
  route.route.nodeCount = 9;
  route.route.edgeCount = 8;
  route.route.steps.push({ fraArcId: 8 });

  const result = compileSacramentoOgdenTableWindows({ route, corridorPlan });
  assert.equal(result.windows.length, 3);
});

test("rejects a disconnected route graph and non-monotonic route measures", () => {
  const disconnected = makeRoute();
  disconnected.route.nodeCount = 9;
  assert.throws(
    () => compileSacramentoOgdenTableWindows({ route: disconnected, corridorPlan }),
    /connected/
  );

  const nonMonotonic = makeRoute();
  nonMonotonic.route.routeMeasureKmByVertex[3] = 10;
  assert.throws(
    () => compileSacramentoOgdenTableWindows({ route: nonMonotonic, corridorPlan }),
    /non-decreasing/
  );
});

test("rejects duplicate or unknown physical table assignments", () => {
  const duplicate = structuredClone(corridorPlan);
  duplicate.tableAssignments[2].tableId = "freight-yard";
  assert.throws(
    () => compileSacramentoOgdenTableWindows({ route: makeRoute(), corridorPlan: duplicate }),
    /three distinct/
  );

  const unknown = structuredClone(corridorPlan);
  unknown.tableAssignments[0].tableId = "unknown-table";
  assert.throws(
    () => compileSacramentoOgdenTableWindows({ route: makeRoute(), corridorPlan: unknown }),
    /No physical table preset/
  );
});
